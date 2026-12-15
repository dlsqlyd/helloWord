using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using System.Collections.Generic;
namespace Slot.Game
{
	public class PetMaxStartObj : PetMaxStartObjBase
	{
		public PetAttrObj[] petAttrObjs;
		public PetSkillObj[] petSkillObjs;
		private PetEntity _petEntity;
		public void Refresh(PetEntity petEntity)
		{
			this._petEntity = petEntity;
			e_maxTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText23");
			e_appedTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText14");
			e_addTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText4");
			PetController.Instance.SetStar(e_starGo.transform,petEntity.StarLv,baseUI);
			e_naturaAttrTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText9");
			e_attendTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText8");
			//设置天赋
			foreach(var item in petAttrObjs)
			   item.SetEmpty(baseUI,petEntity.CfgId);
			if(petEntity.Talent != null)
			{ 
				for(int i=0;i<petEntity.Talent.Count;i++)
				{
					if(petEntity.Talent.TryGetValue(i + 1,out var attrData))
					{ 
						petAttrObjs[i].SetData(i + 1,attrData.Id,attrData.SlotLv, petEntity.CfgId, baseUI);
						petAttrObjs[i].gameObject.SetActive(true);
					}
				}
			}
			//设置技能
			Dictionary<int,int>skils = PetController.Instance.GetPetSkill(_petEntity.PartnerCfg,_petEntity.Lv);
			List<int>skilGroup = _petEntity.PartnerCfg.SkillGroup;
			for(int i=0;i<skilGroup.Count;i++)
			{
				int key = skilGroup[i];
				if(skils.TryGetValue(key,out int tclv))
				{
					petSkillObjs[i].SetData(key,tclv,_petEntity.PartnerCfg.Id,baseUI);
				}
			}

			//
			int qlt = _petEntity.PartnerCfg.Qlt;
			PetSkillObj petSkillObj = petSkillObjs[petSkillObjs.Length - 1];
			petSkillObj.gameObject.SetActive(qlt >= 4);
			petSkillObj.SetBUffSkill(true);
			//计算附灵技能 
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

			//继承比列。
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
			//对角色加成计算
			Dictionary<int,int> petAddRole = PetController.Instance.GetPetAttrAdd(petEntity.CfgId);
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
