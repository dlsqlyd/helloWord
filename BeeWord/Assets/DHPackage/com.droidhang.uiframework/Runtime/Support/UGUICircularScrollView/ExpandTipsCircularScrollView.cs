//*****************************-》 展开Tips 循环列表 《-****************************
//初始化:
//      Init()
//刷新列表:
//      ShowList(int = 数量, bJumpStart = 是否跳到开头)
//回调:
// 1: Func(cell, index)  //列表刷新回调
// 2: OnClickCell(cell, index) 点击Cell 回调

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DH.UIFramework
{
    public class ExpandTipsCircularScrollView : UICircularScrollView
    {
        public float m_TipsSpacing;
        public Action<GameObject, int> m_FuncOnClickCallBack;
        public Func<int, string> m_FuncTipPrefabTemplate;
        
        public override void Init()
        {
            base.Init();
            m_CanAutoScroll = false;
            
            InitForTipExpand();
        }

        protected override void ResetExpandTipState()
        {
            base.ResetExpandTipState();
            lastClickCellIndex = -1;
        }

        public override void ShowList(int num, bool bJumpStart = false)
        {
            base.ShowList(num, bJumpStart);

            ResetExpandTipState();
        }

        protected override void DisposeAll()
        {
            base.DisposeAll();
            
            m_FuncOnClickCallBack = null;
        }

        private int lastClickCellIndex = -1;

        protected override void OnClickCell(GameObject cell)
        {
            string curName = cell.name;
            int index = int.Parse(curName);
            ShowCellTip(index, true);
        }
        
        /// <summary>
        /// 点击展开tips提示
        /// </summary>
        /// <param name="cellIndex">从0开始</param>
        public void ShowCellTip(int index, bool canShrink = true)
        {
            if (m_IsExpandTip && !canShrink && index == lastClickCellIndex)
            {
                return;
            }
                
            if(index == lastClickCellIndex || !m_IsExpandTip)
            {
                m_IsExpandTip = !m_IsExpandTip;
            }
            
            lastClickCellIndex = index;

            if (m_bNeedDynamicGetTipObj)
            {
                CheckDynamicTipObj(index);
            }
            
            UIUtils.SetActive(m_ExpandTips, m_IsExpandTip);
            
            int curRow = index / m_Row; //这个cell所在的行
            int tipLastCellIndex = (curRow + 1) * m_Row - 1;
            tipLastCellIndex = Mathf.Min(tipLastCellIndex, m_CellInfos.Count - 1);
            
            var lastCell = m_CellInfos[tipLastCellIndex];
            var tipLastCellPos = GetCellOriPos(tipLastCellIndex);
            float xOffset = 0, yOffset = 0;

            if (m_Direction == e_Direction.Vertical)
            {
                xOffset = 0;
                yOffset = m_IsExpandTip ? -(m_ExpandTipsHeight + m_TipsSpacing + m_SpacingY): 0;
                if (m_IsExpandTip)
                {
                    m_ExpandTips.transform.localPosition = new Vector3(m_PaddingLeft, tipLastCellPos.y - lastCell.itemSize - m_TipsSpacing, 0);
                }
            }
            else
            {
                xOffset = m_IsExpandTip ? m_ExpandTipsWidth + m_TipsSpacing + m_SpacingX : 0;
                yOffset = 0;

                if (m_IsExpandTip)
                {
                    m_ExpandTips.transform.localPosition = new Vector3(tipLastCellPos.x + lastCell.itemSize + m_TipsSpacing, m_PaddingTop, 0);
                }
            }

            if(m_IsExpandTip)
            {
                m_FuncOnClickCallBack(m_ExpandTips, index + 1); //刷新tips
            }

            ApplyOffset(index, xOffset, yOffset);
        }

        protected void ApplyOffset(int index, float xOffset, float yOffset)
        {
            for (int i = 0; i < m_CellInfos.Count; ++i)
            {
                int rowNum = index / m_Row;
                var cellInfo = m_CellInfos[i];
                
                var newPos = GetCellOriPos(i);
                
                if (i / m_Row > rowNum)
                {
                    newPos += new Vector3(xOffset, yOffset, 0);
                }

                cellInfo.pos = newPos;
                cellInfo.RefreshObjPos(newPos);
            }

            UpdateContentSize();
            m_Dirty = true;
        }

        //取Tip对应的prefab
        protected void CheckDynamicTipObj(int idx)
        {
            if (m_FuncTipPrefabTemplate != null)
            {
                var prefabTemplate = m_FuncTipPrefabTemplate(idx);
                CheckTipPrefabObj(prefabTemplate);
            }
        }

        protected override GameObject GetPoolsObj(int idx)
        {
            GameObject cell = base.GetPoolsObj(idx);

            AddCellClickListener(cell);

            return cell;
        }
    }
}

