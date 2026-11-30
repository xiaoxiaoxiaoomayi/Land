using Common.Tweening;
using DG.Tweening;
using System;
using System.Threading;
using Cysharp.Threading.Tasks;

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary> 通过 Inspector 配置、预览及播放 DOTween 动画序列。 </summary>
[AddComponentMenu("DOTween/DOTween Sequence")]
public class DOTweenSequence : MonoBehaviour
{
    #region Properties

    /// <summary> 按顺序组合的动画配置，字段名保留以兼容旧预制体。 </summary>
    [SerializeField]
    private SequenceAnimation[] m_Sequences;
    
    /// <summary> 组件启用时是否自动播放。 </summary>
    [SerializeField]
    private bool _autoPlay;

    /// <summary> 整个序列开始前的延迟。 </summary>
    [SerializeField]
    private float m_Delay = 0;

    /// <summary> 序列整体缓动类型。 </summary>
    [SerializeField]
    private Ease m_Ease = Ease.OutQuad;

    /// <summary> 整个序列的循环次数。 </summary>
    [SerializeField]
    private int m_Loops = 1;

    /// <summary> 整个序列的循环方式。 </summary>
    [SerializeField]
    private LoopType m_LoopType = LoopType.Restart;

    /// <summary> 整个序列使用的更新时机。 </summary>
    [SerializeField]
    private UpdateType m_UpdateType = UpdateType.Normal;

    /// <summary> 序列是否使用不受时间缩放影响的时间。 </summary>
    [SerializeField]
    private bool m_IgnoreTimeScale = true;

    /// <summary> 序列开始播放时触发的事件。 </summary>
    [SerializeField]
    private UnityEvent m_OnPlay;

    /// <summary> 序列每次更新时触发的事件。 </summary>
    [SerializeField]
    private UnityEvent m_OnUpdate;

    /// <summary> 序列完成时触发的事件。 </summary>
    [SerializeField]
    private UnityEvent m_OnComplete;
    
    /// <summary> 当前创建并持有的动画序列。 </summary>
    private Tween m_Tween;
    
    /// <summary> 当前构建的动画序列。 </summary>
    public Tween TweenSequence => m_Tween;
    
    /// <summary> 序列中使用的动画配置。 </summary>
    public SequenceAnimation[] GetSequenceAnimations => m_Sequences;
    
    #endregion
    
    /// <summary> 组件启用时按配置自动播放序列。 </summary>
    private void OnEnable()
    {
        // 随UI Active自动播放
        if (_autoPlay)
        {
            DOPlay();
        }
    }

    /// <summary> 组件停用时完成并释放当前序列，停止后台更新。 </summary>
    private void OnDisable()
    {
        // Disable时干掉动画，不然仍会继续播放。
        DOKill(true);
    }

    #region Private Methods
    
    /// <summary> 播放开始时恢复配置的起点，避免多个序列自动播放时相互覆盖。 </summary>
    private void InitTween()
    {
        foreach (var item in m_Sequences)
        {
            var useFromValue = item.UseFromValue;
            if (!useFromValue) continue;
            var targetCom = item.Target;
            var resetValue = item.FromValue;
            if (targetCom == null)
            {
                Debug.LogWarning($"有Sequence Target为null 检查一下:) = {this.gameObject.name}");
                continue;
            }

            switch (item.AnimationType)
            {
                case DOTweenType.DOMove:
                {
                    (targetCom as Transform).position = resetValue;
                    break;
                }
                case DOTweenType.DOMoveX:
                {
                    (targetCom as Transform).SetPositionX(resetValue.x);
                    break;
                }
                case DOTweenType.DOMoveY:
                {
                    (targetCom as Transform).SetPositionY(resetValue.x);
                    break;
                }
                case DOTweenType.DOMoveZ:
                {
                    (targetCom as Transform).SetPositionZ(resetValue.x);
                    break;
                }
                case DOTweenType.DOLocalMove:
                {
                    (targetCom as Transform).localPosition = resetValue;
                    break;
                }
                case DOTweenType.DOLocalMoveX:
                {
                    (targetCom as Transform).SetLocalPositionX(resetValue.x);
                    break;
                }
                case DOTweenType.DOLocalMoveY:
                {
                    (targetCom as Transform).SetLocalPositionY(resetValue.x);
                    break;
                }
                case DOTweenType.DOLocalMoveZ:
                {
                    (targetCom as Transform).SetLocalPositionZ(resetValue.x);
                    break;
                }
                case DOTweenType.DOAnchorPos:
                {
                    (targetCom as RectTransform).anchoredPosition = resetValue;
                    break;
                }
                case DOTweenType.DOAnchorPosX:
                {
                    (targetCom as RectTransform).SetAnchoredPositionX(resetValue.x);
                    break;
                }
                case DOTweenType.DOAnchorPosY:
                {
                    (targetCom as RectTransform).SetAnchoredPositionY(resetValue.x);
                    break;
                }
                case DOTweenType.DOAnchorPosZ:
                {
                    (targetCom as RectTransform).SetAnchoredPosition3DZ(resetValue.x);
                    break;
                }
                case DOTweenType.DOAnchorPos3D:
                {
                    (targetCom as RectTransform).anchoredPosition3D = resetValue;
                    break;
                }
                case DOTweenType.DOColor:
                {
                    (targetCom as UnityEngine.UI.Graphic).color = resetValue;
                    break;
                }
                case DOTweenType.DOFade:
                {
                    (targetCom as UnityEngine.UI.Graphic).SetColorAlpha(resetValue.x);
                    break;
                }
                case DOTweenType.DOCanvasGroupFade:
                {
                    (targetCom as UnityEngine.CanvasGroup).alpha = resetValue.x;
                    break;
                }
                case DOTweenType.DOValue:
                {
                    (targetCom as UnityEngine.UI.Slider).value = resetValue.x;
                    break;
                }
                case DOTweenType.DOSizeDelta:
                {
                    (targetCom as RectTransform).sizeDelta = resetValue;
                    break;
                }
                case DOTweenType.DOFillAmount:
                {
                    (targetCom as UnityEngine.UI.Image).fillAmount = resetValue.x;
                    break;
                }
                case DOTweenType.DOFlexibleSize:
                {
                    (targetCom as LayoutElement).SetFlexibleSize(resetValue);
                    break;
                }
                case DOTweenType.DOMinSize:
                {
                    (targetCom as LayoutElement).SetMinSize(resetValue);
                    break;
                }
                case DOTweenType.DOPreferredSize:
                {
                    (targetCom as LayoutElement).SetPreferredSize(resetValue);
                    break;
                }
                case DOTweenType.DOScale:
                {
                    (targetCom as Transform).localScale = resetValue;
                    break;
                }
                case DOTweenType.DOScaleX:
                {
                    (targetCom as Transform).SetLocalScaleX(resetValue.x);
                    break;
                }
                case DOTweenType.DOScaleY:
                {
                    (targetCom as Transform).SetLocalScaleY(resetValue.x);
                    break;
                }
                case DOTweenType.DOScaleZ:
                {
                    (targetCom as Transform).SetLocalScaleZ(resetValue.z);
                    break;
                }
                case DOTweenType.DORotate:
                {
                    (targetCom as Transform).eulerAngles = resetValue;
                    break;
                }
                case DOTweenType.DOLocalRotate:
                {
                    (targetCom as Transform).localEulerAngles = resetValue;
                    break;
                }
            }
        }
    }

    /// <summary> 根据配置的顺序、并行关系和方向构建动画序列。 </summary>
    private Tween CreateTween(bool reverse = false)
    {
        if (m_Sequences == null || m_Sequences.Length == 0)
        {
            return null;
        }

        var sequence = DOTween.Sequence();
        if (reverse)
        {
            for (int i = m_Sequences.Length - 1; i >= 0; i--)
            {
                var item = m_Sequences[i];
                var tweener = item.CreateTween(true);
                if (tweener == null)
                {
                    Debug.LogWarning($"Tweener is null 检查一下吧:) {this.gameObject.name} Index:{i}, Animation Type:{item.AnimationType}");
                    continue;
                }

                switch (item.AddType)
                {
                    case AddType.Append:
                        sequence.Append(tweener);
                        break;
                    case AddType.Join:
                        sequence.Join(tweener);
                        break;
                    case AddType.Insert:
                        // Insert适用于需要设置多个Delay，并都按Delay时间并行同时开始的情况
                        // Join如果上个动画设置了Delay，它的机制是插入到上个动画的Delay时间点，而不是并行播放
                        sequence.Insert(0, tweener);
                        break;
                }
            }
        }
        else
        {
            for (int i = 0; i < m_Sequences.Length; i++)
            {
                var item = m_Sequences[i];
                var tweener = item.CreateTween(false);
                if (tweener == null)
                {
                    Debug.LogWarning($"Tweener is null 检查一下吧:) {this.gameObject.name} Index:{i}, Animation Type:{item.AnimationType}");
                    continue;
                }

                switch (item.AddType)
                {
                    case AddType.Append:
                        sequence.Append(tweener);
                        break;
                    case AddType.Join:
                        sequence.Join(tweener);
                        break;
                    case AddType.Insert:
                        sequence.Insert(0, tweener);
                        break;
                }
            }
        }

        sequence.SetEase(m_Ease).SetUpdate(m_UpdateType, m_IgnoreTimeScale).SetLoops(m_Loops, m_LoopType).SetDelay(m_Delay);
        if (m_OnPlay != null) sequence.OnPlay(m_OnPlay.Invoke);
        if (m_OnUpdate != null) sequence.OnUpdate(m_OnUpdate.Invoke);
        if (m_OnComplete != null) sequence.OnComplete(m_OnComplete.Invoke);
        sequence.SetAutoKill(true);
        return sequence;
    }
    
    #endregion

    #region Public Methods
    
    /// <summary> 从配置的起点播放序列，供按钮事件调用。 </summary>
    public void Play()
    {
        this.DOPlay();
    }
    
    /// <summary> 播放序列并异步等待结束，支持取消等待。 </summary>
    public async UniTask<Tween> PlayAsync(CancellationToken cancellationToken = default)
    {
        m_Tween.Kill(); // 防止连续重复播放时，上一个动画未结束导致无效果
        m_Tween = CreateTween();
        if (m_Tween != null)
            await m_Tween.Play().WithCancellation(cancellationToken);
        return m_Tween;
    }

    /// <summary> 按反向配置播放序列，供按钮事件调用。 </summary>
    public void Rewind()
    {
        this.DORewind();
    }

    /// <summary> 反向播放序列并异步等待结束，支持取消等待。 </summary>
    public async UniTask<Tween> RewindAsync(CancellationToken cancellationToken = default)
    {
        m_Tween.Kill(); // 防止连续重复播放时，上一个动画未结束导致无效果
        m_Tween = CreateTween(true);
        if (m_Tween != null)
            await m_Tween.Play().WithCancellation(cancellationToken);
        return m_Tween;
    }

    /// <summary> 停止并释放当前序列。 </summary>
    public void Kill()
    {
        this.DOKill();
    }

    /// <summary> 创建并播放序列，可选择先停止旧序列。 </summary>
    public Tween DOPlay(bool isKill = true)
    {
        if (isKill)
            m_Tween?.Kill(); // 防止连续重复播放时，上一个动画未结束导致无效果
        m_Tween = CreateTween();
        // 开始动画前重置到From值，需要在当前Sequence播放时执行，否则多个Sequncen同时AutoPlay会造成冲突
        m_Tween.OnPlay(InitTween);
        return m_Tween?.Play();
    }

    /// <summary> 重新构建并播放反向序列。 </summary>
    public Tween DORewind()
    {
        m_Tween.Kill();
        m_Tween = CreateTween(true);
        return m_Tween?.Play();
    }

    /// <summary> 立即完成当前序列，可选择触发完成回调。 </summary>
    public void DOComplete(bool withCallback = false)
    {
        m_Tween?.Complete(withCallback);
    }

    /// <summary> 释放当前序列，并清除持有的引用。 </summary>
    public void DOKill(bool complete = false)
    {
        m_Tween?.Kill(complete);
        m_Tween = null;
    }
    
    /// <summary> 注册序列完成事件。 </summary>
    public void OnComplete(UnityAction callback)
    {
        m_OnComplete.AddListener(callback);
    }

    #endregion

    public enum DOTweenType
    {
        DOMove,
        DOMoveX,
        DOMoveY,
        DOMoveZ,

        DOLocalMove,
        DOLocalMoveX,
        DOLocalMoveY,
        DOLocalMoveZ,

        DOScale,
        DOScaleX,
        DOScaleY,
        DOScaleZ,

        DORotate,
        DOLocalRotate,

        DOAnchorPos,
        DOAnchorPosX,
        DOAnchorPosY,
        DOAnchorPosZ,
        DOAnchorPos3D,

        DOColor,
        DOFade,
        DOCanvasGroupFade,
        DOFillAmount,
        DOFlexibleSize,
        DOMinSize,
        DOPreferredSize,
        DOSizeDelta,
        DOValue
    }

    #region SequenceAnimation
    
    [Serializable]
    public class SequenceAnimation
    {
        /// <summary> 当前动画与前序动画的组合方式。 </summary>
        public AddType AddType = AddType.Join;
        /// <summary> 当前动画修改的属性类型。 </summary>
        public DOTweenType AnimationType = DOTweenType.DOMove;
        /// <summary> 执行动画的目标组件。 </summary>
        public Component Target = null;
        /// <summary> 动画终点数值。 </summary>
        public Vector4 ToValue = Vector4.zero;

        /// <summary> 是否从另一组件读取终点。 </summary>
        public bool UseToTarget = false;
        /// <summary> 用于读取终点数值的组件。 </summary>
        public Component ToTarget = null;

        /// <summary> 是否使用配置的起点数值。 </summary>
        public bool UseFromValue = true;
        /// <summary> 动画起点数值。 </summary>
        public Vector4 FromValue = Vector4.zero;
        /// <summary> 是否按速度换算动画时长。 </summary>
        public bool SpeedBased = false;
        
        /// <summary> 动画时长，启用速度模式后表示每秒变化量。 </summary>
        public float DurationOrSpeed = 0.5f;
        /// <summary> 当前动画的延迟。 </summary>
        public float Delay = 0;
        /// <summary> 当前动画使用的更新时机。 </summary>
        public UpdateType UpdateType = UpdateType.Normal;
        /// <summary> 是否使用自定义缓动曲线。 </summary>
        public bool CustomEase = false;
        /// <summary> 自定义缓动曲线。 </summary>
        public AnimationCurve EaseCurve;
        /// <summary> 当前动画的缓动类型。 </summary>
        public Ease Ease = Ease.OutQuad;
        /// <summary> 当前动画的循环次数。 </summary>
        public int Loops = 1;
        /// <summary> 当前动画的循环方式。 </summary>
        public LoopType LoopType = LoopType.Restart;
        /// <summary> 是否将支持的坐标值取整。 </summary>
        public bool Snapping = false;
        /// <summary> 当前动画开始播放时的事件。 </summary>
        public UnityEvent OnPlay = null;
        /// <summary> 当前动画更新时的事件。 </summary>
        public UnityEvent OnUpdate = null;
        /// <summary> 当前动画完成时的事件。 </summary>
        public UnityEvent OnComplete = null;

#if UNITY_EDITOR
        /// <summary> 编辑器中的动画配置展开状态。 </summary>
        public bool IsFold = true; // 是否折叠Sequence数组元素
#endif
        
        /// <summary> 根据配置的顺序、并行关系和方向构建动画序列。 </summary>
        public Tween CreateTween(bool reverse)
        {
            if (Target == null) return null;
            Tween result = null;
            float duration = this.DurationOrSpeed;

            switch (AnimationType)
            {
                case DOTweenType.DOMove:
                {
                    var transform = Target as Transform;
                    Vector3 targetValue = UseToTarget ? (ToTarget as Transform).position : ToValue;
                    Vector3 startValue = UseFromValue ? FromValue : transform.position;
                    if (reverse && !UseToTarget) // 如果使用ToTarget，不需要反转，因为此时ToTarget和Reverse的值是一样的
                    {
                        (targetValue, startValue) = (startValue, targetValue);
                    }

                    transform.position = startValue;
                    if (SpeedBased)
                        duration = Vector3.Distance(targetValue, startValue) / this.DurationOrSpeed;
                    result = transform.DOMove(targetValue, duration, Snapping);
                }
                    break;
                case DOTweenType.DOMoveX:
                {
                    var transform = Target as Transform;
                    var targetValue = UseToTarget ? (ToTarget as Transform).position.x : ToValue.x;
                    var startValue = UseFromValue ? FromValue.x : transform.position.x;
                    if (reverse && !UseToTarget)
                    {
                        (targetValue, startValue) = (startValue, targetValue);
                    }

                    transform.SetPositionX(startValue);
                    if (SpeedBased)
                        duration = Mathf.Abs(targetValue - startValue) / this.DurationOrSpeed;
                    result = transform.DOMoveX(targetValue, duration, Snapping);
                }
                    break;
                case DOTweenType.DOMoveY:
                {
                    var transform = Target as Transform;
                    var targetValue = UseToTarget ? (ToTarget as Transform).position.y : ToValue.x;
                    var startValue = UseFromValue ? FromValue.x : transform.position.y;
                    if (reverse && !UseToTarget)
                    {
                        (targetValue, startValue) = (startValue, targetValue);
                    }

                    transform.SetPositionY(startValue);
                    if (SpeedBased)
                        duration = Mathf.Abs(targetValue - startValue) / this.DurationOrSpeed;
                    result = transform.DOMoveY(targetValue, duration, Snapping);
                }
                    break;
                case DOTweenType.DOMoveZ:
                {
                    var transform = Target as Transform;
                    var targetValue = UseToTarget ? (ToTarget as Transform).position.z : ToValue.x;
                    var startValue = UseFromValue ? FromValue.x : transform.position.z;
                    if (reverse && !UseToTarget)
                    {
                        (targetValue, startValue) = (startValue, targetValue);
                    }

                    transform.SetPositionZ(startValue);
                    if (SpeedBased)
                        duration = Mathf.Abs(targetValue - startValue) / this.DurationOrSpeed;
                    result = transform.DOMoveZ(targetValue, duration, Snapping);
                }
                    break;
                case DOTweenType.DOLocalMove:
                {
                    var transform = Target as Transform;
                    var targetValue = UseToTarget ? (ToTarget as Transform).localPosition : (Vector3)ToValue;
                    var startValue = UseFromValue ? (Vector3)FromValue : transform.localPosition;
                    if (reverse && !UseToTarget)
                    {
                        (targetValue, startValue) = (startValue, targetValue);
                    }

                    transform.localPosition = startValue;
                    if (SpeedBased)
                        duration = Vector3.Distance(targetValue, startValue) / this.DurationOrSpeed;
                    result = transform.DOLocalMove(targetValue, duration, Snapping);
                }
                    break;
                case DOTweenType.DOLocalMoveX:
                {
                    var transform = Target as Transform;
                    var targetValue = UseToTarget ? (ToTarget as Transform).localPosition.x : ToValue.x;
                    var startValue = UseFromValue ? FromValue.x : transform.localPosition.x;
                    if (reverse && !UseToTarget)
                    {
                        (targetValue, startValue) = (startValue, targetValue);
                    }

                    transform.SetLocalPositionX(startValue);
                    if (SpeedBased)
                        duration = Mathf.Abs(targetValue - startValue) / this.DurationOrSpeed;
                    result = transform.DOLocalMoveX(targetValue, duration, Snapping);
                }
                    break;
                case DOTweenType.DOLocalMoveY:
                {
                    var transform = Target as Transform;
                    var targetValue = UseToTarget ? (ToTarget as Transform).localPosition.y : ToValue.x;
                    var startValue = UseFromValue ? FromValue.x : transform.localPosition.y;
                    if (reverse && !UseToTarget)
                    {
                        (targetValue, startValue) = (startValue, targetValue);
                    }

                    transform.SetLocalPositionY(startValue);
                    if (SpeedBased)
                        duration = Mathf.Abs(targetValue - startValue) / this.DurationOrSpeed;
                    result = transform.DOLocalMoveY(targetValue, duration, Snapping);
                }
                    break;
                case DOTweenType.DOLocalMoveZ:
                {
                    var transform = Target as Transform;
                    var targetValue = UseToTarget ? (ToTarget as Transform).localPosition.z : ToValue.x;
                    var startValue = UseFromValue ? FromValue.x : transform.localPosition.z;
                    if (reverse && !UseToTarget)
                    {
                        (targetValue, startValue) = (startValue, targetValue);
                    }

                    transform.SetLocalPositionZ(startValue);
                    if (SpeedBased)
                        duration = Mathf.Abs(targetValue - startValue) / this.DurationOrSpeed;
                    result = transform.DOLocalMoveZ(targetValue, duration, Snapping);
                }
                    break;
                case DOTweenType.DOScale:
                {
                    var com = Target as Transform;
                    var targetValue = UseToTarget ? (ToTarget as Transform).localScale : (Vector3)ToValue;
                    var startValue = UseFromValue ? (Vector3)FromValue : com.localScale;
                    if (reverse && !UseToTarget)
                    {
                        (targetValue, startValue) = (startValue, targetValue);
                    }

                    com.localScale = startValue;
                    if (SpeedBased) duration = Vector3.Distance(targetValue, startValue) / this.DurationOrSpeed;
                    result = com.DOScale(targetValue, duration);
                }
                    break;
                case DOTweenType.DOScaleX:
                {
                    var com = Target as Transform;
                    var targetValue = UseToTarget ? (ToTarget as Transform).localScale.x : ToValue.x;
                    var startValue = UseFromValue ? FromValue.x : com.localScale.x;
                    if (reverse && !UseToTarget)
                    {
                        (targetValue, startValue) = (startValue, targetValue);
                    }

                    com.SetLocalScaleX(startValue);
                    if (SpeedBased)
                        duration = Mathf.Abs(targetValue - startValue) / this.DurationOrSpeed;
                    result = com.DOScaleX(targetValue, duration);
                }
                    break;
                case DOTweenType.DOScaleY:
                {
                    var com = Target as Transform;
                    var targetValue = UseToTarget ? (ToTarget as Transform).localScale.y : ToValue.x;
                    var startValue = UseFromValue ? FromValue.x : com.localScale.y;
                    if (reverse && !UseToTarget)
                    {
                        (targetValue, startValue) = (startValue, targetValue);
                    }

                    com.SetLocalScaleY(startValue);
                    if (SpeedBased)
                        duration = Mathf.Abs(targetValue - startValue) / this.DurationOrSpeed;
                    result = com.DOScaleY(targetValue, duration);
                }
                    break;
                case DOTweenType.DOScaleZ:
                {
                    var com = Target as Transform;
                    var targetValue = UseToTarget ? (ToTarget as Transform).localScale.z : ToValue.x;
                    var startValue = UseFromValue ? FromValue.x : com.localScale.z;
                    if (reverse && !UseToTarget)
                    {
                        (targetValue, startValue) = (startValue, targetValue);
                    }

                    com.SetLocalScaleZ(startValue);
                    if (SpeedBased)
                        duration = Mathf.Abs(targetValue - startValue) / this.DurationOrSpeed;
                    result = com.DOScaleZ(targetValue, duration);
                }
                    break;
                case DOTweenType.DORotate:
                {
                    var com = Target as Transform;
                    var targetValue = UseToTarget ? (ToTarget as Transform).eulerAngles : (Vector3)ToValue;
                    var startValue = UseFromValue ? (Vector3)FromValue : com.eulerAngles;
                    if (reverse && !UseToTarget)
                    {
                        (targetValue, startValue) = (startValue, targetValue);
                    }

                    com.eulerAngles = startValue;
                    if (SpeedBased)
                        duration = GetEulerAnglesAngle(targetValue, startValue) / this.DurationOrSpeed;
                    result = com.DORotate(targetValue, duration, RotateMode.FastBeyond360);
                }
                    break;
                case DOTweenType.DOLocalRotate:
                {
                    var com = Target as Transform;
                    var targetValue = UseToTarget ? (ToTarget as Transform).localEulerAngles : (Vector3)ToValue;
                    var startValue = UseFromValue ? (Vector3)FromValue : com.localEulerAngles;
                    if (reverse && !UseToTarget)
                    {
                        (targetValue, startValue) = (startValue, targetValue);
                    }

                    com.localEulerAngles = startValue;
                    if (SpeedBased)
                        duration = GetEulerAnglesAngle(targetValue, startValue) / this.DurationOrSpeed;
                    result = com.DOLocalRotate(targetValue, duration, RotateMode.FastBeyond360);
                }
                    break;
                case DOTweenType.DOAnchorPos:
                {
                    var rectTransform = Target as RectTransform;
                    var targetValue = UseToTarget ? (ToTarget as RectTransform).anchoredPosition : (Vector2)ToValue;
                    var startValue = UseFromValue ? (Vector2)FromValue : rectTransform.anchoredPosition;
                    if (reverse && !UseToTarget)
                    {
                        (targetValue, startValue) = (startValue, targetValue);
                    }

                    rectTransform.anchoredPosition = startValue;
                    if (SpeedBased)
                        duration = Vector2.Distance(targetValue, startValue) / this.DurationOrSpeed;
                    result = rectTransform.DOAnchorPos(targetValue, duration, Snapping);
                }
                    break;
                case DOTweenType.DOAnchorPosX:
                {
                    var rectTransform = Target as RectTransform;
                    var targetValue = UseToTarget ? (ToTarget as RectTransform).anchoredPosition.x : ToValue.x;
                    var startValue = UseFromValue ? FromValue.x : rectTransform.anchoredPosition.x;
                    if (reverse && !UseToTarget)
                    {
                        (targetValue, startValue) = (startValue, targetValue);
                    }

                    rectTransform.SetAnchoredPositionX(startValue);
                    if (SpeedBased)
                        duration = Mathf.Abs(targetValue - startValue) / this.DurationOrSpeed;
                    result = rectTransform.DOAnchorPosX(targetValue, duration, Snapping);
                }
                    break;
                case DOTweenType.DOAnchorPosY:
                {
                    var rectTransform = Target as RectTransform;
                    var targetValue = UseToTarget ? (ToTarget as RectTransform).anchoredPosition.y : ToValue.x;
                    var startValue = UseFromValue ? FromValue.x : rectTransform.anchoredPosition.y;
                    if (reverse && !UseToTarget)
                    {
                        (startValue, targetValue) = (targetValue, startValue);
                    }

                    rectTransform.SetAnchoredPositionY(startValue);
                    if (SpeedBased)
                        duration = Mathf.Abs(targetValue - startValue) / this.DurationOrSpeed;
                    result = rectTransform.DOAnchorPosY(targetValue, duration, Snapping);
                }
                    break;
                case DOTweenType.DOAnchorPosZ:
                {
                    var rectTransform = Target as RectTransform;
                    var targetValue = UseToTarget ? (ToTarget as RectTransform).anchoredPosition3D.z : ToValue.x;
                    var startValue = UseFromValue ? FromValue.x : rectTransform.anchoredPosition3D.z;
                    if (reverse && !UseToTarget)
                    {
                        (targetValue, startValue) = (startValue, targetValue);
                    }

                    rectTransform.SetAnchoredPosition3DZ(startValue);
                    if (SpeedBased)
                        duration = Mathf.Abs(targetValue - startValue) / this.DurationOrSpeed;
                    result = rectTransform.DOAnchorPos3DZ(targetValue, duration, Snapping);
                }
                    break;
                case DOTweenType.DOAnchorPos3D:
                {
                    var rectTransform = Target as RectTransform;
                    var targetValue = UseToTarget ? (ToTarget as RectTransform).anchoredPosition3D : (Vector3)ToValue;
                    var startValue = UseFromValue ? (Vector3)FromValue : rectTransform.anchoredPosition3D;
                    if (reverse && !UseToTarget)
                    {
                        (targetValue, startValue) = (startValue, targetValue);
                    }

                    rectTransform.anchoredPosition3D = startValue;
                    if (SpeedBased)
                        duration = Vector3.Distance(targetValue, startValue) / this.DurationOrSpeed;
                    result = rectTransform.DOAnchorPos3D(targetValue, duration, Snapping);
                }
                    break;
                case DOTweenType.DOSizeDelta:
                {
                    var rectTransform = Target as RectTransform;
                    var targetValue = UseToTarget ? (ToTarget as RectTransform).sizeDelta : (Vector2)ToValue;
                    var startValue = UseFromValue ? (Vector2)FromValue : rectTransform.sizeDelta;
                    if (reverse && !UseToTarget)
                    {
                        (targetValue, startValue) = (startValue, targetValue);
                    }

                    rectTransform.sizeDelta = startValue;
                    if (SpeedBased)
                        duration = Vector2.Distance(targetValue, startValue) / this.DurationOrSpeed;
                    result = rectTransform.DOSizeDelta(targetValue, duration, Snapping);
                }
                    break;
                case DOTweenType.DOColor:
                {
                    var com = Target as UnityEngine.UI.Graphic;
                    var targetValue = UseToTarget ? (ToTarget as UnityEngine.UI.Graphic).color : (Color)ToValue;
                    var startValue = UseFromValue ? (Color)FromValue : com.color;
                    if (reverse && !UseToTarget)
                    {
                        (targetValue, startValue) = (startValue, targetValue);
                    }

                    com.color = startValue;
                    if (SpeedBased)
                        duration = Vector4.Distance(targetValue, startValue) / this.DurationOrSpeed;
                    result = com.DOColor(targetValue, duration);
                }
                    break;
                case DOTweenType.DOFade:
                {
                    var com = Target as UnityEngine.UI.Graphic;
                    var targetValue = UseToTarget ? (ToTarget as UnityEngine.UI.Graphic).color.a : ToValue.x;
                    var startValue = UseFromValue ? FromValue.x : com.color.a;
                    if (reverse && !UseToTarget)
                    {
                        (targetValue, startValue) = (startValue, targetValue);
                    }

                    com.SetColorAlpha(startValue);
                    if (SpeedBased)
                        duration = Mathf.Abs(targetValue - startValue) / this.DurationOrSpeed;
                    result = com.DOFade(targetValue, duration);
                }
                    break;
                case DOTweenType.DOCanvasGroupFade:
                {
                    var com = Target as UnityEngine.CanvasGroup;
                    var targetValue = UseToTarget ? (ToTarget as UnityEngine.CanvasGroup).alpha : ToValue.x;
                    var startValue = UseFromValue ? FromValue.x : com.alpha;
                    if (reverse && !UseToTarget)
                    {
                        (targetValue, startValue) = (startValue, targetValue);
                    }

                    com.alpha = startValue;
                    if (SpeedBased)
                        duration = Mathf.Abs(targetValue - startValue) / this.DurationOrSpeed;
                    result = com.DOFade(targetValue, duration);
                }
                    break;
                case DOTweenType.DOValue:
                {
                    var com = Target as UnityEngine.UI.Slider;
                    var targetValue = UseToTarget ? (ToTarget as UnityEngine.UI.Slider).value : ToValue.x;
                    var startValue = UseFromValue ? FromValue.x : com.value;
                    if (reverse && !UseToTarget)
                    {
                        (targetValue, startValue) = (startValue, targetValue);
                    }

                    com.value = startValue;
                    if (SpeedBased)
                        duration = Mathf.Abs(targetValue - startValue) / this.DurationOrSpeed;
                    result = com.DOValue(targetValue, duration, Snapping);
                }
                    break;

                case DOTweenType.DOFillAmount:
                {
                    var com = Target as UnityEngine.UI.Image;
                    var targetValue = UseToTarget ? (ToTarget as UnityEngine.UI.Image).fillAmount : ToValue.x;
                    var startValue = UseFromValue ? FromValue.x : com.fillAmount;
                    if (reverse && !UseToTarget)
                    {
                        (targetValue, startValue) = (startValue, targetValue);
                    }

                    com.fillAmount = startValue;
                    if (SpeedBased)
                        duration = Mathf.Abs(targetValue - startValue) / this.DurationOrSpeed;
                    result = com.DOFillAmount(targetValue, duration);
                }
                    break;
                case DOTweenType.DOFlexibleSize:
                {
                    var com = Target as LayoutElement;
                    var targetValue = UseToTarget ? (ToTarget as LayoutElement).GetFlexibleSize() : (Vector2)ToValue;
                    var startValue = UseFromValue ? (Vector2)FromValue : com.GetFlexibleSize();
                    if (reverse && !UseToTarget)
                    {
                        (targetValue, startValue) = (startValue, targetValue);
                    }

                    com.SetFlexibleSize(startValue);
                    if (SpeedBased)
                        duration = Vector2.Distance(targetValue, startValue) / this.DurationOrSpeed;
                    result = com.DOFlexibleSize(targetValue, duration, Snapping);
                }
                    break;
                case DOTweenType.DOMinSize:
                {
                    var com = Target as LayoutElement;
                    var targetValue = UseToTarget ? (ToTarget as LayoutElement).GetMinSize() : (Vector2)ToValue;
                    var startValue = UseFromValue ? (Vector2)FromValue : com.GetMinSize();
                    if (reverse && !UseToTarget)
                    {
                        (targetValue, startValue) = (startValue, targetValue);
                    }

                    com.SetMinSize(startValue);
                    if (SpeedBased)
                        duration = Vector2.Distance(targetValue, startValue) / this.DurationOrSpeed;
                    result = com.DOMinSize(targetValue, duration, Snapping);
                }
                    break;
                case DOTweenType.DOPreferredSize:
                {
                    var com = Target as LayoutElement;
                    var targetValue = UseToTarget ? (ToTarget as LayoutElement).GetPreferredSize() : (Vector2)ToValue;
                    var startValue = UseFromValue ? (Vector2)FromValue : com.GetPreferredSize();
                    if (reverse && !UseToTarget)
                    {
                        (targetValue, startValue) = (startValue, targetValue);
                    }

                    com.SetPreferredSize(startValue);
                    if (SpeedBased)
                        duration = Vector2.Distance(targetValue, startValue) / this.DurationOrSpeed;
                    result = com.DOPreferredSize(targetValue, duration, Snapping);
                }
                    break;
            }

            if (result != null)
            {
                result.SetAutoKill(true).SetTarget(Target.gameObject).SetLoops(Loops, LoopType).SetUpdate(UpdateType);
                if (Delay > 0) result.SetDelay(Delay);
                if (CustomEase) result.SetEase(EaseCurve);
                else result.SetEase(Ease);

                if (OnPlay != null) result.OnPlay(OnPlay.Invoke);
                if (OnUpdate != null) result.OnUpdate(OnUpdate.Invoke);
                if (OnComplete != null) result.OnComplete(OnComplete.Invoke);
            }

            return result;
        }

        /// <summary> 计算两组三轴欧拉角最短差值的合成角度。 </summary>
        public static float GetEulerAnglesAngle(Vector3 euler1, Vector3 euler2)
        {
            // 计算差值
            Vector3 delta = euler2 - euler1;
            delta.x = Mathf.DeltaAngle(euler1.x, euler2.x);
            delta.y = Mathf.DeltaAngle(euler1.y, euler2.y);
            delta.z = Mathf.DeltaAngle(euler1.z, euler2.z);

            float angle = Mathf.Sqrt(delta.x * delta.x + delta.y * delta.y + delta.z * delta.z);
            return (angle + 360) % 360;
        }
    }
    
    #endregion

    public enum AddType
    {
        Append,
        Join,
        Insert
    }
    
    // Note: 重置或第一次添加组件时，初始化创建1个动画序列，但很遗憾，play时并不会生效
    /// <summary> 首次添加或重置组件时创建一个默认动画配置。 </summary>
    private void Reset()
    {
        m_Sequences = new SequenceAnimation[1]
        {
            new SequenceAnimation()
        };
    }
}