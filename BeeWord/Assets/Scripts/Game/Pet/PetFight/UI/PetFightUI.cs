using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using Slot.Data;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto;
namespace Slot.Game
{
	public class PetFightUI : PetFightUIBase
	{
		public PetItemObj petItemObj;
		public PetSkillObj[] petSkillObjs;
		public PetAttrObj[] petAttrObjs;
		private List<PetItemObj> _petItemObjs = new List<PetItemObj>();
		private List<PetEntity> _petList;
		private PetEntity _curPetEntity;
		private int slotIndex;			//上阵位置
		private GameObject _heroSpine;
		private string _spineModel;
		private int showPet;
        public override void Refresh()
        {
            base.Refresh(); 
			slotIndex = (int)this.uiParams[0];
			this.showPet = (int)this.uiParams[1];
			e_fightTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText10");
			e_attendTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText6");
			e_descTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText39");
			e_titleTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText7");
			if(slotIndex == 0)
				e_fightNumTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText1");
			else
				e_fightNumTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText2");
			e_attendSkillTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText8");
			e_skillAttrTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText9");
			RefreshPet();
        }

        public override void InitEventListener()
        { 
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspCarryPet, HandleCarryPet);
        }

        public override void RemoveEventListener()
        {
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspCarryPet, HandleCarryPet);
        }

		private void HandleCarryPet(IMessage message)
		{
			RspCarryPet rsp = message as RspCarryPet;
			if(rsp.Status != 0)
				return;
			this.uiParams[1] = rsp.PetId;
			this.showPet = (int)this.uiParams[1];
			RefreshPet();
		}

        private void RefreshPet()
        { 
            _petList = DataCenter.PetData.GetPetFightList(true);
			if(showPet == 0)
				showPet = _petList[0].CfgId;
            for (var i = 0; i < _petList.Count; i++)
			{
				var petEntity = _petList[i];
				PetItemObj obj = GetPetListItemObj(i);
				obj.Init();
				obj.Refresh(petEntity,this);
				obj.SetClick((PetEntity entity)=>
				{
					SetItemNoSelect();
					obj.SetSelect(true);
					_curPetEntity = entity;
					ShowPet(entity);
				});
				obj.Show();
				obj.SetSelect(showPet == petEntity.CfgId);
				if(showPet == petEntity.CfgId)
					_curPetEntity = petEntity;
			} 
			for (var i = _petList.Count; i < _petItemObjs.Count; i++)
			{
				var obj = _petItemObjs[i];
				obj.Hide();
			} 
			ShowPet(_curPetEntity);
		}

		public void ShowPet(PetEntity entity)
		{
			e_appedLvGo.SetActive(entity.BuffLv != 0);
			e_appendLvTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText17")+"+"+entity.BuffLv;
			SetImageSprite(e_fightTypeImg,GameConst.ImagePartnerPath,entity.PartnerCfg.Class==1?"follow_icon_melee" : "follow_icon_remote");
			SetImageSprite(e_attrImg,GameConst.ImagePartnerPath,entity.PartnerCfg.Class==1?"follow_icon_melee" : "follow_icon_remote");
			e_lvTxt.text = ConfigCenter.GetGlobalString("ConfMain13",entity.Lv);
			PetController.Instance.SetStar(e_starGo.transform,entity.StarLv,this);
			RefreshSpine();
			GameUtils.SetGrey(e_fightBtn.GetComponent<Image>(),entity.IsBattle);
			e_fightTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText10");
			if(entity.IsBattle)
			{
				e_fightTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText11");
			}
			else
			{
				PetEntity petEntity = DataCenter.PetData.GetCarryPetBySlot(slotIndex);
				if(petEntity != null)
					e_fightTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText12");
			}
			//设置技能
			Dictionary<int,int>skils = PetController.Instance.GetPetSkill(entity.PartnerCfg,entity.Lv);
			List<int>skilGroup = entity.PartnerCfg.SkillGroup;
			for(int i=0;i<skilGroup.Count;i++)
			{
				int key = skilGroup[i];
				if(skils.TryGetValue(key,out int tclv))
				{
					petSkillObjs[i].SetData(key,tclv,entity.PartnerCfg.Id,this);
				}
			}

			//
			int qlt = entity.PartnerCfg.Qlt;
			PetSkillObj petSkillObj = petSkillObjs[petSkillObjs.Length - 1];
            int needQlt = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_transcend_condi).Value;
            petSkillObj.gameObject.SetActive(qlt >= needQlt);
			petSkillObj.SetBUffSkill(true);
			//计算附灵技能 
			int lv = 0;
			int skillId = entity.PartnerCfg.SkillTranscendGroup;
			List<int> skillTranscendLv = entity.PartnerCfg.PartnerSkillTranscendLv;
			if(skillTranscendLv != null)
			{
				for(int i=0;i<skillTranscendLv.Count;i++)
				{
					int needBuffLv = skillTranscendLv[i];
					if(entity.BuffLv >= needBuffLv)
						lv += 1;
				} 
				petSkillObj.SetData(skillId,lv,entity.PartnerCfg.Id,this);
			}


			e_appedLvGo.SetActive(entity.IsUnlock());
			//属性
			foreach(var item in petAttrObjs)
			   item.SetEmpty(this, entity.CfgId);
			if(entity.Talent != null)
			{ 
				for(int i=0;i<entity.Talent.Count;i++)
				{
					if(entity.Talent.TryGetValue(i + 1,out var attrData))
					{ 
						petAttrObjs[i].SetData(i + 1,attrData.Id,attrData.SlotLv, entity.CfgId, this);
						petAttrObjs[i].gameObject.SetActive(true);
					}
				}
			}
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
				_heroSpine.transform.SetParent(e_petNodeGo.transform);
				if (_heroSpine.transform is RectTransform rectTransform)
				{
					rectTransform.anchoredPosition3D = Vector2.zero;
					rectTransform.localScale = Vector3.one;
				}
			});
		}

        private PetItemObj GetPetListItemObj(int index)
        {
        	if (index >= _petItemObjs.Count)
        	{
        		PetItemObj obj = GameObject.Instantiate(petItemObj,e_petRootRtf);
        		_petItemObjs.Add(obj);
        	}
			PetItemObj itemObj = _petItemObjs[index];
			itemObj.gameObject.SetActive(true);
        	return itemObj;
        }

		private void SetItemNoSelect()
		{
			_petItemObjs.ForEach((obj)=>{ obj.SetSelect(false); });
		}

        protected override void OnFightBtn()
        { 
			if(_curPetEntity.IsBattle)
			{
				ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfPartnerText11"));
				return;
			}
			PetController.Instance.SendCarryPet(slotIndex,_curPetEntity.CfgId);
			CloseUI();
        }
		
        protected override void OnCloseBtn()
        {
			CloseUI();
        }
    }
}
