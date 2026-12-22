#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
/// <summary>
/// Author: ydli
/// Created: 2023/04/17
/// Desc: 通用奖励预览组建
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
    public class UIPreRewardsObj : REScrollRectCommon
    {
        private List<Reward> rewards;
        private List<RewardData> rewardDatas;
        private List<MailRewardData> mailRewardDatas;
        private bool select;
        private bool center;
        private int curSelectIndex; // 选中的索引
        private int curInSelectIndex; // 正在被选择的索引
        private ScrollRect scrollRect;
        private bool playCellEffect; // 是否显示特效
        private bool showNum; // 是否显示数量
        private bool isTipUIWeaponShowLevel; // 是否显示武器等级
        private bool isTipUIWeaponShowFirstAttr; // 是否显示武器初始属性

        private int max_enabled_scroll_count = 2;

        public void Init(Action<BaseCell> overrideCellInitCallBack = null)
        {
            scrollRect = GetComponent<ScrollRect>();
            playCellEffect = true;
            showNum = true;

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
            rewardCell.InitShowTipsClickListener();
            rewardCell.SetParentUI(baseUI);
        }

        private void OnRefreshCell(int dataIndex, BaseCell baseCell)
        {
            var rewardCell = baseCell as RewardCell;
            int count = 0;
            bool bSelect = curSelectIndex < 0 ? select : curSelectIndex == dataIndex;
            if (!GameUtils.IsNull(rewards) && rewards.Count != 0)
            {
                rewardCell.Refresh(rewards[dataIndex], bSelect, false, showNum,
                    isShowTipWeaponLevel: isTipUIWeaponShowLevel,isShowTipWeaponFirstAttr: isTipUIWeaponShowFirstAttr);
                count = rewards.Count;
            }
            else if (!GameUtils.IsNull(rewardDatas) && rewardDatas.Count != 0)
            {
                var item = rewardDatas[dataIndex];
                rewardCell.Refresh(item, bSelect, false, showNum);
                count = rewardDatas.Count;
                rewardCell.SetTipActive(rewardDatas[dataIndex].IsShowRate);
            }
            else if (!GameUtils.IsNull(mailRewardDatas) && mailRewardDatas.Count != 0)
            {
                var item = mailRewardDatas[dataIndex];
                var reward = new RewardData(item.Type, item.Id, item.Count);
                rewardCell.Refresh(reward, bSelect, false, showNum);
                count = mailRewardDatas.Count;
            }

            // if (curInSelectIndex >= 0) rewardCell.inSelectObj.SetActive(curInSelectIndex == dataIndex);

            rewardCell.effectNode.gameObject.SetActive(playCellEffect);

            // if (center)
            //     rewardCell.RefreshCellCenterPos(this, count);
            if (center && count > 0 && direction == REUIDirection.Horizontal)
            {
                float cellWidth = cell.Width + spacing;
                float totalWidth = count * cellWidth - spacing;
                float viewportWidth = scrollRect.viewport.rect.width;
                if (totalWidth < viewportWidth)
                {
                    float offset = (viewportWidth - totalWidth) / 2f;
                    Vector2 pos = direction == REUIDirection.Horizontal ? new Vector2(dataIndex * cellWidth, 0) : new Vector2(0, -dataIndex * cellWidth);
                    if (reverse)
                    {
                        pos = direction == REUIDirection.Horizontal ? new Vector2(-dataIndex * cellWidth, 0) : new Vector2(0, dataIndex * cellWidth);
                    }
                    pos.x += offset;
                    rewardCell.CachedRectTransform.anchoredPosition = pos;
                }
            }
            else if (center && count > 0 && direction == REUIDirection.Vertical)
            {
                float cellHeight = cell.Height + spacing;
                float totalHeight = count * cellHeight - spacing;
                float viewportHeight = scrollRect.viewport.rect.height;
                if (totalHeight < viewportHeight)
                {
                    float offset = (viewportHeight - totalHeight) / 2f;
                    Vector2 pos = new Vector2(0, -dataIndex * cellHeight);
                    if (reverse)
                    {
                        pos = new Vector2(0, dataIndex * cellHeight);
                    }
                    pos.y -= offset;
                    rewardCell.CachedRectTransform.anchoredPosition = pos;
                }
            }
        }

        public void RefreshRewards(List<Reward> rewards, bool select = false, bool center = true, int selectIndex = -1, 
            int inSelectIndex = -1, int targetIndex = 0, bool isTipUIWeaponShowLevel = true,bool isTipUIWeaponShowFirstAttr = false)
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
            this.isTipUIWeaponShowLevel = isTipUIWeaponShowLevel;
            this.isTipUIWeaponShowFirstAttr = isTipUIWeaponShowFirstAttr;
            RefillCells(rewards.Count, targetIndex);
            SetEnableCount();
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
            SetEnableCount();
            SetScrollRectEnable(rewards.Count);
        }
        public void RefreshRewards(List<MailRewardData> rewards, bool select = false, bool center = true, int selectIndex = -1, int inSelectIndex = -1, int targetIndex = 0)
        {
            if (GameUtils.IsNull(rewards))
            {
                return;
            }

            mailRewardDatas = rewards;
            this.select = select;
            this.center = center;
            curSelectIndex = selectIndex;
            curInSelectIndex = inSelectIndex;
            RefillCells(rewards.Count, targetIndex);
            SetEnableCount();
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
            SetEnableCount();
            SetScrollRectEnable(rewardDatas.Count);
        }

        public void SetEnableCount(int count=2)
        {
            int maxCount = max_enabled_scroll_count;
            if (direction == REUIDirection.Horizontal)
            {
                maxCount =(int)((int)((RectTransform)scrollRect.transform).rect.width / cell.Width);
            }
            else
            {
                maxCount =(int)((int)((RectTransform)scrollRect.transform).rect.height / cell.Height);
            }

            // max_enabled_scroll_count = count;
            max_enabled_scroll_count = maxCount;
        }

        public void SetScrollRectEnable(int dataCount)
        {
            bool bEnable = dataCount > max_enabled_scroll_count;
            if (scrollRect) scrollRect.enabled = bEnable;
            if (!bEnable) SetREScrollRectNormalizedPosition(0f);
        }

        // 是否显示数量， 在刷新奖励前调用
        public void ShowNum(bool show)
        {
            showNum = show;
        }
    }
}
#endif  // [disabled]
