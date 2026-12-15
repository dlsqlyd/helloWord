using System;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using System.Collections.Generic;
using Slot.Config;
using Qd.Proto; 

namespace Slot.Game
{
	public class SkillMainUISkill2Obj : SkillMainUISkillObjBase
	{
		private SkillEntity curSkillEntity;
		private List<SkillEntity> skillEntitys;
		public GameObject e_newGo;
		private Action<int> ClickCall;
		private int skillGrowId;
		// public List<GameObject> stars;
		public override void Refresh()
		{
		}

		protected override void OnSkillClickBtn()
		{
			if (ClickCall != null)
			{
				ClickCall?.Invoke(skillGrowId);
				return;
			}
			if (curSkillEntity != null)
				SkillController.Instance.OpenSkillInfoUI(curSkillEntity, skillEntitys);
		}

		public void OpenLongTouch()
		{
			e_skillClickBtn.AddLongClickListener(() =>
			{
				if (curSkillEntity != null)
					SkillController.Instance.OpenSkillInfoUI(curSkillEntity, skillEntitys);
				else
				{
					BattleSkillInfo curBattleSkillInfo = null;
					var list = BattleController.Instance.AllBattleSkills;
					for (int i = 1; i < list.Count; i++)
					{
						if (list[i].Id == skillGrowId)
						{
							curBattleSkillInfo = list[i];
						}
					}
                    var skillEntity = DataCenter.SkillData.GetSkillEntity(curBattleSkillInfo.Id);
                    BattleUIController.Instance.OpenBattleSkillInfoUI(skillEntity, null, 0);
				}
			});
		}

		public void RefreshContent(SkillGrowCfg skillGrowCfg, bool isShowMoreInfo, bool isShowHead, Action<int> clickCall)
		{
			ClickCall = clickCall;
			SkillEntity skillEntity = DataCenter.SkillData.GetSkillEntity(skillGrowCfg.Id);
			e_levelTxt.text = skillEntity == null ? "" : string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13), skillEntity.GetSkillLv());

			skillGrowId = skillGrowCfg.Id;
			SkillCfg cfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(skillGrowCfg.Skill1, 1);
			baseUI.SetImageSprite(e_qualityBgImg, GameConst.ImageCommonQualityPath, string.Format("skill_quality_{0}", skillGrowCfg.Qlt));
			baseUI.SetImageSprite(e_typeBgImg, GameConst.ImageSkillPath, string.Format("skill_type_{0}", skillGrowCfg.Group));
			baseUI.SetImageSprite(e_iconImg, GameConst.IconSkillPath, cfg.SkillIcon);
			e_newTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText16);

			e_levelUpImg.gameObject.SetActive(false);
			e_headImg.gameObject.SetActive(isShowHead && skillGrowCfg.HeroId > 0);
			// e_progressValueImg.transform.parent.gameObject.SetActive(false);
			// e_levelTxt.text = "";
			// if (isShowMoreInfo)
			// {
			// 	BattleSkillInfo haveSkillInfo = null;
			// 	var list = BattleController.Instance.AllBattleSkills;
			// 	for (int i = 1; i < list.Count; i++)
			// 	{
			// 		if (list[i].Id == skillGrowCfg.Id)
			// 		{
			// 			haveSkillInfo = list[i];
			// 		}
			// 	}
			//
			// 	if (haveSkillInfo == null)
			// 	{
			// 		e_progressValueImg.transform.parent.gameObject.SetActive(false);
			// 		e_progressValueTxt.text = "";
			// 		e_progressValueImg.fillAmount = 0;
			// 		for (int i = 0; i < stars.Count; i++)
			// 		{
			// 			stars[i].SetActive(i < 1);
			// 		}
			// 	}
			// 	else
			// 	{
			// 		if (haveSkillInfo.Star >= skillGrowCfg.AttributeStarCost.Count)
			// 		{
			// 			e_progressValueTxt.text = "Max";
			// 			e_progressValueImg.fillAmount = 1;
			// 			for (int i = 0; i < stars.Count; i++)
			// 			{
			// 				stars[i].SetActive(haveSkillInfo.Star > i);
			// 			}
			// 		}
			// 		else
			// 		{
			// 			int need = skillGrowCfg.AttributeStarCost[haveSkillInfo.Star];
			// 			long have = haveSkillInfo.Count;
			// 			e_progressValueTxt.text = string.Format("{0}/{1}", have, need);
			// 			e_progressValueImg.fillAmount = have * 1.0f / need;
			// 			for (int i = 0; i < stars.Count; i++)
			// 			{
			// 				stars[i].SetActive(haveSkillInfo.Star > i);
			// 			}
			// 		}
			// 		e_progressValueImg.transform.parent.gameObject.SetActive(true);
			// 	}
			// }
			// else
			// {
			// 	e_progressValueImg.transform.parent.gameObject.SetActive(false);
			// 	e_progressValueTxt.text = "";
			// 	e_progressValueImg.fillAmount = 0;
			// }

	
			e_greyGo.SetActive(false);
			e_greyGo2.SetActive(false);
			
		}

		public void RefreshContent(SkillEntity skillEntity)
		{
			e_levelTxt.text = skillEntity == null ? "" : string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13), skillEntity.GetSkillLv());
			curSkillEntity = skillEntity;
			skillGrowId = skillEntity.SkillGrowId;
			SkillCfg cfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(skillEntity.skillGrowCfg.Skill1, skillEntity.GetSkillLv());
			baseUI.SetImageSprite(e_qualityBgImg, GameConst.ImageCommonQualityPath, string.Format("skill_quality_{0}", skillEntity.skillGrowCfg.Qlt));
			baseUI.SetImageSprite(e_typeBgImg, GameConst.ImageSkillPath, string.Format("skill_type_{0}", skillEntity.skillGrowCfg.Group));
			baseUI.SetImageSprite(e_iconImg, GameConst.IconSkillPath, cfg.SkillIcon);
			if (skillEntity.IsMaxLevel())
			{
				e_levelUpImg.gameObject.SetActive(false);
				
				e_progressValueTxt.text = "Max";
				e_progressValueImg.fillAmount = 1;
				e_greyGo.SetActive(false);
				e_greyGo2.SetActive(false);
			}
			else
			{
				e_levelUpImg.gameObject.SetActive(skillEntity.IsCanUpgrade());
				e_levelTxt.text = string.Format("Lv.{0}", skillEntity.SkillLv);
				e_progressValueTxt.text = string.Format("{0}/{1}", skillEntity.Num, skillEntity.GetUpgradeCost());
				e_progressValueImg.fillAmount = skillEntity.Num * 1f / skillEntity.GetUpgradeCost();
				e_greyGo.SetActive(!skillEntity.IsUnlock());
				e_greyGo2.SetActive(!skillEntity.IsUnlock());
			}
		}

		public void SetSkillEntitys(List<SkillEntity> list)
		{
			skillEntitys = list;
		}

		public override void RefreshContent()
		{
			if (curSkillEntity == null)
				return;
			RefreshContent(curSkillEntity);
		}
		
	}
}
