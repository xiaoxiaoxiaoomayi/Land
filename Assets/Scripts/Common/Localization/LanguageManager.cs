using System;
using System.Collections.Generic;
using Gin.Event;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>保持旧枚举数值，便于复用序列化配置。</summary>
public enum LanguageEnum
{
    zhcn = 0, en = 1, de = 2, fr = 3, ru = 4, pt = 5, es = 6, ko = 7, zhtw = 8, ja = 9, it = 10, none = 100
}

namespace Gin.Language
{
    public sealed class LanguageManager
    {
        private static LanguageManager _instance;
        public static LanguageManager Instance => _instance ??= new LanguageManager();
        public LanguageEnum languageEnum { get; private set; } = LanguageEnum.zhcn;
        private Dictionary<int, string> _strings;
        private readonly Dictionary<string, int> _chineseIds = new();

        [Serializable]
        private sealed class Catalog
        {
            public Entry[] entries = Array.Empty<Entry>();
        }

        [Serializable]
        private sealed class Entry
        {
            public int id = 0;
            public string text = string.Empty;
        }

        private LanguageManager()
        {
            _strings = Read(languageEnum);
            foreach (var item in _strings)
                if (!_chineseIds.TryAdd(item.Value, item.Key)) _chineseIds[item.Value] = -1;
        }

        /// <summary>进入播放模式时从简体中文表重新初始化。</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSession() => _instance = null;

        /// <summary>按语言加载独立 JSON 表，重复 ID 或缺少文件直接报错。</summary>
        private static Dictionary<int, string> Read(LanguageEnum language)
        {
            string path = $"Localization/{language}";
            var file = Resources.Load<TextAsset>(path);
            if (!file) throw new InvalidOperationException($"缺少语言表 Resources/{path}.json");
            var result = new Dictionary<int, string>();
            foreach (var entry in JsonUtility.FromJson<Catalog>(file.text).entries)
            {
                if (entry.id <= 0 || string.IsNullOrEmpty(entry.text))
                    throw new FormatException($"{path} 的文本 ID 或内容无效，ID={entry.id}");
                result.Add(entry.id, entry.text);
            }
            return result;
        }

        /// <summary>先校验目标语言的 ID 集，再切换并通知所有已绑定控件。</summary>
        public void ChangeLanguage(LanguageEnum language)
        {
            if (language == languageEnum) return;
            var next = Read(language);
            if (next.Count != _strings.Count || !new HashSet<int>(_strings.Keys).SetEquals(next.Keys))
                throw new FormatException($"{language} 的文本 ID 与 {languageEnum} 不一致。");
            _strings = next;
            languageEnum = language;
            EventDispatcher<LanguageEnum>.Dispatch(EventConstant.OnLanguageChanged, language);
        }

        /// <summary>按 ID 取当前语言文本。</summary>
        public string GetString(int id) => _strings[id];

        /// <summary>中文原文重复时要求改用唯一 ID。</summary>
        public string GetString(string zhcn)
        {
            int id = _chineseIds[zhcn];
            if (id < 0) throw new ArgumentException($"中文原文存在多个 ID，请按 ID 查询。{zhcn}");
            return GetString(id);
        }

        /// <summary>在当前语言下更新显示，例如切换调试 ID 后。</summary>
        public static void RefreshLanguageText() => EventDispatcher.Dispatch(EventConstant.OnLanguageRefresh);
    }

    public static class LGM
    {
        /// <summary>读取文本，提供参数时按占位符格式化。</summary>
        public static string Get(int id, params object[] args) => Format(LanguageManager.Instance.GetString(id), args);
        /// <summary>用中文原文反查当前语言。</summary>
        public static string Get(string zhcn, params object[] args) => Format(LanguageManager.Instance.GetString(zhcn), args);

        private static string Format(string text, object[] args) => args.Length == 0 ? text : string.Format(text, args);

        /// <summary>绑定旧版 UGUI 文本，控件跟随语言变化。</summary>
        public static void Bind(this Text text, int id, params object[] args) => BindTo(text, id, args);
        /// <summary>绑定 TMP 文本并支持动态参数。</summary>
        public static void Bind(this TMP_Text text, int id, params object[] args) => BindTo(text, id, args);

        /// <summary>重复绑定同一控件时复用监听组件。</summary>
        private static void BindTo(Component target, int id, object[] args)
        {
            if (!target.TryGetComponent<LanguageGlobalText>(out var binding))
                binding = target.gameObject.AddComponent<LanguageGlobalText>();
            binding.BindID(id, args);
        }
    }
}
