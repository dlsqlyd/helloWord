using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using BGame.Battle.Client;
using BGame.Battle;


namespace Slot.Game
{
	public class BattlePauseUI : BattlePauseUIBase
	{
		public List<RewardData> DropRewardDatas = new List<RewardData>();
		public override void Refresh()
		{
			RefreshLan();
			DropRewardDatas.Clear();
			var list = DataCenter.AdventureData.DropRewardDatas;
			
			for (int i = 0; i < list.Count; i++)
			{
				RewardData haveReward = null;
				for (int j = 0; j < DropRewardDatas.Count; j++)
				{
					if (DropRewardDatas[j].Id == list[i].Id)
					{
						haveReward = DropRewardDatas[j];
						break;
					}
				}
				if (haveReward == null)
					DropRewardDatas.Add(new RewardData { Type = list[i].Type, Id = list[i].Id, Count = list[i].Count });
				else
				{
					haveReward.Count += list[i].Count;
				}

			}
			DropRewardDatas.Sort((a, b) =>
			{
				if (a.Quality == b.Quality)
				{
					return a.Id - b.Id;
				}
				return b.Quality - a.Quality;
			});
			e_scroll.RefillCells(DropRewardDatas.Count);
			bool isShow = DataCenter.AdventureData.BattleChapter > 1;
			e_cancleBtn.gameObject.SetActive(isShow);
			LayoutRebuilder.ForceRebuildLayoutImmediate(e_cancleBtn.transform.parent.GetComponent<RectTransform>());

		}
		
		private void RefreshLan()
		{
			e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText20);
			e_skillGetTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText21);
			e_cancleBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText22);
			e_confitmBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText23);
		}
		
		protected override void OnCloseBtn()
		{
			// CloseUI();
		}
		protected override void OnCancleBtn()
		{
			EntityWorld world = BattleDataManager.Instance.GetWorld();
			if (world.Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue())
				return;
		    var tipsData = new CommonRewardTipsUI.CommonRewardTipUIData();
			tipsData.Content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText24);
			tipsData.TipsType = CommonTipsType.NormalTip;
			tipsData.OkCallBack = () =>
			{
				BattleController.Instance.CreateOverGameCommand();
				BattleStatComponent battleStatComponent = BattleDataManager.Instance.GetWorld().HeroEntity.BattleStatComponent;
				BattleController.Instance.AddStatisticsToBattleVerifyData(BattleDataManager.Instance.GetWorld(), battleStatComponent);
				if (BattleDataManager.Instance.BattleMode == BattleMode.PVELineMain)
				{
					MonsterGenerateSingletonComponent generate = BattleDataManager.Instance.GetWorld()
						.GetSingletonComp<MonsterGenerateSingletonComponent>();
					AdventureController.Instance.SendSettleMainLevel(generate.DefGenerate.ChapterId, false, false);
				}
				else if (BattleDataManager.Instance.BattleMode == BattleMode.ArenaSingle)
				{
					ArenaController.Instance.SendSettleSingleArena(false);
				}
				else if (BattleDataManager.Instance.BattleMode == BattleMode.TowerBattle)
				{
					MonsterGenerateSingletonComponent generate = BattleDataManager.Instance.GetWorld()
						.GetSingletonComp<MonsterGenerateSingletonComponent>();
					TowerController.Instance.SendPassFightTowerFloor( false, generate.DefGenerate.ChapterId, true);
				}
				CloseUI();			
			};
			CommonPopUIController.Instance.OpenSecondTips(tipsData);
		}

		protected override void OnConfirmBtn()
		{
			CloseUI();
			GameEvent.BattleContainer.TriggerEvent(BattleEventType.PlayGame);
		}
		
		protected override void OnScrollInit(BaseCell baseCell)
		{
			BattlePauseUICell cell = baseCell as BattlePauseUICell;
			cell.Init();
			cell.SetParentUI(this);
		}
		protected override void OnScrollRefresh(int idx, BaseCell baseCell)
		{
			BattlePauseUICell cell = baseCell as BattlePauseUICell;
			cell.RefreshContent(DropRewardDatas[idx]);
		}
	
	}
}
