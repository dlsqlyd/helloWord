using System.Collections.Generic;
using UnityEngine;
using System;
using System.Collections;

namespace SP.Framework
{
    public class REScrollRectCommon : REScrollRectBase
    {
        public BaseCell cell;
        public float spacing;
        public REUIDirection direction;
        public bool reverse = false;

        private Stack<BaseCell> cellPool = new Stack<BaseCell>();
        private List<BaseCell> activeCells = new List<BaseCell>();

        private float cellSize;
        private int allCellCount = 0;
        private bool isNotInit;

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
                allCellCount = (int)Math.Floor(ViewPortTrans.rect.height / cellSize) + 2;
            }
            else
            {

                allCellCount = (int)Math.Floor(ViewPortTrans.rect.width / cellSize) + 2;
            }
        }

        public List<BaseCell> GetAllCells()
        {
            return activeCells;
        }

        public override void RefillCells(int totalCount, int targetIndex = 0, float offset = 0f)
        {
            if (isNotInit && totalCount == this.totalCount && this.targetIndex == targetIndex && activeCells.Count > 0)
            {
                RefreshAll();
                return;
            }
            if (!isNotInit)
            {
                isNotInit = true;

                for (int i = 0; i < allCellCount; i++)
                {
                    var cell = GetCell();
                    Pool(cell);
                }
            }
            localPos = Vector2.one;
            this.targetIndex = targetIndex;
            this.totalCount = totalCount;
            if (activeCells.Count != 0)
            {
                while (activeCells.Count != 0)
                {
                    Pool(activeCells[0]);
                }
            }
            UnityScrollRect.StopMovement();
            ContentTrans.anchoredPosition = Vector2.zero;
            if (direction == REUIDirection.Vertical)
            {
                ContentTrans.sizeDelta = new Vector2(ContentTrans.rect.width, cellSize * totalCount - spacing);
            }
            else
            {
                ContentTrans.sizeDelta = new Vector2(cellSize * totalCount - spacing, ContentTrans.rect.height);
            }
            MoveToIndex(targetIndex, offset);
            TryFullFill();
            TryFullFill();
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
                ContentTrans.sizeDelta = new Vector2(ContentTrans.rect.width, cellSize * totalCount - spacing);
            }
            else
            {
                ContentTrans.sizeDelta = new Vector2(cellSize * totalCount - spacing, ContentTrans.rect.height);
            }
        }

        public override void RefreshAll()
        {
            if (direction == REUIDirection.Vertical)
            {
                ContentTrans.sizeDelta = new Vector2(ContentTrans.rect.width, cellSize * totalCount - spacing);
            }
            else
            {
                ContentTrans.sizeDelta = new Vector2(cellSize * totalCount - spacing, ContentTrans.rect.height);
            }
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

        public override void SetREScrollRectNormalizedPosition(float pos = 0f)
        {
            if (direction == REUIDirection.Vertical)
            {
                UnityScrollRect.verticalNormalizedPosition = pos;
            }
            else
            {
                UnityScrollRect.horizontalNormalizedPosition = pos;
            }
        }

        public override void ClearCacheData()
        {
            targetIndex = -1;
        }

        public float GetNormalizedPosition()
        {
            if (direction == REUIDirection.Vertical)
            {
                return UnityScrollRect.verticalNormalizedPosition;
            }
            else
            {
                return UnityScrollRect.horizontalNormalizedPosition;
            }
        }

        public void ForceTryFill()
        {
            TryFullFill();
        }

        protected override void TryFullFill()
        {
            int index = 0;
            while (CheckBorder() && index < totalCount)
            {
                index++;
            }
            MoveAction?.Invoke(localPos);
        }

        protected void TryFullFillNoWait(int beginIndex = 0)
        {
#if UNITY_WEBGL || WECHAT_MINI
            if (gameObject.activeInHierarchy)
                StartCoroutine(TryFullFillWait(beginIndex));
#else
            TryFullFillNoWait(beginIndex);
#endif
        }

        protected IEnumerator TryFullFillWait(int beginIndex = 0)
        {
            int index = beginIndex;
            while (index < totalCount && CheckBorder())
            {
                index++;
                yield return new WaitForSeconds(0.16f);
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
            if (direction == REUIDirection.Vertical)
            {
                if (reverse)
                {
                    var delta = cell.AnchoredPosition.y + ContentTrans.anchoredPosition.y;
                    if (delta > 0 && TryAddUp())
                    {
                        return true;
                    }
                }
                else
                {
                    var delta = cell.AnchoredPosition.y + ContentTrans.anchoredPosition.y;
                    if (delta < 0 && TryAddUp())
                    {
                        return true;
                    }
                }
            }
            else
            {
                if (reverse)
                {
                    var delta = cell.AnchoredPosition.x + ContentTrans.anchoredPosition.x;
                    if (delta < 0 && TryAddUp())
                    {
                        return true;
                    }
                }
                else
                {
                    var delta = cell.AnchoredPosition.x + ContentTrans.anchoredPosition.x;
                    if (delta > 0 && TryAddUp())
                    {
                        return true;
                    }
                }
            }

            cell = activeCells[activeCells.Count - 1];
            if (direction == REUIDirection.Vertical)
            {
                if (reverse)
                {
                    var delta = cell.AnchoredPosition.y + cellSize + ContentTrans.anchoredPosition.y;
                    if (delta < ViewPortTrans.rect.height && TryAddDown())
                    {
                        return true;
                    }
                }
                else
                {
                    var delta = cell.AnchoredPosition.y - cellSize + ContentTrans.anchoredPosition.y;
                    if (delta > -ViewPortTrans.rect.height && TryAddDown())
                    {
                        return true;
                    }
                }
            }
            else
            {
                if (reverse)
                {
                    var delta = cell.AnchoredPosition.x - cellSize + ContentTrans.anchoredPosition.x;
                    if (delta > -ViewPortTrans.rect.width && TryAddDown())
                    {
                        return true;
                    }
                }
                else
                {
                    var delta = cell.AnchoredPosition.x + cellSize + ContentTrans.anchoredPosition.x;
                    if (delta < ViewPortTrans.rect.width && TryAddDown())
                    {
                        return true;
                    }
                }
            }

            if (NeedCull(activeCells[0]))
            {
                Pool(activeCells[0]);
                return true;
            }

            if (NeedCull(activeCells[activeCells.Count - 1]))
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
            CellChangeAction?.Invoke(activeCells[0]);
            cell.gameObject.SetActive(true);
            RefreshAction(cell.dataIndex, cell);
        }

        private int GetStartIndex()
        {
            if (reverse)
            {
                int index = this.targetIndex + allCellCount;
                return index >= totalCount ? totalCount : index;
            }
            else
            {
                allCellCount = allCellCount <= 1 ? 1 : allCellCount;
                int index = this.targetIndex - allCellCount;
                return index <= 0 ? 0 : index;
            }
            return 0;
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
            if (reverse)
            {
                var pos = direction == REUIDirection.Vertical ? new Vector2(0.0f, (downIndex + 1) * cellSize) : new Vector2(-(downIndex + 1) * cellSize, 0.0f);
                cell.CachedRectTransform.anchoredPosition = pos;
            }
            else
            {
                var pos = direction == REUIDirection.Vertical ? new Vector2(0.0f, -(downIndex + 1) * cellSize) : new Vector2((downIndex + 1) * cellSize, 0.0f);
                cell.CachedRectTransform.anchoredPosition = pos;
            }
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
            if (reverse)
            {
                var pos = direction == REUIDirection.Vertical ? new Vector2(0.0f, (topIndex - 1) * cellSize) : new Vector2(-(topIndex - 1) * cellSize, 0.0f);
                cell.CachedRectTransform.anchoredPosition = pos;
            }
            else
            {
                var pos = direction == REUIDirection.Vertical ? new Vector2(0.0f, -(topIndex - 1) * cellSize) : new Vector2((topIndex - 1) * cellSize, 0.0f);
                cell.CachedRectTransform.anchoredPosition = pos;
            }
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
                if (NeedCull(activeCells[0]))
                    
                {
                    Pool(activeCells[0]);
                }

                if (NeedCull(activeCells[activeCells.Count - 1]))
                {
                    Pool(activeCells[activeCells.Count - 1]);
                }

                if (cellPool.Count > 0)
                {
                    return cellPool.Pop();
                }
            }

            var t = Instantiate(cell.CachedRectTransform);
            t.SetParent(ContentTrans);
            t.localScale = cell.transform.localScale;
            t.localRotation = Quaternion.Euler(Vector3.zero);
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
            if (activeCells.Count > 0)
                CellChangeAction?.Invoke(activeCells[0]);
        }

        private bool NeedCull(BaseCell cell)
        {
            if (activeCells.IndexOf(cell) == 0)
            {
                if (direction == REUIDirection.Vertical)
                {
                    if (reverse)
                    {
                        var d1 = cell.AnchoredPosition.y + cellSize + ContentTrans.anchoredPosition.y;
                        if (d1 < -0.01)
                        {
                            return true;
                        }
                    }
                    else
                    {
                        var d1 = cell.AnchoredPosition.y - cellSize + ContentTrans.anchoredPosition.y;
                        if (d1 > 0.01)
                        {
                            return true;
                        }
                    }
                }
                else
                {
                    if (reverse)
                    {
                        var d1 = cell.AnchoredPosition.x - cellSize + ContentTrans.anchoredPosition.x;
                        if (d1 > 0.01)
                        {
                            return true;
                        }
                    }
                    else
                    {
                        var d1 = cell.AnchoredPosition.x + cellSize + ContentTrans.anchoredPosition.x;
                        if (d1 < -0.01)
                        {
                            return true;
                        }
                    }
                }
            }

            if (direction == REUIDirection.Vertical)
            {
                if (reverse)
                {
                    var d2 = cell.AnchoredPosition.y + ContentTrans.anchoredPosition.y;
                    var d3 = ViewPortTrans.rect.height;
                    if (d2 > d3 + 0.01)
                    {
                        return true;
                    }
                }
                else
                {
                    var d2 = cell.AnchoredPosition.y + ContentTrans.anchoredPosition.y;
                    var d3 = -ViewPortTrans.rect.height;
                    if (d2 < d3 - 0.01)
                    {
                        return true;
                    }
                }
            }
            else
            {
                if (reverse)
                {
                    var d2 = cell.AnchoredPosition.x + ContentTrans.anchoredPosition.x;
                    var d3 = -ViewPortTrans.rect.width;
                    if (d2 < d3 - 0.01)
                    {
                        return true;
                    }
                }
                else
                {
                    var d2 = cell.AnchoredPosition.x + ContentTrans.anchoredPosition.x;
                    var d3 = ViewPortTrans.rect.width;
                    if (d2 > d3 + 0.01)
                    {
                        return true;
                    }
                }
            }

            if (cell.dataIndex >= totalCount)
            {
                return true;
            }

            return false;
        }

        public override void MoveToIndex(int index, float offset = 0f)
        {
            if (index >= totalCount)
            {
                return;
            }

            var moveDistance = cellSize * index;
            moveDistance = moveDistance >= 0 ? moveDistance : 0;
            if (direction == REUIDirection.Vertical)
            {
                var moveHeight = Mathf.Min(moveDistance, ContentTrans.rect.height - ViewPortTrans.rect.height);
                if (reverse)
                {
                    ContentTrans.anchoredPosition = new Vector2(ContentTrans.anchoredPosition.x, -moveHeight - offset);
                }
                else
                {
                    ContentTrans.anchoredPosition = new Vector2(ContentTrans.anchoredPosition.x, moveHeight + offset);
                }
            }
            else
            {
                var moveWidth = Mathf.Min(moveDistance, ContentTrans.rect.width - ViewPortTrans.rect.width);
                if (reverse)
                {
                    ContentTrans.anchoredPosition = new Vector2(moveWidth + offset, ContentTrans.anchoredPosition.y);
                }
                else
                {
                    ContentTrans.anchoredPosition = new Vector2(-moveWidth - offset, ContentTrans.anchoredPosition.y);
                }
            }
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