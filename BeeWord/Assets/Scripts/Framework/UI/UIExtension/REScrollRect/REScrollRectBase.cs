using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SP.Framework
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ScrollRect))]
    public abstract class REScrollRectBase : MonoBehaviour, IBeginDragHandler, IEndDragHandler
    {
        protected Vector2 localPos;
        private bool unityScrollRectInited = false;
        private ScrollRect unityScrollRect;
        protected int totalCount = 0;
        protected ScrollRect UnityScrollRect
        {
            get
            {
                if (!unityScrollRectInited)
                {
                    unityScrollRect = GetComponent<ScrollRect>();
                    if (unityScrollRect is object)
                    {
                        unityScrollRectInited = true;
                    }
                }
                return unityScrollRect;
            }
        }

        private bool contentTransInited = false;
        private RectTransform contentTrans;
        protected RectTransform ContentTrans
        {
            get
            {
                if (!contentTransInited)
                {
                    contentTrans = UnityScrollRect.content;
                    if (contentTrans is object)
                    {
                        contentTransInited = true;
                    }
                }
                return contentTrans;
            }
        }

        private bool viewportTransInited = false;
        private RectTransform viewportTrans;
        protected RectTransform ViewPortTrans
        {
            get
            {
                if (!viewportTransInited)
                {
                    viewportTrans = UnityScrollRect.viewport;
                    if (viewportTrans is object)
                    {
                        viewportTransInited = true;
                    }
                }
                return viewportTrans;
            }
        }

        public BaseUI baseUI;

        [System.NonSerialized]
        public int selectedIndex;

        [System.NonSerialized]
        public object[] customParams;
        protected Action SlideEndAction;
        protected Action<int, BaseCell> RefreshAction;
        protected Action<BaseCell> OnInstantiateCell;
        protected Action<bool, BaseCell> Selected;
        protected Action<Vector3> MoveAction;
        protected Action<BaseCell> CellChangeAction;

        public void SetRefreshAction(Action<int, BaseCell> action)
        {
            RefreshAction = action;
        }

        public void SetMoveAction(Action<Vector3> action)
        {
            MoveAction = action;
        }

        public void SetCellChangeAction(Action<BaseCell> action)
        {
            CellChangeAction = action;
        }

        public void SetOnInstantiateCellAction(Action<BaseCell> action)
        {
            OnInstantiateCell = action;
        }

        public void SetSelectedAction(Action<bool, BaseCell> action)
        {
            Selected = action;
        }

        public void SetSlideEndAction(Action action)
        {
            SlideEndAction = action;
        }

        protected abstract void SetTotalCount(int totalCount);

        public abstract void RefillCells(int totalCount, int targetIndex = 0, float offset = 0f);
        
        public abstract void RefreshAll();

        public abstract void ClearCells();

        public abstract void SetSelected(int index);

        public abstract BaseCell GetCellByIndex(int index);

        protected abstract void TryFullFill();

        public virtual void MoveToIndex(int index, float offset = 0f) { }
        
        public virtual void RemoveCell(int index) { }

        public virtual void SetREScrollRectNormalizedPosition(float pos = 0f) { }

        public virtual void ClearCacheData() { }

        public void SetParams(params object[] customParams)
        {
            this.customParams = customParams;
        }
        protected bool isSliding;
        private int slideIndex;
        private void Update()
        {
            Vector2 newPos = ContentTrans.anchoredPosition;
            if (localPos == null || localPos != newPos)
            {
                localPos = newPos;
                TryFullFill();
                slideIndex = 0;
            }
            if(!isSliding)
                return;
            slideIndex++;
            if(slideIndex >= 3)
            {
                isSliding = false;
                SlideEndAction?.Invoke();
            } 
        }

        public int GetTotalCount()
        {
            return totalCount;
        }

        public void OnBeginDrag(PointerEventData eventData)
        { 
            isSliding = false;
        }
    
        public void OnEndDrag(PointerEventData eventData)
        { 
            isSliding = true;
        }
    }
}