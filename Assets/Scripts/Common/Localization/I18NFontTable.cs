using System;
using TMPro;
using UnityEngine;

/// <summary>可选的多语言字体方案，可给不同样式的文本配置不同资产。</summary>
[CreateAssetMenu(menuName = "UI/Language Font Table")]
public sealed class I18NFontTable : ScriptableObject
{
    [Serializable]
    private struct Mapping
    {
        public LanguageEnum language;
        public TMP_FontAsset tmp;
        public Material material;
        public Font font;
    }

    [SerializeField] private Mapping[] _mappings = Array.Empty<Mapping>();

    /// <summary>按控件类型应用所选语言的字体，TMP 材质可独立指定。</summary>
    public void Apply(LanguageEnum language, TMP_Text tmp, UnityEngine.UI.Text text, TextMesh mesh)
    {
        foreach (var entry in _mappings)
        {
            if (entry.language != language) continue;
            if (tmp)
            {
                if (!entry.tmp) throw new InvalidOperationException($"{name} 缺少 {language} 的 TMP 字体。");
                tmp.font = entry.tmp;
                tmp.fontSharedMaterial = entry.material ? entry.material : entry.tmp.material;
            }
            if (text || mesh)
            {
                if (!entry.font) throw new InvalidOperationException($"{name} 缺少 {language} 的 Font。");
                if (text) text.font = entry.font;
                if (mesh)
                {
                    mesh.font = entry.font;
                    mesh.GetComponent<Renderer>().sharedMaterial = entry.font.material;
                }
            }
            return;
        }
        throw new InvalidOperationException($"{name} 未配置 {language}。");
    }
}
