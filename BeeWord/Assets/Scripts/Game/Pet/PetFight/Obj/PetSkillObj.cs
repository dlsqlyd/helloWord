using System.Collections;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Slot.Game
{
    public class PetSkillObj : UIObject
    {
        public Image icon;
        public TextMeshProUGUI lvTxt;
        public UIClickEvent iconBtn;
        public GameObject lockGo;
        public bool isBuffSkill;
        private int partnerId;
        private int skillId;
        private int skillLv;
        public void SetData(int skillId,int lv,int partnerId,BaseUI baseUI)
        {
            this.baseUI = baseUI;
            this.partnerId = partnerId;
            this.skillId = skillId;
            this.skillLv = lv;
            lockGo.SetActive(lv == 0);
            lvTxt.gameObject.SetActive(lv != 0);
            if(lv == 0)
                lv = 1;
            var skillCfg = DataCenter.SkillData.GetSkillCfg(skillId,lv);
            lvTxt.text = ConfigCenter.GetGlobalString("ConfMain13",lv);
            baseUI.SetImageSprite(icon,GameConst.IconSkillPath, skillCfg.SkillIcon);
            iconBtn.AddClickListener(OnIconBtn);
        }

        private void OnIconBtn()
        {
            PartnerCfg partnerCfg = ConfigCenter.PartnerCfgColl.GetDataById(partnerId); 
            int count = 0; 
            if(isBuffSkill)
            {
                //传等级
                count = partnerCfg.PartnerSkillTranscendLv.Count;
            }
            else
            {
                for(int i =0;i<partnerCfg.SkillGroup.Count;i++)
                {
                    int groupId = partnerCfg.SkillGroup[i];
                    if(groupId == skillId)
                    {
                        List<int>skillLvs = partnerCfg.PartnerSkillLv[i];
                        count = skillLvs.Count;
                        break;
                    }
                }
            }
            PetSkillData petSkillData = new PetSkillData(skillId);
            petSkillData.PetId = partnerId;
            petSkillData.Level = skillLv;
            petSkillData.MaxLevel = count;
            petSkillData.BUffSkill = isBuffSkill;
            PetController.Instance.OpenSkillDescInfoUI(icon.rectTransform, petSkillData);
        }

        public void SetBUffSkill(bool val)
        {
            isBuffSkill = val;
        }
    }
}