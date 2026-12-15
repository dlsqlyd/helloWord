using System;
using System.Collections.Generic;
using UnityEngine;

namespace SP.Framework
{
    public class REScrollRectMultCell : REScrollRectBase
    {
        public BaseCell[] cells;
        public float spacing;
        public float padding;
        public int preLineCount = 4;
        public REUIDirection direction;

        private List<BaseCell> activeCells = new List<BaseCell>();
        private Dictionary<int, Stack<BaseCell>> cellPool = new Dictionary<int, Stack<BaseCell>>();

        private float lineSize;
        private float cellSize;
        private int instantiateCount = 0;
        private int topFillCount;
        private int bottomFillCount;

        private Func<int, int> GetCellIndex;

        private void Awake()
        {
            lineSize = direction == REUIDirection.Vertical ? cells[0].Height + spacing : cells[0].Width + spacing;
            cellSize = direction == REUIDirection.Vertical ? cells[0].Width + padding : cells[0].Height + padding;
            int i = 0;
            foreach (var cell in cells)
            {
                if (cell.gameObject.activeSelf)
                {
                    cell.gameObject.SetActive(false);
                }
                cellPool.Add(i, new Stack<BaseCell>());
                i++;
            }
        }

        private int GetTotalLines(int totalCount)
        {
            if (totalCount % preLineCount == 0)
            {
                return totalCount / preLineCount;
            }
            return totalCount / preLineCount + 1;
        }

        public void SetGetCellIndexFunc(Func<int, int> getCellIndex)
        {
            GetCellIndex = getCellIndex;
        }

        public override void RefillCells(int totalCount, int targetIndex = 0, float offset = 0f)
        {
            bottomFillCount = 0;
            topFillCount = 0;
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
                ContentTrans.sizeDelta = new Vector2(ContentTrans.sizeDelta.x, lineSize * GetTotalLines(totalCount) - spacing);
            }
            else
            {
                ContentTrans.sizeDelta = new Vector2(lineSize * GetTotalLines(totalCount) - spacing, ContentTrans.sizeDelta.y);
            }
            TryFullFill();
            TryFullFill();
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
                    if (bottomFillCount > 0)
                    {
                        bottomFillCount--;
                    }
                    else
                    {
                        if (totalCount <= preLineCount)
                        {
                            topFillCount--;
                        }
                        else
                        {
                            bottomFillCount = preLineCount - 1;
                        }
                    }
                }
            }

            if (direction == REUIDirection.Vertical)
            {
                ContentTrans.sizeDelta = new Vector2(ContentTrans.sizeDelta.x, lineSize * GetTotalLines(totalCount) - spacing);
            }
            else
            {
                ContentTrans.sizeDelta = new Vector2(lineSize * totalCount - spacing, ContentTrans.sizeDelta.y);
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

        public override void RefreshAll()
        {
            int count = activeCells.Count;
            for (int i = 0; i < count; i++)
            {
                var cell = activeCells[i];
                RefreshAction(cell.dataIndex, cell);
            }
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
            int i = 0;
            while (CheckBorder() && i < totalCount)
            {
                i++;
            }
        }

        private bool CheckBorder()
        {
            if (activeCells.Count == 0)
            {
                TryStartAdd();
                return false;
            }

            var cell = activeCells[0];
            var delta = direction == REUIDirection.Vertical ?
                cell.AnchoredPosition.y + ContentTrans.anchoredPosition.y :
                cell.AnchoredPosition.x + ContentTrans.anchoredPosition.x;
            if (delta < 0 && TryAddUp())
            {
                return true;
            }

            if (topFillCount < preLineCount && TryAddUp())
            {
                return true;
            }

            cell = activeCells[activeCells.Count - 1];
            delta = direction == REUIDirection.Vertical ?
                cell.AnchoredPosition.y - lineSize + ContentTrans.anchoredPosition.y :
                cell.AnchoredPosition.x - lineSize + ContentTrans.anchoredPosition.x;
            if (delta > -ViewPortTrans.sizeDelta.y && TryAddDown())
            {
                return true;
            }

            if (bottomFillCount < preLineCount && TryAddDown())
            {
                return true;
            }

            if (activeCells.Count <= preLineCount)
            {
                return false;
            }

            if (NeedCull(activeCells[0]))
            {
                Pool(activeCells[0]);
                if (topFillCount == 0)
                {
                    topFillCount = preLineCount;
                }
                else
                {
                    topFillCount--;
                    if (topFillCount == 0)
                    {
                        topFillCount = preLineCount;
                    }
                }
                return true;
            }

            if (NeedCull(activeCells[activeCells.Count - 1]))
            {
                Pool(activeCells[activeCells.Count - 1]);
                if (bottomFillCount == 0)
                {
                    bottomFillCount = preLineCount;
                }
                else
                {
                    bottomFillCount--;
                    if (bottomFillCount == 0)
                    {
                        bottomFillCount = preLineCount;
                    }
                }
                return true;
            }

            return false;
        }

        private void TryStartAdd()
        {
            if (totalCount == 0)
            {
                return;
            }
            var cell = GetCell(0);
            topFillCount = 1;
            cell.CachedRectTransform.anchoredPosition = Vector2.zero;
            activeCells.Add(cell);
            cell.gameObject.SetActive(true);
            RefreshAction(cell.dataIndex, cell);
        }

        private bool TryAddUp()
        {
            var topIndex = activeCells[0].dataIndex;
            if (topIndex == 0 && (topFillCount == preLineCount || activeCells.Count == totalCount))
            {
                return false;
            }

            BaseCell cell;
            if (topFillCount == preLineCount)
            {
                topFillCount = 0;
                cell = GetCell(topIndex - preLineCount);
            }
            else
            {
                cell = GetCell(topIndex + topFillCount);
            }

            var x = direction == REUIDirection.Vertical ? topFillCount * cellSize : -GetLineIndex(cell.dataIndex) * lineSize;
            var y = direction == REUIDirection.Vertical ? -GetLineIndex(cell.dataIndex) * lineSize : topFillCount * cellSize;
            cell.CachedRectTransform.anchoredPosition = new Vector2(x, y);
            cell.gameObject.SetActive(true);
            topFillCount++;

            if (preLineCount == 1)
            {
                activeCells.Insert(0, cell);
                RefreshAction(cell.dataIndex, cell);
                return true;
            }

            if (topFillCount == activeCells.Count)
            {
                activeCells.Add(cell);
            }
            else
            {
                activeCells.Insert(topFillCount - 1, cell);
            }

            RefreshAction(cell.dataIndex, cell);
            return true;
        }

        private bool TryAddDown()
        {
            var downIndex = activeCells[activeCells.Count - 1].dataIndex;
            if (downIndex == totalCount - 1)
            {
                return false;
            }

            if (bottomFillCount == preLineCount)
            {
                bottomFillCount = 0;
            }

            var cell = GetCell(downIndex + 1);
            var x = direction == REUIDirection.Vertical ? bottomFillCount * cellSize : -GetLineIndex(cell.dataIndex) * lineSize;
            var y = direction == REUIDirection.Vertical ? -GetLineIndex(cell.dataIndex) * lineSize : bottomFillCount * cellSize;
            cell.CachedRectTransform.anchoredPosition = new Vector2(x, y);
            activeCells.Add(cell);
            cell.gameObject.SetActive(true);
            bottomFillCount++;
            RefreshAction(cell.dataIndex, cell);
            return true;
        }

        private int GetLineIndex(int index)
        {
            var calIndex = index + 1;
            if (calIndex % preLineCount == 0)
            {
                return calIndex / preLineCount - 1;
            }
            return calIndex / preLineCount;
        }

        private BaseCell GetCell(int dataIndex)
        {
            var index = GetCellIndex(dataIndex);
            if (cellPool[index].Count > 0)
            {
                var cell = cellPool[index].Pop();
                cell.dataIndex = dataIndex;
                return cell;
            }
            else
            {
                var t = Instantiate(cells[index].CachedRectTransform);
                t.SetParent(ContentTrans);
                t.localScale = cells[index].transform.localScale;
                t.anchoredPosition3D = Vector3.zero;
                instantiateCount++;
                var newCell = t.GetComponent<BaseCell>();
                newCell.scrollRectBase = this;
                newCell.SetParentUI(baseUI);
                OnInstantiateCell?.Invoke(newCell);
                newCell.dataIndex = dataIndex;
                return newCell;
            }
        }

        private void Pool(BaseCell cell)
        {
            activeCells.Remove(cell);
            Destroy(cell.gameObject);

            // var index = GetCellIndex(cell.dataIndex);
            // cell.CachedRectTransform.localScale = Vector3.one;
            // cell.CachedRectTransform.anchoredPosition3D = Vector3.zero;
            // cellPool[index].Push(cell);
        }

        private bool NeedCull(BaseCell cell)
        {
            if (activeCells.IndexOf(cell) == 0)
            {
                var d1 = direction == REUIDirection.Vertical ?
                    cell.AnchoredPosition.y - lineSize + ContentTrans.anchoredPosition.y :
                    cell.AnchoredPosition.x - lineSize + ContentTrans.anchoredPosition.x;
                if (d1 > 0.01)
                {
                    return true;
                }
            }

            var d2 = direction == REUIDirection.Vertical ?
                cell.AnchoredPosition.y + ContentTrans.anchoredPosition.y :
                cell.AnchoredPosition.x + ContentTrans.anchoredPosition.x;
            var d3 = direction == REUIDirection.Vertical ?
                -ViewPortTrans.sizeDelta.y : -ViewPortTrans.sizeDelta.x;
            if (d2 < d3 - 0.01)
            {
                return true;
            }

            if (cell.dataIndex >= totalCount)
            {
                return true;
            }

            return false;
        }
    }
}