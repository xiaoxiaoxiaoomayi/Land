using System.Collections.Generic;
using UnityEngine;

public enum ui_sortLayer { unknow, basic, common, istop, guide, story, system, cursor, mask }

/// <summary>挂到 Canvas 下的专用根节点。按需创建全屏层，同层按打开顺序排列。</summary>
[RequireComponent(typeof(RectTransform))]
public sealed class UIManager : MonoBehaviour
{
    private readonly Dictionary<ui_sortLayer, RectTransform> _roots = new();
    private readonly List<BaseView> _stack = new();
    private readonly Dictionary<BaseView, BaseView> _instances = new();

    /// <summary>为指定层建立铺满父级的容器，并保持枚举的绘制顺序。</summary>
    public RectTransform GetTransformByType(ui_sortLayer layer)
    {
        if (_roots.TryGetValue(layer, out var root)) return root;
        root = (RectTransform)new GameObject(layer.ToString(), typeof(RectTransform)).transform;
        root.SetParent(transform, false);
        root.anchorMin = Vector2.zero;
        root.anchorMax = Vector2.one;
        root.offsetMin = root.offsetMax = Vector2.zero;
        int index = 0;
        foreach (var existing in _roots.Keys)
            if (existing < layer) index++;
        root.SetSiblingIndex(index);
        _roots.Add(layer, root);
        return root;
    }

    /// <summary>每个 Prefab 复用一个实例，重复打开移到本层最上方。</summary>
    public T OpenUI<T>(T prefab, object args = null) where T : BaseView
    {
        if (!_instances.TryGetValue(prefab, out var view) || !view)
        {
            view = Instantiate(prefab, GetTransformByType(prefab.Layer), false);
            _instances[prefab] = view;
        }
        _stack.Remove(view);
        _stack.Add(view);
        view.transform.SetAsLastSibling();
        view.IsViewOpen = true;
        RefreshLayer(view.Layer);
        view.OnOpen(args);
        return (T)view;
    }

    /// <summary>关闭实例后恢复该层被遮挡的窗口。</summary>
    public void CloseUI(BaseView view)
    {
        if (!_stack.Remove(view)) return;
        view.IsViewOpen = false;
        view.gameObject.SetActive(false);
        RefreshLayer(view.Layer);
        view.OnClose();
    }

    /// <summary>查找指定层最后打开的窗口。</summary>
    public BaseView GetTopWindow(ui_sortLayer layer = ui_sortLayer.common)
    {
        for (int i = _stack.Count - 1; i >= 0; --i)
            if (_stack[i].Layer == layer) return _stack[i];
        return null;
    }

    /// <summary>由项目自己的返回按钮或输入动作调用。</summary>
    public void EscapeUI(ui_sortLayer layer = ui_sortLayer.common)
    {
        var top = GetTopWindow(layer);
        if (top) CloseUI(top);
    }

    /// <summary>从栈顶向下刷新，遇到第一个全屏窗口后隐藏同层更早的窗口。</summary>
    private void RefreshLayer(ui_sortLayer layer)
    {
        bool visible = true;
        for (int i = _stack.Count - 1; i >= 0; --i)
        {
            var view = _stack[i];
            if (view.Layer != layer) continue;
            view.gameObject.SetActive(visible);
            if (view.FullScreen) visible = false;
        }
    }
}
