using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto;
using BGame.Battle;
using System.Collections.Generic;
namespace Slot.Game
{
	public class PetUpgradeUI : PetUpgradeUIBase
	{ 
		public PetUpgradObj _petUpgradeObj;
		public PetUpStarObj _petUpStarObj;
		public PetPossessionObj _petPossessionObj;
		public PetRefineObj _petRefineObj;
		private PetEntity _petEntity;
		private GameObject _heroSpine;
		private string _spineModel;
		private bool needAttrDescUI;
        public override void Refresh()
        {
            base.Refresh();
			e_tab1Txt.text = ConfigCenter.GetGlobalString("ConfPartnerText15");
			e_tab2Txt.text = ConfigCenter.GetGlobalString("ConfPartnerText16");
			e_tab3Txt.text = ConfigCenter.GetGlobalString("ConfPartnerText17");
			e_tab4Txt.text = ConfigCenter.GetGlobalString("ConfPartnerText18");
			_petEntity = (PetEntity)this.uiParams[0];
			Refresh(_petEntity);
        }

        public override void InitEventListener()
        {
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpLvPet, HandleUpLvPet);
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspResetPet, HandleResetPet);
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpStarLvPet, HandleUpLvStarPet);
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpBuffLvPet, HandleUpBuffLvPet);
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncPet, HandleSyncPet);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWashPetTalent, HandleWashPetTalent);
        }

        public override void RemoveEventListener()
        { 
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpLvPet, HandleUpLvPet);
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspResetPet, HandleResetPet);
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpStarLvPet, HandleUpLvStarPet);
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpBuffLvPet, HandleUpBuffLvPet);
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncPet, HandleSyncPet);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWashPetTalent, HandleWashPetTalent);
        }

		private void HandleWashPetTalent(IMessage message)
		{
			var data = message as RspWashPetTalent;
			if (data.Status != 0)
			{
				return;
			}
            _petEntity = DataCenter.PetData.GetPet(_petEntity.CfgId);
            CheckRed(_petEntity);
        }


        private void HandleSyncPet(IMessage message)
		{
			RspSyncPet rspSync = message as RspSyncPet;
			if (rspSync.Status != 0)
				return;
			if (!needAttrDescUI)
				return;
			RoleInfoController.Instance.OpenPlayerAttrDetailUI(rspSync.PetPer.Attrs,rspSync.PetPer.Power);
			needAttrDescUI = false;
        }

		private void HandleUpBuffLvPet(IMessage message)
		{
			RspUpBuffLvPet rspUpBuff = message as RspUpBuffLvPet;
			if (rspUpBuff.Status != 0)
				return;
			_petEntity = DataCenter.PetData.GetPet(_petEntity.CfgId);
			RefreshAttr();
			CheckRed(_petEntity);
		}

		private void HandleUpLvStarPet(IMessage message)
		{
			var data = message as RspUpStarLvPet;
            if (data.Status != 0)
            {
                return;
            } 
			_petEntity = DataCenter.PetData.GetPet(_petEntity.CfgId);
			PetController.Instance.SetStar(e_starGo.transform,_petEntity.StarLv,this);
			if(_petEntity.StarLv == _petEntity.MaxStar)
			{ 
                _petUpStarObj.Refresh(_petEntity,this);
			} 
			_petEntity = DataCenter.PetData.GetPet(_petEntity.CfgId);
			CheckRed(_petEntity);
		}

		private void HandleResetPet(IMessage message)
		{
			var data = message as RspResetPet;
            if (data?.Status != 0)
            {
                return;
            } 
			_petEntity = DataCenter.PetData.GetPet(_petEntity.CfgId);
			Refresh(_petEntity);
		}

		private void HandleUpLvPet(IMessage message)
		{
			var data = message as RspUpLvPet;
            if (data?.Status != 0)
            {
                return;
            } 
			_petEntity = DataCenter.PetData.GetPet(_petEntity.CfgId);
			Refresh(_petEntity);
		}

		private void Refresh(PetEntity petEntity)
		{
			e_lvTxt.text = ConfigCenter.GetGlobalString("ConfMain13",petEntity.Lv);
			PetController.Instance.SetStar(e_starGo.transform,petEntity.StarLv,this);
			SetImageSprite(e_fightTypeImg,GameConst.ImagePartnerPath,petEntity.PartnerCfg.Class==1?"follow_icon_melee" : "follow_icon_remote");
			OnTab1Btn();
			RefreshSpine();
			RefreshAttr(); 
			CheckRed(petEntity);
		}

		//刷新红点
		private void CheckRed(PetEntity petEntity)
		{
			bool isUp = DataCenter.PetData.IsUpLv(petEntity);
			e_red1Go.SetActive(isUp);
			bool a1 = petEntity.IsMaxStarLv();
            bool a2 = petEntity.IsMaxStar();		//最大等级;
            bool a3 = petEntity.IsNowMaxStar();

            bool isUpStar = (!(a1 && !a2 && a3) && DataCenter.PetData.IsUPStar(petEntity)) && !a2;
			e_red2Go.SetActive(isUpStar);
            bool isUPPossion = DataCenter.PetData.IsUPPossion(petEntity) && petEntity.IsBattle;
			e_red3Go.SetActive(isUPPossion);
            bool isRefine = DataCenter.PetData.IsRefine(petEntity) && petEntity.IsBattle;
            e_red4Go.SetActive(isRefine);
        }


        private void RefreshAttr()
		{
			e_appendLvTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText17")+$"+{_petEntity.BuffLv}";
		}

        protected override void OnTab1Btn()
        {
			SetNoSelect(0);
        }
		protected override void OnTab2Btn()
        {
			SetNoSelect(1);
        }
		protected override void OnTab3Btn()
        {
			SetNoSelect(2);
        }
		protected override void OnTab4Btn()
        {
			SetNoSelect(3);
        }
		
		private void SetNoSelect(int index)
		{
			switch(index)
			{
				case 2:
				{
					int qlt = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_transcend_condi).Value;
					if(_petEntity.PartnerCfg.Qlt < qlt)
					{
						ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfPartnerText38"));
						return;
					} 
				}
				break;
				case 3:
				{
					if(_petEntity.StarLv < 5)
					{
						ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfPartnerText34",5));
						return;
					}
				}
				break;
			}
			e_select1Go.SetActive(index == 0);
			e_select2Go.SetActive(index == 1);
			e_select3Go.SetActive(index == 2);
			e_select4Go.SetActive(index == 3); 
			_petUpgradeObj.gameObject.CheckSetActive(index == 0);
			_petUpStarObj.gameObject.CheckSetActive(index == 1);
			_petPossessionObj.gameObject.CheckSetActive(index == 2);
			_petRefineObj.gameObject.CheckSetActive(index == 3);
			switch(index)
			{
				case 0:
					{ 
                        _petUpgradeObj.Refresh(_petEntity, this);
                        e_titleTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText15");
					}
					break;
				case 1:
					{
                        _petUpStarObj.Refresh(_petEntity, this);
                        e_titleTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText16");
					}
					break;
				case 2:
					{  
						_petPossessionObj.Refresh(_petEntity,true);
						e_titleTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText17");
					}
					break;
				case 3:
					{ 
						_petRefineObj.Refresh(_petEntity, true);
						e_titleTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText18");
					}
					break;
			} 
		}
		private void RefreshSpine()
		{
			if (string.Equals(_petEntity.PartnerCfg.Model, _spineModel))
			{
				return;
			}
			InstantiateGameObjectAsync($"prefabs/model/ui_partner/{_petEntity.PartnerCfg.Model}.prefab", (obj) =>
			{
				if (_heroSpine != null)
				{
					ReleaseGameObject(_heroSpine);
					_heroSpine = null;
				}
				_heroSpine = obj;
				_spineModel = _petEntity.PartnerCfg.Model;
				_heroSpine.transform.SetParent(e_petNodeGo.transform);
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

        protected override void OnCheckBtn()
        {
            needAttrDescUI = true;
            PetController.Instance.SendSyncPet(_petEntity.CfgId);
        }

        protected override void OnResetBtn()
        {
			if(_petEntity.Lv == 1)
			{
				ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfPartnerText43"));
				return;
			}
			PetController.Instance.OpenPetResetConfirmUI(_petEntity);
        }
    }
}
