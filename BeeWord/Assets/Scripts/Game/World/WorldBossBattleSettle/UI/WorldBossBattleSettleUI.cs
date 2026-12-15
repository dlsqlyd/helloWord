using System.Collections.Generic;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
	public class WorldBossBattleSettleUI : WorldBossBattleSettleUIBase
	{
		// public REScrollRectBase e_scroll; //root/middle/content (1)/e_scroll
		private List<RewardData> rewards;
		public CommonRewardsObj RewardsObj;

		public override void Init()
		{
			base.Init();
			// e_scroll.SetOnInstantiateCellAction(OnScrollInit);
			// e_scroll.SetRefreshAction(OnScrollRefresh);
			RewardsObj.SetBaseUI(this);
			RewardsObj.Init();
		}
		
		
		public override void Refresh()
		{
			bool isWin = (bool)uiParams[0];
			rewards = (List<RewardData>)uiParams[1];
			int curKillLayer = (int)uiParams[2];
			long dmg = (long)uiParams[3];
			e_newRecordBossTxt.gameObject.SetActive(DataCenter.WorldBossData.IsNewMaxKillLayer);
			e_newRecordDmgTxt.gameObject.SetActive(DataCenter.WorldBossData.isNewMaxDmg);
			if (curKillLayer == 0 && !isWin)
			{
				e_thisTimeBossNameTxt.text = "";
				e_thisTimeDefeatTxt.gameObject.SetActive(false);
				e_newRecordBossTxt.gameObject.SetActive(false);
			}
			else
			{
				int layer = curKillLayer;
				int count = ConfigCenter.WorldBossCfgColl.DataItems.Count;
				if (layer >= count)
				{
					layer = count - 1;
				}
				WorldBossCfg worldBossCfg = ConfigCenter.WorldBossCfgColl.GetDataById(layer);
				MonsterLanguageCfg monsterLanguageCfg = ConfigCenter.MonsterLanguageCfgColl.GetDataById(worldBossCfg.MonsterId);
				e_thisTimeBossNameTxt.text = $"{ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, curKillLayer > count ? count : curKillLayer)} {monsterLanguageCfg.Name}";
				e_thisTimeDefeatTxt.gameObject.SetActive(true);
			}

			e_thisTimeDmgNumTxt.text = GameUtils.Num2Str(dmg);
		
			RewardsObj.RefreshRewards(rewards);
			RefreshLan();
		}

		private void RefreshLan()
		{
			e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips20);
			e_thisTimeDefeatTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips16);
			e_thisTimeDmgTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips19);
			e_newRecordBossTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips18);
			e_newRecordDmgTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips18);
			e_rewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText30);
			e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText37);
		}

		protected override void OnCloseBtn()
		{
			BattleController.Instance.BackMainScene(()=>
			{
                GameEvent.MainUIContainer.TriggerEvent(MainUIType.SwitchTag, MainUITagType.Instance, (int)InstacneType.WorldBoss, 0);
			});
		}
		
		protected  void OnScrollInit(BaseCell baseCell)
		{
			RewardCell cell = baseCell as RewardCell;
			cell.SetParentUI(this);
			cell.InitShowTipsClickListener();
		}
		
		protected  void OnScrollRefresh(int idx, BaseCell baseCell)
		{
			RewardCell cell = baseCell as RewardCell;
			cell.Refresh(rewards[idx]);
		}

	}
}
