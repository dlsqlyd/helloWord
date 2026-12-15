using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DH.UIFramework
{
    public class DragEventTriggerListener : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        /// <summary>
        /// 调回Lua开始拖拽句柄
        /// </summary>
        public Action<PointerEventData> BeginDragHandle;

        /// <summary>
        /// 调回Lua拖拽中句柄
        /// </summary>
        public Action<PointerEventData> OnDragHandle;

        /// <summary>
        /// 调回Lua结束拖拽句柄
        /// </summary>
        public Action<PointerEventData> EndDragHandle;

        public void OnBeginDrag(PointerEventData eventData)
        {
            BeginDragHandle?.Invoke(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            OnDragHandle?.Invoke(eventData);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            EndDragHandle?.Invoke(eventData);
        }
    }
}