using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using System.Collections.Generic;
namespace Slot.Game
{
	public class PetUnlockUI : PetUnlockUIBase
	{
        public PetAttrObj petAttrObj;
        public PetSkillObj[] petSkillObjs; 
        private PetEntity _curPetEntity;
        private string _spineModel;
        private GameObject _heroSpine;
        public override void Refresh()
        {
            GameUtils.SetLanImage(this, e_titleImg, "obtained_img_title");
            _curPetEntity = (PetEntity)this.uiParams[0];
            PetController.Instance.SetStar(e_startGo.transform, _curPetEntity.StarLv, this);
            int starId = _curPetEntity.GetStarId();
            PartnerStarRaiseCfg partnerStar = ConfigCenter.PartnerStarRaiseCfgColl.GetDataById(starId);
            e_continueTxt.text = ConfigCenter.GetGlobalString("ConfSkill16");
            e_attrDescTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText9");
            e_skillTxt.text = ConfigCenter.GetGlobalString("ConfMain5");
            //�̳б���
            e_appedTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText14");
            List<int> attributeInherit = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_attribute_inherit).ValueList;
            for (int i = 0; i < attributeInherit.Count; i++)
            {
                int id = attributeInherit[i];
                switch (i)
                {
                    case 0:
                        e_appedAtkTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(id).AttribName + $"+{_curPetEntity.PartnerCfg.AttrbInherit[i] / 10f}%";
                        break;
                    case 1:
                        e_appedDefTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(id).AttribName + $"+{_curPetEntity.PartnerCfg.AttrbInherit[i] / 10f}%";
                        break;
                    case 2:
                        e_appedHpTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(id).AttribName + $"+{_curPetEntity.PartnerCfg.AttrbInherit[i] / 10f}%";
                        break;
                }
            }
            //�Խ�ɫ�ӳ�
            e_addTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText4");
            List<int> attributeGive = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_attribute_give).ValueList;
            Dictionary<int, int> petAddRole =  PetController.Instance.GetPetAttrAdd(_curPetEntity);
            for (int i = 0; i < attributeGive.Count; i++)
            {
                int id = attributeGive[i]; 
                if(petAddRole.TryGetValue(id, out int val))
                {
                    switch (i)
                    {
                        case 0:
                            e_atkTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(id).AttribName + $"+{val / 10f}%";
                            break;
                        case 1:
                            e_defTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(id).AttribName + $"+{val / 10f}%";
                            break;
                        case 2:
                            e_hpTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(id).AttribName + $"+{val / 10f}%";
                            break;
                    }
                }
            }
            foreach (var item in petSkillObjs)
                item.gameObject.SetActive(false);
            Dictionary<int, int> skils = PetController.Instance.GetPetSkill(_curPetEntity.PartnerCfg, _curPetEntity.Lv);
            List<int> skilGroup = _curPetEntity.PartnerCfg.SkillGroup;
            for (int i = 0; i < skilGroup.Count; i++)
            {
                int key = skilGroup[i];
                if (skils.TryGetValue(key, out int skkLv))
                {
                    petSkillObjs[i].SetData(key, skkLv, _curPetEntity.PartnerCfg.Id, this);
                    petSkillObjs[i].gameObject.SetActive(true);
                }
            }
            e_attrContentRtf.SetShowChild(false);
            PetAttrObj petAttr;
            foreach (int id in _curPetEntity.Talent.Keys)
            {
                int index = id - 1;
                var talenper = _curPetEntity.Talent[id];
                if (talenper.Id == 0)
                    continue;
                if (index < e_attrContentRtf.childCount)
                {
                    petAttr = e_attrContentRtf.GetChild(index).GetComponent<PetAttrObj>();
                }
                else
                {
                    petAttr = GameObject.Instantiate(petAttrObj, e_attrContentRtf);
                }
                petAttr.gameObject.SetActive(true);
                petAttr.SetData(index, talenper.Id, talenper.SlotLv, _curPetEntity.CfgId, this);
                //if (DataCenter.PetData.PetAttrChange.TryGetValue(id, out int val))
                //{
                //    petAttr.SetAttrChange(val);
                //}
            }
            DataCenter.PetData.PetAttrChange.Clear();
            RefreshSpine();
        }

        private void RefreshSpine()
        {
            if (string.Equals(_curPetEntity.PartnerCfg.Model, _spineModel))
            {
                return;
            }
            InstantiateGameObjectAsync($"prefabs/model/ui_partner/{_curPetEntity.PartnerCfg.Model}.prefab", (obj) =>
            {
                if (_heroSpine != null)
                {
                    ReleaseGameObject(_heroSpine);
                    _heroSpine = null;
                }
                _heroSpine = obj;
                _spineModel = _curPetEntity.PartnerCfg.Model;
                _heroSpine.transform.SetParent(e_nodeGo.transform);
                if (_heroSpine.transform is RectTransform rectTransform)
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
