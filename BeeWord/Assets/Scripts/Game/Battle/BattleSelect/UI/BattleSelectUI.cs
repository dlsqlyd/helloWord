using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto; 
using System.Collections.Generic;
using BGame.Battle;
using Slot.Config;
using Google.Protobuf;
using Slot.Data;
using SP.Base;

namespace Slot.Game
{
	public class BattleSelectUI : BattleSelectUIBase
	{
		public List<BattleSelectUISkillObj> selectSkillObjs;
		public CommonConsume2Obj consumeObj;
		public TextMeshProUGUI e_releationTitleTxt;
		private bool isLastTower = false;
		public Animator reFreshAnimator;

		public override void Refresh()
		{
			isLastTower = true;
			GameEvent.BattleContainer.TriggerEvent(BattleEventType.StopGame);
			List<BattleSkillInfo> selectSkills = (List<BattleSkillInfo> )uiParams[0];
			_Refresh(selectSkills);
			RefreshLan();
			// consumeObj
		}

		public override void OnClose()
		{
			base.OnClose();
			BattleMode battleMode = BattleDataManager.Instance.BattleMode;
			bool isRealMax = false;
			TowerFloorCfg towerFloorCfg = ConfigCenter.TowerFloorCfgColl.GetDataById(DataCenter.TowerData.GetCurCanFightId(out isRealMax));
			if (battleMode == BattleMode.TowerBattle)
			{
				if (!isLastTower)
					return;
			}
			GameEvent.BattleContainer.TriggerEvent(BattleEventType.PlayGame);
		}

		private void _Refresh(List<BattleSkillInfo> selectSkills)
		{
			for (int i = 0; i < selectSkillObjs.Count; i++)
			{
				selectSkillObjs[i].RefreshContent(selectSkills[i], i);
			}

			RefreshLan();
			RefreshCount();
			consumeObj.Refresh(ItemConst.BattleSkillRefreshItemId, 1);
			BattleMode battleMode = BattleDataManager.Instance.BattleMode;
			e_totalTipsTxt.gameObject.SetActive(false);
			bool isRealMax = false;
			TowerFloorCfg towerFloorCfg = ConfigCenter.TowerFloorCfgColl.GetDataById(DataCenter.TowerData.GetCurCanFightId(out isRealMax));
			if (battleMode == BattleMode.TowerBattle && DataCenter.TowerData.CurFightFloorId < DataCenter.TowerData.GetCurCanFightId(out isRealMax))
			{
				e_totalTipsTxt.gameObject.SetActive(true);
				var list = ConfigCenter.TowerFloorCfgColl.DataItems;
				int cur = 0;
				int total = 0;
				for (int i = 0; i < list.Count; i++)
				{
					var temp = list[i];
					if (temp.Chapter == towerFloorCfg.Chapter && temp.SkillChoose == 1)
					{
						if (temp.Id <= DataCenter.TowerData.CurFightFloorId)
							cur++;
						if (temp.Id <= DataCenter.TowerData.GetCurCanFightId(out isRealMax))
							total++;
					}
				}
				isLastTower = cur >= total - 2;
				// e_totalTipsTxt.text = string.Format("剩余选择次数：{0}/{1}", total - cur, total);
				e_totalTipsTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMatch3CodeText6), total - cur, total);
			}
		}

		private void RefreshLan()
		{
			e_releationTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText22);
			e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText38);
			e_refreshBtnFreeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText26);
			e_refreshBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText26);
			e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText28);
			LayoutRebuilder.ForceRebuildLayoutImmediate(e_tipRft);
		}

		private void RefreshCount()
		{
			int max = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.MainChapterPowerADRefresh).Value;
			if (BattleController.Instance.FreeRefreshSkillTimes > 0)
			{
				e_refreshBtnFreeTxt.gameObject.SetActive(true);
				e_summonFreeCountTxt.text =
					string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText25), BattleController.Instance.FreeRefreshSkillTimes);
				consumeObj.gameObject.SetActive(false);
				e_refreshBtnTxt.gameObject.SetActive(false);
			}
			else
			{
				e_summonFreeCountTxt.text = "";
				e_refreshBtnFreeTxt.gameObject.SetActive(false);
				consumeObj.gameObject.SetActive(true);
				e_refreshBtnTxt.gameObject.SetActive(true);
			}

			e_adsBtnTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText27), BattleController.Instance.AdRefreshSkillTimes, max);
			
		}

		public override void InitEventListener()
		{
			// GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRefreshSkillMainLevel, HandleRefreshSkillMainLevel);
			// GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSelectSkillMainLevel, HandleSelectSkillMainLevel);
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRefreshSkillTowerFloor, HandleRefreshSkillTowerFloor);
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSelectSkillTowerFloor, HandleSelectSkillTowerFloor);
		}

		public override void RemoveEventListener()
		{
			// GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRefreshSkillMainLevel, HandleRefreshSkillMainLevel);
			// GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSelectSkillMainLevel, HandleSelectSkillMainLevel);
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRefreshSkillTowerFloor, HandleRefreshSkillTowerFloor);
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSelectSkillTowerFloor, HandleSelectSkillTowerFloor);
		}

		private void HandleRefreshSkillTowerFloor(IMessage message)
		{
			var data = message as RspRefreshSkillTowerFloor;
			if (data.Status != 0)
			{
				GameUtils.ShowServerCode(RspGameMsg.RspRefreshSkillTowerFloor, data.Status);
				return;
			}

			reFreshAnimator.enabled = false;
			reFreshAnimator.enabled = true;
			reFreshAnimator.Rebind();
			reFreshAnimator.Play("content");
	
			List<BattleSkillInfo> selectSkills = BattleController.Instance.SelectedSkills;
			_Refresh(selectSkills);
		}
		
		private void HandleSelectSkillTowerFloor(IMessage message)
		{
			CloseUI(false, false);
		}

		private void HandleSelectSkillMainLevel(IMessage message)
		{
			CloseUI();
		}

		// private void HandleRefreshSkillMainLevel(IMessage message)
		// {
		// 	var data = message as RspRefreshSkillMainLevel;
		// 	if (data.Status != 0)
		// 	{
		// 		GameUtils.ShowServerCode(RspGameMsg.RspRefreshSkillMainLevel, data.Status);
		// 		return;
		// 	}
		// 	reFreshAnimator.enabled = false;
		// 	reFreshAnimator.enabled = true;
		// 	reFreshAnimator.Rebind();
		// 	reFreshAnimator.Play("content");
		// 	List<BattleSkillInfo> selectSkills = BattleController.Instance.SelectedSkills;
		// 	_Refresh(selectSkills);
		// }

		protected override void OnCloseBtn()
		{
			// CloseUI();
		}
		protected override void OnRefreshBtn()
		{
			if (BattleDataManager.Instance.BattleMode == BattleMode.PVELineMain)
			{
				if (BattleController.Instance.FreeRefreshSkillTimes > 0)
				{
					// AdventureController.Instance.SendRefreshSkillMainLevel(BattleSkillRefreshTyp.Free);
					return;
				}

				if (DataCenter.BagData.GetItemNum(ItemConst.BattleSkillRefreshItemId) < 1)
				{
					GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon3));
					return;
				}

				// AdventureController.Instance.SendRefreshSkillMainLevel(BattleSkillRefreshTyp.Item);
			}
			else if (BattleDataManager.Instance.BattleMode == BattleMode.TowerBattle)
			{
				if (BattleController.Instance.FreeRefreshSkillTimes > 0)
				{
					TowerController.Instance.SendRefreshSkillTowerFloor(BattleSkillRefreshTyp.Free);
					return;
				}

				if (DataCenter.BagData.GetItemNum(ItemConst.BattleSkillRefreshItemId) < 1)
				{
					GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon3));
					return;
				}
				TowerController.Instance.SendRefreshSkillTowerFloor(BattleSkillRefreshTyp.Item);
			}
		}
		
		protected override void OnInfoBtn()
		{
			e_tipRft.parent.gameObject.SetActive(!e_tipRft.parent.gameObject.activeSelf);
			LayoutRebuilder.ForceRebuildLayoutImmediate(e_tipRft);
		}
		
		protected override void OnAdsBtn()
		{
			if (BattleDataManager.Instance.BattleMode == BattleMode.PVELineMain)
			{
				if (BattleController.Instance.AdRefreshSkillTimes <= 0)
				{
					GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText42));
					return;
				}

				AdsController.Instance.ShowRewardAds($"SelectSkillInChapter", () =>
				{
					// AdventureController.Instance.SendRefreshSkillMainLevel(BattleSkillRefreshTyp.Ads);
				});
			}
			else if (BattleDataManager.Instance.BattleMode == BattleMode.TowerBattle)
			{
				if (BattleController.Instance.AdRefreshSkillTimes <= 0)
				{
					GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText42));
					return;
				}
				AdsController.Instance.ShowRewardAds($"selectSkillInTower", () =>
				{
					TowerController.Instance.SendRefreshSkillTowerFloor(BattleSkillRefreshTyp.Ads);
				});
			}
		}
	
	}
}
