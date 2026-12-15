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
using Spine.Unity;
using TMPro;
namespace Slot.Game
{
	public class DungeonSelectUIBossObj : DungeonSelectUIBossObjBase
	{
		public TextMeshProUGUI[] infoTitle;
		public TextMeshProUGUI[] infoValue;

		public TextMeshProUGUI attrTxt;
		private List<TextMeshProUGUI> attrTxts = new();
		public TextMeshProUGUI[] skillTxt;
		public TagGroup monsterTag;
		public TagGroup chapterTag;
		private List<RuinBossCfg> cfgL;
		private int activeMonsterId;
		List<RewardData> rewardL;
		private GameObject boosSpineGo;

		public override void Init()
		{
			base.Init();
			//chapterTag.SetClickCallback(i =>
			//{
			//	cfgL = ConfigCenter.RuinBossCfgColl.GetDataByType(i + 1);
			//	monsterTag.SetActiveCount(cfgL.Count);
			//	activeMonsterId = DataCenter.worldBossData.GetActiveId(chapterTag.lightingIdx + 1);
			//	for (int j = 0; j < cfgL.Count; j++)
			//	{
			//		if (cfgL[j].Id == activeMonsterId)
			//		{
			//			monsterTag.SetLightingIdx(j);
			//			return;
			//		}
			//	}
			//	monsterTag.SetLightingIdx(0);
			//});
			//monsterTag.SetClickCallback(i =>
			//{
			//	RefreshContent();
			//});
		}

		public override void RefreshContent()
		{
			//base.RefreshContent();
			//e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRuinBoss);
			//var cfg = cfgL[monsterTag.lightingIdx];
			//activeMonsterId = DataCenter.worldBossData.GetActiveId(cfg.Type);
			//var monsterCfg = ConfigCenter.RuinBossMonsterCfgColl.GetDataById(cfg.Monster[0][0]);
			//ShowMonster(monsterCfg.MonsterId[0]);
			//rewardL = GameUtils.GetMonsterReward(cfg.ProbabilityReward, cfg.Reward);
			//ShowReward();
			//SetBtn();
		}

		void SetBtn()
		{
			// var cfg = cfgL[monsterTag.lightingIdx];
			// var isActive = activeMonsterId == cfg.Id;
			// // e_challengeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRuinBoss2);
			// bool isUnlock = DataCenter.RoleData.RoleLv >= cfg.Playerlevel;
			// e_challengeBtn.gameObject.SetActive(isActive && isUnlock);
			// e_lockImg.gameObject.SetActive(!isUnlock);
			// e_lockTipTxt.gameObject.SetActive(!isActive || !isUnlock);
			// e_lockTipTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRuinBoss5), cfg.Playerlevel);
			// if (!isActive && isUnlock)
			// 	e_lockTipTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRuinBoss4);
			// SetTime();
			// e_leftBtn.gameObject.SetActive(monsterTag.lightingIdx > 0);
			// e_rightBtn.gameObject.SetActive(monsterTag.lightingIdx < cfgL.Count - 1);
		}

		void SetTime()
		{
			//var cfg = cfgL[monsterTag.lightingIdx];
			//var isActive = activeMonsterId == cfg.Id;
			//if (!isActive)
			//{
			//	e_timeTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRuinBoss3),
			//		GameUtils.FormatTime(DataCenter.worldBossData.GetRestTime(cfg.Id)));
			//}
			//else
			//{
			//	e_timeTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRuinBoss1),
			//					 GameUtils.FormatTime(DataCenter.worldBossData.GetRestTime(cfg.Id)));
			//}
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
			// infoValue[2].text = GameUtils.Num2Str(tempCfg.AdBasic);
			// infoValue[3].text = GameUtils.Num2Str(tempCfg.DrBasic);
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
			for (int i = 0; i < skillTxt.Length; i++)
			{
				skillTxt[i].text = string.Empty;
				if (cfg.SkillGroup.Count <= i + 1)
				{
					continue;
				}
				var lanCfg = ConfigCenter.SkillLanguageCfgColl.GetDataById(ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(cfg.SkillGroup[i + 1], cfg.SpriteSkillLv[i + 1]).Id);
				skillTxt[i].text = "<color=#DFA648>" + lanCfg.SkillName + "</color>: " + lanCfg.SkillDescription;
			}
		}

		void SetMonsterSpine(int monsterId)
		{
			var cfg = ConfigCenter.MonsterCfgColl.GetDataById(monsterId);
			try
			{
				if (boosSpineGo != null)
				{
					baseUI.ReleaseGameObject(boosSpineGo);
					boosSpineGo = null;
				}

				baseUI.InstantiateGameObjectAsync(string.Format(GameConst.MonsterUISpinesPath, cfg.Model), (RectTransform)e_monsterGo.transform, (go) =>
				{
					if (boosSpineGo != null)
					{
						baseUI.ReleaseGameObject(boosSpineGo);
						boosSpineGo = null;
					}

					boosSpineGo = go;
					boosSpineGo.name = cfg.Model;
					var isActive = activeMonsterId == cfgL[monsterTag.lightingIdx].Id;
					boosSpineGo.GetComponentInChildren<SkeletonGraphic>().color = isActive ? Color.white : new Color(0.6f, .6f, .6f);
				});

				// baseUI.LoadAssetAsync<GameObject>(string.Format(GameConst.MonsterUISpinesPath, cfg.Model), (obj) =>
				// {
				// 	if (obj == null)
				// 		return;
				// 	GameUtils.ClearAllChild(e_monsterGo.transform);
				// 	obj = Instantiate(obj, e_monsterGo.transform, false);
				// 	obj.name = cfg.Model;
				// 	var isActive = activeMonsterId == cfgL[monsterTag.lightingIdx].Id;
				// 	obj.GetComponentInChildren<SkeletonGraphic>().color = isActive ? Color.white : new Color(0.6f, .6f, .6f);
				// });
			}
			catch (Exception e)
			{
				RELog.LogError(e.Message);
			}
		}

		void ShowReward()
		{
			// e_rewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain21);
			e_rewardScroll.RefillCells(rewardL.Count);
			ScrollRect scroll = e_rewardScroll.GetComponent<ScrollRect>();
			float width = scroll.content.rect.width;
			float height = scroll.content.rect.height;
			scroll.viewport.sizeDelta = new Vector2(width, height);
			RectTransform rt = (RectTransform)scroll.transform;
			rt.sizeDelta = new Vector2(width, height);
		}

		protected override void OnRewardScrollRefresh(int idx, BaseCell baseCell)
		{
			base.OnRewardScrollRefresh(idx, baseCell);
			var cell = baseCell as RewardCell;
			cell.Refresh(rewardL[idx]);
			if (rewardL.Count < 5)
			{
				cell.RefreshCellCenterPos(e_rewardScroll as REScrollRectCommon, rewardL.Count);
			}
			cell.nameText.text = rewardL[idx].rate + "%";
		}

		protected override void OnChallengeBtn()
		{
			base.OnChallengeBtn();
		}

		protected override void OnHelpBtn()
		{
		
		}
		protected override void OnAttrBtn()
		{
			
		}

		protected override void OnLeftBtn()
		{
			base.OnLeftBtn();
			if (monsterTag.lightingIdx == 0)
			{
				monsterTag.SetLightingIdx(cfgL.Count - 1);
			}
			else
			{
				monsterTag.SetLightingIdx(monsterTag.lightingIdx - 1);
			}
		}

		protected override void OnRightBtn()
		{
			base.OnRightBtn();
			if (monsterTag.lightingIdx >= cfgL.Count - 1)
			{
				monsterTag.SetLightingIdx(0);
			}
			else
			{
				monsterTag.SetLightingIdx(monsterTag.lightingIdx + 1);
			}
		}

		public override void InitEventListener()
		{
			base.InitEventListener();
			DataEvent.TimeContainer.AddListener(TimeEventType.Tick, SetTime);

		}

		public override void RemoveEventListener()
		{
			base.RemoveEventListener();
			DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, SetTime);
		}

	}
}
