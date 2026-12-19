using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gin.Event
{
    internal static class EventSession
    {
        /// <summary>关闭域重载时，进入播放模式也要释放上一局的监听。</summary>
        internal static event Action Reset;

        /// <summary>各参数组合只注册一次清理方法。</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Begin() => Reset?.Invoke();
    }

    /// <summary>主线程事件表。仅在订阅变化时复制数组，分发和嵌套分发不分配快照。</summary>
    internal static class Listeners<T> where T : Delegate
    {
        private static readonly Dictionary<int, T[]> _callbacks = new();

        static Listeners() => EventSession.Reset += _callbacks.Clear;

        internal static T[] Get(int id) => _callbacks.TryGetValue(id, out var list) ? list : Array.Empty<T>();

        /// <summary>以新数组发布订阅，避免改动正在遍历的数组。</summary>
        internal static void Add(int id, T callback)
        {
            if (callback == null) throw new ArgumentNullException(nameof(callback));
            var list = Get(id);
            if (Array.IndexOf(list, callback) >= 0) return;
            Array.Resize(ref list, list.Length + 1);
            list[^1] = callback;
            _callbacks[id] = list;
        }

        /// <summary>移除监听并释放空事件槽。</summary>
        internal static void Remove(int id, T callback)
        {
            var list = Get(id);
            int index = Array.IndexOf(list, callback);
            if (index < 0) return;
            if (list.Length == 1)
            {
                Clear(id);
                return;
            }
            var next = new T[list.Length - 1];
            Array.Copy(list, next, index);
            Array.Copy(list, index + 1, next, index, next.Length - index);
            _callbacks[id] = next;
        }

        /// <summary>释放单个编号的监听。</summary>
        internal static void Clear(int id) => _callbacks.Remove(id);
    }
}
