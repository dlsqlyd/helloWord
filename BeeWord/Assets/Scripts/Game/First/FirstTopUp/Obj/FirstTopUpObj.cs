using System.Collections.Generic;
using Slot.Config;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{
	public class FirstTopUpObj : FirstTopUpObjBase
	{
		// public GameObject e_selectGo;
		// public TextMeshProUGUI e_dateTxt;
		public List<RewardCell> e_awardItems;
		public RectTransform RewardsLayout;

		public override void Init()
		{
			base.Init();
			for (int i = 0; i < e_awardItems.Count; i++)
			{
				var awardObj = e_awardItems[i];
                awardObj.SetParentUI(baseUI);
            }
        }

		public void Refresh(int day, List<Reward> rewards, FirstTopUpState state)
		{
            e_dateTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips30, day);
            int rewardsCount = rewards.Count;
            for (int i = 0; i < e_awardItems.Count; i++)
            {
                var award = e_awardItems[i];
                if (i >= rewardsCount)
                {
                    award.gameObject.SetActive(false);
                }
                else
                {
                    var reward = rewards[i];
                    award.gameObject.SetActive(true);
                    award.Refresh(reward, false, state == FirstTopUpState.CanGet);
                    award.selectObj.SetActive(state == FirstTopUpState.AlreadyGet);
                    award.PlayEffect(false);
                    award.PlayEffect(state == FirstTopUpState.CanGet);
                }
            }
            e_selectGo.SetActive(state == FirstTopUpState.CanGet);

            LayoutRebuilder.ForceRebuildLayoutImmediate(RewardsLayout);
        }
	}
}
