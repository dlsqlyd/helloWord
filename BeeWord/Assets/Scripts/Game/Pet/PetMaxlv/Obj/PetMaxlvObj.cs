using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using System.Collections.Generic;
using Slot.Config;
namespace Slot.Game
{
	public class PetMaxlvObj : PetMaxlvObjBase
	{
		public PetAttrObj[] petAttrObjs;
		public PetSkillObj[] petSkillObjs;
		private PetEntity _petEntity;
		public void Refresh(PetEntity petEntity,BaseUI baseUI)
		{
			this.baseUI = baseUI;
			_petEntity = petEntity;
			Dictionary<int,int>skils = PetController.Instance.GetPetSkill(_petEntity.PartnerCfg,_petEntity.Lv);
			List<int>skilGroup = _petEntity.PartnerCfg.SkillGroup;
			for(int i=0;i<skilGroup.Count;i++)
			{
				int key = skilGroup[i];
				if(skils.TryGetValue(key,out int skillLv))
					petSkillObjs[i].SetData(key,skillLv,_petEntity.PartnerCfg.Id,baseUI);
			}
			int qlt = _petEntity.PartnerCfg.Qlt;
			PetSkillObj petSkillObj = petSkillObjs[petSkillObjs.Length - 1];
			petSkillObj.gameObject.SetActive(qlt >= 4);
			petSkillObj.SetBUffSkill(true);
			//计算附灵技能
			//if(_petEntity.BuffLv > 0) 
			int lv = 0;
			int skillId = _petEntity.PartnerCfg.SkillTranscendGroup;
			List<int> skillTranscendLv = _petEntity.PartnerCfg.PartnerSkillTranscendLv;
			if(skillTranscendLv != null)
			{
				for(int i=0;i<skillTranscendLv.Count;i++)
				{
					int needBuffLv = skillTranscendLv[i];
					if(_petEntity.BuffLv >= needBuffLv)
						lv += 1;
				} 
				petSkillObj.SetData(skillId,lv,_petEntity.PartnerCfg.Id,baseUI);
			}
			//
			foreach(var item in petAttrObjs)
			   item.SetEmpty(baseUI, _petEntity.CfgId);
			if(_petEntity.Talent != null)
			{ 
				for(int i=0;i<_petEntity.Talent.Count;i++)
				{
					if(_petEntity.Talent.TryGetValue(i + 1,out var attrData))
					{ 
						petAttrObjs[i].SetData(i + 1,attrData.Id,attrData.SlotLv, _petEntity.CfgId, baseUI);
						petAttrObjs[i].gameObject.SetActive(true);
					}
				}
			}
			// e_maxTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquip46);
			e_attendTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText8");
			e_naturaAttrTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText9");
			e_lvTxt.text = ConfigCenter.GetGlobalString("ConfMain13",_petEntity.Lv);
			e_appedTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText14");
			e_addTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText4");
			SetAttr();
		}

		private void SetAttr()
		{
			List<int> attributeInherit = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_attribute_inherit).ValueList;
			for(int i = 0;i<attributeInherit.Count;i++)
			{
				int id = attributeInherit[i];
				switch(i)
				{
					case 0:
						e_atk1Txt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(id).AttribName + $"+{_petEntity.PartnerCfg.AttrbInherit[i]/10f}%";
						break;
					case 1:	
						e_def1Txt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(id).AttribName + $"+{_petEntity.PartnerCfg.AttrbInherit[i]/10f}%";
						break;
					case 2:
						e_hp1Txt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(id).AttribName + $"+{_petEntity.PartnerCfg.AttrbInherit[i]/10f}%";
						break;
				}
			}
			
			Dictionary<int,int> petAddRole = PetController.Instance.GetPetAttrAdd(_petEntity.CfgId);
			List<int> attributeGive = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_attribute_give).ValueList;
			for(int i=0;i<attributeGive.Count;i++)
			{
				int attriId = attributeGive[i];
				if(petAddRole.TryGetValue(attriId,out int val))
				{
					switch(i)
					{
						case 0:
							e_atk2Txt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attriId).AttribName + $"+{val/10f}%";
							break;
						case 1:	
							e_def2Txt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attriId).AttribName + $"+{val/10f}%";
							break;
						case 2:
							e_hp2Txt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attriId).AttribName + $"+{val/10f}%";
							break;
					}
				}
			}
		}

        protected override void OnAllAttrBtn()
        {
			PetController.Instance.OpenPetAllBuffUI();
        }
    }
}
