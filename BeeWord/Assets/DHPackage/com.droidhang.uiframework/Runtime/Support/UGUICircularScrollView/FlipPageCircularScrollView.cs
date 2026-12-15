//*****************************-》 滑动翻页 循环列表 《-****************************
//刷新列表:
//      ShowList(int = 数量)
//回调:
// 1: Func(cell, index)  //列表刷新回调

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DH.UIFramework
{
    public enum NavAlignment
    {
        Left = 0,
        Middle = 1,
        Right = 2
    }
    
    public class FlipPageCircularScrollView : UICircularScrollView
    {
        public int m_OnePageCount = 1;
        public float m_SlideSpeed = 5;
        public bool m_Teleport = false;
        public bool m_IsMaxRange = false;
        public bool m_CanDragScrollView = true;
        public bool m_IsOpenNavIcon = false;
        public GameObject m_NavNormalPrefab;
        public GameObject m_NavSelectedPrefab;
        public float m_NavSpacing = 5.0f;
        public Transform m_ObjNavigationParent;
        public NavAlignment m_CurNavAlignment = NavAlignment.Middle;

        private float m_NavNormalSizeX = 20;
        private float m_NavSelectSizeX = 40;
        private int m_AllPageCount;          //总页数
        private int m_NowIndex = 0;          //当前位置索引
        private int m_LastIndex = -1;        //上一次的索引
        private Vector2 m_TargetPos;       //滑动的目标位置  
        private bool m_Lerping = false;
        private float m_LastAutoFlipTime = 0f;

        private List<Transform> m_NavNormalTransList = new List<Transform>();
        private Transform m_NavSelectedTrans;

        protected new Action<int> m_FuncOnClickCallBack;
        public new Action<int> m_FuncPageMoveEndCallBack;
        public override void Init()
        {
            base.Init();
            m_ScrollRect.enabled = m_CanDragScrollView;
            
            if (Application.isPlaying)
            {
                if (!m_NavNormalPrefab || !m_NavSelectedPrefab)
                {
                    m_IsOpenNavIcon = false;
                }
                else
                {
                    var navNormalPrefabRt = m_NavNormalPrefab.transform as RectTransform;
                    if (!(navNormalPrefabRt is null)) m_NavNormalSizeX = navNormalPrefabRt.sizeDelta.x;

                    var navSelectedPrefabRt = m_NavSelectedPrefab.transform as RectTransform;
                    if (!(navSelectedPrefabRt is null)) m_NavSelectSizeX = navSelectedPrefabRt.sizeDelta.x;
                }
            }
        }

        public override void ShowList(int num, bool bJumpStart = false)
        {
            if (num == 0)
            {
                m_TargetPos = Vector2.zero;
                m_NowIndex = 0;
            }
            
            m_AllPageCount = num - m_OnePageCount + 1;
            base.ShowList(num);
            
            Jump2Start();
            ListPageValueInit();
            m_LastAutoFlipTime = Time.time;
        }

        public override void AddItems(int totalCount)
        {
            base.AddItems(totalCount);
            m_AllPageCount += totalCount;
            ListPageValueInit();
        }

        public override void InsertItems(int posIdx, int insertCount)
        {
            base.InsertItems(posIdx, insertCount);
            m_AllPageCount += insertCount;
            ListPageValueInit();
        }

        //翻页到某一页
        public override void SetToPageIndex(int index , bool teleport = false)
        {
            m_IsDrag = false;
            m_NowIndex = index - 1;
            m_NowIndex %= m_AllPageCount;
            m_Teleport = teleport ;
            
            m_TargetPos = GetSpecificCellPos(m_NowIndex);
            RefreshNavState(m_NowIndex);
            
            if (m_FuncOnClickCallBack != null)
            {
                Func(m_FuncOnClickCallBack, m_NowIndex);
            }

            m_Dirty = true;
        }
        
        //滑动事件
        protected override void RefreshDragInView(bool bContentInView)
        {
            if (m_CanDragScrollView && !m_CanDragInView)
            {
                m_ScrollRect.enabled = m_AllPageCount > 1;
            }
        }

        //每页比例  
        void ListPageValueInit()
        {
            m_NowIndex = 0;
            m_AllPageCount = m_MaxCount - m_OnePageCount + 1;

            if (m_IsOpenNavIcon && m_AllPageCount > 1)
            {
                if (!m_ObjNavigationParent)
                {
                    return;
                }

                if (!m_NavSelectedTrans)
                {
                    var normalObj = GameObject.Instantiate(m_NavSelectedPrefab, Vector3.zero, Quaternion.identity, m_ObjNavigationParent);
                    m_NavSelectedTrans = normalObj.transform;
                    m_NavSelectedTrans.localScale = Vector3.one;
                }

                // 生成normal状态的列表
                for (int i = 0; i < m_AllPageCount; ++i)
                {
                    if (i < m_NavNormalTransList.Count)
                    {
                        m_NavNormalTransList[i].gameObject.SetActive(true);
                    }
                    else
                    {
                        var normalObj = GameObject.Instantiate(m_NavNormalPrefab, Vector3.zero, Quaternion.identity, m_ObjNavigationParent);
                        var tmpTrans = normalObj.transform;
                        tmpTrans.localScale = Vector3.one;
                        m_NavNormalTransList.Add(tmpTrans);
                        
                        normalObj.name = i.ToString();
                        Button buttonComponent = normalObj.GetComponent<Button>();
                        if (buttonComponent != null)
                        {
                            int pageIdx = i + 1;
                            buttonComponent.onClick.AddListener(delegate () { OnNavButtonClick(pageIdx); });
                        }
                    }
                }

                RefreshNavState(0);
            }

            int idx = m_AllPageCount > 0 ? m_AllPageCount : 0;
            for (int i = idx; i < m_NavNormalTransList.Count; ++i)
            {
                m_NavNormalTransList[i].gameObject.SetActive(false);
            }
            
            if (m_FuncOnClickCallBack != null)
            {
                Func(m_FuncOnClickCallBack, m_NowIndex);
            }
        }

        protected override void Update()
        {
            if (!m_IsDrag)
            {
                if (m_ContentRectTrans == null) return;
                
                if (m_AllPageCount <= 1 || m_ScrollRect == null)
                {
                    return;
                }
                
                if ((m_ContentRectTrans.anchoredPosition - m_TargetPos).sqrMagnitude < 1f)
                {
                    m_ContentRectTrans.anchoredPosition = m_TargetPos;
                    if (m_Lerping)
                    {
                        m_LastAutoFlipTime = Time.time;
                        if (m_FuncPageMoveEndCallBack != null)
                        {
                            Func(m_FuncPageMoveEndCallBack, m_NowIndex);
                        }
                    }
                    m_Lerping = false;
                }
                else
                {
                    m_Lerping = true;
                }

                if (m_Lerping)
                {
                    if(m_Teleport)
                    {
                        m_ContentRectTrans.anchoredPosition = m_TargetPos;
                        m_Dirty = true;
                        m_Teleport = false ;
                    }
                    else
                    {
                        m_ContentRectTrans.anchoredPosition = Vector2.Lerp(m_ContentRectTrans.anchoredPosition, m_TargetPos, Time.deltaTime * m_SlideSpeed);
                        m_Dirty = true;
                    }
                }
                else if (m_CanAutoScroll && IsLargeEnough() && Time.time - m_LastAutoFlipTime > m_AutoScrollSpeed)
                {
                    float spaing = 0f;
                    if(m_Direction == e_Direction.Vertical)
                    {
                        spaing = m_SpacingY;
                    }
                    else
                    {
                        spaing = m_SpacingX;
                    }
                    
                    MoveContent(spaing + 20f);
                    CheckItemIsOutRangeForAutoScroll(null);
                    
                    m_NowIndex = GetNextIndex(1);
                    RefreshNavState(m_NowIndex);
                    _lastShowIndex = m_NowIndex;
                }
            }
        }

        protected override void OnCheckItemOutRangeEnd(Vector2 offset)
        {
            m_TargetPos -= offset;
        }

        protected override bool IsLargeEnough()
        {
            return m_AllPageCount > 1;
        }

        private int _lastShowIndex = 0;
        /// 拖动开始   
        public override void OnBeginDrag(PointerEventData eventData)
        {
            base.OnBeginDrag(eventData);
            _lastShowIndex = m_NowIndex;
        }

        public override void OnDrag(PointerEventData eventData)
        {
            base.OnDrag(eventData);
            
            if (m_AllPageCount <= 1 || m_ScrollRect == null)
            {
                return;
            }

            if (_curOffset == 0)
            {
                return;
            }
            
            int selectIdx = GetNextIndex(_curOffset);

            if (_lastShowIndex != selectIdx)
            {
                RefreshNavState(selectIdx);
                _lastShowIndex = selectIdx;
            }
        }

        /// 拖拽结束   
        public override void OnEndDrag(PointerEventData eventData)
        {
            base.OnEndDrag(eventData);
            
            if (m_AllPageCount <= 1 || m_ScrollRect == null)
            {
                return;
            }

            if (_curOffset == 0)
            {
                return;
            }
            
            m_ScrollRect.velocity = Vector2.zero;
            
            Vector2 tempPos = m_ContentRectTrans.anchoredPosition;

            if (m_IsMaxRange)
            {
                //获取拖动的值  
                var index = GetNearestIndex();
                m_TargetPos = GetSpecificCellPos(index);
                m_NowIndex = index;
                
                if (m_NowIndex != m_LastIndex && m_FuncOnClickCallBack != null)
                {
                    Func(m_FuncOnClickCallBack, m_NowIndex);
                }
                
                m_LastIndex = m_NowIndex;
            }
            else
            {
                Vector2 curPos = GetSpecificCellPos(m_NowIndex);
                int offset = 0;
                
                if(m_Direction == e_Direction.Vertical && tempPos.y > curPos.y
                || m_Direction == e_Direction.Horizontal && tempPos.x < curPos.x)
                {
                    offset = 1;
                }
                else if(m_Direction == e_Direction.Vertical && tempPos.y < curPos.y
                         || m_Direction == e_Direction.Horizontal && tempPos.x > curPos.x)
                {
                    offset = -1;
                }

                if (offset == 0)
                {
                    return;
                }
                
                m_NowIndex = GetNextIndex(offset);

                if (m_NowIndex != m_LastIndex && m_FuncOnClickCallBack != null)
                {
                    Func(m_FuncOnClickCallBack, m_NowIndex);
                }
                
                m_LastIndex = m_NowIndex;
            }

            RefreshNavState(m_NowIndex);
        }

        //翻页时的回调
        private void Func(Action<int> Func, int index)
        {
            if (Func == null)
                return;

            Func(index + 1);
        }

        public void ResetNavPosForEditor()
        {
            if (m_ObjNavigationParent)
            {
                m_AllPageCount = m_ObjNavigationParent.childCount;
                
                if (m_AllPageCount > 0)
                {
                    m_NavNormalTransList.Clear();
                    for (int i = 0; i < m_AllPageCount; ++i)
                    {
                        RectTransform childRect = m_ObjNavigationParent.GetChild(i) as RectTransform;

                        if (i == 0)
                        {
                            m_NavNormalSizeX = m_NavSelectSizeX = childRect.sizeDelta.x;
                        }
                        m_NavNormalTransList.Add(childRect);
                    }

                    RefreshNavState(-1);
                }
            }
        }

        private void RefreshNavState(int selectedIndex)
        {
            if (m_IsOpenNavIcon)
            {
                float totalLength = m_NavNormalSizeX * (m_AllPageCount - 1) + m_NavSelectSizeX + m_NavSpacing * (m_AllPageCount - 1);
                float lastPos = -totalLength / 2;

                switch (m_CurNavAlignment)
                {
                    case NavAlignment.Left:
                        lastPos = 0f;
                        break;
                    case NavAlignment.Middle:
                        lastPos = -totalLength / 2;
                        break;
                    case NavAlignment.Right:
                        lastPos = -totalLength;
                        break;
                }
                
                float lastOffset = 0f;
                
                for (int i = 0; i < m_AllPageCount; ++i)
                {
                    UIUtils.SetActive(m_NavNormalTransList[i], i != selectedIndex);
                    
                    var curTrans = m_NavSelectedTrans;
                    var curOffset = m_NavSelectSizeX;
                    
                    if (i != selectedIndex)
                    {   
                        curOffset = m_NavNormalSizeX;
                        curTrans = m_NavNormalTransList[i];
                    }

                    lastPos = lastPos + lastOffset + curOffset * 0.5f;
                    curTrans.localPosition = new Vector3(lastPos, 0, 0);
                    lastOffset = curOffset * 0.5f + m_NavSpacing;
                }
            }
        }

        private int GetNearestIndex()
        {
            Vector2 tempPos = m_ContentRectTrans.anchoredPosition;
            //获取拖动的值  
            var index = 0;
            float offset = (GetSpecificCellPos(index) - tempPos).sqrMagnitude;    //拖动的绝对值  
                
            for (int i = 1; i < m_CellInfos.Count; i++)
            {
                float temp = (tempPos - GetSpecificCellPos(i)).sqrMagnitude;
                    
                if (temp < offset)
                {
                    index = i;
                    offset = temp;
                }
            }

            return index;
        }
        
        private int GetNextIndex(int offset)
        {
            if (m_AllPageCount <= 1 || offset == 0)
            {
                return m_NowIndex;
            }
            
            int nextIndex = m_NowIndex;
            int checkIndex = m_NowIndex + offset;
            if (checkIndex == -1)
            {
                checkIndex = m_MaxCount - 1;
            }
            
            int checkItemIndex = offset > 0 ? checkIndex + m_OnePageCount - 1 : checkIndex;
            checkItemIndex %= m_CellInfos.Count;
            
            checkIndex %= m_MaxCount;
            int checkPageIdx = -1;

            while (checkIndex >= 0 && checkIndex < m_MaxCount)
            {
                if (checkItemIndex < m_CellInfos.Count)
                {
                    Vector3 pos = m_CellInfos[checkItemIndex].pos;
                    int pageIdx = m_CellInfos[checkItemIndex].pageIdx;
                    if (checkPageIdx >= 0 && (offset > 0 && pageIdx < checkPageIdx || offset < 0 && pageIdx > checkPageIdx))
                    {
                        break;
                    }

                    checkPageIdx = pageIdx;
                    
                    float rangePos = m_Direction == e_Direction.Vertical ? pos.y - m_ContentHeight * pageIdx : pos.x + m_ContentWidth * pageIdx;
                    
                    if (!IsOutRange(rangePos, m_CellInfos[checkItemIndex].itemSize))
                    {
                        nextIndex = checkIndex;
                        int finalItemIndex = checkItemIndex;

                        if (offset > 0)
                        {
                            finalItemIndex -= (m_OnePageCount - 1);

                            if (finalItemIndex < 0)
                            {
                                finalItemIndex += m_CellInfos.Count;
                            }
                        }
                        
                        m_TargetPos = GetSpecificCellPos(finalItemIndex);
                    }
                }
                
                checkItemIndex += offset;
                checkIndex += offset;
            }
            
            return nextIndex;
        }

        private void OnNavButtonClick(int pageIdx)
        {
            SetToPageIndex(pageIdx);
        }
    }
}

