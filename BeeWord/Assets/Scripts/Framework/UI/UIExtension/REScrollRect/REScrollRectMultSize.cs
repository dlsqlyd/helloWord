using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SP.Framework
{
    public class REScrollRectMultSize : REScrollRectBase
    {
        public BaseCell cell;
        public float spacing;
        public REUIDirection direction;
        public bool reverse = false;

        private Stack<BaseCell> cellPool = new Stack<BaseCell>();
        private List<BaseCell> activeCells = new List<BaseCell>();

        private int instantiateCount = 0;

        private void Awake()
        {
            if (cell.gameObject.activeSelf)
            {
                cell.gameObject.SetActive(false);
            }
        }

        public override void RefillCells(int totalCount, int targetIndex = 0, float offset = 0f)
        {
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
            ContentTrans.sizeDelta = direction == REUIDirection.Vertical ?
                new Vector2(ContentTrans.sizeDelta.x, 0) : new Vector2(0, ContentTrans.sizeDelta.y);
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
                }
            }
        }

        public override void RefreshAll()
        {
            int count = activeCells.Count;
            for (int i = 0; i < count; i++)
            {
                var cell = activeCells[i];
                var lastSize = direction == REUIDirection.Vertical ? cell.Height + spacing : cell.Width + spacing;
                RefreshAction(cell.dataIndex, cell);
                var size = direction == REUIDirection.Vertical ? cell.Height + spacing : cell.Width + spacing;
                for (int j = i + 1; j < count; j++)
                {
                    if (direction == REUIDirection.Vertical)
                    {
                        activeCells[j].AnchoredPosition = new Vector2(activeCells[j].AnchoredPosition.x, activeCells[j].AnchoredPosition.y - size);
                    }
                    else
                    {
                        activeCells[j].AnchoredPosition = new Vector2(activeCells[j].AnchoredPosition.x - size, activeCells[j].AnchoredPosition.y);
                    }
                }

                if (direction == REUIDirection.Vertical)
                {
                    ContentTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, ContentTrans.sizeDelta.y + size);
                }
                else
                {
                    ContentTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, ContentTrans.sizeDelta.x + size);
                }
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
            ContentTrans.sizeDelta = direction == REUIDirection.Vertical ?
                new Vector2(ContentTrans.sizeDelta.x, 0) : new Vector2(0, ContentTrans.sizeDelta.y);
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
                    var delta = cell.AnchoredPosition.y + cell.Height + spacing + ContentTrans.anchoredPosition.y;
                    if (delta < ViewPortTrans.sizeDelta.y && TryAddDown())
                    {
                        return true;
                    }
                }
                else
                {
                    var delta = cell.AnchoredPosition.y - cell.Height - spacing + ContentTrans.anchoredPosition.y;
                    if (delta > -ViewPortTrans.sizeDelta.y && TryAddDown())
                    {
                        return true;
                    }
                }
            }
            else
            {
                if (reverse)
                {
                    var delta = cell.AnchoredPosition.x - cell.Width - spacing + ContentTrans.anchoredPosition.x;
                    if (delta > -ViewPortTrans.sizeDelta.x && TryAddDown())
                    {
                        return true;
                    }
                }
                else
                {
                    var delta = cell.AnchoredPosition.x + cell.Width + spacing + ContentTrans.anchoredPosition.x;
                    if (delta < ViewPortTrans.sizeDelta.x && TryAddDown())
                    {
                        return true;
                    }
                }
            }

            if (activeCells.Count <= 1)
            {
                return false;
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

            return false;
        }

        private void TryStartAdd()
        {
            if (totalCount == 0)
            {
                return;
            }
            var cell = GetCell();
            cell.dataIndex = 0;
            cell.CachedRectTransform.anchoredPosition = Vector2.zero;
            activeCells.Add(cell);
            cell.gameObject.SetActive(true);
            RefreshAction(cell.dataIndex, cell);

            if (direction == REUIDirection.Vertical)
            {
                ContentTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, ContentTrans.sizeDelta.y + cell.Height + spacing);
            }
            else
            {
                ContentTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, ContentTrans.sizeDelta.x + cell.Width + spacing);
            }
        }

        private bool TryAddDown()
        {
            var downCell = activeCells[activeCells.Count - 1];
            var downIndex = downCell.dataIndex;
            if (downIndex + 1 == totalCount)
            {
                return false;
            }

            var cell = GetCell();
            cell.dataIndex = downIndex + 1;
            activeCells.Add(cell);
            cell.gameObject.SetActive(true);
            RefreshAction(cell.dataIndex, cell);
            Vector2 pos;
            if (direction == REUIDirection.Vertical)
            {
                var d1 = downCell.AnchoredPosition.y;
                var d2 = downCell.Height + spacing;
                var d3 = cell.Height + spacing;
                if (reverse)
                {
                    pos = new Vector2(0.0f, d1 + d2);
                    cell.CachedRectTransform.anchoredPosition = pos;
                    if (ContentTrans.sizeDelta.y <= cell.AnchoredPosition.y + d3 * 0.5f)
                    {
                        ContentTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, ContentTrans.sizeDelta.y + d3);
                    }
                }
                else
                {
                    pos = new Vector2(0.0f, d1 - d2);
                    cell.CachedRectTransform.anchoredPosition = pos;
                    if (ContentTrans.sizeDelta.y <= -cell.AnchoredPosition.y + d3 * 0.5f)
                    {
                        ContentTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, ContentTrans.sizeDelta.y + d3);
                    }
                }

            }
            else
            {
                var d1 = downCell.AnchoredPosition.x;
                var d2 = downCell.Width + spacing;
                var d3 = cell.Width + spacing;
                if (reverse)
                {
                    pos = new Vector2(d1 - d2, 0.0f);
                    cell.CachedRectTransform.anchoredPosition = pos;
                    if (ContentTrans.sizeDelta.x <= -cell.AnchoredPosition.x + d3 * 0.5f)
                    {
                        ContentTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, ContentTrans.sizeDelta.x + d3);
                    }
                }
                else
                {
                    pos = new Vector2(d1 + d2, 0.0f);
                    cell.CachedRectTransform.anchoredPosition = pos;
                    if (ContentTrans.sizeDelta.x <= cell.AnchoredPosition.x + d3 * 0.5f)
                    {
                        ContentTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, ContentTrans.sizeDelta.x + d3);
                    }
                }
            }

            return true;
        }

        private bool TryAddUp()
        {
            var topCell = activeCells[0];
            var topIndex = topCell.dataIndex;
            if (topIndex == 0)
            {
                return false;
            }

            var cell = GetCell();
            cell.dataIndex = topIndex - 1;
            activeCells.Insert(0, cell);
            cell.gameObject.SetActive(true);
            RefreshAction(cell.dataIndex, cell);

            var d1 = direction == REUIDirection.Vertical ?
            cell.Height + spacing :
            cell.Width + spacing;

            if (reverse)
            {
                var pos = direction == REUIDirection.Vertical ?
                    new Vector2(0.0f, topCell.AnchoredPosition.y - d1) :
                    new Vector2(topCell.AnchoredPosition.x + d1, 0.0f);
                cell.CachedRectTransform.anchoredPosition = pos;
            }
            else
            {
                var pos = direction == REUIDirection.Vertical ?
                    new Vector2(0.0f, topCell.AnchoredPosition.y + d1) :
                    new Vector2(topCell.AnchoredPosition.x - d1, 0.0f);
                cell.CachedRectTransform.anchoredPosition = pos;
            }

            return true;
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
            cellPool.Push(cell);
        }

        private bool NeedCull(BaseCell cell)
        {
            if (activeCells.IndexOf(cell) == 0)
            {
                if (direction == REUIDirection.Vertical)
                {
                    if (reverse)
                    {
                        var d1 = cell.AnchoredPosition.y + cell.Height + spacing + ContentTrans.anchoredPosition.y;
                        if (d1 < -0.01)
                        {
                            return true;
                        }
                    }
                    else
                    {
                        var d1 = cell.AnchoredPosition.y - cell.Height - spacing + ContentTrans.anchoredPosition.y;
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
                        var d1 = cell.AnchoredPosition.x - cell.Width - spacing + ContentTrans.anchoredPosition.x;
                        if (d1 > 0.01)
                        {
                            return true;
                        }
                    }
                    else
                    {
                        var d1 = cell.AnchoredPosition.x + cell.Width + spacing + ContentTrans.anchoredPosition.x;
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
                    var d3 = ViewPortTrans.sizeDelta.y;
                    if (d2 > d3 + 0.01)
                    {
                        return true;
                    }
                }
                else
                {
                    var d2 = cell.AnchoredPosition.y + ContentTrans.anchoredPosition.y;
                    var d3 = -ViewPortTrans.sizeDelta.y;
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
                    var d3 = -ViewPortTrans.sizeDelta.x;
                    if (d2 < d3 - 0.01)
                    {
                        return true;
                    }
                }
                else
                {
                    var d2 = cell.AnchoredPosition.x + ContentTrans.anchoredPosition.x;
                    var d3 = ViewPortTrans.sizeDelta.x;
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
    }
}