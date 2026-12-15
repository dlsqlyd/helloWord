using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using System.Collections.Generic;

namespace Slot.Game
{
	public class ActPetDetailUI : ActPetDetailUIBase
	{
        public override bool FullScreen => false;
        public PetSkillObj[] petSkillObjs;

        private int partnerId;


        private PetEntity petEntity;
        private GameObject petSpine;
        private string spineModel;

        public override void Init()
        {
            base.Init();
        }

        public override void Refresh()
        {
            RefreshTexts();
            partnerId = (int)uiParams[0];
            petEntity = new PetEntity(partnerId);
            PetController.Instance.SetStar(e_starGo.transform, petEntity.StarLv, this);
            e_lvTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, petEntity.Lv);
            e_bufflvGo.SetActive(petEntity.BuffLv != 0);

            SetImageSprite(e_fightTypeImg, GameConst.ImagePartnerPath, petEntity.PartnerCfg.Class == 1 ? "follow_icon_melee" : "follow_icon_remote");
            SetImageSprite(e_attrImg, GameConst.ImagePartnerPath, petEntity.PartnerCfg.Class == 1 ? "follow_icon_melee" : "follow_icon_remote");
            e_attrImg.gameObject.SetActive(false);
            // e_appendLvTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPartnerText17) + "+" + petEntity.BuffLv;

            //技能
            foreach (var item in petSkillObjs)
                item.gameObject.SetActive(false);
            Dictionary<int, int> skils = PetController.Instance.GetPetSkill(petEntity.PartnerCfg, petEntity.Lv);
            List<int> skilGroup = petEntity.PartnerCfg.SkillGroup;
            for (int i = 0; i < skilGroup.Count; i++)
            {
                int key = skilGroup[i];
                if (skils.TryGetValue(key, out int skkLv))
                {
                    petSkillObjs[i].SetData(key, skkLv, petEntity.PartnerCfg.Id, this);
                    petSkillObjs[i].gameObject.SetActive(true);
                }
            }

            int qlt = petEntity.PartnerCfg.Qlt;
            PetSkillObj petSkillObj = petSkillObjs[petSkillObjs.Length - 1];
            int needQlt = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_transcend_condi).Value;
            petSkillObj.gameObject.SetActive(qlt >= needQlt);
            petSkillObj.SetBUffSkill(true);
            //计算附灵技能 
            int lv = 0;
            int skillId = petEntity.PartnerCfg.SkillTranscendGroup;
            List<int> skillTranscendLv = petEntity.PartnerCfg.PartnerSkillTranscendLv;
            if (skillTranscendLv != null)
            {
                for (int i = 0; i < skillTranscendLv.Count; i++)
                {
                    int needBuffLv = skillTranscendLv[i];
                    if (petEntity.BuffLv >= needBuffLv)
                        lv += 1;
                }
                petSkillObj.SetData(skillId, lv, petEntity.PartnerCfg.Id, this);
            }

            RefreshAttr();
            RefreshPetSpine();
        }

        private void RefreshTexts()
        {
            // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActFirstChargeTitle);
            // e_skillTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPartnerText8);
            // e_appedTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPartnerText14);
            // e_addTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPartnerText4);
        }

        private void RefreshAttr()
        {
            List<int> attributeInherit = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_attribute_inherit).ValueList;
            for (int i = 0; i < attributeInherit.Count; i++)
            {
                int id = attributeInherit[i];
                switch (i)
                {
                    case 0:
                        e_atk1Txt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(id).AttribName + $"+{petEntity.PartnerCfg.AttrbInherit[i] / 10f}%";
                        break;
                    case 1:
                        e_def1Txt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(id).AttribName + $"+{petEntity.PartnerCfg.AttrbInherit[i] / 10f}%";
                        break;
                    case 2:
                        e_hp1Txt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(id).AttribName + $"+{petEntity.PartnerCfg.AttrbInherit[i] / 10f}%";
                        break;
                }
            }

            Dictionary<int, int> petAddRole = PetController.Instance.GetPetAttrAdd(petEntity);
            List<int> attributeGive = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_attribute_give).ValueList;
            for (int i = 0; i < attributeGive.Count; i++)
            {
                int attriId = attributeGive[i];
                if (petAddRole.TryGetValue(attriId, out int val))
                {
                    switch (i)
                    {
                        case 0:
                            e_atk2Txt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attriId).AttribName + $"+{val / 10f}%";
                            break;
                        case 1:
                            e_def2Txt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attriId).AttribName + $"+{val / 10f}%";
                            break;
                        case 2:
                            e_hp2Txt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attriId).AttribName + $"+{val / 10f}%";
                            break;
                    }
                }
            }
        }

        private void RefreshPetSpine()
        {
            if (string.Equals(petEntity.PartnerCfg.Model, spineModel))
            {
                return;
            }

            InstantiateGameObjectAsync($"prefabs/model/ui_partner/{petEntity.PartnerCfg.Model}.prefab", (obj) =>
            {
                if (petSpine != null)
                {
                    ReleaseGameObject(petSpine);
                    petSpine = null;
                }
                petSpine = obj;
                spineModel = petEntity.PartnerCfg.Model;
                petSpine.transform.SetParent(e_petNodeRtf);
                if (petSpine.transform is RectTransform rectTransform)
                {
                    rectTransform.anchoredPosition3D = Vector2.zero;
                    rectTransform.localScale = Vector3.one;
                }
            });
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }
    }
}
