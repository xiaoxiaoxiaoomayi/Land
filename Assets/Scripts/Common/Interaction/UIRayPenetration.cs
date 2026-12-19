using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI
{
    /// <summary>将点击转交给遮罩下方的可交互控件，或由调用方选择命中项。</summary>
    public sealed class UIRayPenetration : MonoBehaviour, IPointerClickHandler
    {
        private event Action<List<RaycastResult>> _onClick;

        /// <summary>注册自定义命中处理，替代默认转发。</summary>
        public void RegisterFunction(Action<List<RaycastResult>> action) => _onClick += action;
        /// <summary>解除自定义处理。</summary>
        public void RemoveFunction(Action<List<RaycastResult>> action) => _onClick -= action;

        /// <summary>向指定控件发送一次单击。</summary>
        public static void ExecuteFunction(GameObject btn) =>
            ExecuteEvents.Execute(btn, new PointerEventData(EventSystem.current), ExecuteEvents.pointerClickHandler);

        /// <summary>按射线顺序查找按钮，跳过穿透层本身，避免多个遮罩相互转发。</summary>
        public void OnPointerClick(PointerEventData eventData)
        {
            var hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, hits);
            var results = new List<RaycastResult>();
            var found = new HashSet<GameObject>();
            foreach (var hit in hits)
            {
                var button = hit.gameObject.GetComponentInParent<Selectable>();
                if (!button || !button.IsInteractable() || !button.isActiveAndEnabled ||
                    button.GetComponent<UIRayPenetration>() || !found.Add(button.gameObject)) continue;
                var result = hit;
                result.gameObject = button.gameObject;
                results.Add(result);
            }
            if (_onClick != null) _onClick(results);
            else if (results.Count > 0)
                ExecuteEvents.Execute(results[0].gameObject, eventData, ExecuteEvents.pointerClickHandler);
        }
    }
}
