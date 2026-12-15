using System;
using System.Collections.Generic;
using BGame.Battle;
using Slot.Config;
using Slot.Data;
using SP.Base;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public enum EnemyUIShowType
	{
		Monsters = 0,//按照怪物列表显示敌人
		Waves, //按照波次显示敌人
	}

	public class EnemyUIParam
	{
		public List<List<int>> monsterWaves;
		public List<int> monsters;
		public EnemyUIShowType type;//界面显示类型
		public List<List<RewardData>> rewards;
		public List<List<Reward>> passRewards;
		public List<bool> isPassed;
		public string bgName;
		public int bottomTagIdx;
	}

	public class MapEnemyUI : MapEnemyUIBase
	{
		public const string uiPath = "prefabs/ui/map/map_enemy_ui.prefab";
		public TextMeshProUGUI[] infoTitle;
		public TextMeshProUGUI[] infoValue;
		public TextMeshProUGUI attrTxt;
		private List<TextMeshProUGUI> attrTxts = new();
		public TextMeshProUGUI[] skillTxt;
		public TagGroup bottomTag;
		public TagGroup topTag;
		private EnemyUIParam param;
		public override bool FullScreen => false;
		private int passRewardIdx;

		//按照怪物列表显示敌人
		public static void OpenUI(EnemyUIParam param)
		{
			if (param.rewards == null)
				param.rewards = new List<List<RewardData>>(1) { new List<RewardData>() };
			ManagerCenter.UiMgr.OpenUI<MapEnemyUI>(uiPath, param);
		}

		protected override void OnCloseBtn()
		{
			base.OnCloseBtn();
			CloseUI();
		}

		protected override void OnAttrBtn()
		{
			base.OnAttrBtn();
			return;
			
		}

		protected override void OnLeftBtn()
		{
			base.OnLeftBtn();
			if (topTag.lightingIdx == 0)
			{
				topTag.SetLightingIdx(param.monsterWaves[bottomTag.lightingIdx].Count - 1);
			}
			else
			{
				topTag.SetLightingIdx(topTag.lightingIdx - 1);
			}
		}

		protected override void OnRightBtn()
		{
			base.OnRightBtn();
			if (topTag.lightingIdx >= param.monsterWaves[bottomTag.lightingIdx].Count - 1)
			{
				topTag.SetLightingIdx(0);
			}
			else
			{
				topTag.SetLightingIdx(topTag.lightingIdx + 1);
			}
		}

		public override void Refresh()
		{
			base.Refresh();
			param = uiParams[0] as EnemyUIParam;
			if (param.type == EnemyUIShowType.Waves)
			{
				ShowWaveContent();
			}
			else if (param.type == EnemyUIShowType.Monsters)
			{
				ShowMonsterContent();
			}
			if (param.bgName != string.Empty)
			{
				string imgPath = string.Format(GameConst.LevelBattleBgSpriteName, param.bgName);
				LoadAssetAsync<Sprite>(imgPath, (sprite =>
				{
					e_bgImg.sprite = sprite;
				}));
			}
		}

		//根据波次数据展示怪物
		void ShowWaveContent()
		{
			bottomTag.SetActiveCount(param.monsterWaves.Count);
			bottomTag.SetClickCallback(i =>
			{
				topTag.gameObject.SetActive(param.monsterWaves[i].Count > 1);
				e_leftBtn.gameObject.SetActive(param.monsterWaves[i].Count > 1);
				e_rightBtn.gameObject.SetActive(param.monsterWaves[i].Count > 1);
				ShowReward(i);
				topTag.SetActiveCount(param.monsterWaves[i].Count);
				topTag.SetClickCallback(j =>
				{
					ShowMonster(param.monsterWaves[i][j]);
				});
				topTag.SetLightingIdx(topTag.lightingIdx);

			});
			bottomTag.gameObject.SetActive(param.monsterWaves.Count > 1);
			bottomTag.SetLightingIdx(param.bottomTagIdx);
		}

		//根据怪物数据展示怪物
		void ShowMonsterContent()
		{
			topTag.gameObject.SetActive(false);
			e_leftBtn.gameObject.SetActive(false);
			e_rightBtn.gameObject.SetActive(false);
			topTag.gameObject.SetActive(false);
			bottomTag.SetActiveCount(param.monsters.Count);
			bottomTag.SetClickCallback(i =>
			{
				ShowMonster(param.monsters[i]);
				ShowReward(i);
			});
			bottomTag.SetLightingIdx(param.bottomTagIdx);
			bottomTag.gameObject.SetActive(param.monsters.Count > 1);
		}

		void ShowMonster(int monsterId)
		{
			SetMonsterInfo(monsterId);
			SetMonsterAttrValue(monsterId);
			SetMonsterSkill(monsterId);
			SetMonsterSpine(monsterId);
		}

		void SetMonsterInfo(int monsterId)
		{
			var cfg = ConfigCenter.MonsterCfgColl.GetDataById(monsterId);
			var lanCfg = ConfigCenter.MonsterLanguageCfgColl.GetDataById(monsterId);
			e_nameTxt.text = lanCfg.Name;
			// infoTitle[0].text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain25);
			infoValue[0].text = cfg.MonsterLv.ToString();
			var tempCfg = ConfigCenter.TemplateCfgColl.GetDataById(cfg.AttrbTemp);
			infoTitle[1].text = ConfigCenter.AttributesLanguageCfgColl.GetDataById((int)AttributeType.Hp * 10).AttribName;
			infoTitle[2].text = ConfigCenter.AttributesLanguageCfgColl.GetDataById((int)AttributeType.AdDmg * 10).AttribName;
			infoTitle[3].text = ConfigCenter.AttributesLanguageCfgColl.GetDataById((int)AttributeType.AtkSpeed * 10).AttribName;
			infoValue[1].text = GameUtils.Num2Str(tempCfg.HpBasic);
			//infoValue[2].text = GameUtils.Num2Str(tempCfg.AdBasic);
			//infoValue[3].text = GameUtils.Num2Str(tempCfg.DrBasic);
		}

		void SetMonsterAttrValue(int monsterId)
		{
			var cfg = ConfigCenter.MonsterCfgColl.GetDataById(monsterId);
			var tempCfg = ConfigCenter.TemplateCfgColl.GetDataById(cfg.AttrbTemp);

			int index = 0;
			for (int i = index; i < attrTxts.Count; i++)
			{
				attrTxts[i].gameObject.CheckSetActive(false);
			}
		}

		private void SetAttrTxt(ref int index, AttributeType type, long value)
		{
			if (value > 0)
			{
				TextMeshProUGUI text = null;
				if (index >= attrTxts.Count)
				{
					text = GameObject.Instantiate<TextMeshProUGUI>(attrTxt, e_attrRootRtf);
					attrTxts.Add(text);
				}
				text = attrTxts[index];
				text.gameObject.CheckSetActive(true);
				var attribName = ConfigCenter.AttributesLanguageCfgColl.GetDataById((int)type * 10 + 2).AttribName;
				var attribType = ConfigCenter.AttributesCfgColl.GetDataById((int)type * 10 + 2).AttribType;
				text.text = attribName + " " + GameUtils.FormatAttrValue(attribType, value, false);
				index++;
			}
		}

		void SetMonsterSkill(int monsterId)
		{
			var cfg = ConfigCenter.MonsterCfgColl.GetDataById(monsterId);
			// e_notSkillTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain20);
			e_notSkillTxt.gameObject.SetActive(cfg.SkillGroup.Count <= 1);
			for (int i = 0; i < 1; i++)
			{
				skillTxt[i].text = string.Empty;
				if (cfg.SkillGroup.Count <= i)
				{
					continue;
				}
				var skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(cfg.SkillGroup[i], cfg.SpriteSkillLv[i]);
				int skillId = skillCfg.Id;
                var lanCfg = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillId);
				if (lanCfg == null)
				{
					RELog.LogError($"技能多语言配置报错  skillId = {skillId}");
				}

				skillTxt[i].text = "<color=#DFA648>" + lanCfg.SkillName + "</color>: " + lanCfg.SkillDescription;
			}
		}

		void SetMonsterSpine(int monsterId)
		{
			var cfg = ConfigCenter.MonsterCfgColl.GetDataById(monsterId);
			try
			{
				LoadAssetAsync<GameObject>(string.Format(GameConst.MonsterUISpinesPath, cfg.Model), (obj) =>
				{
					GameUtils.ClearAllChild(e_monsterGo.transform);
					obj = Instantiate(obj, e_monsterGo.transform, false);
					obj.name = cfg.Model;
				});
			}
			catch (Exception e)
			{
				RELog.LogError(e.Message);
			}
		}

		void ShowPassReward(int idx)
		{
			e_passrewardGo.SetActive(false);
			if (param.passRewards == null)
				return;
			if (param.passRewards[idx] == null)
				return;
			passRewardIdx = idx;
			e_passrewardGo.SetActive(true);
			// e_passRewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTower4);
			e_passRewardScroll.RefillCells(param.passRewards[idx].Count);
		}


		protected override void OnPassRewardScrollRefresh(int idx, BaseCell baseCell)
		{
			base.OnPassRewardScrollRefresh(idx, baseCell);
			var rewardCell = baseCell as RewardCell;
			var rewardL = param.passRewards[passRewardIdx];
			rewardCell.Refresh(rewardL[idx]);
			rewardCell.selectObj.SetActive(param.isPassed[passRewardIdx]);
			rewardCell.RefreshCellCenterPos(e_passRewardScroll as REScrollRectCommon, rewardL.Count);

		}
		protected override void OnRewardScrollRefresh(int idx, BaseCell baseCell)
		{
			base.OnRewardScrollRefresh(idx, baseCell);
			var rewardCell = baseCell as RewardCell;
			var rewardL = param.rewards[bottomTag.lightingIdx];
			rewardCell.Refresh(rewardL[idx]);
			rewardCell.nameText.text = rewardL[idx].rate + "%";
			rewardCell.RefreshCellCenterPos(e_rewardScroll as REScrollRectCommon, rewardL.Count);
		}
		void ShowReward(int idx)
		{
			ShowPassReward(idx);
			var rewards = param.rewards[idx];
			// e_rewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain21);
			if (rewards != null)
			{
				e_rewardScroll.RefillCells(rewards.Count);
			}
		}
	}
}
