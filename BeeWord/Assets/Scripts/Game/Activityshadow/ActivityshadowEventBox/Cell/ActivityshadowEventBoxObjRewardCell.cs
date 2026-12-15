using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;

namespace Slot.Game
{
	public class ActivityshadowEventBoxObjRewardCell : ActivityshadowEventBoxObjRewardCellBase
	{
		public RewardCell rewardCell;

        public override void Init()
        {
            base.Init();
            rewardCell.InitShowTipsClickListener();
        }

        public void Refresh(Reward reward)
        {
            rewardCell.SetParentUI(baseUI);
            rewardCell.Refresh(reward);
        }
    }
}
