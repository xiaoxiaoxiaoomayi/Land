using System;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>左右中键独立回调，按住时可额外触发连续操作。</summary>
public sealed class ButtonClickComponent : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    private Action _left, _right, _middle, _repeat;
    private double _nextRepeat;
    private int? _pointer;

    /// <summary>列表项复用时替换整组监听。</summary>
    public void AddListeners(Action leftClickAction = null, Action rightClickAction = null,
        Action middleClickAction = null, Action longClickContinueAction = null)
    {
        _pointer = null;
        _left = leftClickAction;
        _right = rightClickAction;
        _middle = middleClickAction;
        _repeat = longClickContinueAction;
    }

    /// <summary>清除全部回调并终止连按。</summary>
    public void RemoveAllListeners() => AddListeners();

    /// <summary>按指针按键分发单击。</summary>
    public void OnPointerClick(PointerEventData eventData)
    {
        switch (eventData.button)
        {
            case PointerEventData.InputButton.Left: _left?.Invoke(); break;
            case PointerEventData.InputButton.Right: _right?.Invoke(); break;
            case PointerEventData.InputButton.Middle: _middle?.Invoke(); break;
        }
    }

    /// <summary>首次连续操作延迟 1.2 秒，不受游戏暂停影响。</summary>
    public void OnPointerDown(PointerEventData eventData)
    {
        if (_repeat == null || _pointer.HasValue) return;
        _pointer = eventData.pointerId;
        _nextRepeat = Time.unscaledTimeAsDouble + 1.2;
    }

    /// <summary>松开当前指针后停止连按。</summary>
    public void OnPointerUp(PointerEventData eventData)
    {
        if (_pointer == eventData.pointerId) _pointer = null;
    }

    /// <summary>移出可点击区域后停止连按。</summary>
    public void OnPointerExit(PointerEventData eventData) => OnPointerUp(eventData);
    /// <summary>隐藏时取消进行中的按压。</summary>
    private void OnDisable() => _pointer = null;

    /// <summary>按住期间每半秒触发一次。</summary>
    private void Update()
    {
        if (!_pointer.HasValue || Time.unscaledTimeAsDouble < _nextRepeat) return;
        _nextRepeat = Time.unscaledTimeAsDouble + 0.5;
        _repeat();
    }
}
