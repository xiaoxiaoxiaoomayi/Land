using UnityEngine;

/// <summary>挂在常驻控件上，point 指向显示红点的子物体。</summary>
public sealed class UI_RedPoint : MonoBehaviour
{
    [SerializeField] private string nodeName;
    [SerializeField] private GameObject point;
    private string _registeredNodeName;
    private bool _isDisplayEnabled = true;

    /// <summary>恢复界面时读取隐藏期间发生的数量变化。</summary>
    private void OnEnable()
    {
        if (!string.IsNullOrEmpty(nodeName)) RegisterEvent(nodeName);
    }

    /// <summary>列表项回收时解除旧订阅。</summary>
    private void OnDisable()
    {
        if (_registeredNodeName == null) return;
        RedPointSystem.Instance.RemoveRedPointNodeCallBack(_registeredNodeName, Func);
        _registeredNodeName = null;
    }

    /// <summary>动态复用控件时切换到新节点。</summary>
    public void RegisterEvent(string newName)
    {
        OnDisable();
        nodeName = newName;
        if (!isActiveAndEnabled) return;
        if (!point || point == gameObject) throw new System.InvalidOperationException("请为红点指定独立的显示对象。");
        RedPointSystem.Instance.SetRedPointNodeCallBack(newName, Func);
        _registeredNodeName = newName;
        SetDisplayEnabled(_isDisplayEnabled);
    }

    /// <summary>仅控制本控件显示，不改变红点数量。</summary>
    public void SetDisplayEnabled(bool isDisplayEnabled)
    {
        _isDisplayEnabled = isDisplayEnabled;
        if (_registeredNodeName != null)
            point.SetActive(isDisplayEnabled && RedPointSystem.Instance.GetRedPointNum(_registeredNodeName) > 0);
    }

    /// <summary>跟随已绑定节点刷新。</summary>
    public void Func(RedPointNode node) => point.SetActive(_isDisplayEnabled && node.pointNum > 0);
}
