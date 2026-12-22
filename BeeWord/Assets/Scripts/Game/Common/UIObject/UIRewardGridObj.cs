#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
/// <summary>
/// Author: Junie (adapted from UIPreRewardsObj)
/// Created: 2026/03/27
/// Desc: 通用奖励预览组件 - 网格版
/// </summary>

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using Slot.Config;
using Slot.Data;
using Qd.Proto;
using System;

namespace Slot.Game
{
    public class UIRewardGridObj : REScrollRectGrid
    {
        private List<Reward> rewards;
        private List<RewardData> rewardDatas;
        private bool select;
        private bool center;
        private int curSelectIndex; // 选中的索引
        private int curInSelectIndex; // 正在被选择的索引
        private bool playCellEffect; // 是否显示特效

        private int max_enabled_scroll_count = 10;

        public void Init(Action<BaseCell> overrideCellInitCallBack = null)
        {
            playCellEffect = true;
            direction = REUIDirection.Vertical;
            preLineCount = 5;

            //// 重新计算 lineSize 和 cellSize，因为 Awake 可能在 Init 之前运行，使用了默认值
            //var fieldLineSize = typeof(REScrollRectGrid).GetField("lineSize", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            //var fieldCellSize = typeof(REScrollRectGrid).GetField("cellSize", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);

            //// 确保同步最新的 spacing 和 padding 
            //float calculatedLineSize = direction == REUIDirection.Vertical ? cell.Height + spacing : cell.Width + spacing;
            //float calculatedCellSize = direction == REUIDirection.Vertical ? cell.Width + padding : cell.Height + padding;
            
            //fieldLineSize?.SetValue(this, calculatedLineSize);
            //fieldCellSize?.SetValue(this, calculatedCellSize);

            if (overrideCellInitCallBack == null) SetOnInstantiateCellAction(OnInstantiateCellAction);
            else SetOnInstantiateCellAction(overrideCellInitCallBack);

            SetRefreshAction(OnRefreshCell);
        }

        public void SetShowCellEffect(bool showEffect)
        {
            playCellEffect = showEffect;
        }

        private void OnInstantiateCellAction(BaseCell baseCell)
        {
            var rewardCell = baseCell as RewardCell;
            if (rewardCell == null)
            {
                Debug.LogError($"UIRewardGridObj OnInstantiateCellAction: baseCell is not RewardCell! Type: {baseCell?.GetType().Name}, Name: {baseCell?.name}");
                return;
            }
            rewardCell.InitShowTipsClickListener();
            rewardCell.SetParentUI(baseUI);
        }

        private void OnRefreshCell(int dataIndex, BaseCell baseCell)
        {
            var rewardCell = baseCell as RewardCell;
            if (rewardCell == null) return;
            int count = 0;
            bool bSelect = curSelectIndex < 0 ? select : curSelectIndex == dataIndex;
            if (!GameUtils.IsNull(rewards) && rewards.Count != 0)
            {
                rewardCell.Refresh(rewards[dataIndex], bSelect);
                count = rewards.Count;
            }
            else if (!GameUtils.IsNull(rewardDatas) && rewardDatas.Count != 0)
            {
                var item = rewardDatas[dataIndex];
                rewardCell.Refresh(item, bSelect);
                count = rewardDatas.Count;
                rewardCell.SetTipActive(rewardDatas[dataIndex].IsShowRate);
            }

            rewardCell.effectNode.gameObject.SetActive(playCellEffect);

            if (center && count > 0)
            {
                int totalLines = (count + preLineCount - 1) / preLineCount;
                float currentLineSize = cell.Height + spacing;
                float totalHeight = totalLines * currentLineSize - spacing + Math.Abs(topPadding) + bottomPadding;
                float viewportHeight = UnityScrollRect.viewport.rect.height;
                if (totalHeight < viewportHeight)
                {
                    // 修正居中偏移量，使起始位置 Y 坐标考虑 topPadding
                    float offset = (viewportHeight - totalHeight) / 2f;
                    Vector2 pos = rewardCell.CachedRectTransform.anchoredPosition;
                    // 在 REScrollRectGrid.cs 中，起始位置是 topPadding
                    // 如果原本 pos.y 是基于 topPadding 计算的（见 TryAddUp/TryAddDown），
                    // 我们应该将整个内容块向下偏移 offset，也就是 Y 减去 offset
                    pos.y -= offset;
                    rewardCell.CachedRectTransform.anchoredPosition = pos;
                }
            }
        }

        public void RefreshRewards(List<Reward> rewards, bool select = false, bool center = true, int selectIndex = -1, int inSelectIndex = -1, int targetIndex = 0)
        {
            if (GameUtils.IsNull(rewards))
            {
                return;
            }

            this.rewards = rewards;
            this.select = select;
            this.center = center;
            curSelectIndex = selectIndex;
            curInSelectIndex = inSelectIndex;
            RefillCells(rewards.Count, targetIndex);
            SetScrollRectEnable(rewards.Count);
        }

        public void RefreshRewards(List<RewardData> rewards, bool select = false, bool center = false, int selectIndex = -1, int inSelectIndex = -1, int targetIndex = 0)
        {
            if (GameUtils.IsNull(rewards))
            {
                return;
            }

            this.rewardDatas = rewards;
            this.select = select;
            this.center = center;
            curSelectIndex = selectIndex;
            curInSelectIndex = inSelectIndex;
            RefillCells(rewards.Count, targetIndex);
            SetScrollRectEnable(rewards.Count);
        }

        public void RefreshRewards(Rewards rewards, bool select = false, bool center = false, int selectIndex = -1, int targetIndex = 0)
        {
            if (GameUtils.IsNull(rewards))
            {
                return;
            }

            rewardDatas = DataUtils.ServerRewardsConvertReward(rewards);
            this.select = select;
            this.center = center;
            curSelectIndex = selectIndex;
            curInSelectIndex = selectIndex;
            RefillCells(rewardDatas.Count, targetIndex);
            SetScrollRectEnable(rewardDatas.Count);
        }

        public void SetScrollRectEnable(int dataCount)
        {
            bool bEnable = dataCount > max_enabled_scroll_count;
            if (UnityScrollRect) UnityScrollRect.enabled = bEnable;
            if (!bEnable)
            {
                SetREScrollRectNormalizedPosition(0f);
            }
        }
    }
}

#endif  // [disabled]
