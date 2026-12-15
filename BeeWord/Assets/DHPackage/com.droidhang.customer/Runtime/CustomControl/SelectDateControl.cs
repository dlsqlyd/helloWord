using System;
using System.Collections.Generic;
using System.Globalization;
using DH.UIFramework;
using TMPro;
using UIWidgets;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DH.Customer
{
    public class SelectDateControl : MonoBehaviour,IPointerClickHandler
    {
        [Serializable]
        /// <summary>
        /// UnityEvent callback for when a toggle is toggled.
        /// </summary>
        public class ValueChangedEvent : UnityEvent<DateTime>
        {
            
        }

        public int maxYears = 5;
        public Canvas datePickerCanvas;
        public GameObject datePicker;
        public TextMeshProUGUI dateTxt;
        public DateScroller dateScroller;
        public ValueChangedEvent onValueChanged;

        public DateTime Date
        {
            get => dateScroller.Date;
            set
            {
                dateScroller.Date = value;
            }
        }

        private Canvas rootCanvas;
        private GameObject blocker;
        private bool initScroller;

        private void Start()
        {
            dateScroller.Culture = new CultureInfo("zh-CN",false);
            
            dateScroller.OnDateChanged.AddListener(OnDateChanged);
            datePicker.SetActive(false);
            dateTxt.text = DateTime.Now.ToString(dateScroller.Format);
            // Get root Canvas.
            var list = new List<Canvas>();
            gameObject.GetComponentsInParent(false, list);
            if (list.Count == 0)
                return;

            rootCanvas = list[list.Count - 1];
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].isRootCanvas)
                {
                    rootCanvas = list[i];
                    break;
                }
            }
        }

        private void OnDestroy()
        {
            dateScroller.OnDateChanged.RemoveListener(OnDateChanged);
        }

        private void OnDateChanged(DateTime dateTime)
        {
            Date = dateTime;
            dateTxt.text = Date.ToString(dateScroller.Format);
            onValueChanged?.Invoke(dateTime);
        }

        /// <summary>
        /// Create a blocker that blocks clicks to other controls while the dropdown list is open.
        /// </summary>
        /// <remarks>
        /// Override this method to implement a different way to obtain a blocker GameObject.
        /// </remarks>
        /// <param name="rootCanvas">The root canvas the dropdown is under.</param>
        /// <returns>The created blocker object</returns>
        protected virtual GameObject CreateBlocker()
        {
            if (!initScroller)
            {
                dateScroller.DateMax = DateTime.Now;
                dateScroller.DateMin = DateTime.Now.AddYears(-maxYears);
                initScroller = true;
            }
            
            // Create blocker GameObject.
            blocker = new GameObject("Blocker");

            // Setup blocker RectTransform to cover entire root canvas area.
            RectTransform blockerRect = blocker.AddComponent<RectTransform>();
            blockerRect.SetParent(rootCanvas.transform, false);
            blockerRect.anchorMin = Vector3.zero;
            blockerRect.anchorMax = Vector3.one;
            blockerRect.sizeDelta = Vector2.zero;

            // Make blocker be in separate canvas in same layer as dropdown and in layer just below it.
            Canvas blockerCanvas = blocker.AddComponent<Canvas>();
            blockerCanvas.overrideSorting = true;
            blockerCanvas.sortingLayerID = datePickerCanvas.sortingLayerID;
            blockerCanvas.sortingOrder = datePickerCanvas.sortingOrder - 1;

            // Find the Canvas that this dropdown is a part of
            Canvas parentCanvas = null;
            Transform parentTransform = transform.parent;
            while (parentTransform != null)
            {
                parentCanvas = parentTransform.GetComponent<Canvas>();
                if (parentCanvas != null)
                    break;

                parentTransform = parentTransform.parent;
            }

            // Add image since it's needed to block, but make it clear.
            blocker.AddComponent<CanvasRenderer>();
            blocker.AddComponent<NonDrawingGraphic>();
            // If we have a parent canvas, apply the same raycasters as the parent for consistency.
            if (parentCanvas != null)
            {
                Component[] components = parentCanvas.GetComponents<BaseRaycaster>();
                for (int i = 0; i < components.Length; i++)
                {
                    Type raycasterType = components[i].GetType();
                    if (blocker.GetComponent(raycasterType) == null)
                    {
                        blocker.AddComponent(raycasterType);
                    }
                }
            }
            else
            {
                // Add raycaster since it's needed to block.
                GetOrAddComponent<GraphicRaycaster>(blocker);
            }
            
            // Add button since it's needed to block, and to close the dropdown when blocking area is clicked.
            Button blockerButton = blocker.AddComponent<Button>();
            blockerButton.onClick.AddListener(Hide);

            return blocker;
        }

         private void Hide()
         {
             datePicker.SetActive(false);
             if (blocker)
             {
                 Destroy(blocker);
                 blocker = null;
             }
             onValueChanged?.Invoke(dateScroller.Date);
         }
         
         private static T GetOrAddComponent<T>(GameObject go) where T : Component
         {
             T comp = go.GetComponent<T>();
             if (!comp)
                 comp = go.AddComponent<T>();
             return comp;
         }

         public void OnPointerClick(PointerEventData eventData)
         {
             if (blocker)
             {
                 return;
             }
             datePicker.SetActive(true);
             CreateBlocker();
         }
    }
}