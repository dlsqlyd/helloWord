using UnityEngine;
using UnityEngine.EventSystems;
using System;
using UnityEngine.UI;

namespace SP.Framework
{
    public enum UITouchEventType
    {
        Unknown = 0,
        Down,
        Drag,
        UpInside,
        UpOutside,
        DragCancelUp,
        Cancel,
        DragUp,
        DragDown,
        DragLeft,
        DragRight,
    }

    [RequireComponent(typeof(Graphic))]
    public class UITouchEvent : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler, ICancelHandler,IPointerMoveHandler
    {
        protected Action<UITouchEventType, float, float> callback;
         protected Action onBeginClick;
        public bool isLog = false;
        protected int currentPointerId = 0;
        protected bool enable = true;
        private bool touchInsideButton = false;
        private bool touching = false;

#if UNITY_EDITOR
        private UITouchEventType touchEvent = UITouchEventType.Unknown;
#endif

        public void AddTouchEventListener(Action<UITouchEventType, float, float> func)
        {
            callback = func;
        }

        public void RemoveTouchEventListener()
        {
            callback = null;
        }

        public bool TryInvokeDrag(Vector2 pressPosition, Vector2 position)
        {
            if (!enable || callback == null) return false;
            callback.Invoke(UITouchEventType.Down, pressPosition.x, pressPosition.y);
            if (callback == null) return false;
            callback.Invoke(UITouchEventType.Drag, position.x, position.y);
            return true;
        }

        public void SetTouchEnable(bool enable)
        {
            this.enable = enable;
            if (enable)
            {
                touching = false;
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (isLog)
                Debug.Log(" OnPointerDown 1" + eventData.pointerId);
            if (!enable)
            {
                return;
            }
            if (isLog)
                Debug.Log(" OnPointerDown 2" + eventData.pointerId);

            onBeginClick?.Invoke();
            if (touching)
            {
                return;
            }

            if (isLog)
                Debug.Log(" OnPointerDown 3" + eventData.pointerId);
#if UNITY_EDITOR
            touchEvent = UITouchEventType.Down;
#endif
            touching = true;
            currentPointerId = eventData.pointerId;
            touchInsideButton = true;
            OnTouchBegin();
            callback?.Invoke(UITouchEventType.Down, eventData.position.x, eventData.position.y);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (isLog)
                Debug.Log(" OnPointerUp 1" + eventData.pointerId);
            if (!enable)
            {
                return;
            }
            if (isLog)
                Debug.Log(" OnPointerUp 2" + eventData.pointerId);
            if (currentPointerId != eventData.pointerId)
            {
                return;
            }
            if (isLog)
                Debug.Log(" OnPointerUp 3" + eventData.pointerId);
#if UNITY_EDITOR
            if (touchInsideButton)
            {
                touchEvent = UITouchEventType.UpInside;
            }
            else
            {
                touchEvent = UITouchEventType.UpOutside;
            }
#endif
            OnTouchEnd();


            if (!eventData.dragging)
            {
                if (touchInsideButton)
                {
                    callback?.Invoke(UITouchEventType.UpInside, eventData.position.x, eventData.position.y);
                    OnUpInside();
                }
                else
                {
                    callback?.Invoke(UITouchEventType.UpOutside, eventData.position.x, eventData.position.y);
                }
            }
            else
            {
                callback?.Invoke(UITouchEventType.DragCancelUp, eventData.position.x, eventData.position.y);
            }
            touching = false;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (isLog)
                Debug.Log(" OnPointerEnter 1" + eventData.pointerId);
            if (!enable)
            {
                return;
            }
            if (isLog)
                Debug.Log(" OnPointerEnter 2" + eventData.pointerId);
            if (currentPointerId != eventData.pointerId)
            {
                return;
            }
            if (isLog)
                Debug.Log(" OnPointerEnter 3" + eventData.pointerId);
            if (!ReferenceEquals(eventData.pointerPress, eventData.pointerEnter))
            {
                return;
            }
            if (isLog)
                Debug.Log(" OnPointerEnter 4" + eventData.pointerId);
#if UNITY_EDITOR
            if (touchEvent != UITouchEventType.Down)
            {
                return;
            }
#endif
            if (isLog)
                Debug.Log(" OnPointerEnter 5" + eventData.pointerId);
            touchInsideButton = true;
            OnTouchBegin();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (isLog)
                Debug.Log(" OnPointerExit 1" + eventData.pointerId);
            if (!enable)
            {
                return;
            }
            if (isLog)
                Debug.Log(" OnPointerExit 2" + eventData.pointerId);
            if (currentPointerId != eventData.pointerId)
            {
                return;
            }
            if (isLog)
                Debug.Log(" OnPointerExit 3" + eventData.pointerId);
            /*if (!ReferenceEquals(eventData.pointerPress, eventData.pointerEnter))
            {
                return;
            }*/
            callback?.Invoke(UITouchEventType.Cancel, 0.0f, 0.0f);
#if UNITY_EDITOR
            if (touchEvent != UITouchEventType.Down)
            {
                return;
            }
#endif
            if (isLog)
                Debug.Log(" OnPointerExit 4" + eventData.pointerId);
            touchInsideButton = false;
            OnTouchEnd();
        }

        public void OnCancel(BaseEventData eventData)
        {
            if (!enable)
            {
                return;
            }
#if UNITY_EDITOR
            touchEvent = UITouchEventType.Cancel;
#endif
            OnTouchEnd();
            callback?.Invoke(UITouchEventType.Cancel, 0.0f, 0.0f);
            touching = false;
        }

        protected virtual void OnTouchBegin() { }

        protected virtual void OnTouchEnd() { }

        protected virtual void OnUpInside() { }

        protected virtual void OnDestroy()
        {
            callback = null;
        }

        public void OnPointerMove(PointerEventData eventData)
        {
            if (!enable)
            {
                return;
            }
            if (!touching)
                return;
            if (isLog)
                Debug.Log(" OnPointerMove" + eventData.pointerId);
            callback?.Invoke(UITouchEventType.Drag, eventData.position.x, eventData.position.y);
        }
    }
}
