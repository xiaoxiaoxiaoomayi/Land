#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Text;
using System.Threading;

namespace Cysharp.Threading.Tasks.Diagnostics
{
    /// <summary>
    /// 编辑器工作流计时；由采集命令显式开启，关闭日志仍保留统计，不参与业务调度。
    /// </summary>
    public static class WorkflowPerformanceProbe
    {
        // 所有统计写入与快照共用一把锁；关闭采集时不读取时间、不创建日志字符串。
        private static readonly object Gate = new object();
        // 聚合键按调用点、线程和采集秒分组；慢调用列表保留达到阈值的单次样本。
        private static readonly Dictionary<(object, int, int), Window> Windows = new Dictionary<(object, int, int), Window>();
        private static readonly List<SlowSample> SlowSamples = new List<SlowSample>();
        // 代数用于隔离跨越停止/重启边界的在途 Scope。
        private static volatile bool enabled;
        private static int generation;
        private static int mainThreadId;
        // 使用 Stopwatch 时间戳计算持续时间，startedUtc 仅用于与战斗采集对齐。
        private static long captureStart;
        private static long captureEnd;
        private static string startedUtc;
        private static double slowThresholdMs;
        private static int logCursor;
        // 静默采集仅跳过采集器日志，不改变 Unity 日志设置或慢调用统计。
        private static bool emitSlowLogs = true;
        // 只发布战斗线程最近观测值，供主线程关联时间线，不回写任何战斗状态。
        private static long latestLogicMs = -1;
        private static int latestUnits = -1;

        /// <summary>当前是否正在采集；与 Unity 日志开关相互独立。</summary>
        public static bool IsCapturing => enabled;

        /// <summary>记录一个同步调用片段，结构体避免为每次计时创建对象。</summary>
        public readonly struct Scope : IDisposable
        {
            // key 延迟到导出时解析名称；其余字段固定本次计时的会话、线程及战斗上下文。
            private readonly object key;
            private readonly long start;
            private readonly int session;
            private readonly int thread;
            private readonly int frame;
            private readonly int detail;
            private readonly long logic;
            private readonly int units;

            internal Scope(object key, int detail)
            {
                this.key = key;
                this.detail = detail;
                session = Volatile.Read(ref generation);
                thread = Thread.CurrentThread.ManagedThreadId;
                // 工作线程不调用 Unity 的帧号接口。
                frame = thread == mainThreadId ? UnityEngine.Time.frameCount : -1;
                logic = Volatile.Read(ref latestLogicMs);
                units = Volatile.Read(ref latestUnits);
                start = Stopwatch.GetTimestamp();
            }

            /// <summary>保存本次同步片段耗时；异常仍按原调用链向外传播。</summary>
            public void Dispose()
            {
                if (key == null) return;
                long end = Stopwatch.GetTimestamp();
                double cost = (end - start) * (1000d / Stopwatch.Frequency);
                lock (Gate)
                {
                    // 旧会话里尚未结束的调用不能混入下一轮采集。
                    if (!enabled || session != generation) return;
                    double atMs = (start - captureStart) * (1000d / Stopwatch.Frequency);
                    var windowKey = (key, thread, (int)(atMs / 1000d));
                    if (!Windows.TryGetValue(windowKey, out var window))
                    {
                        window = new Window { key = key, threadId = thread, second = windowKey.Item3 };
                        Windows.Add(windowKey, window);
                    }
                    window.calls++;
                    window.totalMs += cost;
                    window.maxMs = Math.Max(window.maxMs, cost);
                    if (cost >= slowThresholdMs)
                    {
                        SlowSamples.Add(new SlowSample
                        {
                            key = key, atMs = atMs, costMs = cost, threadId = thread,
                            frame = frame, logicMs = logic, units = units, detail = detail
                        });
                    }
                }
            }
        }

        /// <summary>计时命名业务片段；detail 可附带单位 ID 等诊断信息。</summary>
        public static Scope Measure(string name, int detail = -1) => enabled ? new Scope(name, detail) : default;

        /// <summary>计时具体异步状态机或轮询项；类型名称只在输出时解析。</summary>
        public static Scope Measure(Type type) => enabled ? new Scope(type, -1) : default;

        /// <summary>计时同步续体；保留原委托，不包装或重排回调。</summary>
        public static Scope Measure(MethodInfo method) => enabled ? new Scope(method, -1) : default;

        /// <summary>由战斗线程发布最近逻辑时间及实体总数，供跨线程结果关联。</summary>
        public static void PublishBattleState(long logicMs, int units)
        {
            if (!enabled) return;
            Volatile.Write(ref latestLogicMs, logicMs);
            Volatile.Write(ref latestUnits, units);
        }

        /// <summary>在编辑器主线程开启新会话；重复开启显式报错，不丢弃已有结果。</summary>
        public static void StartCapture(double thresholdMs = 10d)
        {
            StartCapture(thresholdMs, true);
        }

        /// <summary>开启新会话，并可选择是否输出采集器自身的慢调用日志。</summary>
        public static void StartCapture(double thresholdMs, bool emitSlowLogs)
        {
            if (thresholdMs <= 0d || double.IsNaN(thresholdMs) || double.IsInfinity(thresholdMs))
                throw new ArgumentOutOfRangeException(nameof(thresholdMs));
            lock (Gate)
            {
                if (enabled) throw new InvalidOperationException("工作流性能采集已经开启。");
                Windows.Clear();
                SlowSamples.Clear();
                generation++;
                mainThreadId = Thread.CurrentThread.ManagedThreadId;
                latestLogicMs = -1;
                latestUnits = -1;
                logCursor = 0;
                slowThresholdMs = thresholdMs;
                WorkflowPerformanceProbe.emitSlowLogs = emitSlowLogs;
                startedUtc = DateTime.UtcNow.ToString("O");
                captureStart = Stopwatch.GetTimestamp();
                captureEnd = captureStart;
                enabled = true;
                UnityEditor.EditorApplication.update += FlushLogs;
            }
        }

        /// <summary>停止会话并移除日志回调；统计保留到下次显式开启，供 MCP 导出。</summary>
        public static void StopCapture()
        {
            lock (Gate)
            {
                if (!enabled) throw new InvalidOperationException("工作流性能采集尚未开启。");
                enabled = false;
                captureEnd = Stopwatch.GetTimestamp();
                UnityEditor.EditorApplication.update -= FlushLogs;
            }
            FlushLogs();
        }

        /// <summary>复制每秒聚合与慢调用；包含耗时不能跨父子片段相加。</summary>
        public static Report GetReport()
        {
            lock (Gate)
            {
                var windows = new Window[Windows.Count];
                int index = 0;
                foreach (var value in Windows.Values)
                {
                    windows[index++] = new Window
                    {
                        name = Describe(value.key), second = value.second, threadId = value.threadId,
                        calls = value.calls, totalMs = value.totalMs, maxMs = value.maxMs
                    };
                }
                var slow = SlowSamples.ToArray();
                for (int i = 0; i < slow.Length; i++) slow[i].name = Describe(slow[i].key);
                return new Report
                {
                    startedUtc = startedUtc, isCapturing = enabled, mainThreadId = mainThreadId,
                    durationMs = ((enabled ? Stopwatch.GetTimestamp() : captureEnd) - captureStart) * (1000d / Stopwatch.Frequency),
                    slowThresholdMs = slowThresholdMs, windows = windows, slowSamples = slow
                };
            }
        }

        /// <summary>在编辑器更新中统一输出慢调用，避免日志开销被计入被测回调。</summary>
        private static void FlushLogs()
        {
            SlowSample[] pending;
            lock (Gate)
            {
                if (!emitSlowLogs)
                {
                    logCursor = SlowSamples.Count;
                    return;
                }

                // 日志关闭时不创建字符串，也不积压待打印日志；采集数据仍完整保留。
                if (!UnityEngine.Debug.unityLogger.IsLogTypeAllowed(UnityEngine.LogType.Log))
                {
                    logCursor = SlowSamples.Count;
                    return;
                }
                int count = SlowSamples.Count - logCursor;
                if (count == 0) return;
                pending = SlowSamples.GetRange(logCursor, count).ToArray();
                logCursor = SlowSamples.Count;
            }
            var text = new StringBuilder("[WorkflowPerf] 同步慢调用（包含子调用耗时）");
            foreach (var sample in pending)
            {
                text.AppendFormat("\n采集+{0:F1}ms 线程={1} 帧={2} 逻辑={3}ms 实体={4} 明细={5} 耗时={6:F2}ms {7}",
                    sample.atMs, sample.threadId, sample.frame, sample.logicMs, sample.units,
                    sample.detail, sample.costMs, Describe(sample.key));
            }
            UnityEngine.Debug.Log(text.ToString());
        }

        private static string Describe(object key)
        {
            if (key is Type type) return type.FullName;
            if (key is MethodInfo method) return method.DeclaringType.FullName + "." + method.Name;
            return (string)key;
        }

        /// <summary>导出数据：按线程及采集秒分组，保留具体慢调用和最近战斗状态。</summary>
        [Serializable]
        public sealed class Report
        {
            // startedUtc 用于跨采集器对齐；durationMs 是本会话累计时长。
            public string startedUtc;
            public bool isCapturing;
            public int mainThreadId;
            public double durationMs;
            // 慢调用阈值和按线程、秒聚合后的结果。
            public double slowThresholdMs;
            public Window[] windows;
            public SlowSample[] slowSamples;
        }

        /// <summary>每个同步片段的一秒聚合；同名片段仍按线程分开统计。</summary>
        [Serializable]
        public sealed class Window
        {
            [NonSerialized] internal object key;
            // name 是导出时解析的调用点；second 与 threadId 一起确定统计区间。
            public string name;
            public int second;
            public int threadId;
            // 调用次数、累计耗时及单次最大耗时，不包含父子片段去重处理。
            public int calls;
            public double totalMs;
            public double maxMs;
        }

        /// <summary>达到诊断阈值的单次调用；单位数为最近一次战斗线程发布值。</summary>
        [Serializable]
        public struct SlowSample
        {
            [NonSerialized] internal object key;
            public string name;
            // 相对采集起点的时间与单次同步调用耗时。
            public double atMs;
            public double costMs;
            // 线程、帧号、最近战斗上下文和调用方附加明细。
            public int threadId;
            public int frame;
            public long logicMs;
            public int units;
            public int detail;
        }
    }
}
#endif
