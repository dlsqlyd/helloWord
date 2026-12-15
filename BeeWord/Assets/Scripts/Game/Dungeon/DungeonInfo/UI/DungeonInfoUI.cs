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
	public class DungeonInfoUI : DungeonInfoUIBase
	{
		public override bool FullScreen => false;
		public GameObject[] monsterGos;
		public GameObject[] monsterInfoGos;
		public TextMeshProUGUI[] monsterTxtL;
		public UIClickEvent[] monsterInfoBtnL;
		public TagGroup hardTag;
		public TagGroup waveTag;
		private DungeonCfg cfg;
		private List<RewardData> rewardL;
		public Image e_itemImg;

		public override void Init()
		{
			base.Init();
			waveTag.SetClickCallback(i =>
			{
				SetMonster();
			});
			rewardL = new List<RewardData>();
		}

		public override void Refresh()
		{
			base.Refresh();
			cfg = ConfigCenter.DungeonCfgColl.GetDataById((int)uiParams[0]);
			RefreshContent();
		}

		void RefreshContent()
		{
			e_nameTxt.text = ConfigCenter.GetGlobalString(cfg.NameDungeonStage);
			string imgPath = string.Format(GameConst.LevelBattleBgSpriteName, cfg.Monsterbg);
			LoadAssetAsync<Sprite>(imgPath, (sprite =>
			{
				e_bgImg.sprite = sprite;
			}));
			SetHardTag();
			SetWaveTag();
			SetReward();
			SetBtn();
			SetPower();
			waveTag.SetLightingIdx(0);
		}

		void SetPower()
		{
			EntityBase entity = BattleDataManager.Instance.GetWorld().HeroEntity;
			var pow = BattleDataManager.Instance.GetBattlePower(entity);
			// var suggestStr = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDungeon5);
			// var powStr = pow < cfg.Power ? "<color="+GameConst.Red1Color+">{0}</color>" : "<color="+GameConst.Green3Golor+">{0}</color>";
			// e_powerTxt.text = suggestStr + string.Format(powStr, pow) + "/" + cfg.Power;
		}

		protected override void OnCloseBtn()
		{
			base.OnCloseBtn();
			CloseUI();
		}

		protected override void OnHelpBtn()
		{
			base.OnHelpBtn();
			var data = GetWaveData();
			var param = new EnemyUIParam();
			param.monsterWaves = data.Item1;
			param.rewards = data.Item2;
			param.type = EnemyUIShowType.Waves;
			param.bgName = cfg.Monsterbg;
			param.bottomTagIdx = waveTag.lightingIdx;
			MapEnemyUI.OpenUI(param);
		}

		(List<List<int>>, List<List<RewardData>>) GetWaveData()
		{
			List<List<int>> idL = new List<List<int>>();
			List<List<RewardData>> randomRewards = new List<List<RewardData>>();
			foreach (var monsterWaveId in cfg.Monster)
			{
				var monsterWaveCfg = ConfigCenter.DungeonMonsterCfgColl.GetDataById(monsterWaveId[0]);
				idL.Add(monsterWaveCfg.MonsterId);
				var reward = GameUtils.GetMonsterReward(monsterWaveCfg.ProbabilityReward, monsterWaveCfg.Reward);
				randomRewards.Add(reward);
			}
			return (idL, randomRewards);
		}

		protected override void OnChallengeBtn()
		{
			base.OnChallengeBtn();
			// if (DataCenter.worldBossData.preTeamInfo != null)
			// {
			// 	GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRuinBoss49));
			// 	return;
			// }
			/*DataCenter.DungeonData.data.FreeClgTime.TryGetValue(cfg.Id, out int useTimes);
			int freeTimes = cfg.FreeTimes - useTimes;
			bool canFight = freeTimes > 0 || DataCenter.BagData.GetItemNum(ItemConst.DungeonItem) >= cfg.Cost;
			if (!canFight)
			{
				GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquip29));
				return;
			}
			if (EquipController.Instance.IsBagFull())
			{
				var tipsData = new CommonTipsPopUI.TipsData()
				{
					Title = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDungeon10),
					Content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDungeon11),
					OkCall = () =>
					{
						DungeonController.Instance.SendStartBattle(cfg.Id);
					}
				};
				CommonPopUIController.Instance.OpenTips(tipsData);
				return;
			}
			DungeonController.Instance.SendStartBattle(cfg.Id);*/
		}

		protected override void OnRightBtn()
		{
			base.OnRightBtn();
			cfg = ConfigCenter.DungeonCfgColl.GetDataByChapter(cfg.Chapter)[(cfg.Stage + 1) - 1];
			RefreshContent();
		}

		protected override void OnLeftBtn()
		{
			base.OnLeftBtn();
			cfg = ConfigCenter.DungeonCfgColl.GetDataByChapter(cfg.Chapter)[(cfg.Stage - 1) - 1];
			RefreshContent();
		}


		void SetHardTag()
		{

		}

		void SetWaveTag()
		{
			// e_waveTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDungeon3);
			waveTag.SetActiveCount(cfg.Monster.Count);
		}

		void SetReward()
		{
			SetRewardList();
			// e_rewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDungeon4);
			e_rewardScroll.RefillCells(rewardL.Count);
		}

		void SetRewardList()
		{
			rewardL.Clear();
			List<RewardData> anchorRewardL = new List<RewardData>();
			List<RewardData> randomRewardL = new List<RewardData>();
			int dungeonMonsterId = 0;
			DungeonMonsterCfg dungeonMonsterCfg = null;
			for (int i = 0; i < cfg.Monster.Count; i++)
			{
				dungeonMonsterId = cfg.Monster[i][0];
				dungeonMonsterCfg = ConfigCenter.DungeonMonsterCfgColl.GetDataById(dungeonMonsterId);
				foreach (var reward in dungeonMonsterCfg.ProbabilityReward)
				{
					var randomReward = new RewardData(reward[0], reward[1], reward[2]);
					randomReward.rate = reward[3] / 100f;
					if (CheckHasReward(randomReward.Id, randomReward.Count, randomReward.rate))
					{
						continue;
					}
					anchorRewardL.Add(randomReward);
				}
			}

			dungeonMonsterId = cfg.Monster[^1][0];
			dungeonMonsterCfg = ConfigCenter.DungeonMonsterCfgColl.GetDataById(dungeonMonsterId);
			foreach (var reward in dungeonMonsterCfg.Reward)
			{
				if (CheckHasReward(reward.Id, reward.Count, 1000))
				{
					continue;
				}
				var randomReward = new RewardData(reward.Type, reward.Id, reward.Count);
				randomReward.rate = 100;
				randomRewardL.Add(randomReward);
			}

			anchorRewardL.Sort(SortAward);
			randomRewardL.Sort(SortAward);
			rewardL.AddRange(anchorRewardL);
			rewardL.AddRange(randomRewardL);
		}

		int SortAward(RewardData a, RewardData b)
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
		}

		bool CheckHasReward(int id, long count, float rate)
		{
			foreach (var rewardData in rewardL)
			{
				if (rewardData.Id == id && rewardData.Count == count && rewardData.rate == rate)
				{
					return true;
				}
			}
			return false;
		}

		protected override void OnRewardScrollRefresh(int idx, BaseCell baseCell)
		{
			base.OnRewardScrollRefresh(idx, baseCell);
			var rewardCell = baseCell as RewardCell;
			rewardCell.Refresh(rewardL[idx]);
			rewardCell.nameText.text = rewardL[idx].rate + "%";
		}

		void SetMonster()
		{
			for (int i = 0; i < monsterGos.Length; i++)
			{
				monsterGos[i].SetActive(false);
				monsterInfoGos[i].SetActive(false);
			}
			var dungeonMonsterId = cfg.Monster[waveTag.lightingIdx][0];
			var dungeonMonsterCfg = ConfigCenter.DungeonMonsterCfgColl.GetDataById(dungeonMonsterId);
			for (int i = 0; i < dungeonMonsterCfg.MonsterId.Count; i++)
			{
				monsterGos[i].SetActive(true);
				monsterInfoGos[i].SetActive(true);
				monsterInfoBtnL[i].AddClickListener(() =>
				{
					var data = GetWaveData();
					var param = new EnemyUIParam();
					param.monsterWaves = data.Item1;
					param.rewards = data.Item2;
					param.type = EnemyUIShowType.Waves;
					param.bgName = cfg.Monsterbg;
					param.bottomTagIdx = waveTag.lightingIdx;
					MapEnemyUI.OpenUI(param);
				});
				var lanCfg = ConfigCenter.MonsterLanguageCfgColl.GetDataById(dungeonMonsterCfg.MonsterId[i]);
				monsterTxtL[i].text = lanCfg.Name;
				ShowMonsterSpine(dungeonMonsterCfg.MonsterId[i], monsterGos[i]);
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

		void SetBtn()
		{
			// e_powerTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDungeon5), 0, cfg.Power);
			var cfgL = ConfigCenter.DungeonCfgColl.GetDataByChapter(cfg.Chapter);
			e_rightBtn.gameObject.SetActive(cfg.Stage < cfgL.Count);
			e_leftBtn.gameObject.SetActive(cfg.Stage > 1);
			var isLock = DataCenter.RoleData.RoleLv < cfg.Playerlevel;
			e_challengeBtn.gameObject.SetActive(!isLock);
			e_itemGo.SetActive(!isLock);
			// e_powerTxt.gameObject.SetActive(!isLock);
			//策划需要屏蔽战力显示
			e_powerTxt.gameObject.SetActive(false);
			e_activeUnlockTxt.gameObject.SetActive(isLock);
			if (cfg.MainTask != 0)
			{
				// var chapterCfg = ConfigCenter.ChapterCfgColl.GetDataById(cfg.MainTask);
				// e_activeUnlockTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquip23)
				// 	, ConfigCenter.GetGlobalString(chapterCfg.NameChapter) + "-" +
				// 	 ConfigCenter.GetGlobalString(chapterCfg.NameLevel));
			}
			else
			{
				// e_activeUnlockTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDungeon8)
				// 	, cfg.Playerlevel);
			}
		/*	DataCenter.DungeonData.data.FreeClgTime.TryGetValue(cfg.Id, out int useTimes);
			int freeTimes = cfg.FreeTimes - useTimes;
			bool isFree = freeTimes > 0;
			e_challengeGreyGo.SetActive(false);
			e_itemGo.SetActive(!isFree);
			if (isFree)
			{
				e_challengeBtnTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDungeon1),
					freeTimes, cfg.FreeTimes);
			}
			else
			{
				var itemCfg = ConfigCenter.ItemCfgColl.GetDataById(ItemConst.DungeonItem);
				SetImageSprite(e_itemImg, GameConst.IconItemPath, itemCfg.Icon);
				e_challengeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDungeon2);
				e_itemTxt.text = GameUtils.FormatItemConsume(ItemConst.DungeonItem, cfg.Cost);
			}*/
		}

		public override void InitEventListener()
		{
			base.InitEventListener();
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDungeonChallenge, HandleChallenge);

		}

		public override void RemoveEventListener()
		{
			base.RemoveEventListener();
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDungeonChallenge, HandleChallenge);

		}

		void HandleChallenge(IMessage msg)
		{
			RspDungeonChallenge rsp = msg as RspDungeonChallenge;
			if (rsp?.Status != 0)
			{
				GameUtils.ShowServerCode(RspGameMsg.RspDungeonChallenge, rsp.Status);
				return;
			}
			CloseUI();
		}

		protected override void OnItemBtn()
		{
			base.OnItemBtn();
			CommonPopUIController.Instance.OpenIconTips(e_itemImg.transform.position, ItemConst.ForgeUpTimeItemId);
		}
	}
}
