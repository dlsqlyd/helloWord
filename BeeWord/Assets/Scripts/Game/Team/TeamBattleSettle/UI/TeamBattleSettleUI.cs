using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class TeamBattleSettleUI : TeamBattleSettleUIBase
	{
		public override bool FullScreen => false;
		private List<RewardData> rewardL;
		public AvatarObj[] heads;
		public TextMeshProUGUI[] nameL;
		public TextMeshProUGUI[] lvL;
		public override void Refresh()
		{
			base.Refresh();
			string titleTxt = uiParams[0] as string;
			rewardL = uiParams[1] as List<RewardData>;
			MergeAndSortReward();
			SetRole();
			GameUtils.SetLanImage(this, e_titleImg, "congratulations_img_title");
			// e_detailBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRuinBoss32);
			e_rewardScroll.RefillCells(rewardL.Count);
			// e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkill16);
			//播放音效
			ManagerCenter.SoundMgr.PlayEffect(SoundEffectConst.UiGetreward);
		}

		void SetRole()
		{
			
		}

		void MergeAndSortReward()
		{
			Dictionary<int, RewardData> rewardDic = new Dictionary<int, RewardData>();
			foreach (var reward in rewardL)
			{
				if (!rewardDic.TryAdd(reward.Id, reward))
					rewardDic[reward.Id].Count += reward.Count;
			}
			rewardL.Clear();
			foreach (var kv in rewardDic)
			{
				rewardL.Add(kv.Value);
			}
			rewardL.Sort((a, b) =>
			{
				var aQlt = GameUtils.GetRewardQlt(a);
				var bQlt = GameUtils.GetRewardQlt(b);
				if (aQlt != bQlt)
				{
					return aQlt - bQlt;
				}
				if (a.Count != b.Count)
				{
					return (int)(b.Count - a.Count);
				}
				return a.Id - b.Id;
			});
		}

		protected override void OnRewardScrollRefresh(int idx, BaseCell baseCell)
		{
			base.OnRewardScrollRefresh(idx, baseCell);
			var cell = baseCell as RewardCell;
			cell.Refresh(rewardL[idx]);
			cell.RefreshCellCenterPos(e_rewardScroll as REScrollRectCommon, rewardL.Count);
		}

		protected override void OnRewardScrollInit(BaseCell baseCell)
		{
			base.OnRewardScrollInit(baseCell);
			var cell = baseCell as RewardCell;
			cell.SetParentUI(this);
		}

		protected override void OnCloseBtn()
		{
			base.OnCloseBtn();
			CloseUI();
		}

		protected override void OnDetailBtn()
		{
			//base.OnDetailBtn();
			//WorldBossController.Instance.OpenDetailUI();
		}
	}
}
