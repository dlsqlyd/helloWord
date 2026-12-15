using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SP.Framework
{
    public class REScrollRectGrid : REScrollRectBase
    {
        public BaseCell cell;
        public float spacing;
        public float padding;
        public float topPadding;
        public float bottomPadding;
        public int preLineCount = 4;
        public REUIDirection direction;
        public bool enableFastScrollbarJump;
        public bool centerSingleRow;


        private Stack<BaseCell> cellPool = new Stack<BaseCell>();
        private List<BaseCell> activeCells = new List<BaseCell>();

        private float lineSize;
        private float cellSize;
        private int instantiateCount = 0;
        private int topFillCount;
        private int bottomFillCount;

        private void Awake()
        {
            lineSize = direction == REUIDirection.Vertical ? cell.Height + spacing : cell.Width + spacing;
            cellSize = direction == REUIDirection.Vertical ? cell.Width + padding : cell.Height + padding;
            if (cell.gameObject.activeSelf)
            {
                cell.gameObject.SetActive(false);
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

        public override void RefillCells(int totalCount, int targetIndex = 0, float offset = 0f)
        {
            bottomFillCount = 0;
            topFillCount = 0;
            if (activeCells.Count != 0)
            {
                while (activeCells.Count != 0)
                {
                    Pool(activeCells[0]);
                }
                UnityScrollRect.StopMovement();
            }
            //不一样的大小才刷新位置
            if (this.totalCount != totalCount)
                ContentTrans.anchoredPosition = Vector2.zero;
            this.totalCount = totalCount;
            if (direction == REUIDirection.Vertical)
            {
                ContentTrans.sizeDelta = new Vector2(ContentTrans.rect.width, lineSize * GetTotalLines(totalCount) - spacing + Math.Abs(topPadding) + bottomPadding);
            }
            else
            {
                ContentTrans.sizeDelta = new Vector2(lineSize * GetTotalLines(totalCount) - spacing, ContentTrans.rect.height);
            }

            TryFullFill();
            TryFullFill();
            if (targetIndex == -1)
                return;
            if (targetIndex > 0)
                MoveToIndex(targetIndex);
            else
                ContentTrans.anchoredPosition = Vector2.one;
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
                SyncFillCounts();
            }

            if (direction == REUIDirection.Vertical)
            {
                ContentTrans.sizeDelta = new Vector2(ContentTrans.rect.width, lineSize * GetTotalLines(totalCount) - spacing + Math.Abs(topPadding) + bottomPadding);
            }
            else
            {
                ContentTrans.sizeDelta = new Vector2(lineSize * totalCount - spacing, ContentTrans.rect.height);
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
                cell.name = $"cell{cell.dataIndex}";
                cell.transform.SetAsLastSibling();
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
            bottomFillCount = 0;
            topFillCount = 0;
        }

        protected override void TryFullFill()
        {
            if (enableFastScrollbarJump && TryRelocateVisibleRange())
            {
                return;
            }

#if UNITY_WEBGL || WECHAT_MINI
            //if (gameObject.activeInHierarchy)
            //    StartCoroutine(_TryFullFillWait(0));
            //else
            _TryFullFillNoWait(0);
#else
            _TryFullFillNoWait(0);
#endif
        }

        /// <summary>
        /// Scrollbar dragging can move the content across thousands of cells in one frame.
        /// Rebind the visible range directly instead of visiting every skipped cell.
        /// </summary>
        private bool TryRelocateVisibleRange()
        {
            if (activeCells.Count == 0 || totalCount == 0 || lineSize <= 0)
            {
                return false;
            }

            var viewportSize = direction == REUIDirection.Vertical ? ViewPortTrans.rect.height : ViewPortTrans.rect.width;
            var contentSize = direction == REUIDirection.Vertical ? ContentTrans.rect.height : ContentTrans.rect.width;
            var scrollPosition = direction == REUIDirection.Vertical ? ContentTrans.anchoredPosition.y : -ContentTrans.anchoredPosition.x;

            scrollPosition = Mathf.Clamp(scrollPosition, 0, Mathf.Max(0, contentSize - viewportSize));

            var totalLines = GetTotalLines(totalCount);
            var firstVisibleLine = Mathf.Clamp(Mathf.FloorToInt(scrollPosition / lineSize), 0, totalLines - 1);
            var lastVisibleLine = Mathf.Clamp(Mathf.CeilToInt((scrollPosition + viewportSize) / lineSize), firstVisibleLine + 1, totalLines);

            var activeFirstLine = GetLineIndex(activeCells[0].dataIndex);
            var activeLastLine = GetLineIndex(activeCells[activeCells.Count - 1].dataIndex);
            if (firstVisibleLine <= activeLastLine && lastVisibleLine > activeFirstLine)
            {
                return false;
            }

            var firstLine = Mathf.Max(0, firstVisibleLine - 1);
            var lastLine = Mathf.Min(totalLines, lastVisibleLine + 1);
            RelocateCells(firstLine * preLineCount, Mathf.Min(totalCount, lastLine * preLineCount));
            return true;
        }

        private void RelocateCells(int startIndex, int endIndex)
        {
            var requiredCount = endIndex - startIndex;
            while (activeCells.Count > requiredCount)
            {
                Pool(activeCells[activeCells.Count - 1]);
            }

            while (activeCells.Count < requiredCount)
            {
                var newCell = GetCell();
                activeCells.Add(newCell);
                newCell.gameObject.SetActive(true);
            }

            for (int i = 0; i < requiredCount; i++)
            {
                var dataIndex = startIndex + i;
                var activeCell = activeCells[i];

                activeCell.dataIndex = dataIndex;
                activeCell.CachedRectTransform.anchoredPosition = GetCellPosition(dataIndex);
                activeCell.name = $"cell{dataIndex}";
                RefreshAction(dataIndex, activeCell);
            }

            SyncFillCounts();
        }


        protected void _TryFullFillNoWait(int beginIndex = 0)
        {
            int i = beginIndex;
            while (i < totalCount && CheckBorder())
            {
                i++;
            }
        }

        protected IEnumerator _TryFullFillWait(int beginIndex = 0)
        {
            int i = beginIndex;
            while (i < totalCount && CheckBorder())
            {
                i++;
                yield return new WaitForSeconds(0.1f);
            }
        }

        private bool CheckBorder()
        {
            if (activeCells.Count == 0)
            {
                TryStartAdd();
                return false;
            }
            SyncFillCounts();
            float contentSize = direction == REUIDirection.Vertical ? ContentTrans.rect.height : ContentTrans.rect.width;
            float viewportSize = direction == REUIDirection.Vertical ? ViewPortTrans.rect.height : ViewPortTrans.rect.width;
            if (activeCells.Count == totalCount && contentSize <= viewportSize) return false;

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
            if (delta > -ViewPortTrans.rect.height && TryAddDown())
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
                CullLineUp();
                return true;
            }
            if (NeedCull(activeCells[activeCells.Count - 1]))
            {
                CullLineDown(activeCells.Count - 1);
                return true;
            }

            return false;
        }

        private void SyncFillCounts()
        {
            int count = activeCells.Count;
            if (count == 0)
            {
                topFillCount = bottomFillCount = 0;
                return;
            }

            int topLine = GetLineIndex(activeCells[0].dataIndex);
            int bottomLine = GetLineIndex(activeCells[count - 1].dataIndex);
            topFillCount = bottomFillCount = 0;
            while (topFillCount < count && topFillCount < preLineCount && GetLineIndex(activeCells[topFillCount].dataIndex) == topLine) topFillCount++;
            while (bottomFillCount < count && bottomFillCount < preLineCount && GetLineIndex(activeCells[count - bottomFillCount - 1].dataIndex) == bottomLine) bottomFillCount++;
            if (topFillCount == Mathf.Min(preLineCount, totalCount - topLine * preLineCount)) topFillCount = preLineCount;
        }

        private void TryStartAdd()
        {
            if (totalCount == 0)
            {
                return;
            }
            var cell = GetCell();
            cell.dataIndex = 0;
            topFillCount = 1;
            cell.CachedRectTransform.anchoredPosition = GetCellPosition(0);
            activeCells.Add(cell);
            cell.gameObject.SetActive(true);
            cell.name = $"cell{cell.dataIndex}";
            RefreshAction(cell.dataIndex, cell);
        }

        private bool TryAddUp()
        {
            var topIndex = activeCells[0].dataIndex;
            int dataIndex = topFillCount == preLineCount ? topIndex - preLineCount : topIndex + topFillCount;
            if ((uint)dataIndex >= (uint)totalCount) return false;

            var cell = GetCell();
            if (topFillCount == preLineCount)
            {
                topFillCount = 0;
            }
            cell.dataIndex = dataIndex;

            cell.CachedRectTransform.anchoredPosition = GetCellPosition(cell.dataIndex);
            cell.gameObject.SetActive(true);
            topFillCount++;

            if (topFillCount == activeCells.Count)
            {
                activeCells.Add(cell);
            }
            else
            {
                activeCells.Insert(topFillCount - 1, cell);
            }
            cell.name = $"cell{cell.dataIndex}";
            RefreshAction(cell.dataIndex, cell);
            return true;
        }

        private bool TryAddDown()
        {
            int dataIndex = activeCells[activeCells.Count - 1].dataIndex + 1;
            if ((uint)dataIndex >= (uint)totalCount) return false;

            if (bottomFillCount == preLineCount)
            {
                bottomFillCount = 0;
            }

            var cell = GetCell();
            cell.dataIndex = dataIndex;
            cell.CachedRectTransform.anchoredPosition = GetCellPosition(cell.dataIndex);
            activeCells.Add(cell);
            cell.gameObject.SetActive(true);
            bottomFillCount++;
            cell.name = $"cell{cell.dataIndex}";
            RefreshAction(cell.dataIndex, cell);
            return true;
        }

        private int GetLineIndex(int index)
        {
            int calIndex = index + 1;
            if (calIndex % preLineCount == 0)
            {
                return calIndex / preLineCount - 1;
            }
            return calIndex / preLineCount;
        }

        private Vector2 GetCellPosition(int index)
        {
            int lineIndex = GetLineIndex(index);
            int crossIndex = index % preLineCount;
            if (direction != REUIDirection.Vertical)
            {
                return new Vector2(-lineIndex * lineSize, crossIndex * cellSize + topPadding);
            }

            float offsetX = 0;
            if (centerSingleRow && totalCount > 1 && totalCount <= preLineCount)
            {
                float rowWidth = totalCount * cell.Width + (totalCount - 1) * padding;
                offsetX = Mathf.Max(0, (ViewPortTrans.rect.width - rowWidth) * 0.5f);
            }
            return new Vector2(offsetX + crossIndex * cellSize, -lineIndex * lineSize + topPadding);
        }

        private BaseCell GetCell()
        {
            if (cellPool.Count > 0)
            {
                return cellPool.Pop();
            }
            else
            {
                var t = Instantiate(cell.CachedRectTransform);
                t.SetParent(ContentTrans);
                t.localScale = cell.transform.localScale;
                t.localRotation = Quaternion.Euler(Vector3.zero);
                t.anchoredPosition3D = Vector3.zero;
                instantiateCount++;
                var newCell = t.GetComponent<BaseCell>();
                newCell.scrollRectBase = this;
                newCell.SetParentUI(baseUI);
                OnInstantiateCell?.Invoke(newCell);
                return newCell;
            }
        }

        private void Pool(BaseCell cell)
        {
            activeCells.Remove(cell);
            cell.gameObject.SetActive(false);
            cell.name = "cache_cell";
            cellPool.Push(cell);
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
                -ViewPortTrans.rect.height : -ViewPortTrans.rect.width;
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

        private void CullLineUp()
        {
            for (int i = topFillCount - 1; i >= 0; i--)
            {
                Pool(activeCells[i]);
                topFillCount--;
                if (topFillCount == 0)
                {
                    topFillCount = preLineCount;
                    return;
                }
            }

        }

        private void CullLineDown(int lastIndex)
        {
            for (int i = lastIndex; i >= 0; i--)
            {
                Pool(activeCells[i]);
                bottomFillCount--;
                if (bottomFillCount == 0)
                {
                    bottomFillCount = preLineCount;
                    return;
                }
            }
        }

        public override void MoveToIndex(int index, float offset = 0)
        {
            if (index >= totalCount)
            {
                return;
            }
            float line = index / preLineCount;
            line = line >= 0 ? line : 0;

            if (direction == REUIDirection.Vertical)
            {
                float moveHeight = Mathf.Min(lineSize * line, Math.Max(0, ContentTrans.rect.height - ViewPortTrans.rect.height));
                ContentTrans.anchoredPosition = new Vector2(ContentTrans.anchoredPosition.x, moveHeight);
            }
            else
            {
                float moveWidth = Mathf.Min(lineSize * line, Math.Max(0, ContentTrans.rect.width - ViewPortTrans.rect.width));
                ContentTrans.anchoredPosition = new Vector2(-moveWidth, ContentTrans.anchoredPosition.y);
            }
        }
    }
}
