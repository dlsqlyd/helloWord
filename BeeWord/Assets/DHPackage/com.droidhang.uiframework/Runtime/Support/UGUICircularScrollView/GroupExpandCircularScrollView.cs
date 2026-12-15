//*****************************-》 可收展 循环列表 《-****************************
//初始化:
//       Init()
//刷新列表:
//      ShowList(List<int>)
//回调:
//Func(GameObject = 收展按钮, GameObject = Cell, int = 收展按钮索引 Index, int = 子cell索引) 
//OnClickCell(GameObject = Cell, int = Index)    //点击Cell 

using System;
using System.Collections.Generic;
using DHFramework;
using UnityEngine;
using UnityEngine.UI;

namespace DH.UIFramework
{
    public class GroupExpandCircularScrollView : UICircularScrollView
    {
        public GameObject m_ExpandButton;
        public bool m_IsExpand = true;
        public bool m_HasExpandTip = false; //是否有展开提示的需求
        public float m_TipsSpacing;

        private float m_ExpandButtonWidth;
        private float m_ExpandButtonHeight;

        //展开信息
        class ExpandInfo : IReference
        {
            public Vector3 buttonPos;
            public GameObject button;
            public bool isExpand; 
            public List<CellInfo> cellInfos;
            public List<int> inRangeIdxList = new List<int>();
            public float size; // 这个组的高度,只算的是cellInfos的size
            public int cellCount;
            public int needShowTipCellIndex = -1;
            
            public void RefreshButtonPos(Vector3 newPos)
            {
                buttonPos = newPos;
                
                if (button != null)
                {
                    button.transform.localPosition = newPos;
                }
            }

            public void Clear()
            {
                needShowTipCellIndex = -1;
                size = 0;
                cellCount = 0;
                button = null;
                inRangeIdxList.Clear();

                if (cellInfos != null)
                {
                    foreach (var cellInfo in cellInfos)
                    {
                        ReferencePool.Release(cellInfo);
                    }
                    
                    cellInfos.Clear();
                }
            }
        }
        
        private List<ExpandInfo> m_ExpandInfos = null;

        private Dictionary<GameObject, bool> m_IsAddedListener = new Dictionary<GameObject, bool>(); //用于 判断是否重复添加 点击事件

        //<Button的GO，Item的Go，button的序号，item的序号>
        public Action<GameObject, GameObject, int, int> m_FuncCallBackFunc;
        public Func<int, int, string> m_FuncGetCellPrefabTemplate;

        public void Init()
        {
            base.Init();
            m_CanAutoScroll = false;

            if (m_ExpandButton != null)
            {
                RectTransform rectTrans = m_ExpandButton.transform as RectTransform;

                rectTrans.pivot = new Vector2(0, 1);
                rectTrans.anchorMin = new Vector2(0, 1);
                rectTrans.anchorMax = new Vector2(0, 1);
                
                var rect = rectTrans.rect;
                m_ExpandButtonWidth = rect.width;
                m_ExpandButtonHeight = rect.height;
            }

            if (m_HasExpandTip)
            {
                InitForTipExpand();
            }
        }

        public void ShowList(List<int> numArray)
        {
            if (m_HasExpandTip)
            {
                ResetExpandTipState();
            }
            
            m_lastNormalizedPos = -1f;
            ClearCell(); //清除所有Cell
            
            int buttonCount = numArray.Count;

            bool isReset;
            if(m_IsListInited && m_ExpandInfos.Count == buttonCount)
            {
                isReset = false;
            }
            else
            {
                if (m_ExpandInfos == null)
                {
                    m_ExpandInfos = new List<ExpandInfo>();
                }
                else
                {
                    //过多的放回缓存池
                    if (m_ExpandInfos.Count > buttonCount)
                    {
                        for (int i = m_ExpandInfos.Count - 1; i >= buttonCount; --i)
                        {
                            var info = m_ExpandInfos[i];
                            
                            ReferencePool.Release(info);
                            m_ExpandInfos.RemoveAt(i);
                        }
                    }
                }
                
                isReset = true;
            }

            for (int k = 0; k < buttonCount; k++)
            {
                if (k >= m_ExpandInfos.Count)
                {
                    m_ExpandInfos.Add(ReferencePool.Acquire<ExpandInfo>());
                }
                
                //-> Button 物体处理
                GameObject button = GetPoolsButtonObj();
                button.name = k.ToString();
                Button buttonComponent = button.GetComponent<Button>();
                if (!m_IsAddedListener.ContainsKey(button) && buttonComponent != null)
                {
                    m_IsAddedListener[button] = true;
                    buttonComponent.onClick.AddListener(delegate () { OnClickExpand(button); });
                }
                button.transform.SetSiblingIndex(k);

                int count = numArray[k];

                //-> 存储数据
                ExpandInfo expandInfo = m_ExpandInfos[k];
                expandInfo.button = button;
                expandInfo.cellCount = count;
                ReSizeExpandInfoCellInfoList(expandInfo);
                expandInfo.isExpand = isReset ? m_IsExpand : expandInfo.isExpand;
                
                float cellSize = m_Direction == e_Direction.Vertical ? m_CellObjectHeight : m_CellObjectWidth;
                expandInfo.size = (cellSize + m_SpacingY) * Mathf.CeilToInt((float)count / m_Row);
                Func(m_FuncCallBackFunc, button, null);
                
                expandInfo.isExpand = !expandInfo.isExpand;
                OnButtonExpand(k, true);
            }

            UpdateContentSize();
            m_IsListInited = true;
        }
        
        public void RefreshSingleItem(int groupNum, int index)
        {
            if (m_ScrollRect == null)
            {
                return;
            }

            if (groupNum < 0 || groupNum >= m_ExpandInfos.Count)
            {
                return;
            }
            
            ExpandInfo expandInfo = m_ExpandInfos[groupNum];
            
            if(!expandInfo.isExpand)
            {
                return;
            }

            if (index >= expandInfo.cellCount)
            {
                return;
            }

            if (index < 0) //刷新group button
            {
                Func(m_FuncCallBackFunc, expandInfo.button, null);
                return;
            }
            
            CellInfo cellInfo = expandInfo.cellInfos[index];
            
            float rangePos = m_Direction == e_Direction.Vertical ? cellInfo.pos.y : cellInfo.pos.x;
            if(!IsOutRange(rangePos) && cellInfo.obj)
            {
                Func(m_FuncCallBackFunc, expandInfo.button, cellInfo.obj);
            }
        }
        
        public bool IsGroupExpand(int groupNum)
        {
            if (groupNum < 0 || groupNum >= m_ExpandInfos.Count)
            {
                return false;
            }
            
            ExpandInfo expandInfo = m_ExpandInfos[groupNum];

            return expandInfo.isExpand;
        }

        public void Jump2SpecificItem(int groupNum, int index)
        {
            if (groupNum < 0 || groupNum >= m_ExpandInfos.Count)
            {
                Jump2Start();
                return;
            }
            
            if (m_ScrollRect == null)
            {
                return;
            }
            
            m_ScrollRect.velocity = Vector2.zero;
            
            ExpandInfo expandInfo = m_ExpandInfos[groupNum];
            Vector3 targetPos = Vector3.zero;
            
            if(!expandInfo.isExpand)
            {
                targetPos = expandInfo.buttonPos;
            }
            else
            {
                if (index < 0 || index >= expandInfo.cellCount)
                {
                    index = 0;
                }
                
                CellInfo cellInfo = expandInfo.cellInfos[index];
                targetPos = cellInfo.pos;
            }
            
            if(m_Direction == e_Direction.Vertical)
            {
                m_ContentRectTrans.anchoredPosition = new Vector2(m_ContentRectTrans.anchoredPosition.x, -targetPos.y);
            }
            else
            {
                m_ContentRectTrans.anchoredPosition = new Vector2(-targetPos.x, m_ContentRectTrans.anchoredPosition.y);
            }
        }

        public void ExpandGroup(int groupIdx)
        {
            ExpandOrShrinkGroup(groupIdx, false);
        }

        public void ShrinkGroup(int groupIdx)
        {
            if (groupIdx < 0 || groupIdx >= m_ExpandInfos.Count)
            {
                return;
            }

            var info = m_ExpandInfos[groupIdx];

            if (!info.isExpand) //已经收回了，就不处理了
            {
                return;
            }
            
            ExpandOrShrinkGroup(groupIdx, true);
        }

        public override void Clear()
        {
            ClearCell();
        }

        protected override void DisposeAll()
        {
            base.DisposeAll();
            m_FuncCallBackFunc = null;
        }

        protected override void LateUpdate()
        {
            if (m_ContentRectTrans == null)
            {
                return;
            }
            
            if (m_Dirty)
            {
                m_Dirty = !CheckItemIsOutRange();
            }
        }

        protected override void ResetAllCellPos()
        {
            if (!m_IsListInited)
            {
                return;
            }
            
            var buttonCount = m_ExpandInfos.Count;
            
            for (int i = 0; i < buttonCount; ++i)
            {
                //-> 存储数据
                ExpandInfo expandInfo = m_ExpandInfos[i];
                
                float cellSize = m_Direction == e_Direction.Vertical ? m_CellObjectHeight : m_CellObjectWidth;
                expandInfo.size = (cellSize + m_SpacingY) * Mathf.CeilToInt((float)expandInfo.cellCount / m_Row);
                expandInfo.isExpand = !expandInfo.isExpand;
                
                OnButtonExpand(i, true);
            }
            
            UpdateContentSize();
        }

        protected override bool CheckItemIsOutRange()
        {
            for(int k = 0, length = m_ExpandInfos.Count; k < length; k++)
            {
                //收集显示范围内的index
                int kIdx = k;
     
                ExpandInfo expandInfo = m_ExpandInfos[kIdx];
                if(!expandInfo.isExpand)
                {
                    continue;
                }

                expandInfo.inRangeIdxList.Clear();
                int count = expandInfo.cellCount;
                
                for(int i = 0; i < count; i++)
                {
                    CellInfo cellInfo = expandInfo.cellInfos[i];
                    float rangePos = m_Direction == e_Direction.Vertical ? cellInfo.pos.y : cellInfo.pos.x;
                    if(!IsOutRange(rangePos))
                    {
                        expandInfo.inRangeIdxList.Add(i);
                    }
                    else
                    {
                        GameObject obj = cellInfo.obj;
                    
                        //把超出范围的cell 扔进 poolsObj里
                        if (obj)
                        {
                            SetPoolsObj(obj);
                            cellInfo.Clear();
                        }
                    }
                }
            }
            
            for(int k = 0, length = m_ExpandInfos.Count; k < length; k++)
            {
                //收集显示范围内的index
                int kIdx = k;
     
                ExpandInfo expandInfo = m_ExpandInfos[kIdx];
                if(!expandInfo.isExpand)
                {
                    continue;
                }
                
                var cellList = expandInfo.cellInfos;
                bool bAllChecked = true;

                for (int i = 0; i < expandInfo.inRangeIdxList.Count; ++i)
                {
                    int idx = expandInfo.inRangeIdxList[i];
                
                    CellInfo cellInfo = cellList[idx];
                    GameObject obj = cellInfo.obj;
                    Vector3 pos = cellInfo.pos;

                    if (obj == null)
                    {
                        //优先从 poolsObj中 取出 （poolsObj为空则返回 实例化的cell）
                        GameObject cell = GetCellObj(kIdx, idx);

                        if (cell == null)
                        {
                            return false;
                        }

                        if (m_HasExpandTip)
                        {
                            AddCellClickListener(cell);
                        }
                        
                        cellInfo.obj = cell;
                        cellInfo.RefreshObjPos(pos);
                        cell.name = kIdx + "-" + idx;
                        
                        Func(m_FuncCallBackFunc, expandInfo.button, cell);

                        if (!HasItemsInPoolByInstance(cell))
                        {
                            bAllChecked = i == (expandInfo.inRangeIdxList.Count - 1);
                            if (idx == m_Row - 1)
                            {
                                break; //一帧实例化一行对象
                            }
                        }
                    }

                    //刷新位置
                    cellInfo.RefreshObjPos(pos);
                }

                if (!bAllChecked)
                {
                    return false;
                }
            }

            return true;
        }

        //清除所有Cell (扔到对象池)
        private void ClearCell()
        {
            if (!m_IsListInited || m_ExpandInfos == null) return;

            for (int i = 0, length = m_ExpandInfos.Count; i < length; i++)
            {
                ClearOneExpandInfo(m_ExpandInfos[i]);
            }
        }

        private void UpdateContentSize()
        {
            float contentSize = 0f;
            int buttonCount = m_ExpandInfos.Count;
            
            if(m_Direction == e_Direction.Vertical)
            {
                contentSize = (m_SpacingY + m_ExpandButtonHeight) * buttonCount + m_PaddingBottom + m_PaddingTop;
            }
            else
            {
                contentSize = (m_SpacingX + m_ExpandButtonWidth) * buttonCount + m_PaddingRight + m_PaddingLeft;
            }

            if (m_HasExpandTip && lastClickGroupIndex >= 0 && lastClickGroupIndex < m_ExpandInfos.Count)
            {
                var groupInfo = m_ExpandInfos[lastClickGroupIndex];
                if (groupInfo.isExpand)
                {
                    //说明是展示tip的所在行最后一个
                    if (m_Direction == e_Direction.Vertical)
                    {
                        contentSize += m_ExpandTipsHeight + m_TipsSpacing + m_SpacingY;
                    }
                    else
                    {
                        contentSize += m_ExpandTipsWidth + m_TipsSpacing + m_SpacingX;
                    }
                }
            }
            
            for (int i = 0; i < buttonCount; ++i)
            {
                var info = m_ExpandInfos[i];

                if (info.isExpand)
                {
                    contentSize += info.size;
                }
            }
            
            bool bContentInView = false;
            if(m_Direction == e_Direction.Vertical)
            {
                bContentInView = contentSize < m_scrollViewRectTransRect.height;
                m_ContentRectTrans.sizeDelta = new Vector2(m_ContentRectTrans.sizeDelta.x, contentSize);
            }
            else
            {
                bContentInView = contentSize < m_scrollViewRectTransRect.width;
                m_ContentRectTrans.sizeDelta = new Vector2(contentSize, m_ContentRectTrans.sizeDelta.y);
            }

            if (!m_CanDragInView)
            {
                m_ScrollRect.enabled = !bContentInView;
            }
            
            m_Dirty = true;
        }

        //清除所有Cell (扔到对象池)
        private void ClearOneExpandInfo(ExpandInfo info)
        {
            if (info == null)
            {
                return;
            }
            
            if (info.button != null)
            {
                SetPoolsButtonObj(info.button);
                info.button = null;
            }

            if (info.cellInfos != null)
            {
                for (int j = 0, count = info.cellInfos.Count; j < count; j++)
                {
                    if (info.cellInfos[j] != null && info.cellInfos[j].obj != null)
                    {
                        SetPoolsObj(info.cellInfos[j].obj);
                    } 
                }
            }

            info.Clear();
        }

        //收展按钮 点击事件
        private void OnClickExpand(GameObject button)
        {
            int index = int.Parse(button.name);
            ExpandOrShrinkGroup(index);
        }
        
        private void ExpandOrShrinkGroup(int index, bool canShrink = true)
        {
            if (index < 0 || index >= m_ExpandInfos.Count)
            {
                return;
            }

            var info = m_ExpandInfos[index];

            if (!canShrink && info.isExpand) //不允许收回但已经展开了，就不处理了
            {
                return;
            }
            
            bool targetExpand = !info.isExpand;
            if (!targetExpand) //要收起来
            {
                if(m_HasExpandTip && lastClickGroupIndex == index)
                {
                    info.needShowTipCellIndex = lastClickCellIndex;
                    base.ResetExpandTipState();
                }
                else
                {
                    info.needShowTipCellIndex = -1;
                }
            }
            else
            {
                if (info.needShowTipCellIndex > 0)
                {
                    int cellIndex = info.needShowTipCellIndex;
                    info.needShowTipCellIndex = -1;
                    info.isExpand = true;
                    ShowCellTip(index, cellIndex, false);
                    return;
                }
            }
            
            OnButtonExpand(index);
            UpdateContentSize();
            
            if (index > 0 && index == m_ExpandInfos.Count - 1 && info.isExpand && info.cellCount > 0) //点击的是最后一个并且要展开
            {
                var cellInfo = info.cellInfos[0];
                float rangePos = m_Direction == e_Direction.Vertical ? cellInfo.pos.y : cellInfo.pos.x;
                float spacing = m_Direction == e_Direction.Vertical ? m_SpacingY : m_SpacingX;

                if (IsOutRange(rangePos))
                {
                    MoveContent(cellInfo.itemSize + spacing);
                }
            }
        }
        
        public void OnButtonExpand(int index, bool bForInit = false)
        {
            m_Dirty = true;
            bool expand = !m_ExpandInfos[index].isExpand;
            m_ExpandInfos[index].isExpand = expand;

            int beforeCellCount = 0;
            float pos = 0;
            float rowPos = 0;
            Vector3 showTipOffset = Vector3.zero;

            //-> 重新计算坐标 并 显示处理
            for (int k = 0, length = m_ExpandInfos.Count; k < length; k++)
            {
                ExpandInfo expandInfo = m_ExpandInfos[k];
                int count = expandInfo.cellCount;

                if (lastClickGroupIndex == k)
                {
                    //说明是展示tip的所在行最后一个
                    if (m_Direction == e_Direction.Vertical)
                    {
                        showTipOffset.y += m_IsExpandTip ? -(m_ExpandTipsHeight + m_TipsSpacing): 0;
                    }
                    else
                    {
                        showTipOffset.x += m_IsExpandTip ? m_ExpandTipsWidth + m_TipsSpacing : 0;
                    }
                }

                if (k >= index)
                {
                    //-> 计算 按钮位置
                    GameObject button = expandInfo.button;
                    if (button == null)
                    {
                        continue;
                    }

                    var buttonPos = Vector3.zero;
                    if (m_Direction == e_Direction.Vertical)
                    {
                        pos = m_ExpandButtonHeight * k + m_SpacingY * k;
                        pos += (m_CellObjectHeight + m_SpacingY) * Mathf.CeilToInt((float) beforeCellCount / m_Row);
                        buttonPos = new Vector3(0, -pos, 0);
                    }
                    else
                    {
                        pos = m_ExpandButtonWidth * k + m_SpacingY * k;
                        pos += (m_CellObjectWidth + m_SpacingX) * Mathf.CeilToInt((float) beforeCellCount / m_Row);
                        buttonPos = new Vector3(pos, 0, 0);
                    }

                    buttonPos += new Vector3(m_PaddingLeft, -m_PaddingTop, 0);
                    
                    if (lastClickGroupIndex >= 0 && k > lastClickGroupIndex)
                    {
                        buttonPos += showTipOffset;
                    }
                    
                    expandInfo.RefreshButtonPos(buttonPos);

                    int tipRowNum = -1;
                    if (lastClickGroupIndex == k)
                    {
                        tipRowNum = lastClickCellIndex / m_Row;
                    }

                    for (int i = 0; i < count; i++)
                    {
                        //-> 按钮 收 状态时
                        if (!expandInfo.isExpand)
                        {
                            if (expandInfo.cellInfos[i] != null && expandInfo.cellInfos[i].obj != null)
                            {
                                SetPoolsObj(expandInfo.cellInfos[i].obj);
                                m_ExpandInfos[k].cellInfos[i].Clear();
                            }

                            continue;
                        }

                        CellInfo cellInfo = expandInfo.cellInfos[i];

                        if (cellInfo == null)
                        {
                            continue;
                        }

                        cellInfo.itemSize = m_Direction == e_Direction.Vertical ? m_CellObjectHeight : m_CellObjectWidth;
                        
                        var rowNum = i / m_Row;
                        Vector3 newCellPos;
                        // * -> 计算每个Cell坐标
                        if (m_Direction == e_Direction.Vertical)
                        {
                            pos = m_CellObjectHeight * rowNum + m_SpacingY * rowNum;
                            pos += (m_ExpandButtonHeight + m_SpacingY) * (k + 1);
                            pos += (m_CellObjectHeight + m_SpacingY) * Mathf.CeilToInt((float) beforeCellCount / m_Row);
                            rowPos = m_CellObjectWidth * (i % m_Row) + m_SpacingX * (i % m_Row);
                            newCellPos = new Vector3(rowPos, -pos, 0);
                        }
                        else
                        {
                            pos = m_CellObjectWidth * rowNum + m_SpacingX * rowNum;
                            pos += (m_ExpandButtonWidth + m_SpacingX) * (k + 1);
                            pos += (m_CellObjectWidth + m_SpacingX) * Mathf.CeilToInt((float) beforeCellCount / m_Row);
                            rowPos = m_CellObjectHeight * (i % m_Row) + m_SpacingY * (i % m_Row);
                            newCellPos = new Vector3(pos, -rowPos, 0);
                        }

                        newCellPos += new Vector3(m_PaddingLeft, -m_PaddingTop, 0);
                        if (lastClickGroupIndex >= 0 && k > lastClickGroupIndex || lastClickGroupIndex == k && tipRowNum >= 0 && rowNum > tipRowNum)
                        {
                            newCellPos += showTipOffset;
                        }

                        cellInfo.pos = newCellPos;

                        if (tipRowNum == rowNum && (i == count - 1 || (i + 1) / m_Row > tipRowNum))
                        {
                            //说明是展示tip的所在行最后一个
                            if (m_Direction == e_Direction.Vertical)
                            {
                                if (m_IsExpandTip)
                                {
                                    m_ExpandTips.transform.localPosition = new Vector3(m_PaddingLeft,
                                        newCellPos.y - cellInfo.itemSize - m_TipsSpacing, 0);
                                }
                            }
                            else
                            {
                                if (m_IsExpandTip)
                                {
                                    m_ExpandTips.transform.localPosition =
                                        new Vector3(newCellPos.x + cellInfo.itemSize + m_TipsSpacing, m_PaddingTop, 0);
                                }
                            }
                        }
                    }

                    if (bForInit)
                    {
                        break;
                    }
                }
                
                if (m_ExpandInfos[k].isExpand)
                {
                    beforeCellCount += Mathf.CeilToInt((float)count / m_Row) * m_Row;
                }
            }
        }

        protected override void ScrollRectListener(Vector2 value)
        {
            if (m_ExpandInfos == null) return;

            float normalizedPos = m_Direction == e_Direction.Vertical ? value.y : value.x;

            if (Mathf.Abs(m_lastNormalizedPos - normalizedPos) < 0.0001f)
            {
                return;
            }

            bool bReverse = m_lastNormalizedPos > -1f && normalizedPos > m_lastNormalizedPos;

            if (normalizedPos > 0 && normalizedPos < 1f) //只记录有效的位置
            {
                m_lastNormalizedPos = normalizedPos;
            }

            m_Dirty = true;
        }

        //取出 cell
        protected GameObject GetCellObj(int groupNum, int idx)
        {
            if (m_FuncGetCellPrefabTemplate != null)
            {
                var prefabTemplate = m_FuncGetCellPrefabTemplate(groupNum, idx);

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

        //取出 button
        private GameObject GetPoolsButtonObj()
        {
            return GetPoolsObj(m_ExpandButton, m_Content.transform);
        }
        
        //存入 button
        private void SetPoolsButtonObj(GameObject button)
        {
            base.SetPoolsObj(button);
        }
        
        string[] defaultObjName = { "1", "-2" };
        
        private void Func(Action<GameObject, GameObject, int, int> callbackFunc, GameObject button, GameObject selectObject)
        {
            if (callbackFunc == null)
            {
                return; //没有注册函数就没必要做一些解析工作
            }

            string[] objName = defaultObjName;
            if (selectObject != null)
            {
                objName = (selectObject.name).Split('-');
            }
            
            int buttonNum = int.Parse(button.name) + 1;
            int num = int.Parse(objName[1]) + 1;

            callbackFunc.Invoke(button, selectObject, buttonNum, selectObject != null ? num : -1);
        }
        
        private void ReSizeExpandInfoCellInfoList(ExpandInfo info)
        {
            if (info.cellInfos == null)
            {
                info.cellInfos = new List<CellInfo>();
            }
                
            if (info.cellInfos.Count > info.cellCount)
            {
                for (int i = info.cellInfos.Count - 1; i >= info.cellCount; --i)
                {
                    CellInfo tmpCell = info.cellInfos[i];
                    if (tmpCell.obj != null)
                    {
                        SetPoolsObj(tmpCell.obj);
                    }
                    
                    ReferencePool.Release(tmpCell);
                    info.cellInfos.RemoveAt(i);
                }
            }

            for (int i = 0; i < info.cellCount; ++i)
            {
                if (i >= info.cellInfos.Count)
                {
                    info.cellInfos.Add(ReferencePool.Acquire<CellInfo>());
                }
            }
        }
        
        //和tip提示展开有关

        public Action<GameObject, int, int> m_FuncOnClickCallBack;
        public Func<int, int, string> m_FuncTipPrefabTemplate;
        
        private int lastClickGroupIndex = -1;
        private int lastClickCellIndex = -1;
        

        protected override void ResetExpandTipState()
        {
            base.ResetExpandTipState();
            lastClickGroupIndex = -1;
            lastClickCellIndex = -1;
        }
        
        protected override void OnClickCell(GameObject cell)
        {
            string[] objName = cell.name.Split('-');
            
            lastClickGroupIndex = int.Parse(objName[0]);
            lastClickCellIndex = int.Parse(objName[1]);

            ShowCellTip(int.Parse(objName[0]), int.Parse(objName[1]));
        }
        
        /// <summary>
        /// 点击展开tips提示
        /// </summary>
        /// <param name="cellIndex">从0开始</param>
        public void ShowCellTip(int groupIndex, int cellIndex, bool canShrink = true)
        {
            if (!m_HasExpandTip)
            {
                return;
            }
            
            var groupInfo = m_ExpandInfos[groupIndex];
            if (groupInfo != null)
            {
                if (!groupInfo.isExpand)
                {
                    return;
                }

                bool bSameCell = lastClickGroupIndex == groupIndex && cellIndex == lastClickCellIndex;
                if (m_IsExpandTip && !canShrink && bSameCell)
                {
                    return;
                }

                if (bSameCell || !m_IsExpandTip)
                {
                    m_IsExpandTip = !m_IsExpandTip;
                }

                if (m_bNeedDynamicGetTipObj)
                {
                    CheckDynamicTipObj(groupIndex, cellIndex);
                }
                
                m_HasExpandTip = m_ExpandTips;
                if (!m_HasExpandTip)
                {
                    ResetExpandTipState();
                }

                UIUtils.SetActive(m_ExpandTips, m_IsExpandTip);
                
                int beginIndex = lastClickGroupIndex;
                beginIndex = beginIndex < 0 || lastClickGroupIndex > groupIndex ? groupIndex : beginIndex;
                lastClickGroupIndex = groupIndex;
                lastClickCellIndex = cellIndex;

                for (int i = beginIndex; i < m_ExpandInfos.Count; ++i)
                {
                    var curGroup = m_ExpandInfos[i];
                    curGroup.needShowTipCellIndex = -1;
                    curGroup.isExpand = !curGroup.isExpand;
                    OnButtonExpand(i, true);
                }
            
                if(m_IsExpandTip && m_FuncOnClickCallBack != null)
                {
                    m_FuncOnClickCallBack(m_ExpandTips, groupIndex + 1, cellIndex + 1); //刷新tips
                }

                UpdateContentSize();
            }
        }

        //取Tip对应的prefab
        protected void CheckDynamicTipObj(int groupIndex, int cellIndex)
        {
            if (m_FuncTipPrefabTemplate != null)
            {
                var prefabTemplate = m_FuncTipPrefabTemplate(groupIndex, cellIndex);
                CheckTipPrefabObj(prefabTemplate);
            }
        }
    }
}

