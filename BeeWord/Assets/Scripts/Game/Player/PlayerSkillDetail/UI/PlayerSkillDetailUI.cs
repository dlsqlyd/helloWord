#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using System.Collections.Generic;
namespace Slot.Game
{
	public class PlayerSkillDetailUI : PlayerSkillDetailUIBase
	{
        private int skillGroupId;
        public override void Init()
        {
            base.Init();
        }

        public override void Refresh()
        {
            base.Refresh();
            skillGroupId = (int)this.uiParams[0];
            int index = (int)this.uiParams[1];
            GlyphsEntity glyphsEntity = (GlyphsEntity)this.uiParams[2];
            SkillCfg skillCfg = DataCenter.SkillData.GetSkillCfg(skillGroupId,1);
            SetImageSprite(e_skillIconImg,GameConst.IconSkillPath,skillCfg.SkillIcon);
            SkillLanguageCfg languageCfg = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg.Id);
            e_skillNameTxt.text = ConfigCenter.GetGlobalString(languageCfg.SkillName);
            e_skillCoolingTxt.text = ConfigCenter.GetGlobalString("ConfSkill2",(skillCfg.SkillCd[0]/1000).ToString()) ;
			// e_skillEnergyRecoveryTxt.text = ConfigCenter.GetGlobalString("ConfSkillNew20",(skillCfg.EnergyCost).ToString());
   //          e_skillEnergyRecoveryTxt.gameObject.SetActive(skillCfg.EnergyCost > 0);
            e_skillDescTxt.text = ConfigCenter.GetGlobalString(languageCfg.SkillDescription);
            e_titleTxt.text = ConfigCenter.GetGlobalString($"ConfSkillNew{9+index}");
            //SetSkillAttrLable(skillCfg.Label);
            e_smashTitleTxt.text = ConfigCenter.GetGlobalString("ConfTips43");
            e_noneSmashTxt.text = ConfigCenter.GetGlobalString("ConfSkill23");
            //判断是否激活
            bool isActivity = glyphsEntity != null;
            e_haveSmashGo.SetActive(isActivity);
            e_noneSmashGo.SetActive(!isActivity);
            
        }

        protected override void OnSkillDescBtn()
        {
             SkillCfg skillCfg = DataCenter.SkillData.GetSkillCfg(skillGroupId,1);
			SkillLanguageCfg languageCfg = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg.Id);
			if(languageCfg == null || languageCfg.SkillDescriptionTips == null || string.IsNullOrEmpty(languageCfg.SkillDescriptionTips.Trim()))
				return;
            var pos = e_skillDescBtn.transform.position;
            var tipPos = new Vector3(pos.x, pos.y, pos.z);
            var tipsData = new CommonIconTipsUI.IconTipsData()
            {
                Num = 0,
                Name = languageCfg.SkillName,
                Desc = languageCfg.SkillDescriptionTips,
                Pos = tipPos
            };
            CommonPopUIController.Instance.OpenIconTips(tipsData);
        }

        private void SetSkillAttrLable(List<int> label)
		{
			//设置标签
			e_skillTag1Img.gameObject.SetActive(false);
			e_skillTag2Img.gameObject.SetActive(false);
			if(label == null)
				return; 
			for(int i=0;i<label.Count;i++)
			{
				int l = label[i];
				Image icon = null;
				switch(i)
				{
					case 0:
						icon = e_skillTag1Img;
						e_skillTag1Txt.text = ConfigCenter.GetGlobalString($"ConfSkillNew1{3+l}");
                        e_skillTag1Img.gameObject.SetActive(true);
						break;
					case 1:
						icon = e_skillTag2Img;
						e_skillTag2Txt.text = ConfigCenter.GetGlobalString($"ConfSkillNew1{3+l}");
                        e_skillTag2Img.gameObject.SetActive(true);
						break;
				}
				SetImageSprite(icon,GameConst.ImageSkillPath,$"label_{l}");
			}
		}


        protected override void OnCloseBtn()
        {
            CloseUI();
        }
    }
}

#endif  // [disabled]
