using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
	public class BattlePauseUICell : BattlePauseUICellBase
	{
		public RewardCell rewardCell;

		public override void Init()
		{
			base.Init();
			rewardCell.SetParentUI(baseUI);
		}

		public void RefreshContent(RewardData rewardData)
		{
			rewardCell.Refresh(rewardData);
		}
	}
}
