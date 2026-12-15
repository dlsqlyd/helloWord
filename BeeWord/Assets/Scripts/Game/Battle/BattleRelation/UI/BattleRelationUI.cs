using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Qd.Proto;
using System.Collections.Generic;
using Slot.Data;

namespace Slot.Game
{
	public class BattleRelationUI : BattleRelationUIBase
	{
		private SkillFactionType curFactionType = SkillFactionType.Greed;
		private List<SkillEntity> skillList;
        private List<SkillEntity> paramSkillList;
        private bool IsNeedStopGame = false;
		public List<GameObject> selectObjs;
		private int activedCount;

		public override void Refresh()
		{
			curFactionType = (SkillFactionType)uiParams[0];
			IsNeedStopGame = (bool)uiParams[1];
            paramSkillList = (List<SkillEntity>)uiParams[2];
            RefreshLan();
			RefreshContent();
			if (IsNeedStopGame)
				GameEvent.BattleContainer.TriggerEvent(BattleEventType.StopGame);
			SetImageSprite(e_type1Btn.GetComponent<Image>(), GameConst.ImageSkillPath, "skill_type_1");
			SetImageSprite(e_type2Btn.GetComponent<Image>(), GameConst.ImageSkillPath, "skill_type_2");
			SetImageSprite(e_type3Btn.GetComponent<Image>(), GameConst.ImageSkillPath, "skill_type_3");
			SetImageSprite(e_type4Btn.GetComponent<Image>(), GameConst.ImageSkillPath, "skill_type_4");
			SetImageSprite(e_type5Btn.GetComponent<Image>(), GameConst.ImageSkillPath, "skill_type_5");
		}

		public override void OnClose()
		{
			base.OnClose();
			if (IsNeedStopGame)
				GameEvent.BattleContainer.TriggerEvent(BattleEventType.PlayGame);
		}

		private void RefreshLan()
		{
			e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText2);
			e_tipTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText6);
			e_skillTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText12);
		}

		protected override void OnCloseBtn()
		{
			CloseUI();
		}
		
		private void RefreshContent()
		{
			for (int i = 0; i < selectObjs.Count; i++)
			{
				selectObjs[i].SetActive((int)curFactionType - 1 == i);
			}
			SetImageSprite(e_typeIconImg, GameConst.ImageSkillPath,  string.Format("skill_type_{0}", (int)curFactionType));
			SkillBookEntity entity = DataCenter.SkillData.GetBookEntity((int)curFactionType);
			SkillCfg cfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(entity.skillContractCfg.Skill[0], entity.GetBookLv());
			SkillLanguageCfg skillLanguageCfg1 = ConfigCenter.SkillLanguageCfgColl.GetDataById(cfg.Id);
			cfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(entity.skillContractCfg.Skill[1], entity.GetBookLv());
			SkillLanguageCfg skillLanguageCfg2 = ConfigCenter.SkillLanguageCfgColl.GetDataById(cfg.Id);
			cfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(entity.skillContractCfg.Skill[2], entity.GetBookLv());
			SkillLanguageCfg skillLanguageCfg3 = ConfigCenter.SkillLanguageCfgColl.GetDataById(cfg.Id);
			e_typeNameTxt.text = GameUtils.GetSkillFactionName(curFactionType);
			e_content1Txt.text = skillLanguageCfg1.SkillDescription;
			e_content2Txt.text = skillLanguageCfg2.SkillDescription;
			e_content3Txt.text = skillLanguageCfg3.SkillDescription;
			e_content1NoActiveTxt.text = skillLanguageCfg1.SkillDescription;
			e_content2NoActiveTxt.text = skillLanguageCfg2.SkillDescription;
			e_content3NoActiveTxt.text = skillLanguageCfg3.SkillDescription;

			if (paramSkillList != null)
			{
				skillList = paramSkillList.FindAll(s => s.skillGrowCfg.Group == (int)curFactionType);
			}
			else
			{
                skillList = new List<SkillEntity>();
                var battleSkillList = BattleController.Instance.GetSkillsByFactionType(curFactionType);
                for (int i = 0; i < battleSkillList.Count; i++)
                {
                    int skillId = battleSkillList[i].Id;
                    var skill = DataCenter.SkillData.GetSkillEntity(skillId);
                    if (skill != null) skillList.Add(skill);
                }
            }

			skillList.Sort((a, b) =>
			{
				int aQlt = a.skillGrowCfg.Qlt;
				int bQlt = b.skillGrowCfg.Qlt;
				if (aQlt == bQlt)
				{
					return a.SkillGrowId - b.SkillGrowId;
				}

				return bQlt - aQlt;
			});
			int count = skillList.Count;
			e_content1Txt.gameObject.SetActive(count >= 2);
			e_content2Txt.gameObject.SetActive(count >= 4);
			e_content3Txt.gameObject.SetActive(count >= 6);
			e_content1NoActiveTxt.gameObject.SetActive(count < 2);
			e_content2NoActiveTxt.gameObject.SetActive(count < 4);
			e_content3NoActiveTxt.gameObject.SetActive(count < 6);

			e_number1Txt.gameObject.SetActive(count >= 2);
			e_number2Txt.gameObject.SetActive(count >= 4);
			e_number3Txt.gameObject.SetActive(count >= 6);
			e_number1NoActiveTxt.gameObject.SetActive(count < 2);
			e_number2NoActiveTxt.gameObject.SetActive(count < 4);
			e_number3NoActiveTxt.gameObject.SetActive(count < 6);
			SetImageSprite(e_flag1Img, GameConst.ImageBattlePath, count >= 2 ? "battle_point_2" : "battle_point_1");
			SetImageSprite(e_flag2Img, GameConst.ImageBattlePath, count >= 4 ? "battle_point_2" : "battle_point_1");
			SetImageSprite(e_flag3Img, GameConst.ImageBattlePath, count >= 6 ? "battle_point_2" : "battle_point_1");


			e_skillNumTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText13), count);
			e_scroll.RefillCells(count);
		}

		protected override void OnType1Btn()
		{
			curFactionType = SkillFactionType.Greed;
			RefreshContent();
		}
		protected override void OnType2Btn()
		{
			curFactionType = SkillFactionType.Rage;
			RefreshContent();
		}
		protected override void OnType3Btn()
		{
			curFactionType = SkillFactionType.Arrogance;
			RefreshContent();
		}
		protected override void OnType4Btn()
		{
			curFactionType = SkillFactionType.Jealousy;
			RefreshContent();
		}
		protected override void OnType5Btn()
		{
			curFactionType = SkillFactionType.BingeEating;
			RefreshContent();
		}

		protected override void OnScrollInit(BaseCell baseCell)
		{
			BattleRelationUICell cell = baseCell as BattleRelationUICell;
			cell.Init();
			cell.SetParentUI(this);
		}
		protected override void OnScrollRefresh(int idx, BaseCell baseCell)
		{
			BattleRelationUICell cell = baseCell as BattleRelationUICell;
			int count = skillList.Count;
			if (idx < 0 || idx >= count)
			{
				cell.gameObject.SetActive(false);
				return;
			}
            cell.gameObject.SetActive(true);
            cell.RefreshContent(idx, skillList[idx], skillList);
		}
	
	}
}
