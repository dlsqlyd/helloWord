using System;
using System.Collections.Generic;
using BGame.Battle;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Base;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class TowerInfoUI : TowerInfoUIBase
	{
		public override bool FullScreen => false;
		public RewardCell[] firstPassCells;
		public RewardCell[] sweepPassCells;
		public GameObject[] monsterGos;
		public TextMeshProUGUI[] monsterTxtL;
		public UIClickEvent[] monsterInfoBtnL;
		private TowerCfg cfg;
		private int towerIdx;
		private int[] towerTypeL = new int[] { };
		private bool lockFlag = false;
		public override void Init()
		{
			base.Init();
			e_itemImg.GetComponent<UIClickEvent>().AddClickListener(() =>
			{
				CommonPopUIController.Instance.OpenIconTips(e_itemImg.transform.position, ItemConst.DiamondId);
			});
			e_item10Img.GetComponent<UIClickEvent>().AddClickListener(() =>
			{
				CommonPopUIController.Instance.OpenIconTips(e_itemImg.transform.position, ItemConst.DiamondId);
			});
		}

		protected override void OnHelpBtn()
		{
			base.OnHelpBtn();
			var param = new EnemyUIParam();
			param.monsters = cfg.Monster[0];
			param.bgName = cfg.Monsterbg;
			MapEnemyUI.OpenUI(param);
		}

		protected override void OnChallengeBtn()
		{
			base.OnChallengeBtn();
			// if (DataCenter.worldBossData.preTeamInfo != null)
			// {
			// 	GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRuinBoss49));
			// 	return;
			// }
			DungeonController.Instance.StartTowerChallenge(cfg);
		}

		protected override void OnChallengedBtn()
		{
			base.OnChallengedBtn();
			// if (DataCenter.worldBossData.preTeamInfo != null)
			// {
			// 	GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRuinBoss49));
			// 	return;
			// }
			var towerInfo = DataCenter.DungeonData.GetTowerInfo(cfg.Type);
			if (towerInfo.MaxLayers >= ConfigCenter.TowerCfgColl.GetDataByType(cfg.Type).Count)
			{
				// GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTower9));
				return;
			}
			if (lockFlag)
				return;
			lockFlag = true;
			RETime.Instance.CreateSchedule(() =>
            {
                lockFlag = false;
            }, 1);
			DungeonController.Instance.StartTowerChallenge(cfg);
		}


		protected override void OnCloseBtn()
		{
			base.OnCloseBtn();
			CloseUI();
		}

		protected override void OnSweepOneBtn()
		{
			base.OnSweepOneBtn();
			var towerInfo = DataCenter.DungeonData.GetTowerInfo(cfg.Type);
			int DailySweep = (int)towerInfo.DailySweep;
			if ((int)towerInfo.DailySweep >= cfg.Sweep.Count)
			{
				// GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTower12));
				return;
			}
			int cost = cfg.Sweep[DailySweep];
			if (towerInfo.IsDaySweep && DataCenter.BagData.GetItemNum(ItemConst.DiamondId) < cost)
			{
				// GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon4));
				return;
			}

			bool hasFree = !towerInfo.IsDaySweep;
			if (hasFree)
				DungeonController.Instance.SendSweepTower(cfg.Type, 1);
			else
			{ 
				 // 直接扫荡
				var tipsData = new CommonRewardTipsUI.CommonRewardTipUIData();
				tipsData.Content = "";//"\n\n\n" + string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTower10), cost); //, GameUtils.Num2Str(dataHub.HighDmg));
				tipsData.RewardItemId = 0;
				tipsData.RewardNum = 0;
				tipsData.TipsType = CommonTipsType.TowerSweep;
				tipsData.OkCallBack = () =>
				{
					DungeonController.Instance.SendSweepTower(cfg.Type, 1);
				};
				CommonPopUIController.Instance.OpenSecondTips(tipsData);
			}
		}

		protected override void OnSweepTenBtn()
		{
			base.OnSweepTenBtn();
			var towerInfo = DataCenter.DungeonData.GetTowerInfo(cfg.Type);
			int DailySweep = (int)towerInfo.DailySweep;
			int cost = cfg.Sweep[DailySweep];
			if (DataCenter.BagData.GetItemNum(ItemConst.DiamondId) < cost * 10)
			{
				// GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkill20));
				return;
			}
			DungeonController.Instance.SendSweepTower(cfg.Type, 10);
		}

		protected override void OnRightBtn()
		{
			base.OnRightBtn();
			if (!GameUtils.CheckModuleIsOpen(towerTypeL[towerIdx + 1], true))
				return;
			towerIdx++;
			RefreshContent();
		}

		protected override void OnLeftBtn()
		{
			base.OnLeftBtn();
			if (!GameUtils.CheckModuleIsOpen(towerTypeL[towerIdx - 1], true))
				return;
			towerIdx--;
			RefreshContent();
		}

		public override void Refresh()
		{
			base.Refresh();
			towerIdx = (int)uiParams[0];
			RefreshContent();
		}

		void RefreshContent()
		{
			var towerType = towerTypeL[towerIdx];
			var layer = Math.Min(DataCenter.DungeonData.GetTowerInfo(towerType).MaxLayers + 1,
				ConfigCenter.TowerCfgColl.GetDataByType(towerType).Count);
			RELog.Log("towerIdx:" + towerIdx);
			RELog.Log("layer:" + layer);
			cfg = ConfigCenter.TowerCfgColl.GetDataByType(towerType)[layer - 1];
			RELog.Log("TowerCfgColl.Id:" + cfg.Id);
			// e_titleTxt.text = ConfigCenter.FunctionOpenLanguageCfgColl.GetDataById(towerType).Name
			// 	+ "-" + string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTower3), layer);
			SetFirstPassReward();
			SetSweepReward();
			SetBtn();
			SetMonster();
			ShowBg();
			SetPower();
		}

		void SetPower()
		{
			// EntityBase entity = BattleDataManager.Instance.GetWorld().HeroEntity;
			// var pow = BattleDataManager.Instance.GetBattlePower(entity);
			// var suggestStr = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDungeon5);
			// var powStr = pow < cfg.Power ? "<color=#F93B3B>{0}</color>" : "<color=#49B777>{0}</color>";
			// e_powerTxt.text = suggestStr + string.Format(powStr, pow) + "/" + cfg.Power;
			//策划需要屏蔽战力显示
			// e_powerTxt.text = string.Empty;
		}

		void ShowBg()
		{
			string imgPath = string.Format(GameConst.LevelBattleBgSpriteName, cfg.Monsterbg);
			LoadAssetAsync<Sprite>(imgPath, (sprite =>
			{
				e_bgImg.sprite = sprite;
			}));
		}

		void SetFirstPassReward()
		{
			// e_firstRewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTower4);
			for (int i = 0; i < firstPassCells.Length; i++)
			{
				bool hasReward = i < cfg.RewardFirst.Count;
				firstPassCells[i].gameObject.SetActive(hasReward);
				if (!hasReward)
					continue;
				bool isReceived = DataCenter.DungeonData.GetTowerInfo(cfg.Type).MaxLayers >= cfg.Floor;
				firstPassCells[i].SetParentUI(this);
				firstPassCells[i].Refresh(cfg.RewardFirst[i], isReceived);
			}
		}

		void SetSweepReward()
		{
			e_sweepRewardGo.SetActive(cfg.Floor > 1);
			if (cfg.Floor == 1)
				return;
			var towerInfo = DataCenter.DungeonData.GetTowerInfo(cfg.Type);
			var sweepCfg = ConfigCenter.TowerCfgColl.GetDataByType(cfg.Type)[towerInfo.MaxLayers - 1];
			// e_sweepRewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTower5);
			for (int i = 0; i < sweepPassCells.Length; i++)
			{
				bool hasReward = i < sweepCfg.RewardSweep.Count;
				sweepPassCells[i].gameObject.SetActive(hasReward);
				if (!hasReward)
					continue;
				sweepPassCells[i].SetParentUI(this);
				sweepPassCells[i].Refresh(sweepCfg.RewardSweep[i]);
			}
		}

		void SetBtn()
		{
			var towerInfo = DataCenter.DungeonData.GetTowerInfo(cfg.Type);
			e_sweepBtnsGo.SetActive(towerInfo.MaxLayers > 0);
			GameUtils.SetGrey(e_sweepOneBtn.transform, false);
			e_itemTxt.transform.parent.gameObject.SetActive(true);
			e_challengeBtn.gameObject.SetActive(towerInfo.MaxLayers == 0);
			e_challengeGreyGo.SetActive(towerInfo.MaxLayers >= ConfigCenter.TowerCfgColl.GetDataByType(cfg.Type).Count);
			e_powerTxt.text = string.Empty;
			// if (towerInfo.MaxLayers > 0)
			// {
			// 	var item = ConfigCenter.ItemCfgColl.GetDataById(ItemConst.DiamondId);
			// 	SetImageSprite(e_itemImg, GameConst.IconItemPath, item.Icon);
			// 	SetImageSprite(e_item10Img, GameConst.IconItemPath, item.Icon);
			// 	bool hasFree = !towerInfo.IsDaySweep;
			// 	e_itemImg.gameObject.SetActive(!hasFree);
			// 	if ((int)towerInfo.DailySweep >= cfg.Sweep.Count)
			// 	{
			// 		e_itemTxt.transform.parent.gameObject.SetActive(false);
			// 		GameUtils.SetGrey(e_sweepOneBtn.transform, true);
			// 	}
			// 	else
			// 	{
			// 		e_itemTxt.gameObject.SetActive(true);
			// 		int DailySweep = (int)towerInfo.DailySweep;
			// 		int cost = cfg.Sweep[DailySweep];
			// 		e_itemTxt.text = hasFree ? string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTower8), 1, 1)
			// 			: GameUtils.FormatItemConsume(ItemConst.DiamondId, cost);
			// 		e_item10Txt.text = GameUtils.FormatItemConsume(ItemConst.DiamondId, cost * 10);
			// 		if (hasFree)
			// 			e_powerTxt.text = string.Empty;
			// 		else
			// 			e_powerTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTower11), cfg.Sweep.Count - DailySweep, cfg.Sweep.Count);
			// 	}				
			// }

			// e_challengeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDungeon2);
			// e_challengedBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDungeon2);
			// e_sweepOneTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTower6);
			// e_sweepTenTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTower7);
			e_leftBtn.gameObject.SetActive(false);//(towerIdx > 0);
			e_rightBtn.gameObject.SetActive(false);//(towerIdx < towerTypeL.Length - 1);
		}

		void SetMonster()
		{
			foreach (var monsterGo in monsterGos)
			{
				monsterGo.SetActive(false);
			}
			var towerMonsterId = cfg.Monster[0];
			for (int i = 0; i < towerMonsterId.Count; i++)
			{
				monsterGos[i].SetActive(true);
				var lanCfg = ConfigCenter.MonsterLanguageCfgColl.GetDataById(towerMonsterId[i]);
				monsterTxtL[i].text = lanCfg.Name;
				ShowMonsterSpine(towerMonsterId[i], monsterGos[i]);
				monsterInfoBtnL[i].AddClickListener(() =>
				{
					var param = new EnemyUIParam();
					param.monsters = towerMonsterId;
					param.bgName = cfg.Monsterbg;
					MapEnemyUI.OpenUI(param);
				});
			}
		}

		void ShowMonsterSpine(int monsterId, GameObject monsterParentGo)
		{
			var cfg = ConfigCenter.MonsterCfgColl.GetDataById(monsterId);
			try
			{
				LoadAssetAsync<GameObject>(string.Format(GameConst.MonsterUISpinesPath, cfg.Model), (obj) =>
				{
					GameUtils.ClearAllChild(monsterParentGo.transform);
					obj = Instantiate(obj, monsterParentGo.transform, false);
					obj.name = cfg.Model;
				});
			}
			catch (Exception e)
			{
				RELog.LogError(e.Message);
			}
		}

		public override void InitEventListener()
		{
			base.InitEventListener();
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSweepTrialTower, HandleTowerSweep);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspTrialTowerSync, HandleRspTrialTowerSync);

        }

		public override void RemoveEventListener()
		{
			base.RemoveEventListener();
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSweepTrialTower, HandleTowerSweep);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspTrialTowerSync, HandleRspTrialTowerSync);

        }

		void HandleTowerSweep(IMessage message)
		{
			RspSweepTrialTower rsp = message as RspSweepTrialTower;
			if (rsp?.Status != 0)
			{
				GameUtils.ShowServerCode(RspGameMsg.RspSweepTrialTower, rsp.Status);
				return;
			}
			// var rewardData = DataUtils.ServerRewardsConvertReward(rsp.Rewards);
			// // DungeonController.Instance.OpenSettleUI(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTower5),
			// 	string.Empty, rewardData, false);
			Refresh();
		}

		private void HandleRspTrialTowerSync(IMessage message)
		{
            RspTrialTowerSync data = message as RspTrialTowerSync;
            if (data.Status != 0) return;
            Refresh();
        }

    }
}
