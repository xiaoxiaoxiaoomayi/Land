#if UNITY_EDITOR
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using DG.DOTweenEditor;
using UnityEditor;


#region Editor Inspector

[CanEditMultipleObjects]
[CustomEditor(typeof(DOTweenSequence))]
public class DOTweeSequenceInspector : Editor
{
    /// <summary> 播放按钮图标和提示。 </summary>
    private GUIContent m_PlayBtnContent;
    /// <summary> 倒放按钮图标和提示。 </summary>
    private GUIContent m_RewindBtnContent;
    /// <summary> 重置按钮图标和提示。 </summary>
    private GUIContent m_ResetBtnContent;
    /// <summary> 预览操作按钮的统一高度。 </summary>
    private GUILayoutOption m_btnHeight;

    /// <summary> 初始化序列预览按钮。 </summary>
    private void OnEnable()
    {

        
        m_PlayBtnContent = EditorGUIUtility.TrIconContent("Animation.Play@2x", "播放");
        m_RewindBtnContent = EditorGUIUtility.TrIconContent("d_preAudioAutoPlayOff@2x", "倒放");
        m_ResetBtnContent = EditorGUIUtility.TrIconContent("Refresh@2x", "重置");
        m_btnHeight = GUILayout.Height(35);
        
        // 取消ReorderableList这种序列化列表方式，因为类默认值不会被序列化，改为默认数组序列化方式并添加折叠按钮
        // m_Sequence = serializedObject.FindProperty("m_Sequence");
        // m_SequenceList = new ReorderableList(serializedObject, m_Sequence);
        // m_SequenceList.drawElementCallback = OnDrawSequenceItem;
        // m_SequenceList.elementHeightCallback = index =>
        // {
        //     var item = m_Sequence.GetArrayElementAtIndex(index);
        //     return EditorGUI.GetPropertyHeight(item);
        // };
        // m_SequenceList.drawHeaderCallback = OnDrawSequenceHeader;
    }
    
    /// <summary> 绘制播放、倒放、重置按钮和序列配置。 </summary>
    public override void OnInspectorGUI()
    {
        // Note: 在编辑器运行时可预览，修改可直接重置回动画初始状态
        // 编辑器下预览按钮，编辑器运行时可用
        EditorGUILayout.BeginHorizontal();
        {
            // 播放
            if (GUILayout.Button(m_PlayBtnContent, m_btnHeight))
            {
                if (!EditorApplication.isPlaying)
                {
                    // Note: 这会在每次播放时都会Stop，Start时isPreviewing设为true，Stop时设为false，ToTarget下这会导致归一聚拢问题
                    // if (DOTweenEditorPreview.isPreviewing)
                    // {
                    //     DOTweenEditorPreview.Stop(true, true);
                    //     (target as DOTweenSequence).DOKill();
                    // }
                    
                    DOTweenEditorPreview.PrepareTweenForPreview((target as DOTweenSequence).DOPlay());
                    DOTweenEditorPreview.Start();
                }
                else
                {
                    (target as DOTweenSequence).DOKill();
                    (target as DOTweenSequence).Play();
                }
            }

            // 倒带
            if (GUILayout.Button(m_RewindBtnContent, m_btnHeight))
            {
                if (!EditorApplication.isPlaying)
                {
                    // Note: 这会在每次播放时都会Stop，Start时isPreviewing设为true，Stop时设为false，ToTarget下这会导致无法倒带问题
                    // if (DOTweenEditorPreview.isPreviewing)
                    // {
                    //     DOTweenEditorPreview.Stop(true, true);
                    //     (target as DOTweenSequence).DOKill();
                    //     Debug.Log($"previewing");
                    // }
                    
                    DOTweenEditorPreview.PrepareTweenForPreview((target as DOTweenSequence).DORewind());
                    DOTweenEditorPreview.Start();
                }
                else
                {
                    (target as DOTweenSequence).DOKill();
                    (target as DOTweenSequence).DORewind();
                }
            }

            // 重置
            if (GUILayout.Button(m_ResetBtnContent, m_btnHeight))
            {
                if (!EditorApplication.isPlaying)
                {
                    // DOTweenEditorPreview.PrepareTweenForPreview((target as DOTweenSequence).DOPlay());
                    // DOTweenEditorPreview.Start();
                    // // 完成后再重置，防止倒带时初始点错误(从终点倒带)
                    // (target as DOTweenSequence).DOComplete();
                    // DOTweenEditorPreview.Stop(true);
                    // (target as DOTweenSequence).DOKill();
                    
                    // 因为播放后才能重置，所以先Play一下再Kill，这样可以直接回到初始状态，前提要勾选和设置From
                    DOTweenEditorPreview.Stop(true);
                    (target as DOTweenSequence).DOComplete(); // 保证当前Tween完成
                    (target as DOTweenSequence).DOPlay();
                    (target as DOTweenSequence).DOKill();
                }
                else
                {
                    (target as DOTweenSequence).DOComplete();
                    (target as DOTweenSequence).DOPlay();
                    (target as DOTweenSequence).DOKill();
                }
            }

            EditorGUILayout.EndHorizontal();
        }
        
        // serializedObject.Update();
        // m_SequenceList.DoLayoutList();
        // serializedObject.ApplyModifiedProperties();
        DrawDefaultInspector();
    }
    
}
#endregion

#region Inspector Drawer
[CustomPropertyDrawer(typeof(DOTweenSequence.SequenceAnimation))]
public class SequenceTweenMoveDrawer : PropertyDrawer
{
    /// <summary> 动画配置背景色块的绘制偏移。 </summary>
    private Rect _backgroundRectExtra = new Rect(19f, -3f, 43f, 4f);
    
    /// <summary> 计算折叠状态、错误提示和动画事件所需的显示高度。 </summary>
    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        // Note: 优化字段行高计算和显示
        // 默认字段高度
        float propertyHeight = EditorGUIUtility.singleLineHeight / 2f;
        
        // 只显示折叠按钮高度
        if(!property.FindPropertyRelative("IsFold").boolValue)
        {
            propertyHeight = EditorGUIUtility.singleLineHeight;
            return propertyHeight;
        }
        
        // 如果Events展开，添加事件字段的高度
        if(property.isExpanded)
        {
            var onPlay = property.FindPropertyRelative("OnPlay");
            var onUpdate = property.FindPropertyRelative("OnUpdate");
            var onComplete = property.FindPropertyRelative("OnComplete");
            propertyHeight += EditorGUI.GetPropertyHeight(onPlay) + EditorGUI.GetPropertyHeight(onUpdate) + 
                              EditorGUI.GetPropertyHeight(onComplete);
        }

        // 如果ToTarget为null，添加错误消息的高度
        float errHeight = 0f;
        var useToTarget = property.FindPropertyRelative("UseToTarget");
        var toTarget = property.FindPropertyRelative("ToTarget");
        if (useToTarget.boolValue && toTarget.objectReferenceValue == null)
        {
            errHeight += EditorGUIUtility.singleLineHeight;
        }
        
        // 如果目标类型不支持，添加错误消息的高度
        var target = property.FindPropertyRelative("Target");
        var tweenType = property.FindPropertyRelative("AnimationType");
        if (target.objectReferenceValue != null && null ==
            GetFixedComponentType(target.objectReferenceValue as Component, (DOTweenSequence.DOTweenType)tweenType.enumValueIndex))
        {
            errHeight += EditorGUIUtility.singleLineHeight;
        }
        
        // 增加错误消息高度
        propertyHeight += errHeight;
        
        // 增加字段高度
        propertyHeight += EditorGUIUtility.singleLineHeight * 14;
        return propertyHeight;
    }

    /// <summary> 当前绘制的动画类型，用于选择数值控件。 </summary>
    private DOTweenSequence.DOTweenType _doTweenTp;
    /// <summary> 绘制动画参数，并允许从目标组件读取或写入数值。 </summary>
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);
        
        var target = property.FindPropertyRelative("Target");
        var addType = property.FindPropertyRelative("AddType");
        var tweenType = property.FindPropertyRelative("AnimationType");
        var toValue = property.FindPropertyRelative("ToValue");
        var useToTarget = property.FindPropertyRelative("UseToTarget");
        var toTarget = property.FindPropertyRelative("ToTarget");
        var useFromValue = property.FindPropertyRelative("UseFromValue");
        var fromValue = property.FindPropertyRelative("FromValue");
        var duration = property.FindPropertyRelative("DurationOrSpeed");
        var speedBased = property.FindPropertyRelative("SpeedBased");
        var delay = property.FindPropertyRelative("Delay");
        var customEase = property.FindPropertyRelative("CustomEase");
        var ease = property.FindPropertyRelative("Ease");
        var easeCurve = property.FindPropertyRelative("EaseCurve");
        var loops = property.FindPropertyRelative("Loops");
        var loopType = property.FindPropertyRelative("LoopType");
        var updateType = property.FindPropertyRelative("UpdateType");
        var snapping = property.FindPropertyRelative("Snapping");
        var onPlay = property.FindPropertyRelative("OnPlay");
        var onUpdate = property.FindPropertyRelative("OnUpdate");
        var onComplete = property.FindPropertyRelative("OnComplete");
        var isFold = property.FindPropertyRelative("IsFold");

        var lastRect = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
        
        // Note: 添加折叠显示
        Rect backgroundRect = new Rect(_backgroundRectExtra.x, position.y, position.width + _backgroundRectExtra.width, 
            EditorGUIUtility.singleLineHeight);
        EditorGUI.DrawRect(backgroundRect, new Color32(66, 102, 102, 255));
        isFold.boolValue = EditorGUI.Foldout(lastRect, isFold.boolValue, ">>> Sequence <<<");
        
        // 折叠时不绘制后续字段
        if(!isFold.boolValue) return;
        
        lastRect.y += EditorGUIUtility.singleLineHeight;
        EditorGUI.PropertyField(lastRect, addType);
        
        EditorGUI.BeginChangeCheck();
        lastRect.y += EditorGUIUtility.singleLineHeight;
        EditorGUI.PropertyField(lastRect, target);
        lastRect.y += EditorGUIUtility.singleLineHeight;
        EditorGUI.PropertyField(lastRect, tweenType);

        var fixedComType = GetFixedComponentType(target.objectReferenceValue as Component, (DOTweenSequence.DOTweenType)tweenType.enumValueIndex);
        if (EditorGUI.EndChangeCheck())
        {
            if (fixedComType != null)
            {
                target.objectReferenceValue = fixedComType;
            }
        }

        if (target.objectReferenceValue != null && fixedComType == null)
        {
            lastRect.y += EditorGUIUtility.singleLineHeight;
            EditorGUI.HelpBox(lastRect,
                string.Format("{0}不支持{1}", target.objectReferenceValue == null ? "Target" : target.objectReferenceValue.GetType().Name,
                    tweenType.enumDisplayNames[tweenType.enumValueIndex]), MessageType.Error);
        } // 当类型受支持时，例如添加了CanvasGroup，自动设置为支持的类型
        else if (target.objectReferenceValue != null && fixedComType != null)
        {
            target.objectReferenceValue = fixedComType;
        }

        const float itemWidth = 110;
        const float setBtnWidth = 30;
        const float resetBtnWidth = 50;
        //Delay, Snapping
        lastRect.y += EditorGUIUtility.singleLineHeight;
        var horizontalRect = lastRect;
        horizontalRect.width -= setBtnWidth + itemWidth;
        EditorGUI.PropertyField(horizontalRect, delay);
        horizontalRect.x += setBtnWidth + horizontalRect.width;
        horizontalRect.width = itemWidth;
        snapping.boolValue = EditorGUI.ToggleLeft(horizontalRect, "Snapping", snapping.boolValue);

        // Note: From和To字段及其属性改为两行显示，防止Inspector上显示不全
        // From Label
        lastRect.y += EditorGUIUtility.singleLineHeight;
        EditorGUI.LabelField(lastRect, "From");
        
        // From Value
        lastRect.y += EditorGUIUtility.singleLineHeight;
        horizontalRect = lastRect;
        horizontalRect.width = resetBtnWidth;
        // From Reset Btn 将target重置到FromValue，方便调整值后还原
        if (GUI.Button(horizontalRect, new GUIContent("Reset", "重置到From值")))
        {
            if(target.serializedObject == null) return;
            // 记录该操作，防止误操作时无法撤回
            Undo.RecordObject(target.objectReferenceValue, "Reset DoTweenSequence FromValue");
            SetValueFromTarget(_doTweenTp, target, fromValue, true);
        }
        horizontalRect = lastRect;
        horizontalRect.width -= setBtnWidth + itemWidth;

        // To Label
        lastRect.y += EditorGUIUtility.singleLineHeight;
        EditorGUI.LabelField(lastRect, "To");
        
        // To Value
        lastRect.y += EditorGUIUtility.singleLineHeight;
        var toRect = lastRect;
        // To Reset Btn 将target重置到ToValue
        toRect.width = resetBtnWidth;
        if (GUI.Button(toRect, new GUIContent("Reset", "重置到To值")))
        {
            // 没有设置target组件时忽略
            if(target.serializedObject == null) return;
            // 记录该操作，防止误操作时无法撤回
            Undo.RecordObject(target.objectReferenceValue, "Reset DoTweenSequence ToValue");
            SetValueFromTarget(_doTweenTp, target, toValue, true);
        }
        toRect = lastRect;
        toRect.width -= setBtnWidth + itemWidth;

        _doTweenTp = (DOTweenSequence.DOTweenType)tweenType.enumValueIndex;
        switch (_doTweenTp)
        {
            case DOTweenSequence.DOTweenType.DOMoveX:
            case DOTweenSequence.DOTweenType.DOMoveY:
            case DOTweenSequence.DOTweenType.DOMoveZ:
            case DOTweenSequence.DOTweenType.DOLocalMoveX:
            case DOTweenSequence.DOTweenType.DOLocalMoveY:
            case DOTweenSequence.DOTweenType.DOLocalMoveZ:
            case DOTweenSequence.DOTweenType.DOAnchorPosX:
            case DOTweenSequence.DOTweenType.DOAnchorPosY:
            case DOTweenSequence.DOTweenType.DOAnchorPosZ:
            case DOTweenSequence.DOTweenType.DOFade:
            case DOTweenSequence.DOTweenType.DOCanvasGroupFade:
            case DOTweenSequence.DOTweenType.DOFillAmount:
            case DOTweenSequence.DOTweenType.DOValue:
            case DOTweenSequence.DOTweenType.DOScaleX:
            case DOTweenSequence.DOTweenType.DOScaleY:
            case DOTweenSequence.DOTweenType.DOScaleZ:
            {
                EditorGUI.BeginDisabledGroup(!useFromValue.boolValue);
                var value = fromValue.vector4Value;
                value.x = EditorGUI.FloatField(horizontalRect, " ", value.x);
                fromValue.vector4Value = value;
                EditorGUI.EndDisabledGroup();

                if (!useToTarget.boolValue)
                {
                    value = toValue.vector4Value;
                    value.x = EditorGUI.FloatField(toRect, " ", value.x);
                    toValue.vector4Value = value;
                }
            }
                break;
            case DOTweenSequence.DOTweenType.DOAnchorPos:
            case DOTweenSequence.DOTweenType.DOFlexibleSize:
            case DOTweenSequence.DOTweenType.DOMinSize:
            case DOTweenSequence.DOTweenType.DOPreferredSize:
            case DOTweenSequence.DOTweenType.DOSizeDelta:
            {
                EditorGUI.BeginDisabledGroup(!useFromValue.boolValue);
                horizontalRect.width -= resetBtnWidth;
                horizontalRect.x += resetBtnWidth;
                fromValue.vector4Value = EditorGUI.Vector2Field(horizontalRect, string.Empty, fromValue.vector4Value);
                EditorGUI.EndDisabledGroup();
                if (!useToTarget.boolValue)
                {
                    toRect.width -= resetBtnWidth;
                    toRect.x += resetBtnWidth;
                    toValue.vector4Value = EditorGUI.Vector2Field(toRect, string.Empty, toValue.vector4Value);
                }
            }
                break;
            case DOTweenSequence.DOTweenType.DOMove:
            case DOTweenSequence.DOTweenType.DOLocalMove:
            case DOTweenSequence.DOTweenType.DOAnchorPos3D:
            case DOTweenSequence.DOTweenType.DOScale:
            case DOTweenSequence.DOTweenType.DORotate:
            case DOTweenSequence.DOTweenType.DOLocalRotate:
            {
                EditorGUI.BeginDisabledGroup(!useFromValue.boolValue);
                horizontalRect.width -= resetBtnWidth;
                horizontalRect.x += resetBtnWidth;
                fromValue.vector4Value = EditorGUI.Vector3Field(horizontalRect, string.Empty, fromValue.vector4Value);
                EditorGUI.EndDisabledGroup();
                if (!useToTarget.boolValue)
                {
                    toRect.width -= resetBtnWidth;
                    toRect.x += resetBtnWidth;
                    toValue.vector4Value = EditorGUI.Vector3Field(toRect, string.Empty, toValue.vector4Value);
                }
            }
                break;
            case DOTweenSequence.DOTweenType.DOColor:
            {
                EditorGUI.BeginDisabledGroup(!useFromValue.boolValue);
                fromValue.vector4Value = EditorGUI.ColorField(horizontalRect, string.Empty, fromValue.vector4Value);
                EditorGUI.EndDisabledGroup();
                if (!useToTarget.boolValue)
                    toValue.vector4Value = EditorGUI.ColorField(toRect, string.Empty, toValue.vector4Value);
            }
                break;
        }

        if (useToTarget.boolValue)
        {
            toTarget.objectReferenceValue = EditorGUI.ObjectField(toRect, string.Empty, toTarget.objectReferenceValue,
                target.objectReferenceValue != null ? target.objectReferenceValue.GetType() : typeof(Component), true);

            if (toTarget.objectReferenceValue == null)
            {
                lastRect.y += EditorGUIUtility.singleLineHeight;
                EditorGUI.HelpBox(lastRect, "To target cannot be null.", MessageType.Error);
            }
        }

        horizontalRect.x += horizontalRect.width;
        horizontalRect.width = setBtnWidth;
        if (useFromValue.boolValue && GUI.Button(horizontalRect, new GUIContent("Set", "设置当前属性值")))
        {
            SetValueFromTarget(_doTweenTp, target, fromValue);
        }

        horizontalRect.x += setBtnWidth;
        horizontalRect.width = itemWidth;
        useFromValue.boolValue = EditorGUI.ToggleLeft(horizontalRect, "Enable", useFromValue.boolValue);

        toRect.x += toRect.width;
        toRect.width = setBtnWidth;
        if (!useToTarget.boolValue && GUI.Button(toRect, new GUIContent("Set", "设置当前属性值")))
        {
            SetValueFromTarget(_doTweenTp, target, toValue);
        }

        toRect.x += setBtnWidth;
        toRect.width = itemWidth;
        useToTarget.boolValue = EditorGUI.ToggleLeft(toRect, "ToTarget", useToTarget.boolValue);
        
        //Duration
        lastRect.y += EditorGUIUtility.singleLineHeight;
        horizontalRect = lastRect;
        horizontalRect.width -= setBtnWidth + itemWidth;
        EditorGUI.PropertyField(horizontalRect, duration);
        horizontalRect.x += setBtnWidth + horizontalRect.width;
        horizontalRect.width = itemWidth;
        speedBased.boolValue = EditorGUI.ToggleLeft(horizontalRect, "Use Speed", speedBased.boolValue);

        //Ease
        lastRect.y += EditorGUIUtility.singleLineHeight;
        horizontalRect = lastRect;
        horizontalRect.width -= setBtnWidth + itemWidth;
        EditorGUI.PropertyField(horizontalRect, customEase.boolValue ? easeCurve : ease);
        horizontalRect.x += setBtnWidth + horizontalRect.width;
        horizontalRect.width = itemWidth;
        customEase.boolValue = EditorGUI.ToggleLeft(horizontalRect, "Use Curve", customEase.boolValue);

        //Loops
        lastRect.y += EditorGUIUtility.singleLineHeight;
        horizontalRect = lastRect;
        horizontalRect.width -= setBtnWidth + itemWidth;
        EditorGUI.PropertyField(horizontalRect, loops);
        horizontalRect.x += setBtnWidth + horizontalRect.width;
        horizontalRect.width = itemWidth;
        EditorGUI.BeginDisabledGroup(loops.intValue == 1);
        loopType.enumValueIndex = (int)(LoopType)EditorGUI.EnumPopup(horizontalRect, (LoopType)loopType.enumValueIndex);
        EditorGUI.EndDisabledGroup();

        //UpdateType
        lastRect.y += EditorGUIUtility.singleLineHeight;
        EditorGUI.PropertyField(lastRect, updateType);

        //Events
        lastRect.y += EditorGUIUtility.singleLineHeight;
        // Animation Events折叠
        property.isExpanded = EditorGUI.Foldout(lastRect, property.isExpanded, "Animation Events");
        if (property.isExpanded)
        {
            //OnPlay
            lastRect.y += EditorGUIUtility.singleLineHeight;
            EditorGUI.PropertyField(lastRect, onPlay);

            //OnUpdate
            lastRect.y += EditorGUI.GetPropertyHeight(onPlay);
            EditorGUI.PropertyField(lastRect, onUpdate);

            //OnComplete
            lastRect.y += EditorGUI.GetPropertyHeight(onUpdate);
            EditorGUI.PropertyField(lastRect, onComplete);
        }
        EditorGUI.EndProperty();
    }

    /// <summary> 按动画类型同步目标组件与配置中的数值。 </summary>
    private void SetValueFromTarget(DOTweenSequence.DOTweenType tweenType, SerializedProperty target, SerializedProperty value, bool isReset = false)
    {
        if (target.objectReferenceValue == null) return;

        var targetCom = target.objectReferenceValue;

        // 设置目标值的逻辑
        switch (tweenType)
        {
            case DOTweenSequence.DOTweenType.DOMove:
            {
                if (isReset)
                    (targetCom as Transform).position = value.vector4Value;
                else
                    value.vector4Value = (targetCom as Transform).position;
                break;
            }
            case DOTweenSequence.DOTweenType.DOMoveX:
            {
                if (isReset)
                {
                    var tmpValue = (targetCom as Transform).position;
                    tmpValue.x = value.vector4Value.x;
                    (targetCom as Transform).position = tmpValue;
                }
                else
                {
                    var tmpValue = value.vector4Value;
                    tmpValue.x = (targetCom as Transform).position.x;
                    value.vector4Value = tmpValue;
                }

                break;
            }
            case DOTweenSequence.DOTweenType.DOMoveY:
            {
                if (isReset)
                {
                    var tmpValue = (targetCom as Transform).position;
                    tmpValue.y = value.vector4Value.x;
                    (targetCom as Transform).position = tmpValue;
                }
                else
                {
                    var tmpValue = value.vector4Value;
                    tmpValue.x = (targetCom as Transform).position.y;
                    value.vector4Value = tmpValue;
                }

                break;
            }
            case DOTweenSequence.DOTweenType.DOMoveZ:
            {
                if (isReset)
                {
                    var tmpValue = (targetCom as Transform).position;
                    tmpValue.z = value.vector4Value.x;
                    (targetCom as Transform).position = tmpValue;
                }
                else
                {
                    var tmpValue = value.vector4Value;
                    tmpValue.x = (targetCom as Transform).position.z;
                    value.vector4Value = tmpValue;
                }

                break;
            }
            case DOTweenSequence.DOTweenType.DOLocalMove:
            {
                if (isReset)
                    (targetCom as Transform).localPosition = value.vector4Value;
                else
                    value.vector4Value = (targetCom as Transform).localPosition;
                break;
            }
            case DOTweenSequence.DOTweenType.DOLocalMoveX:
            {
                if (isReset)
                {
                    var tmpValue = (targetCom as Transform).localPosition;
                    tmpValue.x = value.vector4Value.x;
                    (targetCom as Transform).localPosition = tmpValue;
                }
                else
                {
                    var tmpValue = value.vector4Value;
                    tmpValue.x = (targetCom as Transform).localPosition.x;
                    value.vector4Value = tmpValue;
                }

                break;
            }
            case DOTweenSequence.DOTweenType.DOLocalMoveY:
            {
                if (isReset)
                {
                    var tmpValue = (targetCom as Transform).localPosition;
                    tmpValue.y = value.vector4Value.x;
                    (targetCom as Transform).localPosition = tmpValue;
                }
                else
                {
                    var tmpValue = value.vector4Value;
                    tmpValue.x = (targetCom as Transform).localPosition.y;
                    value.vector4Value = tmpValue;
                }

                break;
            }
            case DOTweenSequence.DOTweenType.DOLocalMoveZ:
            {
                if (isReset)
                {
                    var tmpValue = (targetCom as Transform).localPosition;
                    tmpValue.z = value.vector4Value.x;
                    (targetCom as Transform).localPosition = tmpValue;
                }
                else
                {
                    var tmpValue = value.vector4Value;
                    tmpValue.x = (targetCom as Transform).localPosition.z;
                    value.vector4Value = tmpValue;
                }

                break;
            }
            case DOTweenSequence.DOTweenType.DOAnchorPos:
            {
                if (isReset)
                    (targetCom as RectTransform).anchoredPosition = value.vector4Value;
                else
                    value.vector4Value = (targetCom as RectTransform).anchoredPosition;
                break;
            }
            case DOTweenSequence.DOTweenType.DOAnchorPosX:
            {
                if (isReset)
                {
                    var tmpValue = (targetCom as RectTransform).anchoredPosition;
                    tmpValue.x = value.vector4Value.x;
                    (targetCom as RectTransform).anchoredPosition = tmpValue;
                }
                else
                {
                    var tmpValue = value.vector4Value;
                    tmpValue.x = (targetCom as RectTransform).anchoredPosition.x;
                    value.vector4Value = tmpValue;
                }

                break;
            }
            case DOTweenSequence.DOTweenType.DOAnchorPosY:
            {
                if (isReset)
                {
                    var tmpValue = (targetCom as RectTransform).anchoredPosition;
                    tmpValue.y = value.vector4Value.x;
                    (targetCom as RectTransform).anchoredPosition = tmpValue;
                }
                else
                {
                    var tmpValue = value.vector4Value;
                    tmpValue.x = (targetCom as RectTransform).anchoredPosition.y;
                    value.vector4Value = tmpValue;
                }

                break;
            }
            case DOTweenSequence.DOTweenType.DOAnchorPosZ:
            {
                if (isReset)
                {
                    var tmpValue = (targetCom as RectTransform).anchoredPosition3D;
                    tmpValue.z = value.vector4Value.x;
                    (targetCom as RectTransform).anchoredPosition3D = tmpValue;
                }
                else
                {
                    var tmpValue = value.vector4Value;
                    tmpValue.x = (targetCom as RectTransform).anchoredPosition3D.z;
                    value.vector4Value = tmpValue;
                }

                break;
            }
            case DOTweenSequence.DOTweenType.DOAnchorPos3D:
            {
                if (isReset)
                    (targetCom as RectTransform).anchoredPosition3D = value.vector4Value;
                else
                    value.vector4Value = (targetCom as RectTransform).anchoredPosition3D;
                break;
            }
            case DOTweenSequence.DOTweenType.DOColor:
            {
                if (isReset)
                    (targetCom as UnityEngine.UI.Graphic).color = value.vector4Value;
                else
                    value.vector4Value = (targetCom as UnityEngine.UI.Graphic).color;
                break;
            }
            case DOTweenSequence.DOTweenType.DOFade:
            {
                if (isReset)
                {
                    var tmpValue = (targetCom as UnityEngine.UI.Graphic).color;
                    tmpValue.a = value.vector4Value.x;
                    (targetCom as UnityEngine.UI.Graphic).color = tmpValue;
                }
                else
                {
                    var tmpValue = value.vector4Value;
                    tmpValue.x = (targetCom as UnityEngine.UI.Graphic).color.a;
                    value.vector4Value = tmpValue;
                }

                break;
            }
            case DOTweenSequence.DOTweenType.DOCanvasGroupFade:
            {
                if (isReset)
                    (targetCom as UnityEngine.CanvasGroup).alpha = value.vector4Value.x;
                else
                    value.vector4Value = new Vector4((targetCom as UnityEngine.CanvasGroup).alpha, 0, 0, 0);
                break;
            }
            case DOTweenSequence.DOTweenType.DOValue:
            {
                if (isReset)
                    (targetCom as UnityEngine.UI.Slider).value = value.vector4Value.x;
                else
                    value.vector4Value = new Vector4((targetCom as UnityEngine.UI.Slider).value, 0, 0, 0);
                break;
            }
            case DOTweenSequence.DOTweenType.DOSizeDelta:
            {
                if (isReset)
                    (targetCom as RectTransform).sizeDelta = value.vector4Value;
                else
                    value.vector4Value = (targetCom as RectTransform).sizeDelta;
                break;
            }
            case DOTweenSequence.DOTweenType.DOFillAmount:
            {
                if (isReset)
                {
                    var tmpValue = value.vector4Value.x;
                    (targetCom as UnityEngine.UI.Image).fillAmount = tmpValue;
                }
                else
                {
                    var tmpValue = value.vector4Value;
                    tmpValue.x = (targetCom as UnityEngine.UI.Image).fillAmount;
                    value.vector4Value = tmpValue;
                }

                break;
            }
            case DOTweenSequence.DOTweenType.DOFlexibleSize:
            {
                if (isReset)
                    (targetCom as LayoutElement).flexibleWidth = value.vector4Value.x;
                else
                    value.vector4Value = new Vector4((targetCom as LayoutElement).flexibleWidth, 0, 0, 0);
                break;
            }
            case DOTweenSequence.DOTweenType.DOMinSize:
            {
                if (isReset)
                    (targetCom as LayoutElement).minWidth = value.vector4Value.x; // Example for min width
                else
                    value.vector4Value =
                        new Vector4((targetCom as LayoutElement).minWidth, 0, 0, 0); // Example for min width
                break;
            }
            case DOTweenSequence.DOTweenType.DOPreferredSize:
            {
                if (isReset)
                    (targetCom as LayoutElement).preferredWidth = value.vector4Value.x; // Example for preferred width
                else
                    value.vector4Value =
                        new Vector4((targetCom as LayoutElement).preferredWidth, 0, 0,
                            0); // Example for preferred width
                break;
            }
            case DOTweenSequence.DOTweenType.DOScale:
            {
                if (isReset)
                    (targetCom as Transform).localScale = value.vector4Value;
                else
                    value.vector4Value = (targetCom as Transform).localScale;
                break;
            }
            case DOTweenSequence.DOTweenType.DOScaleX:
            {
                if (isReset)
                {
                    var tmpValue = (targetCom as Transform).localScale;
                    tmpValue.x = value.vector4Value.x;
                    (targetCom as Transform).localScale = tmpValue;
                }
                else
                {
                    var tmpValue = value.vector4Value;
                    tmpValue.x = (targetCom as Transform).localScale.x;
                    value.vector4Value = tmpValue;
                }

                break;
            }
            case DOTweenSequence.DOTweenType.DOScaleY:
            {
                if (isReset)
                {
                    var tmpValue = (targetCom as Transform).localScale;
                    tmpValue.y = value.vector4Value.x;
                    (targetCom as Transform).localScale = tmpValue;
                }
                else
                {
                    var tmpValue = value.vector4Value;
                    tmpValue.x = (targetCom as Transform).localScale.y;
                    value.vector4Value = tmpValue;
                }

                break;
            }
            case DOTweenSequence.DOTweenType.DOScaleZ:
            {
                if (isReset)
                {
                    var tmpValue = (targetCom as Transform).localScale;
                    tmpValue.z = value.vector4Value.x;
                    (targetCom as Transform).localScale = tmpValue;
                }
                else
                {
                    var tmpValue = value.vector4Value;
                    tmpValue.x = (targetCom as Transform).localScale.z;
                    value.vector4Value = tmpValue;
                }

                break;
            }
            case DOTweenSequence.DOTweenType.DORotate:
            {
                if (isReset)
                    (targetCom as Transform).eulerAngles = value.vector4Value;
                else
                    value.vector4Value = (targetCom as Transform).eulerAngles;
                break;
            }
            case DOTweenSequence.DOTweenType.DOLocalRotate:
            {
                if (isReset)
                    (targetCom as Transform).localEulerAngles = value.vector4Value;
                else
                    value.vector4Value = (targetCom as Transform).localEulerAngles;
                break;
            }
        }
    }

    /// <summary> 查找目标对象上与动画类型匹配的组件。 </summary>
    private static Component GetFixedComponentType(Component com, DOTweenSequence.DOTweenType tweenType)
    {
        if (com == null) return null;
        switch (tweenType)
        {
            case DOTweenSequence.DOTweenType.DOMove:
            case DOTweenSequence.DOTweenType.DOMoveX:
            case DOTweenSequence.DOTweenType.DOMoveY:
            case DOTweenSequence.DOTweenType.DOMoveZ:
            case DOTweenSequence.DOTweenType.DOLocalMove:
            case DOTweenSequence.DOTweenType.DOLocalMoveX:
            case DOTweenSequence.DOTweenType.DOLocalMoveY:
            case DOTweenSequence.DOTweenType.DOLocalMoveZ:
            case DOTweenSequence.DOTweenType.DOScale:
            case DOTweenSequence.DOTweenType.DOScaleX:
            case DOTweenSequence.DOTweenType.DOScaleY:
            case DOTweenSequence.DOTweenType.DOScaleZ:
            case DOTweenSequence.DOTweenType.DORotate:
            case DOTweenSequence.DOTweenType.DOLocalRotate:
                return com.gameObject.GetComponent<Transform>();
            case DOTweenSequence.DOTweenType.DOAnchorPos:
            case DOTweenSequence.DOTweenType.DOAnchorPosX:
            case DOTweenSequence.DOTweenType.DOAnchorPosY:
            case DOTweenSequence.DOTweenType.DOAnchorPosZ:
            case DOTweenSequence.DOTweenType.DOAnchorPos3D:
            case DOTweenSequence.DOTweenType.DOSizeDelta:
                return com.gameObject.GetComponent<RectTransform>();
            case DOTweenSequence.DOTweenType.DOColor:
            case DOTweenSequence.DOTweenType.DOFade:
                return com.gameObject.GetComponent<UnityEngine.UI.Graphic>();
            case DOTweenSequence.DOTweenType.DOCanvasGroupFade:
                return com.gameObject.GetComponent<UnityEngine.CanvasGroup>();
            case DOTweenSequence.DOTweenType.DOFillAmount:
                return com.gameObject.GetComponent<UnityEngine.UI.Image>();
            case DOTweenSequence.DOTweenType.DOFlexibleSize:
            case DOTweenSequence.DOTweenType.DOMinSize:
            case DOTweenSequence.DOTweenType.DOPreferredSize:
                return com.gameObject.GetComponent<UnityEngine.UI.LayoutElement>();
            case DOTweenSequence.DOTweenType.DOValue:
                return com.gameObject.GetComponent<UnityEngine.UI.Slider>();
        }

        return null;
    }
}

#endregion

#endif
