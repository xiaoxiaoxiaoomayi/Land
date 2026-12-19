using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public sealed class UIPointerScaleTween : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Transform target;
    [SerializeField] private float hoverScale = 1.02f;
    [SerializeField] private float duration = 0.1f;
    [SerializeField] private Ease ease = Ease.OutQuad;
    private Transform _target;
    private Vector3 _originScale;
    private Tween _scaleTween;

    /// <summary>每次复用时记录控件的初始缩放。</summary>
    private void OnEnable()
    {
        _target = target ? target : transform;
        _originScale = _target.localScale;
    }

    /// <summary>隐藏时仅结束本组件创建的动画并复位。</summary>
    private void OnDisable()
    {
        _scaleTween?.Kill();
        _scaleTween = null;
        if (_target) _target.localScale = _originScale;
    }

    /// <summary>指针悬停时放大。</summary>
    public void OnPointerEnter(PointerEventData eventData) => PlayScale(_originScale * hoverScale);
    /// <summary>指针移开时还原。</summary>
    public void OnPointerExit(PointerEventData eventData) => PlayScale(_originScale);

    /// <summary>打断上次过渡，从当前缩放继续。</summary>
    private void PlayScale(Vector3 scale)
    {
        _scaleTween?.Kill();
        _scaleTween = _target.DOScale(scale, duration).SetEase(ease).SetUpdate(true).SetRecyclable(false);
    }
}
