using System.Collections.Generic;
using UnityEngine;
using System;

namespace SP.Framework
{
    public class REScrollRectCommonNew : REScrollRectBase
    {
        public BaseCell cell;
        public float spacing;
        public REUIDirection direction;

        private Stack<BaseCell> cellPool = new Stack<BaseCell>();
        private List<BaseCell> activeCells = new List<BaseCell>();

        private float cellSize;
        private int allCellCount = 0;
        private bool isNotInit;
        public bool isReverse = false; //回影响 anchorPosition的计算 后面想办法转换成localPos

        private Rect viewRect;
        private int targetIndex = 0;
        private void Awake()
        {
            cellSize = direction == REUIDirection.Vertical ? cell.Height + spacing : cell.Width + spacing;
            if (cell.gameObject.activeSelf)
            {
                cell.gameObject.SetActive(false);
            }

            if (direction == REUIDirection.Vertical)
            {
                allCellCount = (int)Math.Floor(ViewPortTrans.sizeDelta.y / cellSize) + 2;
            }
            else
            {

                allCellCount = (int)Math.Floor(ViewPortTrans.sizeDelta.x / cellSize) + 2;
            }
            viewRect = new Rect(0, 0, ViewPortTrans.sizeDelta.x, ViewPortTrans.sizeDelta.y); //没计算缩放参数
        }

        public override void RefillCells(int totalCount, int targetIndex = 0, float offset = 0f)
        {
            if (!isNotInit)
            {
                isNotInit = true;

                for (int i = 0; i < allCellCount; i++)
                {
                    var cell = GetCell();
                    Pool(cell);
                }
            }

            this.targetIndex = targetIndex;
            this.totalCount = totalCount;
            if (activeCells.Count != 0)
            {
                while (activeCells.Count != 0)
                {
                    Pool(activeCells[0]);
                }
                UnityScrollRect.StopMovement();
            }
            ContentTrans.anchoredPosition = Vector2.zero;
            if (direction == REUIDirection.Vertical)
            {
                ContentTrans.sizeDelta = new Vector2(ContentTrans.sizeDelta.x, cellSize * totalCount - spacing);
            }
            else
            {
                ContentTrans.sizeDelta = new Vector2(cellSize * totalCount - spacing, ContentTrans.sizeDelta.y);
            }
            MoveToIndex(targetIndex);
        }

        protected override void SetTotalCount(int totalCount)
        {
            this.totalCount = totalCount;
            if (totalCount < activeCells.Count)
            {
                for (int i = activeCells.Count - 1; i > totalCount - 1; i--)
                {
                    Pool(activeCells[i]);
                }
            }

            if (direction == REUIDirection.Vertical)
            {
                ContentTrans.sizeDelta = new Vector2(ContentTrans.sizeDelta.x, cellSize * totalCount - spacing);
            }
            else
            {
                ContentTrans.sizeDelta = new Vector2(cellSize * totalCount - spacing, ContentTrans.sizeDelta.y);
            }
        }

        public override void RefreshAll()
        {
            int count = activeCells.Count;
            for (int i = 0; i < count; i++)
            {
                var cell = activeCells[i];
                RefreshAction(cell.dataIndex, cell);
            }
        }

        public override void SetSelected(int index)
        {
            selectedIndex = index;
            int count = activeCells.Count;
            for (int i = 0; i < count; i++)
            {
                var cell = activeCells[i];
                Selected?.Invoke(cell.dataIndex == index, cell);
            }
        }

        public override BaseCell GetCellByIndex(int index)
        {
            for (int i = 0; i < activeCells.Count; i++)
            {
                if (activeCells[i].dataIndex == index)
                {
                    return activeCells[i];
                }
            }
            return null;
        }

        public override void ClearCells()
        {
            while (activeCells.Count != 0)
            {
                Pool(activeCells[0]);
            }
            ContentTrans.anchoredPosition = Vector2.zero;
        }

        protected override void TryFullFill()
        {

            int index = 0;
            while (CheckBorder() && index < totalCount)
            {
                index++;
            }
        }

        bool CheckBorder()
        {
            if (activeCells.Count == 0)
            {
                TryStartAdd();
                return false;
            }

            var cell = activeCells[0];
            Rect rect = cell.CachedRectTransform.GetLocalEdge(cell.transform);
            var delta = rect.yMax + ContentTrans.anchoredPosition.y;
            if (delta < viewRect.yMax && TryAddUp())
            {
                return true;
            }
  
            cell = activeCells[activeCells.Count - 1];
            Rect rect2 = cell.CachedRectTransform.GetLocalEdge(cell.transform);
            delta = rect2.yMin + ContentTrans.anchoredPosition.y;
            if (delta > viewRect.yMin && TryAddDown())
            {
                return true;
            }

            if (NeedCull(rect))
            {
                Pool(activeCells[0]);
                return true;
            }

            if (NeedCull(rect2))
            {
                Pool(activeCells[activeCells.Count - 1]);
                return true;
            }

            if (activeCells.Count <= 1)
            {
                return false;
            }

            return false;
        }

        private void TryStartAdd()
        {
            if (totalCount == 0)
            {
                return;
            }
            var cell = GetCell();
            cell.dataIndex = GetStartIndex();
            cell.CachedRectTransform.anchoredPosition = Vector2.zero;
            activeCells.Add(cell);
            cell.gameObject.SetActive(true);
            RefreshAction(cell.dataIndex, cell);
        }

        private int GetStartIndex()
        {
            int index = this.targetIndex - allCellCount;
            return index <= 0 ? 0 : index;
        }

        private bool TryAddDown()
        {
            var downIndex = activeCells[activeCells.Count - 1].dataIndex;
            if (downIndex == totalCount - 1)
            {
                return false;
            }

            var cell = GetCell();
            cell.dataIndex = downIndex + 1;
            var pos = direction == REUIDirection.Vertical ? new Vector2(0.0f, -(downIndex + 1) * cellSize) : new Vector2((downIndex + 1) * cellSize, 0.0f);
            cell.CachedRectTransform.anchoredPosition = pos;
            activeCells.Add(cell);
            cell.gameObject.SetActive(true);
            RefreshAction(cell.dataIndex, cell);

            return true;
        }

        private bool TryAddUp()
        {
            var topIndex = activeCells[0].dataIndex;
            if (topIndex == 0)
            {
                return false;
            }

            var cell = GetCell();
            cell.dataIndex = topIndex - 1;    
            var pos = direction == REUIDirection.Vertical ? new Vector2(0.0f, -(topIndex - 1) * cellSize) : new Vector2((topIndex - 1) * cellSize, 0.0f);
            cell.CachedRectTransform.anchoredPosition = pos;
            activeCells.Insert(0, cell);
            cell.gameObject.SetActive(true);
            RefreshAction(cell.dataIndex, cell);
            return true;
        }

        private BaseCell GetCell()
        {
            if (cellPool.Count > 0)
            {
                return cellPool.Pop();
            }

            if (activeCells.Count >= allCellCount && activeCells.Count > 0)
            {
                var cell = activeCells[0];
                if (NeedCull(cell.CachedRectTransform.GetLocalEdge(cell.transform)))
                {
                    Pool(cell);
                }
                cell = activeCells[activeCells.Count - 1];
                if (NeedCull(cell.CachedRectTransform.GetLocalEdge(cell.transform)))
                {
                    Pool(cell);
                }

                if (cellPool.Count > 0)
                {
                    return cellPool.Pop();
                }
            }

            var t = Instantiate(cell.CachedRectTransform);
            t.SetParent(ContentTrans);
            t.localScale = cell.transform.localScale;
            t.anchoredPosition3D = Vector3.zero;
            var newCell = t.GetComponent<BaseCell>();
            newCell.scrollRectBase = this;
            newCell.SetParentUI(baseUI);
            OnInstantiateCell?.Invoke(newCell);
            return newCell;
        }

        private void Pool(BaseCell cell)
        {
            activeCells.Remove(cell);
            cell.gameObject.SetActive(false);
            cellPool.Push(cell);
        }

        private bool NeedCull(Rect rect)
        {
            var d2 = rect.yMin + ContentTrans.anchoredPosition.y;
            if (d2 > viewRect.yMax - 0.01)
            {
                return true;
            }
            d2 = rect.yMax + ContentTrans.anchoredPosition.y;
            if (d2 < viewRect.yMin - 0.01)
            {
                return true;
            }
            return false;
        }

        public override void MoveToIndex(int index, float offset = 0)
        {
            if (index > totalCount)
            {
                return;
            }

            var moveDistance = cellSize * index;
            if (isReverse)
                moveDistance = moveDistance * -1;
            var moveHeight = Mathf.Min(moveDistance, ContentTrans.sizeDelta.y - ViewPortTrans.sizeDelta.y);
            ContentTrans.anchoredPosition = new Vector2(ContentTrans.anchoredPosition.x, moveHeight);
        }

        public override void RemoveCell(int index)
        {
            if (totalCount <= 0)
            {
                return;
            }

            var activeCount = activeCells.Count;
            if (activeCells[activeCount - 1].dataIndex == totalCount - 1 && activeCells[0].dataIndex > index)
            {
                foreach (var cell in activeCells)
                {
                    cell.dataIndex -= 1;
                }
            }

            SetTotalCount(totalCount - 1);
            TryFullFill();
            RefreshAction(cell.dataIndex, cell);
        }
    }
}