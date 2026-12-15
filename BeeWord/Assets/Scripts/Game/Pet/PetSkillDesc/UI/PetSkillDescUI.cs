using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using System.Collections.Generic;

namespace Slot.Game
{
	public class PetSkillDescUI : PetSkillDescUIBase
	{
		public GameObject e_skillUnlockGo;
		public GameObject e_skillNextUnlockGo;

		public override void Refresh()
		{
			base.Refresh();

			SkillDescInfoParamData data = (SkillDescInfoParamData)this.uiParams[0];
			PetSkillData skillData = data.SkillData;
			SetSkillData(skillData);
			SetNextSkillData(skillData);
			LayoutRebuilder.ForceRebuildLayoutImmediate(e_contentRtf);

			Locate(data.TargetRectTransform, data.TipsAlignType, Vector2.zero, e_contentRtf);
		}

		private void SetSkillData(PetSkillData skillData)
		{
			SkillCfg skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(skillData.GroupId, skillData.Level);
			var skillLang = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg.Id);
			e_skillLvTxt.text = $"{skillLang.SkillName} Lv.{skillCfg.SkillLevel}";
			// e_skillLvCdTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPartnerSkillTxet1, skillCfg.EnergyCost);
			e_skillLvDescTxt.text = skillLang.SkillDescription;
			e_skillUnlockGo.CheckSetActive(!skillData.IsUnlock); 
			if (!skillData.IsUnlock)
			{
				int nextLv = skillData.Level + 1;
				PartnerCfg partnerCfg = ConfigCenter.PartnerCfgColl.GetDataById(skillData.PetId);
				List<int> skillGroup = partnerCfg.SkillGroup;
				for(int i=0;i<skillGroup.Count;i++)
				{
					int skillGroupId = skillGroup[i];
					if(skillGroupId == skillData.GroupId)
					{
						skillData.UpgradeStarLv = partnerCfg.PartnerSkillLv[i][nextLv - 1];
					}
				} 
				//从附灵里面取
				if(skillData.BUffSkill)
				{
					skillData.UpgradeStarLv = partnerCfg.PartnerSkillTranscendLv[skillData.Level - 1];
				}
				// e_skillUnlockTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPartnerText45, skillData.UpgradeStarLv);
			}
		}

		private void SetNextSkillData(PetSkillData skillData)
		{
			e_lineGo.CheckSetActive(skillData.IsUnlock && !skillData.IsMaxLevel);
			e_skill2Go.CheckSetActive(skillData.IsUnlock && !skillData.IsMaxLevel);
			if (skillData.IsUnlock && !skillData.IsMaxLevel)
			{
				int nextLv = skillData.Level + 1;
				SkillCfg skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(skillData.GroupId, nextLv);
				var skillLang = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg.Id);
				e_skillNextLvTxt.text = $"{skillLang.SkillName} Lv.{skillCfg.SkillLevel}";
				// e_skillNextLvCdTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPartnerSkillTxet1, skillCfg.EnergyCost);
				e_skillNextLvDescTxt.text = skillLang.SkillDescription;
				PartnerCfg partnerCfg = ConfigCenter.PartnerCfgColl.GetDataById(skillData.PetId);
				//从普通技能里面取
				List<int> skillGroup = partnerCfg.SkillGroup;
				for(int i=0;i<skillGroup.Count;i++)
				{
					int skillGroupId = skillGroup[i];
					if(skillGroupId == skillData.GroupId)
					{
						skillData.UpgradeStarLv = partnerCfg.PartnerSkillLv[i][nextLv - 1];
					}
				}

				// if (skillData.UpgradeStarLv > 0)
				// 	e_skillNextUnlockTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPartnerText44, skillData.UpgradeStarLv);
				// else if(skillData.BUffSkill)
				// {
				// 	//从附灵里面取
				// 	skillData.UpgradeStarLv = partnerCfg.PartnerSkillTranscendLv[nextLv - 1];
				// 	// e_skillNextUnlockTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPartnerText45, skillData.UpgradeStarLv);
				// } 
			}
		}

		protected override void OnCloseBtn()
		{
			base.OnCloseBtn();
			CloseUI();
		}
	}
}
