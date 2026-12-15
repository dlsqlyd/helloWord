using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class WorldBossRankUI : WorldBossRankUIBase
	{
		private WorldBossDataHub dataHub => DataCenter.WorldBossData;
		public WorldBossRankListRewardObj selfToggle1RewardObj;
		public WorldBossRankListRewardObj selfToggle2RewardObj;
		public override void Init()
		{
			base.Init();
			selfToggle1RewardObj.SetBaseUI(this);
			selfToggle2RewardObj.SetBaseUI(this);
			selfToggle1RewardObj.Init();
			selfToggle2RewardObj.Init();
		}

		protected override void OnCloseBtn()
		{
			CloseUI();
		}
		public override void LanguageChange()
		{
			base.LanguageChange();
			e_btn1Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMailTips11);
			e_selectedBtn1Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMailTips11);
			e_btn2Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaRewardText1);
			e_selectedBtn2Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaRewardText1);
			e_toggle1TitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips13);
			e_toggle2TitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips4);
			e_myRankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips12);
			e_toogle1TipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips14);
			e_toggle2TipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips14);
		}

		public override void Refresh()
		{
			var cfgRewardCount = ConfigCenter.WorldBossRankRewardCfgColl.Count;
			e_scroll.RefillCells(cfgRewardCount);
			e_scroll1.RefillCells(DataCenter.WorldBossData.RankList.Count);
			if (e_toggle1Rtf.gameObject.activeSelf)
			{
				e_toggle2Rtf.gameObject.SetActive(false);
			}
			
			selfToggle1RewardObj.RefreshSelf(1, dataHub.SelfRank);
			selfToggle2RewardObj.RefreshSelf(2, dataHub.SelfRank);
		}

		protected override void OnScrollInit(BaseCell baseCell)
		{
			WorldBossRankUIToggle1Cell cell = baseCell as WorldBossRankUIToggle1Cell;
			cell.Init();
			cell.SetParentUI(this);
		}

		protected override void OnScrollRefresh(int idx, BaseCell baseCell)
		{
			WorldBossRankUIToggle1Cell cell = baseCell as WorldBossRankUIToggle1Cell;
			cell.Refresh(idx);
		}

		protected override void OnScroll1Refresh(int idx, BaseCell baseCell)
		{
			WorldBossRankUIToggle2Cell cell = baseCell as WorldBossRankUIToggle2Cell;
			cell.Refresh(idx,DataCenter.WorldBossData.RankList[idx]);
		}

		protected override void OnScroll1Init(BaseCell baseCell)
		{
			WorldBossRankUIToggle2Cell cell = baseCell as WorldBossRankUIToggle2Cell;
			cell.Init();
			cell.SetParentUI(this);
		}
	}
}
