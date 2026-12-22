#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using System.Collections.Generic;

public class LoopSingle : LoopBase
{
    // 记录每一个grid的长度或者高度
    protected List<Vector2> outwards;
    // outwards总长度或总高度
    protected Vector2 sumOutwards;

    protected override void RefillTotal(int startIdx)
    {
        direction = direction;
        InitSize();
        InitOutward();
        InitDirection();
        InitVerticalHorizontalType();
        InitTemplatePivotAnchor();
        InitContentSize();
        InitContentPos(startIdx);
        SetFirstAndLastIdx();
        Arrange();
    }
    protected void InitOutward()
    {
        sumOutwards = Vector2.zero;
        outwards = new List<Vector2>();
        Vector2 sizeTemp = gridSize;

        for (int i = 0; i < totalCount; i++)
        {
            if (size != null)
            {
                sizeTemp = size.Invoke(i);
            }
            outwards.Add(sizeTemp);
            sumOutwards += sizeTemp;
        }
    }
    protected override void InitContentSize()
    {
        if (direction == Direction.Horizontal)
            m_contentSize = sumOutwards.x + m_spacing * (totalCount - 1) + m_padding;
        else
            m_contentSize = sumOutwards.y + m_spacing * (totalCount - 1) + m_padding;
        if (direction == Direction.Horizontal)
        {
            content.anchorMin = content.anchorMax = content.pivot = new Vector2(0f, 0.5f);
            content.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, m_contentSize);
            content.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, viewSize.y);
            contentSize = new Vector2(m_contentSize, viewSize.y);
        }
        else
        {
            content.anchorMin = new Vector2(0, 1);
            content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1f);
            content.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, viewSize.x);
            content.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, m_contentSize);
            contentSize = new Vector2(viewSize.x, m_contentSize);
        }
    }
    protected override void InitContentPos(int startIdx)
    {
        if (direction == Direction.Horizontal)
        {
            if (startIdx == -1)
                content.anchoredPosition = new Vector2(0, 0);
            else if (startIdx == -2)
                content.anchoredPosition = new Vector2(-(contentSize.x - viewSize.x), 0);
            else if (startIdx >= 0)
            {
                float sum = 0;
                for (int i = 0; i < startIdx; i++)
                {
                    if (direction == Direction.Horizontal)
                        sum += outwards[i].x + m_spacing;
                    else
                        sum += outwards[i].y + m_spacing;
                }
                content.anchoredPosition = new Vector2(Mathf.Clamp(-sum - padding.left, -(contentSize.x - viewSize.x), 0), 0);
            }
        }
        else
        {
            if (startIdx == -1)
                content.anchoredPosition = new Vector2(0, 0);
            else if (startIdx == -2)
                content.anchoredPosition = new Vector2(0, contentSize.y - viewSize.y);
            else if (startIdx >= 0)
            {
                float sum = 0;
                for (int i = 0; i < startIdx; i++)
                {
                    if (direction == Direction.Horizontal)
                        sum += outwards[i].x + m_spacing;
                    else
                        sum += outwards[i].y + m_spacing;
                }
                content.anchoredPosition = new Vector2(0, Mathf.Clamp(sum + padding.top, 0, contentSize.y - viewSize.y));
            }
        }
    }
    protected override void SetFirstAndLastIdx()
    {
        var value = m_ratio * (m_contentSize - m_viewSize) - m_padding;
        value = value < 0 ? 0 : value;
        int firstIdxTemp = 0;
        int lastIdxTemp = totalCount - 1;
        float sum = 0;
        bool firstIdxTempAlready = false;
        for (int i = 0; i < outwards.Count; i++)
        {
            if (direction == Direction.Horizontal)
                sum += outwards[i].x + m_spacing;
            else
                sum += outwards[i].y + m_spacing;
            if (!firstIdxTempAlready && sum >= value)
            {
                firstIdxTemp = i;
                firstIdxTempAlready = true;
            }
            else if (firstIdxTempAlready && sum >= value + m_viewSize)
            {
                lastIdxTemp = i;
                break;
            }
        }

        firstIdx = firstIdxTemp < 0 ? 0 : firstIdxTemp;
        lastIdx = lastIdxTemp > totalCount - 1 ? totalCount - 1 : lastIdxTemp;
    }
    protected override void Arrange() //排列grid的位置
    {
        if (grids != null && Application.isEditor)
        {
            foreach (var item in grids)
            {
                item.gameObject.SetActive(false);
            }
        }

        float sum = 0;
        for (int i = 0; i < firstIdx; i++)
        {
            if (direction == Direction.Horizontal)
                sum += outwards[i].x + m_spacing;
            else
                sum += outwards[i].y + m_spacing;
        }
        for (int i = firstIdx; i <= lastIdx; i++)
        {
            if (Pool(i, out Grid grid))
            {
                var anchoredPos = templateAnchoredPos;
                if (direction == Direction.Horizontal)
                {
                    if (m_viewSize < m_contentSize)
                    {
                        anchoredPos.x = padding.left + sum;
                    }
                    else
                    {
                        switch (horizontalType)
                        {
                            case Horizontal.Left:
                                anchoredPos.x = padding.left + sum;
                                break;
                            case Horizontal.Center:
                                var offset = (viewSize.x - sumOutwards.x) / 2;
                                if (offset - padding.right > padding.left)
                                {
                                    anchoredPos.x = sum + offset - padding.right;
                                }
                                else
                                {
                                    anchoredPos.x = padding.left + sum;
                                }
                                break;
                            case Horizontal.Right:
                                offset = viewSize.x - sumOutwards.x;
                                if (offset - padding.right > padding.left)
                                {
                                    anchoredPos.x = sum + offset - padding.right;
                                }
                                else
                                {
                                    anchoredPos.x = padding.left + sum;
                                }
                                break;
                        }
                    }
                }
                else
                {
                    if (m_viewSize < m_contentSize)
                    {
                        anchoredPos.y = -padding.top - sum;
                    }
                    else
                    {
                        switch (verticalType)
                        {
                            case Vertical.Upper:
                                anchoredPos.y = -padding.top - sum;
                                break;
                            case Vertical.Middle:
                                var offset = (viewSize.y - sumOutwards.y) / 2;
                                if (offset - padding.bottom > padding.top)
                                {
                                    anchoredPos.y = -sum - offset + padding.bottom;
                                }
                                else
                                {
                                    anchoredPos.y = -padding.top - sum;
                                }
                                break;
                            case Vertical.Lower:
                                offset = viewSize.y - sumOutwards.y;
                                if (offset - padding.bottom > padding.top)
                                {
                                    anchoredPos.y = -sum - offset + padding.bottom;
                                }
                                else
                                {
                                    anchoredPos.y = -padding.top - sum;
                                }
                                break;
                        }
                    }
                }
                grid.transform.anchoredPosition = anchoredPos;
            }
            if (direction == Direction.Horizontal)
                sum += outwards[i].x + m_spacing;
            else
                sum += outwards[i].y + m_spacing;
        }
    }
    protected override bool Pool(int idx, out Grid grid) //对象池得到Grid，true为其他地方拿出来的需要刷新，false为原本的不需要改变
    {
        if (grids == null)
            grids = new List<Grid>();
        foreach (var item in grids)
        {
            if (item.idx == idx)
            {
                grid = item;
                grid.gameObject.SetActive(true);
                if (Application.isEditor)
                    return true;
                return false;
            }
        }
        foreach (var item in grids)
        {
            if (item.idx < firstIdx || item.idx > lastIdx)
            {
                refresh?.Invoke(item.gameObject, idx);
                item.idx = idx;
                grid = item;
                grid.gameObject.SetActive(true);
                return true;
            }
        }

        var go = Instantiate(template).gameObject;
        go.transform.SetParent(template.transform.parent, false);
        go.transform.position = template.transform.position;
        go.SetActive(true);
        instantiate?.Invoke(go);
        refresh?.Invoke(go, idx);
        var temp = new Grid(go, idx);
        grid = temp;
        grids.Add(temp);
        return true;
    }
    public override void Refresh()
    {
        foreach (var item in grids)
        {
            if (item.idx >= firstIdx && item.idx <= lastIdx)
            {
                refresh?.Invoke(item.gameObject, item.idx);
            }
        }
    }
    public override void AddGrid(bool locate = true)
    {
        totalCount++;
        Vector2 value = new Vector2(m_gridSize, m_gridSize);
        if (size != null)
        {
            value = size.Invoke(totalCount - 1);
        }
        outwards.Add(value);
        sumOutwards += value;
        InitContentSize();
        if (m_contentSize < m_viewSize)
        {
            SetFirstAndLastIdx();
            Arrange();
        }
        else
        {
            if (locate)
            {
                InitContentPos(-2);
            }
            else
            {
                InitContentPos(-3);
            }
        }
    }
}


#endif  // [disabled]
