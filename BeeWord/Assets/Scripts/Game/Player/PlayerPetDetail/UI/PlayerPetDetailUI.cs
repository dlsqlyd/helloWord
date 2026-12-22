#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using System.Collections.Generic;
namespace Slot.Game
{
	public class PlayerPetDetailUI : PlayerPetDetailUIBase
	{
		public PetSkillObj[] petSkillObjs;
		public PetAttrObj[] petAttrObjs;
		private PetEntity _curPetEntity;
		private GameObject _heroSpine;
		private string _spineModel;
        public override void Refresh()
        {
            _curPetEntity = (PetEntity)uiParams[0];
            int slotIndex = (int)this.uiParams[1];

            e_titleTxt.text = ConfigCenter.GetGlobalString("ConfMain7");
			PetController.Instance.SetStar(e_starGo.transform,_curPetEntity.StarLv,this);
			e_lvTxt.text = ConfigCenter.GetGlobalString("ConfMain13",_curPetEntity.Lv);
			e_bufflvGo.SetActive(_curPetEntity.BuffLv != 0);
			//
			SetImageSprite(e_fightTypeImg,GameConst.ImagePartnerPath,_curPetEntity.PartnerCfg.Class==1?"follow_icon_melee" : "follow_icon_remote");
			SetImageSprite(e_attrImg,GameConst.ImagePartnerPath,_curPetEntity.PartnerCfg.Class==1?"follow_icon_melee" : "follow_icon_remote");
			e_attrImg.gameObject.SetActive(false);
			e_appendLvTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText17")+"+"+_curPetEntity.BuffLv;
			if(slotIndex == 0)
				e_fightNumTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText1");
			else
				e_fightNumTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText2");

			e_fightNumTxt.transform.parent.gameObject.SetActive(slotIndex >= 0);

            e_attendSkillTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText8");
			e_skillAttrTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText9");
			//技能
			foreach(var item in petSkillObjs)
				item.gameObject.SetActive(false);
			Dictionary<int,int>skils = PetController.Instance.GetPetSkill(_curPetEntity.PartnerCfg,_curPetEntity.Lv);
			List<int>skilGroup = _curPetEntity.PartnerCfg.SkillGroup;
			for(int i=0;i<skilGroup.Count;i++)
			{
				int key = skilGroup[i];
				if(skils.TryGetValue(key,out int skkLv))
				{
					petSkillObjs[i].SetData(key,skkLv,_curPetEntity.PartnerCfg.Id,this);
					petSkillObjs[i].gameObject.SetActive(true);
				}
			} 
			//
			int qlt = _curPetEntity.PartnerCfg.Qlt;
			PetSkillObj petSkillObj = petSkillObjs[petSkillObjs.Length - 1];
            int needQlt = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_transcend_condi).Value;
            petSkillObj.gameObject.SetActive(qlt >= needQlt);
			petSkillObj.SetBUffSkill(true);
			//计算附灵技能 
			int lv = 0;
			int skillId = _curPetEntity.PartnerCfg.SkillTranscendGroup;
			List<int> skillTranscendLv = _curPetEntity.PartnerCfg.PartnerSkillTranscendLv;
			if(skillTranscendLv != null)
			{
				for(int i=0;i<skillTranscendLv.Count;i++)
				{
					int needBuffLv = skillTranscendLv[i];
					if(_curPetEntity.BuffLv >= needBuffLv)
						lv += 1;
				} 
				petSkillObj.SetData(skillId,lv,_curPetEntity.PartnerCfg.Id,this);
			}
			//属性
			foreach(var item in petAttrObjs)
			{
				item.SetEmpty(this,_curPetEntity.CfgId);
				item.SetTips(false);
			}
			if(_curPetEntity.Talent != null)
			{ 
				for(int i=0;i<_curPetEntity.Talent.Count;i++)
				{
					if(_curPetEntity.Talent.TryGetValue(i + 1,out var attrData))
					{ 
						petAttrObjs[i].SetData(i + 1,attrData.Id,attrData.SlotLv, _curPetEntity.CfgId, this);
						petAttrObjs[i].gameObject.SetActive(true);
					}
				}
			}
			RefreshSpine();
			e_descTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText39");
        }

        protected override void OnCloseBtn()
        {
			CloseUI();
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
				_heroSpine.transform.SetParent(e_petNodeRtf);
				if (_heroSpine.transform is RectTransform rectTransform)
				{
					rectTransform.anchoredPosition3D = Vector2.zero;
					rectTransform.localScale = Vector3.one;
				}
			});
		}
    }
}

#endif  // [disabled]
