using Slot.Config;
using SP.Framework;
using UnityEngine;
using Slot.Data;
using System.Collections.Generic;

namespace Slot.Game
{
    public class ActivityOptionalGiftRewardCell : BaseCell
    {
        public RewardCell RewardCell;
        public GameObject OptionalNode;
        public GameObject ReplaceNode;
        public GameObject EmptyNode;
        public UIClickEvent BtnChoose;

        private ActOptionalRewardEntity rewardEntity;
        private List<ActOptionalRewardEntity> rewardsEntities;
        private ActivityType activityType;

        public void OnInstantiate()
        {
            BtnChoose.AddClickListener(OnClickChoose);
            RewardCell.SetParentUI(baseUI);
            RewardCell.InitShowTipsClickListener();
        }

        public void Refresh(ActivityType actType, ActOptionalRewardEntity entity)
        {
            activityType = actType;
            rewardEntity = entity;
            bool bChoosed = entity.ChoosedIndex >= 0;
            OptionalNode.SetActive(entity.IsOptional);
            EmptyNode.SetActive(!bChoosed);
            ReplaceNode.SetActive(entity.IsOptional && bChoosed);
            RewardCell.gameObject.SetActive(bChoosed);

            if (bChoosed)
            {
                var reward = entity.GetChoosedReward();
                RewardCell.Refresh(reward);
            }
        }

        private void OnClickChoose()
        {
            int pkgId = rewardEntity.PkgCfg.Id;
            //if (activityType == ActivityType.Relay)
            //rewardsEntities = DataCenter.ActivityRelayData.GetOptionalEntities(pkgId);
            //else 
            if(activityType == ActivityType.Optional) 
                rewardsEntities = DataCenter.ActivityOptionalData.GetOptionalEntities(pkgId);
            ActivityController.Instance.OpenOptionalChooseUI(activityType, pkgId, rewardsEntities, rewardEntity.GroupIndex);
        }
    }
}