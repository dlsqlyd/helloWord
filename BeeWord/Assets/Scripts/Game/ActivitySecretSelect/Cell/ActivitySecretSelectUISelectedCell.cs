using Slot.Config;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivitySecretSelectUISelectedCell : ActivitySecretSelectUISelectedCellBase
	{
		#region Field

		/// <summary>
		/// 奖励item
		/// </summary>
		[SerializeField]
		private RewardCell rewardCell;

		#endregion

		public override void Init()
		{
			base.Init();
			rewardCell.SetParentUI(baseUI);
			rewardCell.InitShowTipsClickListener();
		}

		public void Refresh(Reward reward)
		{
			var hasSelected = reward != null;

			rewardCell.gameObject.SetActive(hasSelected);
			e_noStoneGo.gameObject.SetActive(!hasSelected);
			e_rewardNameTxt.gameObject.SetActive(hasSelected);

			if (hasSelected)
			{
				rewardCell.Refresh(reward);
				// e_rewardNameTxt.text = GameUtils.GetRewardName(reward);
			}
		}

		public void Refresh(RandomReward reward)
		{
			var hasSelected = reward != null;

			rewardCell.gameObject.SetActive(hasSelected);
			e_noStoneGo.gameObject.SetActive(!hasSelected);
			e_rewardNameTxt.gameObject.SetActive(hasSelected);

			if (hasSelected)
			{
				rewardCell.Refresh(reward);
				// e_rewardNameTxt.text = GameUtils.GetRewardName(reward);
			}
		}
	}
}
