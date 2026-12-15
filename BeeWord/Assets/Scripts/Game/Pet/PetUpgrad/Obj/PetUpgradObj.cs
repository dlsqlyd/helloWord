using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using SP.Base;
namespace Slot.Game
{
	public class PetUpgradObj : PetUpgradObjBase
	{
		public GameObject []effectObjs;
		public PetSkillObj[] petSkillObjs;
		public PetAttrItemObj[] petAttrItemObjs;
		public CommonRes1Obj commonRes1Obj;
		private PetEntity _petEntity;
		public void Refresh(PetEntity petEntity,BaseUI baseUI)
		{
			this.baseUI	= baseUI;
			this._petEntity = petEntity;
			e_attendTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText8");
			e_appedTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText14");
			e_upgradTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText15");
			e_addTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText4");
			e_maxLvBtnTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText20");
            PetController.Instance.SendSyncPet(_petEntity.CfgId);
            foreach (GameObject obj in effectObjs)
				obj.SetActive(false);  
			RefreshLv();
		}

		private void RefreshLv()
		{
			int nextLv = _petEntity.Lv + 1;
			if(_petEntity.IsMaxLv())
				nextLv = _petEntity.MaxLv;
			PartnerUpgradeCfg partnerUpgrade = ConfigCenter.PartnerUpgradeCfgColl.GetDataById(nextLv);
			if(partnerUpgrade == null)
				return;
			commonRes1Obj.SetData((int)ItemEventType.TrainPoint,partnerUpgrade.PartnerLvupCost,baseUI); 
			SetAttr();
		}

        public override void InitEventListener()
        {
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpLvPet, HandleUpLvPet);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpStarLvPet, HandleUpLvStarPet);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncPet, HandleSyncPet);
        }

        public override void RemoveEventListener()
        {
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpLvPet, HandleUpLvPet);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpStarLvPet, HandleUpLvStarPet);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncPet, HandleSyncPet);
        }

		private void HandleUpLvStarPet(IMessage message)
		{
			RspUpStarLvPet data = message as RspUpStarLvPet;
			if (data?.Status != 0)
			{
				return;
			}
            RefreshLv();
        }


        private void HandleSyncPet(IMessage message)
		{
			RspSyncPet rspSync = message as RspSyncPet;
			if (rspSync.Status != 0)
				return;
            List<int> attributeGive = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_attribute_give).ValueList; 
            for (int i = 0; i < attributeGive.Count; i++)
            {
                int id = attributeGive[i]/10 * 10;
                if (rspSync.PetPer.Attrs.TryGetValue(id, out long val))
                {
                    petAttrItemObjs[i].SetData(id, val, this.baseUI);
                }
            }
        }


        private void HandleUpLvPet(IMessage message)
        {
            this.e_upgradBtn.enabled = true;
            var data = message as RspUpLvPet;
            if (data.Status != 0)
				return;
			foreach(GameObject obj in effectObjs)
			{
				obj.SetActive(false);
				obj.SetActive(true);
			}
			RefreshLv();
        }

        protected override void OnUpgradBtn()
		{
			if(_petEntity.IsLimitMaxLv())
			{
				ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfPartnerText19"));
				return;
			}
			int nextLv = _petEntity.Lv + 1;
			PartnerUpgradeCfg upgrade = ConfigCenter.PartnerUpgradeCfgColl.GetDataById(nextLv);
			long num = DataCenter.BagData.GetItemNum(ItemConst.TrainPoint);
			if(num < upgrade.PartnerLvupCost)
			{
				ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfEquip29"));
				return;
			}
			RELog.Log("OnUpgradBtn:"+ nextLv);
			PetController.Instance.SendUpLvPet(_petEntity.CfgId,nextLv);
			this.e_upgradBtn.enabled = false;
		}

		private void SetAttr()
		{
			List<int> attributeInherit = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_attribute_inherit).ValueList;
			for (int i = 0; i < attributeInherit.Count; i++)
			{
				int id = attributeInherit[i];
				switch (i)
				{
					case 0:
						e_appedHpTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(id).AttribName + $"+{_petEntity.PartnerCfg.AttrbInherit[i] / 10f}%";
						break;
					case 1:
						e_appedDefTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(id).AttribName + $"+{_petEntity.PartnerCfg.AttrbInherit[i] / 10f}%";
						break;
					case 2:
						e_appedAtkTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(id).AttribName + $"+{_petEntity.PartnerCfg.AttrbInherit[i] / 10f}%";
						break;
				}
			}
			Dictionary<int, int> petAddRole = PetController.Instance.GetPetAttrAdd(_petEntity.CfgId);
			List<int> attributeGive = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_attribute_give).ValueList;
			for (int i = 0; i < attributeGive.Count; i++)
			{
				int attriId = attributeGive[i];
				if (petAddRole.TryGetValue(attriId, out int val))
				{
					switch (i)
					{
						case 0:
							e_atk3Txt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attriId).AttribName + $"+{val / 10f}%";
							break;
						case 1:
							e_def3Txt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attriId).AttribName + $"+{val / 10f}%";
							break;
						case 2:
							e_hp3Txt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attriId).AttribName + $"+{val / 10f}%";
							break;
					}
				}
			}

            PetController.Instance.SendSyncPet(_petEntity.CfgId);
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
			int needQlt = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_transcend_condi).Value;
			petSkillObj.gameObject.SetActive(qlt >= needQlt);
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
            //等级
            //e_lv1Txt.text = ConfigCenter.GetGlobalString("ConfMain13",_petEntity.Lv);
            //int nextLv = _petEntity.Lv + 1;
            //e_lv2Txt.text = ConfigCenter.GetGlobalString("ConfMain13",nextLv);
            int starId = _petEntity.GetStarId();
            PartnerStarRaiseCfg starInfoObj = ConfigCenter.PartnerStarRaiseCfgColl.GetDataById(starId);
            e_maxLvTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText21") + starInfoObj.LevelLimitAdd;
            //最大等级 
			e_maxLvBtnTxt.gameObject.CheckSetActive(_petEntity.IsMaxLv());
			GameUtils.SetGrey(e_upgradBtn.GetComponent<Image>(), _petEntity.IsLimitMaxLv());
            GameUtils.SetGreyText(e_upgradTxt, _petEntity.IsLimitMaxLv());
			e_upgradGo.SetActive(!_petEntity.IsMaxLv());
        }
	}
}
