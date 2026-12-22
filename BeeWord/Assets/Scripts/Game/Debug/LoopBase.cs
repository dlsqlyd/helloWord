#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class LoopBase : MonoBehaviour
{
    [SerializeField] public ScrollRect scrollRect;
    [SerializeField] public RectTransform viewport;
    [SerializeField] public RectTransform content;
    // 游戏物体模板
    [SerializeField] public RectTransform template;
    [SerializeField] protected RectOffset padding;
    [SerializeField] protected Vector2 spacing;
    [SerializeField] protected TextAnchor childAlignment;
    [SerializeField] protected Direction m_direction = Direction.Vertical;
    // template总数
    [SerializeField] protected int totalCount;

    // 实例化回调
    protected Action<GameObject> instantiate;
    // 刷新回调
    protected Action<GameObject, int> refresh;
    // 大小回调
    protected Func<int, Vector2> size;
    // 可显示的第一个Index
    protected int firstIdx;
    // 可显示的最后一个Index
    protected int lastIdx;
    // 每个格子template的大小
    protected Vector2 gridSize;
    // View的Size
    protected Vector2 viewSize;
    // Content的Size
    protected Vector2 contentSize;
    // view能展示的数量
    protected int viewCount;
    // 滑动的比例
    protected Vector2 ratio;
    // 模版的锚点位置
    protected Vector2 templateAnchoredPos;
    // ChildAlignment水平类型
    protected Horizontal horizontalType;
    // ChildAlignment垂直类型
    protected Vertical verticalType;
    // 记录所有的Grid
    protected List<Grid> grids;

    protected Direction direction
    {
        set
        {
            m_direction = value;
            if (m_direction == Direction.Horizontal)
            {
                scrollRect.horizontal = true;
                scrollRect.vertical = false;
            }
            else
            {
                scrollRect.horizontal = false;
                scrollRect.vertical = true;
            }
        }
        get
        {
            return m_direction;
        }
    }

    // 主要的ratio（为了区分Horizontal和Vertical）
    protected float m_ratio;
    protected float m_contentSize;
    protected float m_viewSize;
    protected float m_padding;
    protected float m_spacing;
    protected float m_gridSize;

    protected void Awake()
    {
        if (Application.isPlaying)
        {
            grids = new List<Grid>();
        }
        if (scrollRect == null || viewport == null || content == null || template == null)
            return;
        template.gameObject.SetActive(false);
    }
    protected virtual void ScrollUpdate(Vector2 v)
    {
        this.ratio = new Vector2(v.x, 1 - v.y);
        if (direction == Direction.Horizontal)
        {
            m_ratio = ratio.x;
        }
        else
        {
            m_ratio = ratio.y;
        }
        Mathf.Clamp01(m_ratio);
        var firstIdxTemp = firstIdx;
        var lastIdxTemp = lastIdx;
        SetFirstAndLastIdx();
        if (firstIdxTemp == firstIdx && lastIdxTemp == lastIdx)
        {
            return;
        }
        Arrange();
    }
    protected virtual void Clear()
    {
        if (grids == null)
            grids = new List<Grid>();
        foreach (var grid in grids)
        {
            if (Application.isPlaying)
                DestroyImmediate(grid.gameObject);
            else
                grid.gameObject.SetActive(false);
        }
        grids.Clear();
    }
    protected virtual void InitSize()
    {
        viewSize = viewport.rect.size;
        gridSize = template.rect.size;
    }
    protected virtual void InitDirection()
    {
        if (direction == Direction.Horizontal)
        {
            m_ratio = ratio.x;
            m_contentSize = contentSize.x;
            m_viewSize = viewSize.x;
            m_padding = padding.left;
            m_gridSize = gridSize.x;
            m_spacing = spacing.x;
        }
        else
        {
            m_ratio = ratio.y;
            m_contentSize = contentSize.y;
            m_viewSize = viewSize.y;
            m_padding = padding.top;
            m_gridSize = gridSize.y;
            m_spacing = spacing.y;
        }
    }
    protected virtual void InitVerticalHorizontalType()
    {
        switch (childAlignment)
        {
            case TextAnchor.UpperLeft:
                verticalType = Vertical.Upper;
                horizontalType = Horizontal.Left;
                break;
            case TextAnchor.UpperCenter:
                verticalType = Vertical.Upper;
                horizontalType = Horizontal.Center;
                break;
            case TextAnchor.UpperRight:
                verticalType = Vertical.Upper;
                horizontalType = Horizontal.Right;
                break;
            case TextAnchor.MiddleLeft:
                verticalType = Vertical.Middle;
                horizontalType = Horizontal.Left;
                break;
            case TextAnchor.MiddleCenter:
                verticalType = Vertical.Middle;
                horizontalType = Horizontal.Center;
                break;
            case TextAnchor.MiddleRight:
                verticalType = Vertical.Middle;
                horizontalType = Horizontal.Right;
                break;
            case TextAnchor.LowerLeft:
                verticalType = Vertical.Lower;
                horizontalType = Horizontal.Left;
                break;
            case TextAnchor.LowerCenter:
                verticalType = Vertical.Lower;
                horizontalType = Horizontal.Center;
                break;
            case TextAnchor.LowerRight:
                verticalType = Vertical.Lower;
                horizontalType = Horizontal.Right;
                break;
        }
    }
    protected virtual void InitVarietyCount()
    {

    }
    protected virtual void InitTemplatePivotAnchor()
    {
        Vector2 templatePivotAnchor = new Vector2(0, 1);
        template.anchorMin = new Vector2(0, 1);
        template.anchorMax = new Vector2(1, 1);
        template.pivot = templatePivotAnchor;

        templateAnchoredPos = Vector2.zero;
        if (direction == Direction.Horizontal)
        {
            switch (verticalType)
            {
                case Vertical.Upper:
                    templateAnchoredPos.y = -padding.top;
                    break;
                case Vertical.Middle:
                    templateAnchoredPos.y = -(contentSize.y - gridSize.y + padding.top - padding.bottom) / 2;
                    break;
                case Vertical.Lower:
                    templateAnchoredPos.y = -(contentSize.y - gridSize.y) + padding.bottom;
                    break;
            }
        }
        else
        {
            switch (horizontalType)
            {
                case Horizontal.Left:
                    templateAnchoredPos.x = padding.left;
                    break;
                case Horizontal.Center:
                    templateAnchoredPos.x = (contentSize.x - gridSize.x + padding.left - padding.right) / 2;
                    break;
                case Horizontal.Right:
                    templateAnchoredPos.x = contentSize.x - gridSize.x - padding.right;
                    break;
            }
        }
    }
    protected virtual void InitContentSize()
    {

    }
    protected virtual void InitContentPos(int startIdx)
    {

    }
    protected virtual void SetFirstAndLastIdx()
    {

    }
    protected virtual void Arrange()
    {

    }
    protected virtual bool Pool(int idx, out Grid grid)
    {
        grid = null;
        return false;
    }
    /// <summary>
    /// 重新填充
    /// </summary>
    /// <param name="totalCount"></param>
    /// <param name="startIdx">-1到top,-2到bottom</param>
    public virtual void Refill(int totalCount, int startIdx = -1)
    {
        template.gameObject.SetActive(false);
        scrollRect.onValueChanged.RemoveAllListeners();
        scrollRect.onValueChanged.AddListener(ScrollUpdate);
        this.totalCount = totalCount;
        ratio = Vector2.zero;
        m_ratio = 0;
        Clear();
        RefillTotal(startIdx);
    }
    /// <summary>
    /// Refill的一部分，主要是分开一些逻辑方便Editor运行
    /// </summary>
    /// <param name="startIdx"></param>
    protected virtual void RefillTotal(int startIdx) { }
    /// <summary>
    /// 刷新整个组件
    /// </summary>
    public virtual void Refresh() { }
    /// <summary>
    /// 锁定到某一个
    /// </summary>
    /// <param name="idx">-1到top,-2到bottom</param>
    public virtual void TopToIdx(int idx = -1)
    {
        if (m_contentSize < m_viewSize)
            return;
        InitContentSize();
        InitContentPos(idx);
    }
    /// <summary>
    /// 新增Grid
    /// </summary>
    /// <param name="locate">是否要定位到新增的Grid</param>
    public virtual void AddGrid(bool locate = true) { }

    public void SetOnInstantiateItem(Action<GameObject> instantiate)
    {
        this.instantiate = instantiate;
    }
    public void SetOnRefreshItem(Action<GameObject, int> refresh)
    {
        this.refresh = refresh;
    }
    public void SetOnSizeItem(Func<int, Vector2> size)
    {
        this.size = size;
    }
    public void RefreshAll()
    {
        if (grids == null)
            return;
        foreach (var item in grids)
        {
            refresh?.Invoke(item.gameObject, item.idx);
        }
    }

    protected enum Horizontal
    {
        Left, Center, Right
    }
    protected enum Vertical
    {
        Upper, Middle, Lower
    }
    public enum Direction
    {
        Horizontal, Vertical
    }

    protected class Grid
    {
        public GameObject gameObject;
        public RectTransform transform;
        public int idx;

        public Grid(GameObject gameObject, int idx)
        {
            this.gameObject = gameObject;
            this.idx = idx;
            transform = gameObject.GetComponent<RectTransform>();
        }
    }
}

#endif  // [disabled]
