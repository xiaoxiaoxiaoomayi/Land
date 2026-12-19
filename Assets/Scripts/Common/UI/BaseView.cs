using UnityEngine;

/// <summary>窗口独立管理自己的展示逻辑，遮挡时保留打开状态。</summary>
public class BaseView : MonoBehaviour
{
    [SerializeField] private ui_sortLayer _layer = ui_sortLayer.common;
    [SerializeField] private bool _fullScreen;
    public ui_sortLayer Layer => _layer;
    public bool FullScreen => _fullScreen;
    public bool IsViewOpen { get; internal set; }
    public bool IsActive => gameObject.activeInHierarchy;

    /// <summary>在首次显示前建立控件引用，供生成的视图重写。</summary>
    protected virtual void Awake() { }
    /// <summary>接收本次打开参数，重复打开会更新参数。</summary>
    public virtual void OnOpen(object args) { }
    /// <summary>窗口出栈时释放本次打开建立的临时状态。</summary>
    public virtual void OnClose() { }
}
