using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto; 
using System.Collections.Generic;
using Google.Protobuf;
using Slot.Config;
using Slot.Data;
using System;

namespace Slot.Game
{
	public class BattleSkillInfoUI : BattleSkillInfoUIBase
	{
		private int CurIndex;
		private BattleSkillInfo CurSelectSkill;
		private List<BattleSkillInfo> AllSkills;
		public List<GameObject> stars;
		public List<GameObject> selelctBgs;
		public List<GameObject> normalBgs;
		private Action CloseCallback;
		public override void Refresh()
		{
			CurSelectSkill = (BattleSkillInfo)uiParams[0];
			AllSkills = (List<BattleSkillInfo>)uiParams[1];
			CurIndex = (int)uiParams[2];
			CloseCallback = (Action)uiParams[3];
			RefreshLan();
			RefreshContent(CurSelectSkill);
		}

		private void RefreshLan()
		{
			e_skillEffTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText15);
		}
		
		private void RefreshContent(BattleSkillInfo skillInfo)
		{
			
			// SkillEntity skillEntity = DataCenter.SkillData.GetSkillEntity(skillInfo.Id);
			// BattleSkillInfo haveSkillInfo = null;
			// e_headImg.gameObject.SetActive(skillEntity.skillGrowCfg.HeroId > 0);
			// var list = BattleController.Instance.AllBattleSkills;
			// for (int i = 1; i < list.Count; i++)
			// {
			// 	if (list[i].Id == skillEntity.skillGrowCfg.Id)
			// 	{
			// 		haveSkillInfo = list[i];
			// 	}
			// }
			// if (haveSkillInfo != null)
			// {
			// 	if (haveSkillInfo.Star >= skillEntity.skillGrowCfg.AttributeStarCost.Count)
			// 	{
			// 		e_progressValueTxt.text = "Max";
			// 		e_progressValueImg.fillAmount = 1;
			// 	}
			// 	else
			// 	{
			// 		int need = skillEntity.skillGrowCfg.AttributeStarCost[haveSkillInfo.Star];
			// 		long have = haveSkillInfo.Count;
			// 		e_progressValueTxt.text = string.Format("{0}/{1}", have, need);
			// 		e_progressValueImg.fillAmount = have * 1.0f / need;
			// 	}
			// 	e_progressValueImg.transform.parent.gameObject.SetActive(true);
			// 	for (int i = 0; i < stars.Count; i++)
			// 	{
			// 		stars[i].SetActive(haveSkillInfo.Star > i);
			// 	}
			// 	for (int i = 0; i < selelctBgs.Count; i++)
			// 	{
			// 		selelctBgs[i].SetActive(haveSkillInfo.Star >= i+1);
			// 		normalBgs[i].SetActive(haveSkillInfo.Star < i+1);
			// 	}
			// }
			// else
			// {
			// 	e_progressValueImg.transform.parent.gameObject.SetActive(false);
			// 	for (int i = 0; i < stars.Count; i++)
			// 	{
			// 		stars[i].SetActive(false);
			// 	}
			// 	for (int i = 0; i < selelctBgs.Count; i++)
			// 	{
			// 		selelctBgs[i].SetActive(false);
			// 		normalBgs[i].SetActive(true);
			// 	}
			// }
			// SkillCfg cfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(skillEntity.skillGrowCfg.Skill1, skillEntity.GetSkillLv());
			// SetImageSprite(e_qualityBgImg, GameConst.ImageCommonQualityPath, string.Format("skill_quality_{0}", skillEntity.skillGrowCfg.Qlt));
			// SetImageSprite(e_typeBgImg, GameConst.ImageSkillPath, string.Format("skill_type_{0}", skillEntity.skillGrowCfg.Group));
			// SetImageSprite(e_IconImg, GameConst.IconSkillPath, cfg.SkillIcon);
			// SetImageSprite(e_qualityInfobgImg, GameConst.ImageEquipPath, string.Format("equip_infobg{0}", skillEntity.skillGrowCfg.Qlt));

			// e_nameTxt.text = GameUtils.GetQualityColorTxt(skillEntity.SkillName, skillEntity.skillGrowCfg.Qlt);
			// SkillCfg skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(skillEntity.skillGrowCfg.Skill1, skillEntity.GetSkillLv());
			// e_content1Txt.text = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg.Id).SkillDescription;
			// skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(skillEntity.skillGrowCfg.Skill2, skillEntity.GetSkillLv());
			// e_content2Txt.text = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg.Id).SkillDescription;
			// skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(skillEntity.skillGrowCfg.Skill3, skillEntity.GetSkillLv());
			// e_content3Txt.text = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg.Id).SkillDescription;
			// e_leftBtn.gameObject.SetActive(AllSkills != null); 
			// e_rightBtn.gameObject.SetActive(AllSkills != null);
		}

		protected override void OnCloseBtn()
		{
			CloseUI();
		}
		
		public override void OnClose()
		{
			CloseCallback?.Invoke();
		}
		
		protected override void OnLeftBtn()
		{
			if (CurSelectSkill == null)
				return;
			CurIndex--;
			if (CurIndex < 0)
			{
				CurIndex = AllSkills.Count - 1;
			}
			CurSelectSkill = AllSkills[CurIndex];
			RefreshContent(CurSelectSkill);
		}
		
		protected override void OnRightBtn()
		{
			if (CurSelectSkill == null)
				return;
			CurIndex++;
			if (CurIndex > AllSkills.Count - 1)
			{
				CurIndex = 0;
			}
			CurSelectSkill = AllSkills[CurIndex];
			RefreshContent(CurSelectSkill);
		}
		
		protected override void OnText1Click()
		{
			OnTextClick(0);
		}

		protected override void OnText2Click()
		{
			OnTextClick(1);
		}

		protected override void OnText3Click()
		{
			OnTextClick(2);
		}
		private void OnTextClick(int index)
		{
			SkillLanguageCfg languageCfg;
			Transform paTransform;
			SkillEntity curSkillEntity = DataCenter.SkillData.GetSkillEntity(CurSelectSkill.Id);
			if (index == 0)
			{
				SkillCfg skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(curSkillEntity.skillGrowCfg.Skill1, curSkillEntity.GetSkillLv());
				languageCfg = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg.Id);
				paTransform = e_content1Txt.transform;
			}
			// else if (index == 1)
			// {
			// 	SkillCfg skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(curSkillEntity.skillGrowCfg.Skill2, curSkillEntity.GetSkillLv());
			// 	languageCfg = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg.Id);
			// 	paTransform = e_content2Txt.transform;
			// }
			// else
			// {
			// 	SkillCfg skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(curSkillEntity.skillGrowCfg.Skill3, curSkillEntity.GetSkillLv());
			// 	languageCfg = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg.Id);
			// 	paTransform = e_content3Txt.transform;
			// }
			// if (languageCfg.SkillDescriptionTips != "" && languageCfg.SkillDescriptionTips != null)
			// 	SkillController.Instance.OpenCommonSkillTipsUI(paTransform.GetComponent<RectTransform>(), languageCfg.SkillName, languageCfg.SkillDescriptionTips);
		}
		
	}
}
