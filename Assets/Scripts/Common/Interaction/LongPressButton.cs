using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

/// <summary>沿用原 Prefab 的毫秒配置和 Inspector 事件。</summary>
public sealed class LongPressButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Min(0), Tooltip("首次触发延迟，单位毫秒")] public int LongPressTriggerDelay = 500;
    [Min(1), Tooltip("连续触发间隔，单位毫秒")] public int LongPressTriggerInterval = 100;
    public UnityEvent<LongPressButton> onClick = new();
    public UnityEvent<LongPressButton, PointerEventData> onPointerDown = new();
    public UnityEvent<LongPressButton, PointerEventData> onPointerUp = new();
    public UnityEvent<LongPressButton, PointerEventData> onPointerEnter = new();
    public UnityEvent<LongPressButton, PointerEventData> onPointerExit = new();
    public int TriggerCount { get; private set; }
    private int? _pointer;
    private double _nextTrigger;

    /// <summary>通知悬停。</summary>
    public void OnPointerEnter(PointerEventData eventData) => onPointerEnter.Invoke(this, eventData);

    /// <summary>移出后松手不再产生短按。</summary>
    public void OnPointerExit(PointerEventData eventData)
    {
        if (_pointer == eventData.pointerId) Reset();
        onPointerExit.Invoke(this, eventData);
    }

    /// <summary>由首个按下的指针持有本次长按。</summary>
    public void OnPointerDown(PointerEventData eventData)
    {
        if (_pointer.HasValue) return;
        _pointer = eventData.pointerId;
        _nextTrigger = Time.unscaledTimeAsDouble + LongPressTriggerDelay / 1000d;
        onPointerDown.Invoke(this, eventData);
    }

    /// <summary>短按只派发一次，长按结束不补发点击。</summary>
    public void OnPointerUp(PointerEventData eventData)
    {
        if (_pointer != eventData.pointerId) return;
        _pointer = null;
        if (TriggerCount == 0) onClick.Invoke(this);
        onPointerUp.Invoke(this, eventData);
        TriggerCount = 0;
    }

    /// <summary>使用实时时间驱动连续点击。</summary>
    private void Update()
    {
        if (!_pointer.HasValue || Time.unscaledTimeAsDouble < _nextTrigger) return;
        _nextTrigger = Time.unscaledTimeAsDouble + LongPressTriggerInterval / 1000d;
        TriggerCount++;
        onClick.Invoke(this);
    }

    /// <summary>允许业务主动中止按压。</summary>
    public void StopLongPress() => Reset();
    /// <summary>回收时取消按压。</summary>
    private void OnDisable() => Reset();
    /// <summary>重置本次按压计数。</summary>
    public void Reset()
    {
        _pointer = null;
        TriggerCount = 0;
    }
}
