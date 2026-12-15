using Slot.Config;
using SP.Framework;
using UnityEngine;
using Slot.Data;
using System;

namespace Slot.Game
{
    public class ActivitySecretRewardCell : BaseCell
    {
        public RewardCell RewardCell;
        public GameObject OptionalNode;
        public GameObject ReplaceNode;
        public GameObject EmptyNode;
        public UIClickEvent BtnChoose;

        public ActSecretOptionalRewardEntity rewardEntity { get; private set; }
        private Action<int, int> openChooseConfirm;

        public void Init()
        {
            BtnChoose.AddClickListener(OnClickChoose);
            RewardCell.SetParentUI(baseUI);
            RewardCell.InitShowTipsClickListener();
        }

        public void Refresh(ActSecretOptionalRewardEntity entity, Action<int, int> confirm)
        {
            rewardEntity = entity;
            openChooseConfirm = confirm;
            bool bChoosed = entity.bSelected;
            RewardCell.SetParentUI(baseUI);
            OptionalNode.SetActive(false);
            EmptyNode.SetActive(false);
            ReplaceNode.SetActive(false);
            RewardCell.gameObject.SetActive(bChoosed);
            if (bChoosed)
            {
                var rewards = entity.rewardsPool;
                int selectIdx = entity.selectedIndex;
                var reward = selectIdx >= rewards.Count ? rewards[rewards.Count - 1][0] : rewards[selectIdx][0];
                RewardCell.Refresh(reward);
            }
        }

        public void Refresh(int idx)
        {
            bool bChoosed = idx >= 0;
            RewardCell.SetParentUI(baseUI);
            OptionalNode.SetActive(false);
            EmptyNode.SetActive(false);
            ReplaceNode.SetActive(false);
            RewardCell.gameObject.SetActive(bChoosed);
            if (bChoosed)
            {
                var reward = rewardEntity.rewardsPool[idx][0];
                RewardCell.Refresh(reward);
            }
        }

        public void Refresh(Reward curReward, int idx)
        {
            RewardCell.SetParentUI(baseUI);
            OptionalNode.SetActive(false);
            EmptyNode.SetActive(false);
            ReplaceNode.SetActive(false);
            RewardCell.gameObject.SetActive(true);
            var reward = curReward;
            RewardCell.Refresh(reward);
        }

        private void OnClickChoose()
        {
            ActivityController.Instance.OpenActChooseRewardUI(rewardEntity, openChooseConfirm);
        }
    }
}