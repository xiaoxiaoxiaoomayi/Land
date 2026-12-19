using System;
using Gin.Event;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Gin.Language
{
    [DisallowMultipleComponent]
    public sealed class LanguageGlobalText : MonoBehaviour
    {
        [SerializeField] private int id = -1;
        [SerializeField] private TMP_Text textMeshPro;
        [SerializeField] private Text text;
        [SerializeField] private TextMesh textMesh;
        [SerializeField] private I18NFontTable _fontTable;
        private object[] _arguments = Array.Empty<object>();
        private Func<string, string> _reviser;

        /// <summary>控件重新显示时同步隐藏期间的语言变化。</summary>
        private void OnEnable()
        {
            if (!textMeshPro && !text && !textMesh)
            {
                TryGetComponent(out textMeshPro);
                TryGetComponent(out text);
                TryGetComponent(out textMesh);
            }
            if (!textMeshPro && !text && !textMesh)
                throw new MissingComponentException($"{name} 未绑定文本组件。");
            EventRegister<LanguageEnum>.Register(EventConstant.OnLanguageChanged, OnLanguageChanged);
            EventRegister.Register(EventConstant.OnLanguageRefresh, Refresh);
            Refresh();
        }

        /// <summary>隐藏或回收控件时释放事件引用。</summary>
        private void OnDisable()
        {
            EventRegister<LanguageEnum>.UnRegister(EventConstant.OnLanguageChanged, OnLanguageChanged);
            EventRegister.UnRegister(EventConstant.OnLanguageRefresh, Refresh);
        }

        /// <summary>更新语言后同步字体与内容。</summary>
        private void OnLanguageChanged(LanguageEnum language) => Refresh();

        /// <summary>重新绑定列表项，替换上一次格式化参数。</summary>
        public void BindID(int value, params object[] args)
        {
            id = value;
            _arguments = args;
            if (isActiveAndEnabled) Refresh();
        }

        /// <summary>按新 ID 更新无参数文本。</summary>
        public void UpdateID(int value) => BindID(value);

        /// <summary>指定格式化后的额外展示规则。</summary>
        public void SetStringReviser(Func<string, string> reviser)
        {
            _reviser = reviser;
            if (isActiveAndEnabled) Refresh();
        }

        /// <summary>运行时添加组件和绑定 ID 分两步完成，-1 表示尚未绑定。</summary>
        private void Refresh()
        {
            if (id == -1) return;
            string value = LGM.Get(id, _arguments);
            if (_reviser != null) value = _reviser(value);
            if (_fontTable) _fontTable.Apply(LanguageManager.Instance.languageEnum, textMeshPro, text, textMesh);
            if (textMeshPro) textMeshPro.text = value;
            if (text) text.text = value;
            if (textMesh) textMesh.text = value;
        }
    }
}
