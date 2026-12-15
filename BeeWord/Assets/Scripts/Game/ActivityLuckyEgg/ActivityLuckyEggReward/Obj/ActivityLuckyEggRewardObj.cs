using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using System;

namespace Slot.Game
{
	public class ActivityLuckyEggRewardObj : ActivityLuckyEggRewardObjBase
	{
        public RewardCell RewardCell;
        private Image selectedImg;
        private bool isRewarded;
        public override void Init()
        {
            base.Init();
            RewardCell.SetParentUI(baseUI);
            selectedImg = RewardCell.selectObj.GetComponent<Image>();
        }

        public void Refresh(Reward reward, int index, bool isBigReward)
        {
            isRewarded = DataCenter.ActivityLuckyEggData.IsRewardDraw(index);
            RewardCell.Refresh(reward, isRewarded);
            if (isRewarded)
            {
                var itemCfg = ConfigCenter.ItemCfgColl.GetDataById(reward.Id);
                baseUI.SetImageSprite(selectedImg, GameConst.IconItemPath, itemCfg.Icon);
            }
            e_effectGo.SetActive(isBigReward);
        }

        public void PlayGetRewardAnim()
        {
            
        }
    }
}
