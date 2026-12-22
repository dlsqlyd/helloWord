#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto;
using System.Collections.Generic;
using Slot.Data;
using Slot.Config;

namespace Slot.Game
{
    public class CommonRewardsObj : CommonRewardsObjBase
    {
        public RewardCell TemplateCell;
        private int fewShowMaxCount = 5;
        private List<RewardData> rewards;
        public override void Init()
        {
            base.Init();
            TemplateCell.SetParentUI(baseUI);
            TemplateCell.InitShowTipsClickListener();
            e_scroll.baseUI = baseUI;
            var grid = e_fewRewardsLayoutRtf.GetComponent<GridLayoutGroup>();
            fewShowMaxCount = grid?.constraintCount * 2 ?? 5;
        }

        public void RefreshRewards(Rewards datas)
        {
            rewards = DataUtils.ServerRewardsConvertReward(datas);
            RefreshPanel();
        }

        public void RefreshRewards(List<RewardData> datas)
        {
            rewards = datas;
            RefreshPanel();
        }

        public void RefreshRewards(List<Reward> datas)
        {
            rewards = DataUtils.ConvertRewardData(datas);
            RefreshPanel();
        }

        private void RefreshPanel()
        {
            int rewardsCount = rewards.Count;
            e_scroll.gameObject.SetActive(false);
            e_fewRewardsLayoutRtf.gameObject.SetActive(false);
            GameUtils.RemoveAllChildren(e_fewRewardsLayoutRtf);
            if (rewardsCount > fewShowMaxCount)
            {
                e_scroll.gameObject.SetActive(true);
                e_scroll.RefillCells(rewardsCount);
            }
            else
            {
                e_fewRewardsLayoutRtf.SetShowChild(false);
                e_fewRewardsLayoutRtf.gameObject.SetActive(true);
                var childCount = e_fewRewardsLayoutRtf.childCount;
                for (int i = 0; i < rewardsCount; i++)
                {
                    RewardCell cell;
                    // if (i >= childCount)
                    {
                        cell = GetCell();
                    }
                    // else
                    // {
                    //     cell = e_fewRewardsLayoutRtf.GetChild(i).GetComponent<RewardCell>();
                    // }
                    cell.gameObject.SetActive(true);
                    var reward = rewards[i];
                    cell.Refresh(reward);
                }

                LayoutRebuilder.ForceRebuildLayoutImmediate(e_fewRewardsLayoutRtf);
            }
        }

        private RewardCell GetCell()
        {
            var cell = GameObject.Instantiate<RewardCell>(TemplateCell);
            cell.transform.SetParent(e_fewRewardsLayoutRtf, false);
            cell.transform.localScale = Vector3.one;
            cell.transform.localPosition = Vector3.zero;
            cell.transform.localRotation = Quaternion.identity;
            cell.SetParentUI(baseUI);
            cell.InitShowTipsClickListener();
            return cell;
        }

        protected override void OnScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as CommonRewardsObjCell;
            cell.SetParentUI(baseUI);
            cell.Init();
        }

        protected override void OnScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as CommonRewardsObjCell;
            var reward = rewards[idx];
            cell.Refresh(reward);
        }
    }
}

#endif  // [disabled]
