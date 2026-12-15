using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using System.Collections.Generic;
using BGame.Battle;
using Google.Protobuf;
using Qd.Proto;
namespace Slot.Game
{
	public class PetUpStarObj : PetUpStarObjBase
	{
		public PetAttrObj [] petAttrObjs;
		public CommonRes1Obj commonRes1Obj;
		private PetEntity _petEntity;
		private PartnerStarRaiseCfg nextStarInfoObj;
        public override void Init()
        {
            base.Init();
            foreach (var item in petAttrObjs)
                item.SetEmpty(baseUI, 0);
        }
        public void Refresh(PetEntity petEntity,BaseUI baseUI)
		{
			this.baseUI = baseUI;
			_petEntity = petEntity;
			int starId = petEntity.GetStarId();
            PartnerStarRaiseCfg starInfoObj = ConfigCenter.PartnerStarRaiseCfgColl.GetDataById(starId);
            int nextStarId = petEntity.GetStarId(1);
            nextStarInfoObj = ConfigCenter.PartnerStarRaiseCfgColl.GetDataById(nextStarId);
            //
            e_limit1LvTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText21") + starInfoObj.LevelLimitAdd;
            e_appedTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText14");
            e_addTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText4");
            e_unlockLvTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText60");
            e_attrTipsTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText51");
            e_maxStarTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText23");
            //计算下一次突破限制等级星级
            e_starGo.SetActive(false);
            e_unlockLvTxt.gameObject.SetActive(false);
            for (int i = 1;i<= 9999;i++)
            {
                int nextId = petEntity.GetStarId(i);
                PartnerStarRaiseCfg nextInfoObj = ConfigCenter.PartnerStarRaiseCfgColl.GetDataById(nextId);
                if (nextInfoObj == null)
                    break;
                if(nextInfoObj.LevelLimitAdd > starInfoObj.LevelLimitAdd && nextInfoObj.LevelLimitAdd > petEntity.Lv)
                {
                    PetController.Instance.SetStar(e_starGo.transform, i + petEntity.StarLv, baseUI);
                    e_limit1LvTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText21") + nextInfoObj.LevelLimitAdd;
                    e_starGo.SetActive(true);
                    e_unlockLvTxt.gameObject.SetActive(true);
                    break;
                }
            }
            //
            e_naturalAttrTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText9");
			e_upStarTxt.text = ConfigCenter.GetGlobalString("ConfPartner12");
            if(nextStarInfoObj != null)
			    commonRes1Obj.SetData(_petEntity.CfgId,nextStarInfoObj.StarRaiseCost1,baseUI);
            foreach (var item in petAttrObjs)
                item.SetEmpty(baseUI, 0);
            //
            if (petEntity.Talent != null)
			{ 
				for(int i=0;i<petEntity.Talent.Count;i++)
				{
					if(petEntity.Talent.TryGetValue(i + 1,out var attrData))
						petAttrObjs[i].SetData(i + 1,attrData.Id,attrData.SlotLv, petEntity.CfgId, baseUI);
				}
			}
            SetAttr();
            //最大星级
            e_upStarGo.CheckSetActive(_petEntity.StarLv != _petEntity.MaxStar);
            e_maxStarTxt.gameObject.CheckSetActive(_petEntity.StarLv == _petEntity.MaxStar);
            GameUtils.SetGrey(e_upStarBtn.GetComponent<Image>(), false);
            GameUtils.SetGreyText(e_upStarTxt, false);
            if (_petEntity.IsMaxStarLv() && !_petEntity.IsMaxStar() && _petEntity.IsNowMaxStar())
            {
                GameUtils.SetGrey(e_upStarBtn.GetComponent<Image>(), true);
                GameUtils.SetGreyText(e_upStarTxt, true);
            }
        }

        public override void InitEventListener()
        {
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpStarLvPet, HandleUpLvStarPet);
        }

        public override void RemoveEventListener()
        {
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpStarLvPet, HandleUpLvStarPet);
        }

		private void HandleUpLvStarPet(IMessage message)
        {
            this.e_upStarBtn.enabled = true;
            var data = message as RspUpStarLvPet;
            if (data.Status != 0)
            {
                return;
            }
			_petEntity = DataCenter.PetData.GetPet(_petEntity.CfgId);
			if(_petEntity.IsMaxStar())
			{
				//最大等级
				return;
			}
			Refresh(_petEntity,baseUI);
        }

        protected override void OnUpStarBtn()
        {
			long num = DataCenter.BagData.GetItemNum(nextStarInfoObj.SpritId);
			if(num < nextStarInfoObj.StarRaiseCost1)
			{
				ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfEquip29"));
				return;
			}
			if(_petEntity.IsMaxStarLv())
			{
				if(!_petEntity.IsMaxStar())
				{
					if(_petEntity.IsNowMaxStar())
					{
						ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfPartnerText22"));
						return;
					} 
				}
			} 
			PetController.Instance.SendUpStarLvPet(_petEntity.CfgId,nextStarInfoObj.StarNum);
            this.e_upStarBtn.enabled = false;
        }

        protected override void OnAllAttrBtn()
        {
			PetController.Instance.OpenPetAllBuffUI();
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
        }
        }
}
