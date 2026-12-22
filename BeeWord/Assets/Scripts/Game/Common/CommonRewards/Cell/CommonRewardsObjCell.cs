#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;

namespace Slot.Game
{
	public class CommonRewardsObjCell : CommonRewardsObjCellBase
	{
		public RewardCell RewardCell;
        public override void Init()
        {
            base.Init();
            RewardCell.SetParentUI(baseUI);
            RewardCell.InitShowTipsClickListener();
        }

        public void Refresh(RewardData reward)
        {
            RewardCell.Refresh(reward);
        }
    }
}

#endif  // [disabled]
