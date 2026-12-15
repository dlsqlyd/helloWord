using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;

/// <summary>
/// cell高度可变的滑动列表 （先满足竖向滑动）
/// </summary>
namespace SP.Framework
{
    [RequireComponent(typeof(ScrollRect))]
    public class REScrollRectVariable : MonoBehaviour
    {
        public REUIDirection direction;
        private float oldContentPos = -1111f;

        private List<VariableCell> ActiveCells = new List<VariableCell>();

        private List<VariableCell> UnUsedCells = new List<VariableCell>();



  private bool unityScrollRectInited = false;
        private ScrollRect unityScrollRect;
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




        private void Awake()
        {
        }

        private void Update()
        {
            TryFullFill();
        }

        public void SetContentSize(float width, float height)
        {
            UnityScrollRect.StopMovement();
            ContentTrans.anchoredPosition = Vector2.zero;
            ContentTrans.sizeDelta = new Vector2(width, height);
        }

        public void InitCell(List<VariableCell> activeCells)
        {
            ActiveCells = activeCells;
            int count = ActiveCells.Count;
            for(int i = count; i >= 0; i--) 
            {
                var cell = ActiveCells[i];
                cell.Init(contentTrans, viewportTrans);
            }
        }

        public void ClearCells()
        {
            ContentTrans.anchoredPosition = Vector2.zero;
        }

        protected void TryFullFill()
        {
            if (direction == REUIDirection.Vertical)
            {
                if (ContentTrans.anchoredPosition.y != oldContentPos)
                {
                    CheckBorder();
                    oldContentPos = ContentTrans.anchoredPosition.y;
                }
            }
            else
            {
                if (ContentTrans.anchoredPosition.x != oldContentPos)
                {
                    CheckBorder();
                    oldContentPos = ContentTrans.anchoredPosition.x;
                }
            }
        }

        public void CheckBorder()
        {
            int count = ActiveCells.Count;
            for(int i = count; i >= 0; i--) 
            {
                var cell = ActiveCells[i];
                if (cell.NeedCull())
                {
                    ActiveCells.RemoveAt(i);
                    cell.OnRemove();
                    UnUsedCells.Add(cell);
                }
            }

            count = UnUsedCells.Count;
            for(int i = count; i >= 0; i--) 
            {
                var cell = UnUsedCells[i];
                if (!cell.NeedCull())
                {
                    UnUsedCells.RemoveAt(i);
                    cell.OnShow();
                    ActiveCells.Add(cell);
                }
            }
        }
    }
}