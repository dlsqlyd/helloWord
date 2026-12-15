//*****************************-》 基类 循环列表 《-****************************
//ScrollView和item的pivot必须用左上角的方式
//初始化:
//      Init()
//刷新整个列表（首次调用和数量变化时调用）:
//      ShowList(int = 数量, bJumpStart = 是否跳到开头)
//刷新单个项:
//      UpdateCell(int = 索引)
//刷新列表数据(无数量变化时调用):
//      UpdateList()
//回调:
//Func(GameObject = Cell, int = Index)  //刷新列表

using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
#if BEEWORD_DH_ONLINE
using DH.Asset;
#endif
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DHFramework;
using UnityEngine.Serialization;

namespace DH.UIFramework
{
    public enum e_Direction
    {
        Horizontal,
        Vertical
    }

    [RequireComponent(typeof(ScrollRect))]
    public partial class UICircularScrollView : PoolRecyclable, IBeginDragHandler, IEndDragHandler, IDragHandler
    {
        public e_Direction m_Direction = e_Direction.Vertical;
        public bool m_CanAutoScroll = false;
        public float m_AutoScrollSpeed = 50f;
        public int m_Row = 1; //单排显示的个数，对于单排显示多个的时候是不应该要自适应size变化的
        [FormerlySerializedAs("m_Spacing")]
        public float m_SpacingY = 0f; //纵向间距
        public float m_SpacingX = 0f; //横向间距
        public bool m_AdaptingSize = false; //是否自适应大小，只有m_Row为1时才有效
        public bool m_Inverse = false;
        public float m_ShowTipOffset = 200;
        public GameObject m_CellGameObject; //指定的cell
        public float m_PaddingLeft = 0;
        public float m_PaddingRight = 0;
        public float m_PaddingTop = 0;
        public float m_PaddingBottom = 0;
        public bool m_CanDragInView = true; //内容一页可全部显示时是否可拖拽

        public Action<GameObject, int> m_RemoveItemCallBack; //删除该item时的回调
        public Action<GameObject, int> m_RefreshItemCallBack; //需要刷新该item
        public Func<int, string> m_FuncGetPrefabTemplate;
        public Action<bool> m_ShowTopTipCallBack;
        public Action<bool> m_ShowBottomTipCallBack;
        public Action<int, bool, GameObject> m_FuncOnButtonClickCallBack;
        public UnityEvent OnReleaseTopCallback = new UnityEvent(); 
        public UnityEvent OnReleaseDownCallback = new UnityEvent();

        public int MaxIndex => m_MaxIndex; //当前页的最后一条，从0开始
        public int MinIndex => m_MinIndex; //当前页的第一条，从1开始

        protected RectTransform m_scrollViewRectTrans;
        protected Rect m_scrollViewRectTransRect;

        protected float m_ContentWidth;
        protected float m_ContentHeight;

        /// <summary>
        /// 这两个变量在自适应高度的时候不起作用
        /// </summary>
        protected float m_CellObjectWidth;
        protected float m_CellObjectHeight;

        protected GameObject m_Content;
        protected RectTransform m_ContentRectTrans;
        protected bool m_IsDrag = false;       //是否拖拽中

        private bool m_isInited = false;
        protected bool m_Dirty = false;
        private bool m_autoScrolling = false;

        //记录 物体的坐标 和 物体 
        protected class CellInfo : IReference
        {
            public bool bInitSize = false;
            public Vector3 pos; //初始位置，
            public GameObject obj = null;
            public float itemSize = 0;
            public int pageIdx = 0;

            public void RefreshObjPos(Vector3 newPos)
            {
                if (obj != null)
                {
                    obj.transform.localPosition = newPos;
                }
            }

            public void ApplyObjOffsetPos(Vector3 offset)
            {
                if (obj != null)
                {
                    var curPos = obj.transform.localPosition;
                    obj.transform.localPosition = curPos + offset;
                }
            }
            
            public void Clear()
            {
                obj = null;
                pageIdx = 0;
            }
        };
        
        protected List<CellInfo> m_CellInfos = new List<CellInfo>();

        protected bool m_IsListInited = false;

        protected ScrollRect m_ScrollRect;

        protected int m_MaxCount = -1; //列表数量

        protected int m_MinIndex = -1;
        protected int m_MaxIndex = -1;
        protected Dictionary<string, GameObject> m_DynamicPrefabDic = new Dictionary<string, GameObject>();

        public void ResetInit()
        {
            m_isInited = false;
        }
        
        public virtual void Init()
        {
            if (m_isInited)
                return;

            m_DynamicPrefabDic.Clear();
            m_ScrollRect = this.GetComponent<ScrollRect>();
            m_Content = m_ScrollRect.content.gameObject;

            if (m_Direction == e_Direction.Horizontal)
            {
                m_ScrollRect.horizontal = true;
                m_ScrollRect.vertical = false;
            }
            else
            {
                m_ScrollRect.horizontal = false;
                m_ScrollRect.vertical = true;
            }

            //记录 Plane 信息
            m_scrollViewRectTrans = GetComponent<RectTransform>();
            m_scrollViewRectTransRect= m_scrollViewRectTrans.rect;
            
            //记录 Content 信息
            m_ContentRectTrans = m_Content.GetComponent<RectTransform>();
            var rect = m_ContentRectTrans.rect;
            m_ContentHeight = rect.height;
            m_ContentWidth = rect.width;
            m_ContentRectTrans.pivot = new Vector2(0f, 1f);
            CheckAnchor(m_ContentRectTrans);

            InitPrefab(m_CellGameObject);

            m_ScrollRect.onValueChanged.RemoveAllListeners();
            //添加滑动事件
            m_ScrollRect.onValueChanged.AddListener(delegate (Vector2 value) { ScrollRectListener(value); });
            OnDragListener(Vector2.zero);

            m_isInited = true;

            m_RemoveItemCallBack += OnItemRemoved;
            m_RefreshItemCallBack += OnItemUpdated;
        }

        protected void InitPrefab(GameObject cellObj)
        {
            if (cellObj)
            {
                RectTransform cellRectTrans = cellObj.GetComponent<RectTransform>();

                bool bAdaptingContentSize = false;
                if(m_Direction == e_Direction.Vertical)
                {
                    if (cellRectTrans.anchorMin == new Vector2(0, 1) && cellRectTrans.anchorMax == new Vector2(1, 1))
                    {
                        bAdaptingContentSize = true;
                    }
                }
                else
                {
                    if (cellRectTrans.anchorMin == new Vector2(0, 0) && cellRectTrans.anchorMax == new Vector2(0, 1))
                    {
                        bAdaptingContentSize = true;
                    }
                }
                
                CheckCellPrefabAnchor(cellRectTrans);
            
                //记录 Cell 信息 只是prefab里的初始信息
                bool needResetAllCell = Mathf.Approximately(m_CellObjectHeight, 0) &&
                                        Mathf.Approximately(m_CellObjectWidth, 0);
                
                if (needResetAllCell)
                {
                    m_CellGameObject = cellObj;
                    var rect = cellRectTrans.rect;
                    m_CellObjectHeight = rect.height;
                    m_CellObjectWidth = rect.width;
                }
                
                if (m_Row == 1 && m_AdaptingSize && !bAdaptingContentSize)
                {
                    if (m_Direction == e_Direction.Vertical)
                    {
                        cellRectTrans.sizeDelta = new Vector2(m_ContentWidth, cellRectTrans.sizeDelta.y);
                    }
                    else
                    {
                        cellRectTrans.sizeDelta = new Vector2(cellRectTrans.sizeDelta.x, m_ContentHeight);
                    }
                }
                else if (needResetAllCell && !m_AdaptingSize)
                {
                    ResetAllCellPos();
                }
            }
        }
        
        protected void OnRectTransformDimensionsChange()
        {
            if (m_scrollViewRectTrans != null)
            {
                m_scrollViewRectTransRect= m_scrollViewRectTrans.rect;
            }
        }
        
        //检查 Anchor 是否正确
        private void CheckAnchor(RectTransform rectTrans)
        {
            if(m_Direction == e_Direction.Vertical)
            {
                if (!((rectTrans.anchorMin == new Vector2(0, 1) && rectTrans.anchorMax == new Vector2(0, 1)) ||
                         (rectTrans.anchorMin == new Vector2(0, 1) && rectTrans.anchorMax == new Vector2(1, 1))))
                {
                    rectTrans.anchorMin = new Vector2(0, 1);
                    rectTrans.anchorMax = new Vector2(1, 1);
                }
            }
            else
            {
                if (!((rectTrans.anchorMin == new Vector2(0, 1) && rectTrans.anchorMax == new Vector2(0, 1)) ||
                         (rectTrans.anchorMin == new Vector2(0, 0) && rectTrans.anchorMax == new Vector2(0, 1))))
                {
                    rectTrans.anchorMin = new Vector2(0, 0);
                    rectTrans.anchorMax = new Vector2(0, 1);
                }
            }
        }
        
        //检查 Anchor 是否正确
        private void CheckCellPrefabAnchor(RectTransform rectTrans)
        {
            rectTrans.pivot = new Vector2(0f, 1f);
            
            if (m_Direction == e_Direction.Vertical && !(rectTrans.anchorMin == new Vector2(0, 1) && rectTrans.anchorMax == new Vector2(1, 1))
                || m_Direction == e_Direction.Horizontal && !(rectTrans.anchorMin == new Vector2(0, 0) && rectTrans.anchorMax == new Vector2(0, 1)))
            {
                rectTrans.anchorMin = new Vector2(0, 1);
                rectTrans.anchorMax = new Vector2(0, 1);
            }
            
            rectTrans.anchoredPosition = Vector2.zero;
        }

        /// <summary>
        /// index 从0开始
        /// </summary>
        /// <param name="index"></param>
        /// <param name="size"></param>
        public void OneCellSizeChanged(int index, float size)
        {
            if (index < 0 || index >= m_CellInfos.Count)
            {
                return;
            }

            CellInfo cellInfo = m_CellInfos[index];
            if (Mathf.Approximately(size, cellInfo.itemSize))
            {
                return;
            }

            float delta = size - cellInfo.itemSize;
            cellInfo.itemSize = size;

            ReCalCellPos( index + 1, cellInfo.pageIdx);

            if (m_CanAutoScroll && cellInfo.pageIdx > 0 || (m_IsDrag || m_ScrollRect.velocity.SqrMagnitude() > 0.0001f) && _curOffset == -1)
            {
                ReCalCellPos(0);
                
                Vector2 targetAnchorPos;
                var anchoredPosition = m_ContentRectTrans.anchoredPosition;
                if (m_Direction == e_Direction.Vertical)
                {
                    targetAnchorPos = new Vector2(anchoredPosition.x, anchoredPosition.y + delta);
                }
                else
                {
                    targetAnchorPos = new Vector2(anchoredPosition.x - delta, anchoredPosition.y);
                }
                
                m_ContentRectTrans.anchoredPosition = targetAnchorPos;
                m_ScrollRect.Rebuild(CanvasUpdate.PostLayout);
                
                if (_curOffset == -1 && _curEventData != null)
                {
                    var lastVelocity = m_ScrollRect.velocity;
                    m_ScrollRect.OnEndDrag(_curEventData);
                    m_ScrollRect.OnBeginDrag(_curEventData);
                    m_ScrollRect.velocity = lastVelocity;
                }
            }

            ClampScrollView();

            m_Dirty = true;
        }

        public bool IsShowingLastItem()
        {
            if (m_CanAutoScroll)
            {
                return false;
            }
            
            int cellInfoCount = m_CellInfos.Count;
            var cellInfo = cellInfoCount > 0 ? m_CellInfos[cellInfoCount - 1] : null;
            
            if (cellInfo != null)
            {
                Vector3 pos = cellInfo.pos;

                float rangePos = m_Direction == e_Direction.Vertical ? pos.y : pos.x;
                //判断是否超出显示范围
                return !IsOutRange(rangePos, cellInfo.itemSize);
            }

            return true;
        }

        public virtual void ShowList(string numStr) { }

        public virtual void ShowList(int num, bool bJumpStart = false)
        {
            Init();
            
            m_lastNormalizedPos = -1f;
            m_firstChangeForList = true;

            int recycleIdx = bJumpStart ? 0 : num;

            //-> 过多的物体 扔到对象池
            if (m_CellInfos.Count > recycleIdx)
            {
                for (int i = m_CellInfos.Count - 1; i >= recycleIdx; --i)
                {
                    CellInfo tmpCell = m_CellInfos[i];
                    if (tmpCell.obj != null)
                    {
                        SetPoolsObj(tmpCell.obj);
                        tmpCell.Clear();
                    }
                    
                    ReferencePool.Release(tmpCell);
                    m_CellInfos.RemoveAt(i);
                }
            }

            int cellInfoCount = m_CellInfos.Count;
            //-> 1: 计算 每个Cell坐标并存储 2: 显示范围内的 Cell
            for (int i = 0; i < num; i++)
            {
                CellInfo cellInfo = null;
                if (i < cellInfoCount)
                {
                    cellInfo = m_CellInfos[i];
                }
                
                CalCell(i, cellInfo);
                
                if (cellInfo != null && cellInfo.obj)
                {
                    SetPoolsObj(cellInfo.obj);
                    cellInfo.Clear();
                }
            }

            UpdateContentSize();
            
            if (bJumpStart && num != m_MaxCount)
            {
                Jump2Start();
            }
            
            OnDragListener(Vector2.zero);
            m_MaxCount = num;
            m_IsListInited = true;
            m_Dirty = true;
        }

        public virtual void AddItems(int addCount)
        {
            m_MaxCount += addCount;
            bool bLastShowing = IsShowingLastItem();
            int cellInfoCount = m_CellInfos.Count;
            
            //-> 1: 计算 每个Cell坐标并存储 2: 显示范围内的 Cell
            for (int i = cellInfoCount; i < m_MaxCount; i++)
            {
                CalCell(i, null);
            }
            
            UpdateContentSize();
            
            if (bLastShowing)
            {
                Jump2Start();
            }

            ClampScrollView();
            
            m_Dirty = true;
        }

        //posIdx 从0开始的
        public virtual void InsertItems(int posIdx, int insertCount)
        {
            if (insertCount == 0)
            {
                return;
            }

            m_MaxCount += insertCount;
            
            int insertPageIdx = 0;
            //与posIdx前面一个的元素保持一致
            int prePosIdx = posIdx - 1;
            if (prePosIdx >= 0 && prePosIdx < m_CellInfos.Count)
            {
                var preCellInfo = m_CellInfos[prePosIdx];
                insertPageIdx = preCellInfo.pageIdx;
            }
            
            int endIndex = posIdx + insertCount;
            CellInfo firstCell = null;
            CellInfo lastCell = null;
            float delta = 0f;
            
            for (int i = posIdx; i < endIndex; i++)
            {
                CalCell(i, null, true);
                var cellInfo = m_CellInfos[i];
                cellInfo.pageIdx = insertPageIdx;
            }

            ReCalCellPos(endIndex, -1);
            
            if (!m_CanAutoScroll)
            {
                Jump2SpecificItem(endIndex - 1);
            }
            else
            {
                if (insertPageIdx > 0)
                {
                    ReCalCellPos(0);
                    for (int i = posIdx; i < endIndex; i++)
                    {
                        var cellInfo = m_CellInfos[i];
                        delta += cellInfo.itemSize;
                        if (m_Direction == e_Direction.Vertical)
                        {
                            delta += m_SpacingY;
                        }
                        else
                        {
                            delta += m_SpacingX;
                        }
                    }

                    Vector2 targetAnchorPos;
                    var anchoredPosition = m_ContentRectTrans.anchoredPosition;
                    if (m_Direction == e_Direction.Vertical)
                    {
                        targetAnchorPos = new Vector2(anchoredPosition.x, anchoredPosition.y + delta);
                    }
                    else
                    {
                        targetAnchorPos = new Vector2(anchoredPosition.x - delta, anchoredPosition.y);
                    }
                    
                    m_ContentRectTrans.anchoredPosition = targetAnchorPos;
                    m_ScrollRect.Rebuild(CanvasUpdate.PostLayout);
                }
               
                ClampScrollView();
                m_Dirty = true;
            }
        }

        public void RefreshSingleItem(int index)
        {
            if (m_ScrollRect == null)
            {
                return;
            }
            
            if (index < m_CellInfos.Count)
            {
                var cellInfo = m_CellInfos[index];
                if (cellInfo.obj)
                {
                    Func(m_RefreshItemCallBack, cellInfo.obj);
                }
            }
        }

        public void Jump2SpecificItem(int index)
        {
            if (index < 0)
            {
                Jump2Start();
                return;
            }
            
            if (m_ScrollRect == null)
            {
                return;
            }

            _jumpIndex = index;
            m_ScrollRect.velocity = Vector2.zero;
            
            if (index < m_CellInfos.Count)
            {
                var cellInfo = m_CellInfos[index];
                
                if(m_Direction == e_Direction.Vertical)
                {
                    m_ContentRectTrans.anchoredPosition = new Vector2(m_ContentRectTrans.anchoredPosition.x, -cellInfo.pos.y);
                }
                else
                {
                    m_ContentRectTrans.anchoredPosition = new Vector2(-cellInfo.pos.x, m_ContentRectTrans.anchoredPosition.y);
                }
            }
            
            m_Dirty = true;
        }
        
        public void Jump2Start()
        {
            Jump2StartOrEnd(true);
        }

        public void Jump2End()
        {
            Jump2StartOrEnd(false);
        }
        
        private void Jump2StartOrEnd(bool bStart)
        {
            if (m_ScrollRect == null)
            {
                return;
            }

            _jumpIndex = -1;
            m_ScrollRect.velocity = Vector2.zero;
            
            //-> 计算 Content 尺寸
            if(m_Direction == e_Direction.Vertical)
            {
                if (bStart && m_Inverse || !bStart && !m_Inverse)
                {
                    m_ContentRectTrans.anchoredPosition = new Vector2(m_ContentRectTrans.anchoredPosition.x, 
                        m_ContentRectTrans.sizeDelta.y - m_scrollViewRectTransRect.height);
                }
                else
                {
                    m_ContentRectTrans.anchoredPosition = new Vector2(m_ContentRectTrans.anchoredPosition.x, 0);
                }
            }
            else
            {
                if (bStart && m_Inverse || !bStart && !m_Inverse)
                {
                    m_ContentRectTrans.anchoredPosition = new Vector2(m_scrollViewRectTransRect.width - m_ContentRectTrans.sizeDelta.x, 
                        m_ContentRectTrans.anchoredPosition.y);
                }
                else
                {
                    m_ContentRectTrans.anchoredPosition = new Vector2(0, m_ContentRectTrans.anchoredPosition.y);
                }
            }

            m_Dirty = true;
        }

        private float ReCalCellPos(int index, int pageIdx = -1)
        {
            int maxPage = 0;
            
            for (int i = 0; i < m_CellInfos.Count; ++i)
            {
                var cellInfo = m_CellInfos[i];
                if (i < index && (pageIdx == -1 || cellInfo.pageIdx <= pageIdx))
                {
                    continue;
                }
                
                Vector3 offset = Vector3.zero;
                
                if(m_Direction == e_Direction.Vertical)
                {
                    offset.y = -(m_ContentHeight + m_SpacingY) * cellInfo.pageIdx;
                }
                else
                {
                    offset.x = (m_ContentWidth + m_SpacingX) * cellInfo.pageIdx;
                }
                
                var newPos = GetCellOriPos(i);
                cellInfo.pos = newPos;
                cellInfo.RefreshObjPos(newPos + offset);

                if (cellInfo.pageIdx > maxPage)
                {
                    maxPage = cellInfo.pageIdx;
                }
            }
            
            return UpdateContentSize(maxPage);
        }

        private void CalCell(int i, CellInfo cellInfo, bool bInsert = false)
        {
            Vector3 newCellPos = GetCellOriPos(i); //得到cell i 的位置

            if (cellInfo == null)
            {
                cellInfo = ReferencePool.Acquire<CellInfo>();
                
                cellInfo.pos = newCellPos;
                if (bInsert)
                {
                    m_CellInfos.Insert(i, cellInfo);
                }
                else
                {
                    m_CellInfos.Add(cellInfo);
                }
            }
            else
            {
                cellInfo.pos = newCellPos;
            }

            cellInfo.itemSize = m_Direction == e_Direction.Vertical ? m_CellObjectHeight : m_CellObjectWidth;
            cellInfo.bInitSize = false;
        }

        protected virtual void ResetAllCellPos()
        {
            if (!m_isInited)
            {
                return;
            }
            
            int cellInfoCount = m_CellInfos.Count;
            for (int i = 0; i < cellInfoCount; ++i)
            {
                CellInfo cellInfo = m_CellInfos[i];
                if (cellInfo == null)
                {
                    continue;
                }
                
                Vector3 newCellPos = GetCellOriPos(i); //得到cell i 的位置
                cellInfo.itemSize = m_Direction == e_Direction.Vertical ? m_CellObjectHeight : m_CellObjectWidth;
                cellInfo.pos = newCellPos;
                cellInfo.RefreshObjPos(newCellPos);
            }

            UpdateContentSize();
            m_Dirty = true;
        }

        protected void ClampScrollView()
        {
            //-> Clamp scrollView 位置
            if(m_Direction == e_Direction.Vertical)
            {
                var maxY = m_ContentRectTrans.sizeDelta.y - m_scrollViewRectTransRect.height;
                if (m_ContentRectTrans.anchoredPosition.y > maxY)
                {
                    m_ContentRectTrans.anchoredPosition = new Vector2(m_ContentRectTrans.anchoredPosition.x, maxY);
                }
                
                if (m_ContentRectTrans.anchoredPosition.y < 0)
                {
                    m_ContentRectTrans.anchoredPosition = new Vector2(m_ContentRectTrans.anchoredPosition.x, 0);
                }
            }
            else
            {
                var maxX = m_scrollViewRectTransRect.width - m_ContentRectTrans.sizeDelta.x;
                if (m_ContentRectTrans.anchoredPosition.x < maxX)
                {
                    m_ContentRectTrans.anchoredPosition = new Vector2(maxX, m_ContentRectTrans.anchoredPosition.y);
                }
                
                if (m_ContentRectTrans.anchoredPosition.x > 0)
                {
                    m_ContentRectTrans.anchoredPosition = new Vector2(0, m_ContentRectTrans.anchoredPosition.y);
                }
            }
        }

        protected float UpdateContentSize(int maxPage = 0)
        {
            float delta = 0f;
            CellInfo lastCell = null;
            if (m_CellInfos.Count > 0)
            {
                lastCell = m_CellInfos[m_CellInfos.Count - 1];
            }
            
            float totalContentSize = 0;
            bool bContentInView = false;
            if(m_ContentRectTrans == null)
                return delta;
            //-> 计算 Content 尺寸
            if(m_Direction == e_Direction.Vertical)
            {
                if (lastCell != null)
                {
                    totalContentSize = -lastCell.pos.y + lastCell.itemSize;
                }

                m_ContentHeight = totalContentSize;
                totalContentSize = totalContentSize * (maxPage + 1) + m_SpacingY * maxPage;
                totalContentSize += m_PaddingBottom + m_PaddingTop;
                bContentInView = totalContentSize < m_scrollViewRectTransRect.height;
                totalContentSize = bContentInView ? m_scrollViewRectTransRect.height : totalContentSize;

                var sizeDelta = m_ContentRectTrans.sizeDelta;
                delta = totalContentSize - sizeDelta.y;
                sizeDelta = new Vector2(sizeDelta.x, totalContentSize);
                m_ContentRectTrans.sizeDelta = sizeDelta;
            }
            else
            {
                if (lastCell != null)
                {
                    totalContentSize = lastCell.pos.x + lastCell.itemSize;
                }
                
                m_ContentWidth = totalContentSize;
                
                totalContentSize = totalContentSize * (maxPage + 1) + m_SpacingX * maxPage;
                totalContentSize += m_PaddingRight + m_PaddingLeft;
                bContentInView = totalContentSize < m_scrollViewRectTransRect.width;
                totalContentSize = bContentInView ? m_scrollViewRectTransRect.width : totalContentSize;

                var sizeDelta = m_ContentRectTrans.sizeDelta;
                delta = totalContentSize - sizeDelta.x;
                sizeDelta = new Vector2(totalContentSize, sizeDelta.y);
                m_ContentRectTrans.sizeDelta = sizeDelta;
            }

            RefreshDragInView(bContentInView);
            return delta;
        }
        
        //滑动事件
        protected virtual void RefreshDragInView(bool bContentInView)
        {
            if (!m_CanDragInView)
            {
                m_ScrollRect.enabled = !bContentInView;
            }
        }
        
        //滑动事件
        protected virtual void ScrollRectListener(Vector2 value)
        {
            UpdateCheck(value);
            OnDragListener(value);
        }

        protected float m_lastNormalizedPos = -1f;
        protected bool m_firstChangeForList = false;

        private void UpdateCheck(Vector2 value)
        {
            if (m_CellInfos == null || m_CellInfos.Count == 0)
            {
                return;
            }

            float normalizedPos = m_Direction == e_Direction.Vertical ? value.y : value.x;

            if (Mathf.Abs(m_lastNormalizedPos - normalizedPos) < 0.0001f)
            {
                return;
            }
            
            if (normalizedPos > 1.0001f && m_CellInfos[0].obj || normalizedPos < 0f && m_CellInfos[m_CellInfos.Count - 1].obj)
            {
                if (!m_firstChangeForList)
                {
                    return;
                }
            }

            m_Dirty = true;
        }

        private List<int> _inRangeIdxList = new List<int>();

        protected void CheckInRangeItemIdxList(int pageIdx = 0)
        {
            //先检查超出范围
            for (int i = 0, length = m_CellInfos.Count; i < length; i++)
            {
                int idx = i;
                CellInfo cellInfo = m_CellInfos[idx];
                Vector3 pos = cellInfo.pos;

                float rangePos = m_Direction == e_Direction.Vertical ? pos.y - m_ContentHeight * pageIdx : pos.x + m_ContentWidth * pageIdx;
                //判断是否超出显示范围
                if (!IsOutRange(rangePos, cellInfo.itemSize))
                {
                    cellInfo.pageIdx = pageIdx;
                    _inRangeIdxList.Add(idx);
                }
            }
        }

        private void RecycleOutRangeItems()
        {
            //先检查超出范围
            for (int i = 0, length = m_CellInfos.Count; i < length; i++)
            {
                int idx = i;
                if (_inRangeIdxList.Contains(idx)) continue;
                
                CellInfo cellInfo = m_CellInfos[idx];
                GameObject obj = cellInfo.obj;
                    
                //把超出范围的cell 扔进 poolsObj里
                if (!obj) continue;
                
                SetPoolsObj(obj);
                m_CellInfos[idx].Clear();
            }
        }

        private bool CheckInRangeItems(int firstPage, int lastPage)
        {
            bool bAllChecked = true;

            if (_inRangeIdxList.Count > 0)
            {
                m_MinIndex = _inRangeIdxList[0];
                m_MaxIndex = _inRangeIdxList[_inRangeIdxList.Count - 1];
            }
            
            for (int i = 0; i < _inRangeIdxList.Count; ++i)
            {
                int idx = _inRangeIdxList[i];
                
                CellInfo cellInfo = m_CellInfos[idx];
                GameObject obj = cellInfo.obj;

                bool bAlloc = !obj;
                if (bAlloc)
                {
                    //优先从 poolsObj中 取出 （poolsObj为空则返回 实例化的cell）
                    GameObject cell = GetPoolsObj(idx);
                    if (!cell)
                    {
                        return false;
                    }
                    
                    cell.gameObject.name = idx.ToString();
                    cellInfo.obj = cell;
                    Func(m_RefreshItemCallBack, cell);
                }
                
                Vector3 pos = cellInfo.pos;
                Vector3 offset = Vector3.zero;
                
                //刷新位置
                if(m_Direction == e_Direction.Vertical)
                {
                    offset.y = -m_ContentHeight * cellInfo.pageIdx;
                }
                else
                {
                    offset.x = m_ContentWidth * cellInfo.pageIdx;
                }
                    
                cellInfo.RefreshObjPos(pos + offset);

                if (bAlloc)
                {
                    if (!HasItemsInPoolByInstance(cellInfo.obj))
                    {
                        bAllChecked = i == (_inRangeIdxList.Count - 1);
                        
                        if (idx % m_Row == m_Row - 1)
                        {
                            break; //一帧实例化一行对象
                        }
                    }
                }
            }

            return bAllChecked;
        }

        protected Vector2 CheckItemIsOutRangeForAutoScroll(PointerEventData eventData = null)
        {
            Vector2 offset = Vector2.zero;
            
            Vector2 curContentPos = m_ContentRectTrans.anchoredPosition;
            int changeSizeDir = 0;
            
            if(m_Direction == e_Direction.Vertical && curContentPos.y < -1f || m_Direction == e_Direction.Horizontal && curContentPos.x > 1f)
            {
                //需要把最后一个移到前面
                changeSizeDir = -1;
            }
            else if(m_Direction == e_Direction.Vertical && curContentPos.y + m_scrollViewRectTransRect.height > m_ContentRectTrans.sizeDelta.y + 1f
                || m_Direction == e_Direction.Horizontal && -curContentPos.x + m_scrollViewRectTransRect.width > m_ContentRectTrans.sizeDelta.x + 1f)
            {
                //需要把第一个移到后面
                changeSizeDir = 1;
            }

            if (changeSizeDir != 0)
            {
                bool needAddSize = true;
                if(m_Direction == e_Direction.Vertical)
                {
                    needAddSize = Mathf.RoundToInt(m_ContentRectTrans.sizeDelta.y / m_ContentHeight) < 2;
                }
                else
                {
                    needAddSize = Mathf.RoundToInt(m_ContentRectTrans.sizeDelta.x / m_ContentWidth) < 2;
                }
                
                var sizeDelta = m_ContentRectTrans.sizeDelta;
                
                if(m_Direction == e_Direction.Vertical)
                {
                    if (needAddSize)
                    {
                        sizeDelta = new Vector2(sizeDelta.x, sizeDelta.y + m_ContentHeight);
                        m_ContentRectTrans.sizeDelta = sizeDelta;
                    }

                    if (changeSizeDir == -1 || !needAddSize)
                    {
                        offset.y = m_ContentHeight * changeSizeDir;
                        m_ContentRectTrans.anchoredPosition = new Vector2(curContentPos.x, curContentPos.y - m_ContentHeight * changeSizeDir);
                    }
                }
                else
                {
                    if (needAddSize)
                    {
                        sizeDelta = new Vector2(m_ContentRectTrans.sizeDelta.x + m_ContentWidth, sizeDelta.y);
                        m_ContentRectTrans.sizeDelta = sizeDelta;
                    }
                    
                    if (changeSizeDir == -1 || !needAddSize)
                    {
                        offset.x = m_ContentWidth * -changeSizeDir;
                        m_ContentRectTrans.anchoredPosition = new Vector2(curContentPos.x + m_ContentWidth * changeSizeDir, curContentPos.y);
                    }
                }
                
                if (changeSizeDir == -1 || !needAddSize)
                {
                    Vector3 offsetV3 = offset;
                    for (int i = 0, length = m_CellInfos.Count; i < length; i++)
                    {
                        m_CellInfos[i].ApplyObjOffsetPos(offsetV3);
                    }
                }
                
                m_ScrollRect.Rebuild(CanvasUpdate.PostLayout);
                
                if (eventData != null)
                {
                    m_ScrollRect.OnEndDrag(eventData);
                    m_ScrollRect.OnBeginDrag(eventData);
                }
            }
            
            if (m_Dirty)
            {
                curContentPos = m_ContentRectTrans.anchoredPosition;
                int firstPage, lastPage = 0;
                
                if(m_Direction == e_Direction.Vertical)
                {
                    firstPage = Mathf.FloorToInt(curContentPos.y / m_ContentHeight);
                    lastPage = Mathf.FloorToInt((curContentPos.y + m_scrollViewRectTransRect.height) / m_ContentHeight);
                }
                else
                {
                    firstPage = Mathf.FloorToInt(-curContentPos.x / m_ContentWidth);
                    lastPage = Mathf.FloorToInt((-curContentPos.x + m_scrollViewRectTransRect.width) / m_ContentWidth);
                }

                m_Dirty = !CheckItemList(firstPage, lastPage);
            }

            return offset;
        }

        private bool CheckItemList(int firstPage = 0, int lastPage = 0)
        {
            m_MinIndex = -1;
            m_MaxIndex = -1;
            bool bAllCal = false;

            do
            {
                bAllCal = bAllCalSize(firstPage, lastPage, out var targetAnchorPos);

                if (!bAllCal)
                {
                    int maxPage = 0;
                    for (int i = 0; i < m_CellInfos.Count; ++i)
                    {
                        var cellInfo = m_CellInfos[i];
                        var newPos = GetCellOriPos(i);
                        cellInfo.pos = newPos;

                        if (cellInfo.pageIdx > maxPage)
                        {
                            maxPage = cellInfo.pageIdx;
                        }
                    }

                    ReCalCellPos(0);

                    if (_jumpIndex != -2)
                    {
                        if (m_Direction == e_Direction.Vertical)
                        {
                            Jump2SpecificItem(_jumpIndex);
                        }
                        else
                        {
                            Jump2SpecificItem(_jumpIndex);
                        }
                    }
                    else if (targetAnchorPos != Vector2.zero)
                    {
                        m_ContentRectTrans.anchoredPosition = targetAnchorPos;
                        m_ScrollRect.Rebuild(CanvasUpdate.PostLayout);

                        if (m_IsDrag)
                        {
                            m_ScrollRect.OnEndDrag(_curEventData);
                            m_ScrollRect.OnBeginDrag(_curEventData);
                        }
                    }
                }
            } while (false);//(!bAllCal);
            
            RecycleOutRangeItems();
            return CheckInRangeItems(firstPage, lastPage);
        }

        protected virtual bool CheckItemIsOutRange()
        {
            return CheckItemList();
        }

        protected bool bAllCalSize(int firstPage, int lastPage, out Vector2 targetAnchorPos)
        {
            _inRangeIdxList.Clear();
                
            for (int i = firstPage; i <= lastPage; ++i)
            {
                CheckInRangeItemIdxList(i);
            }
            
            bool bAllCal = true;

            float deltaSize = 0f;
            for (int i = 0, length = m_CellInfos.Count; i < length; i++)
            {
                int idx = i;
                if (!_inRangeIdxList.Contains(idx)) continue;
                
                CellInfo cellInfo = m_CellInfos[idx];
                if (!cellInfo.bInitSize)
                {
                    float size = -1;
                    if (m_AdaptingSize)
                    {
                        size = GetItemAdaptingSize(i);
                    }

                    if (size > 0)
                    {
                        var deltaChange = size - cellInfo.itemSize;
                        deltaSize += deltaChange;
                        
                        if(m_Direction == e_Direction.Vertical)
                        {
                            m_ContentHeight += deltaSize;
                        }
                        else
                        {
                            m_ContentWidth += deltaSize;
                        }
                        
                        cellInfo.itemSize = size;
                        bAllCal = false;
                    }
                    
                    cellInfo.bInitSize = true;
                }
            }

            targetAnchorPos = Vector2.zero;
            if (Mathf.Abs(deltaSize) > 0)
            {
                //-> 计算 Content 尺寸
                if (m_Direction == e_Direction.Vertical)
                {
                    if ((m_IsDrag || m_ScrollRect.velocity.SqrMagnitude() > 0.0001f) && _curOffset == -1 || m_autoScrolling && lastPage > 0) //向下拖动时要变化
                    {
                        targetAnchorPos = new Vector2(m_ContentRectTrans.anchoredPosition.x,
                            m_ContentRectTrans.anchoredPosition.y + deltaSize);
                    }
                }
                else
                {
                    if ((m_IsDrag || m_ScrollRect.velocity.SqrMagnitude() > 0.0001f) && _curOffset == -1 || m_autoScrolling && lastPage > 0) //向右拖动时要变化
                    {
                        targetAnchorPos = new Vector2(m_ContentRectTrans.anchoredPosition.x - deltaSize,
                            m_ContentRectTrans.anchoredPosition.y);
                    }
                }
            }
            
            return bAllCal;
        }

        public Vector3 GetCellOriPos(int i)
        {
            float pos = 0;  //坐标( isVertical ? 记录Y : 记录X )
            float rowPos = 0; //计算每排里面的cell 坐标
            Vector3 newCellPos = new Vector3(m_PaddingLeft, -m_PaddingTop, 0);
            
            if (m_Row > 1)
            {
                m_AdaptingSize = false;
            }

            if (Application.isPlaying && (m_AdaptingSize || m_Row == 1))
            {
                Vector3 lastCellPos = new Vector3(m_PaddingLeft, -m_PaddingTop, 0);
                float offset = 0;
                float itemSpacing = m_Direction == e_Direction.Vertical ? m_SpacingY : m_SpacingX;
                
                if (i - 1 >= 0 && i - 1 < m_CellInfos.Count)
                {
                    lastCellPos = m_CellInfos[i - 1].pos;
                    offset = m_CellInfos[i - 1].itemSize + itemSpacing;
                }
                
                // * -> 计算每个Cell坐标
                if(m_Direction == e_Direction.Vertical)
                {
                    newCellPos = new Vector3(m_PaddingLeft, lastCellPos.y - offset, 0);
                }
                else
                {
                    newCellPos = new Vector3(lastCellPos.x + offset, -m_PaddingTop, 0);
                }
            }
            else
            {
                int curRow = i / m_Row;
            
                // * -> 计算每个Cell坐标
                if(m_Direction == e_Direction.Vertical)
                {
                    pos = m_CellObjectHeight * curRow + m_SpacingY * curRow;
                    rowPos = m_CellObjectWidth * (i % m_Row)+ m_SpacingX * (i % m_Row);
                    newCellPos = new Vector3(rowPos, -pos, 0);
                }
                else
                {
                    pos = m_CellObjectWidth * curRow + m_SpacingX * curRow;
                    rowPos = m_CellObjectHeight * (i % m_Row) + m_SpacingY * (i % m_Row);
                    newCellPos = new Vector3(pos, -rowPos, 0);
                }

                newCellPos += new Vector3(m_PaddingLeft, -m_PaddingTop, 0);
            }

            return newCellPos;
        }

        //判断是否超出显示范围
        protected bool IsOutRange(float pos, float cellSize = -1)
        {
            Vector3 curContentPos = m_ContentRectTrans.anchoredPosition;
            if(m_Direction == e_Direction.Vertical)
            {
                cellSize = cellSize < 0 ? m_CellObjectHeight : cellSize;
                cellSize += m_SpacingY * 2;
                cellSize = cellSize < 0 ? 0 : cellSize;
                
                if (pos + curContentPos.y > cellSize || pos + curContentPos.y < -m_scrollViewRectTransRect.height)
                {
                    return true;
                }
            }
            else
            {
                cellSize = cellSize < 0 ? m_CellObjectWidth : cellSize;
                cellSize += m_SpacingX * 2;
                
                if (pos + curContentPos.x < -cellSize || pos + curContentPos.x > m_scrollViewRectTransRect.width)
                {
                    return true;
                }
            }
            
            return false;
        }

        protected GameObject DynamicGetObj(string prefabPath)
        {
            if (!m_DynamicPrefabDic.ContainsKey(prefabPath))
            {
                m_DynamicPrefabDic.Add(prefabPath, null);
                LoadDynamicPrefab(prefabPath).Forget();
            }

            if (m_DynamicPrefabDic.TryGetValue(prefabPath, out var dynamicPrefab))
            {
                return GetPoolsObj(dynamicPrefab, m_Content.transform);
            }

            return null;
        }

        //取出 cell
        protected virtual GameObject GetPoolsObj(int idx)
        {
            if (m_FuncGetPrefabTemplate != null)
            {
                var prefabTemplate = m_FuncGetPrefabTemplate(idx);

                if (!string.IsNullOrEmpty(prefabTemplate))
                {
                    return DynamicGetObj(prefabTemplate);
                }
            }

            if (m_CellGameObject)
            {
                return GetPoolsObj(m_CellGameObject, m_Content.transform);
            }

            return null;
        }
        
        //存入 cell
        protected override void SetPoolsObj(GameObject cell)
        {
            if (cell != null)
            {
                m_RemoveItemCallBack?.Invoke(cell, -1);
                
                base.SetPoolsObj(cell);
            }
        }

        //回调
        protected void Func(Action<GameObject, int> func, GameObject selectObject, bool isUpdate = false)
        {
            int num = int.Parse(selectObject.name);
            func?.Invoke(selectObject, num);
        }

        protected virtual void DisposeAll()
        {
            m_RefreshItemCallBack = null;
            m_FuncGetPrefabTemplate = null;
            // 释放Prefab资源
            PrefabPath = null;
            Items = null;
            ItemsMap = null;
        }

        public virtual void Clear()
        {
            ShowList(0);
        }

        protected virtual bool IsLargeEnough()
        {
            bool enough = false;
            
            if(m_Direction == e_Direction.Vertical)
            {
                enough = m_ContentHeight > m_scrollViewRectTransRect.height * 2f;
            }
            else
            {
                enough = m_ContentWidth > m_scrollViewRectTransRect.width * 2f;
            }

            return enough;
        }

        protected virtual void Update()
        {
            if (m_CanAutoScroll && IsLargeEnough())
            {
                if (!m_IsDrag)
                {
                    if (!m_autoScrolling && m_ScrollRect.velocity.sqrMagnitude < 0.1f)
                    {
                        m_autoScrolling = true;
                        _jumpIndex = -2;
                    }

                    if (m_autoScrolling)
                    {
                        MoveContent(m_AutoScrollSpeed * Time.deltaTime);
                    }
                }
            }
        }

        protected virtual void LateUpdate()
        {
            if (m_ContentRectTrans == null)
            {
                return;
            }
            
            if (m_CanAutoScroll && IsLargeEnough())
            {   
                if (!m_IsDrag)
                {
                    Vector2 offset =CheckItemIsOutRangeForAutoScroll(null);
                    OnCheckItemOutRangeEnd(offset);
                }
            }
            else
            {
                if (m_Dirty)
                {
                    m_Dirty = !CheckItemIsOutRange();
                }
            }
        }

        protected virtual void OnCheckItemOutRangeEnd(Vector2 offset)
        {
        }

        protected void OnDestroy()
        {
            DisposeAll();
        }

        //-> FlipCircularScrollView 函数
        public virtual void SetToPageIndex(int index) { }
        public virtual void SetToPageIndex(int index , bool teleport = false) { }

        
        protected Vector2 _lastPos;
        protected int _curOffset = 0;
        protected int _jumpIndex = -2; //在拖动的时候无效
        protected PointerEventData _curEventData;
        
        public virtual void OnBeginDrag(PointerEventData eventData)
        {
            if (!m_ScrollRect.enabled)
            {
                return;
            }

            _curEventData = eventData;
            _jumpIndex = -2;
            m_IsDrag = true;
            m_autoScrolling = false;
            _lastPos = eventData.position;
        }

        public virtual void OnDrag(PointerEventData eventData)
        {
            _curEventData = eventData;
            _curOffset = 0;
            
            if (!m_ScrollRect.enabled)
            {
                return;
            }

            if(m_Direction == e_Direction.Vertical && eventData.position.y > _lastPos.y
               || m_Direction == e_Direction.Horizontal && eventData.position.x < _lastPos.x)
            {
                //向上滑动或向左滑动
                _curOffset = 1;
            }
            else if(m_Direction == e_Direction.Vertical && eventData.position.y < _lastPos.y
                    || m_Direction == e_Direction.Horizontal && eventData.position.x > _lastPos.x)
            {
                //向下滑动或向右滑动
                _curOffset = -1;
            }

            _lastPos = eventData.position;

            if (m_CanAutoScroll && IsLargeEnough())
            {
                CheckItemIsOutRangeForAutoScroll(eventData);
            }
        }

        public virtual void OnEndDrag(PointerEventData eventData)
        {
            _curEventData = eventData;
            m_IsDrag = false;

            if (!m_ScrollRect.enabled)
            {
                return;
            }

            if (!m_CanAutoScroll)
            {
                Vector3 listP = m_ContentRectTrans.anchoredPosition;
                Vector3 contentSize = m_ContentRectTrans.sizeDelta;
                
                if(m_Direction == e_Direction.Vertical)
                {
                    if (listP.y < -100)
                    {
                        //下拉到顶
                        OnReleaseTopCallback?.Invoke();
                    }
                
                    if (contentSize.y -listP.y < m_scrollViewRectTransRect.height - 100)
                    {
                        //上拉到底
                    
                        OnReleaseDownCallback?.Invoke();
                    }
                }
            }
        }

        protected void OnDragListener(Vector2 value)
        {
            if (m_ShowTopTipCallBack == null && m_ShowBottomTipCallBack == null)
            {
                return;
            }
            
            if(m_Direction == e_Direction.Vertical)
            {
                if (m_ContentHeight - m_scrollViewRectTransRect.height < 10)
                {
                    m_ShowTopTipCallBack?.Invoke(false);
                    m_ShowBottomTipCallBack?.Invoke(false);
                    return;
                }
            }
            else
            {
                if (m_ContentWidth - m_scrollViewRectTransRect.width < 10)
                {
                    m_ShowTopTipCallBack?.Invoke(false);
                    m_ShowBottomTipCallBack?.Invoke(false);
                    return;
                }
            }

            Vector2 curContentPos = m_ContentRectTrans.anchoredPosition;
            if(m_Direction == e_Direction.Vertical)
            {
                m_ShowBottomTipCallBack?.Invoke(curContentPos.y + m_scrollViewRectTransRect.height < m_ContentHeight - m_ShowTipOffset);
                m_ShowTopTipCallBack?.Invoke(curContentPos.y > m_ShowTipOffset);
            }
            else
            {
                m_ShowBottomTipCallBack?.Invoke(-curContentPos.x + m_scrollViewRectTransRect.height < m_ContentHeight - m_ShowTipOffset);
                m_ShowTopTipCallBack?.Invoke(curContentPos.y < -m_ShowTipOffset);
            }
        }
        
        protected void MoveContent(float offset)
        {
            Vector2 curContentPos = m_ContentRectTrans.anchoredPosition;
                    
            if(m_Direction == e_Direction.Vertical)
            {
                m_ContentRectTrans.anchoredPosition = new Vector2(curContentPos.x, curContentPos.y + offset);
            }
            else
            {
                m_ContentRectTrans.anchoredPosition = new Vector2(curContentPos.x - offset, curContentPos.y);
            }

            m_Dirty = true;
        }

        protected Vector2 GetSpecificCellPos(int index)
        {
            if (index >= m_CellInfos.Count)
            {
                return Vector2.zero;
            }
            
            var cellInfo = m_CellInfos[index];
            
            float offset = 0f;
                
            if(m_Direction == e_Direction.Vertical)
            {
                offset = -m_ContentHeight * cellInfo.pageIdx;
            }
            else
            {
                offset = m_ContentWidth * cellInfo.pageIdx;
            }
                
            if(m_Direction == e_Direction.Vertical)
            {
                return new Vector2(m_ContentRectTrans.anchoredPosition.x, -(cellInfo.pos.y + offset));
            }
            
            return new Vector2(-(cellInfo.pos.x + offset), m_ContentRectTrans.anchoredPosition.y);
        }
        
        //以下是Tip展开要用的公用的部分
        
        [HideInInspector]public GameObject m_ExpandTips;
        
        protected float m_ExpandTipsHeight;
        protected float m_ExpandTipsWidth;
        protected bool m_IsExpandTip = false;
        protected bool m_bNeedDynamicGetTipObj = false;
        
        //给cell item本身加上可以点击的button，响应展开tipobj的函数
        private Dictionary<int, bool> isAddedListener = new Dictionary<int, bool>();
        private bool bNeedAddClickEvent = true;
        private int m_curTipPrefabInstanceId = -1;
        
        protected virtual void OnClickCell(GameObject cell)
        {
        }
        
        protected void InitForTipExpand()
        {
            ResetExpandTipState();
            m_bNeedDynamicGetTipObj = !m_ExpandTips;
            
            if (m_ExpandTips)
            {
                //可以后绑定
                UIUtils.SetActive(m_ExpandTips, false);

                var rectTrans = m_ExpandTips.GetComponent<RectTransform>();
                rectTrans.pivot = new Vector2(0, 1);
                rectTrans.anchorMin = new Vector2(0, 1);
                rectTrans.anchorMax = new Vector2(0, 1);
                rectTrans.anchoredPosition = new Vector2(0, 0);

                var rect = rectTrans.rect;
                m_ExpandTipsHeight = rect.height;
                m_ExpandTipsWidth = rect.width;
            }
        }

        protected virtual void ResetExpandTipState()
        {
            m_IsExpandTip = false;
            UIUtils.SetActive(m_ExpandTips, false);
        }
        
        protected void AddCellClickListener(GameObject cell)
        {
            if (bNeedAddClickEvent)
            {
                int instanceId = cell.GetInstanceID();

                if (!isAddedListener.ContainsKey(instanceId))
                {
                    Button button = cell.GetComponent<Button>();

                    if (button)
                    {
                        button.onClick.AddListener(delegate () { OnClickCell(cell); });
                        isAddedListener.Add(instanceId, true);
                    }
                    else
                    {
                        bNeedAddClickEvent = false;
                    }
                }
            }
        }

        protected void CheckTipPrefabObj(string prefabPath)
        {
            if (!m_DynamicPrefabDic.TryGetValue(prefabPath, out var prefabTemplate))
            {
#if BEEWORD_DH_ONLINE
                prefab = AssetsManager.LoadAssetSync<GameObject>(prefabPath);
                m_DynamicPrefabDic.Add(prefabPath, prefab);
                
                //check prefab
                var rectTrans = prefabTemplate.transform as RectTransform;
                rectTrans.pivot = new Vector2(0, 1);
                rectTrans.anchorMin = new Vector2(0, 1);
                rectTrans.anchorMax = new Vector2(0, 1);
#else
                return;
#endif
            }
            
            if (prefabTemplate)
            {
                int instanceId = prefabTemplate.GetInstanceID();

                if (instanceId != m_curTipPrefabInstanceId)
                {
                    SetPoolsObj(m_ExpandTips);
                    m_curTipPrefabInstanceId = instanceId;
                    m_ExpandTips = GetPoolsObj(prefabTemplate, m_Content.transform);
                        
                    var rectTrans = m_ExpandTips.transform as RectTransform;
                    var rect = rectTrans.rect;
                    m_ExpandTipsHeight = rect.height;
                    m_ExpandTipsWidth = rect.width;
                }
            }
        }
    }
}