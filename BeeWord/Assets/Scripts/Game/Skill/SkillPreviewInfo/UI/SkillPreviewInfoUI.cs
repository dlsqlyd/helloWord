using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;

namespace Slot.Game
{
	public class SkillPreviewInfoUI : SkillPreviewInfoUIBase
	{
		private SkillEntity curSkillEntity;

		public override void Refresh()
		{
			curSkillEntity = (SkillEntity)uiParams[0];
			RefreshLan();
		}

		private void RefreshLan()
		{
			e_titleTxt.text =  ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText19);
			e_roleAttrTitleTxt.text =  ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText14);
			e_skillEffTitleTxt.text =  ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText15);
			int attrId = curSkillEntity.skillGrowCfg.Attribute;
			e_roleAttrNameTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attrId).AttribName;
			var attrCfg = ConfigCenter.AttributesCfgColl.GetDataById(attrId);
			SetImageSprite(e_attrIconImg, GameConst.IconAttributePath, attrCfg.Icon);
			e_roleAttrValueTxt.text = "+" + curSkillEntity.skillGrowCfg.AttributeNum[curSkillEntity.SkillLv + 1];
			
			SkillCfg skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(curSkillEntity.skillGrowCfg.Skill1, curSkillEntity.SkillLv + 1);
			e_content1Txt.text = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg.Id).SkillDescription;
			// skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(curSkillEntity.skillGrowCfg.Skill2, curSkillEntity.SkillLv + 1);
			// e_content1Txt1.text = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg.Id).SkillDescription;
			// skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(curSkillEntity.skillGrowCfg.Skill3, curSkillEntity.SkillLv + 1);
			// e_content3Txt.text = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg.Id).SkillDescription;
		}
		protected override void OnCloseBtn()
		{
			CloseUI();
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
	        if (index == 0)
	        {
				SkillCfg skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(curSkillEntity.skillGrowCfg.Skill1, curSkillEntity.SkillLv + 1);
		        languageCfg = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg.Id);
		        paTransform = e_content1Txt.transform;
	        }
	        // else if (index == 1)
	        // {
			// 	SkillCfg skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(curSkillEntity.skillGrowCfg.Skill2, curSkillEntity.SkillLv + 1);
		    //     languageCfg = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg.Id);
		    //     paTransform = e_content1Txt1.transform;
	        // }
	        // else
	        // {
			// 	SkillCfg skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(curSkillEntity.skillGrowCfg.Skill3, curSkillEntity.SkillLv + 1);
		    //     languageCfg = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg.Id);
		    //     paTransform = e_content3Txt.transform;
	        // }
	        // if (languageCfg.SkillDescriptionTips != "" && languageCfg.SkillDescriptionTips != null)
		    //     SkillController.Instance.OpenCommonSkillTipsUI(paTransform.GetComponent<RectTransform>(), languageCfg.SkillName, languageCfg.SkillDescriptionTips);
		}
	
	}
}
