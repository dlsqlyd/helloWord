using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DH.UIFramework
{
    public class HoldButton : MonoBehaviour,IPointerDownHandler,IPointerUpHandler
    {
        public enum HoldState
        {
            None,
            Down,
            Hold,
            Click, 
        }

        [Header("按钮长按时间(S)")]
        public float holdTime = 2;
        public bool enableDebug;
        
        public Button.ButtonClickedEvent OnClick
        {
            get { return onClick; }
            set { onClick = value; }
        }
        
        public Button.ButtonClickedEvent OnHoldClick
        {
            get { return onHoldClick; }
            set { onHoldClick = value; }
        }
        
        private Button.ButtonClickedEvent onClick = new Button.ButtonClickedEvent();
        private Button.ButtonClickedEvent onHoldClick = new Button.ButtonClickedEvent();

        private HoldState state = HoldState.None;
        private float timer = 0;
        private Vector2 onDownPoint;
        
        public void OnPointerDown(PointerEventData eventData)
        {
            onDownPoint = eventData.position;
            state = HoldState.Down;
            timer = 0;
            if (enableDebug)
            {
                Debug.Log("OnPointerDown");
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (state == HoldState.Down)
            {
                var curPoint = eventData.position;

                if ((curPoint - onDownPoint).sqrMagnitude > 1)
                {
                    return;
                }
                
                state = HoldState.Click;
                onClick.Invoke();
                if (enableDebug)
                {
                    Debug.Log($"Normal click");
                }
            }
            
            if (enableDebug)
            {
                Debug.Log("OnPointerUp");
            }
        }

        private void Update()
        {
            if (state != HoldState.Down)
            {
                return;
            }

            timer += Time.unscaledDeltaTime;
            if (timer > holdTime)
            {
                Vector2 curPoint = Input.mousePosition;

                if ((curPoint - onDownPoint).sqrMagnitude > 1)
                {
                    return;
                }
                
                state = HoldState.Hold;
                onHoldClick.Invoke();
                if (enableDebug)
                {
                    Debug.Log($"Hold click");
                }
            }
        }
    }
}