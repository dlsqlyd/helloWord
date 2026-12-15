using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using System;
using Qd.Proto;
using Google.Protobuf;
namespace Slot.Game
{
	public class PetListItemObj : PetListItemObjBase
	{ 

		private PetEntity _petEntity;

		private GameObject _heroSpine;

		private string _spineModel;

		public void Show()
		{
			gameObject.CheckSetActive(true);
		}

		public void Hide()
		{
			gameObject.CheckSetActive(false);
		}

		public void Refresh(PetEntity petEntity)
		{
			RefreshTxt();
			_petEntity = petEntity;
			var isUnlock = _petEntity.StarLv > 0;
			GameUtils.SetPartnerQuality(baseUI, e_qualityBgImg, petEntity.PartnerCfg.Qlt);
			e_maskGo.SetActive(!isUnlock);
			e_canUnlockTxt.gameObject.SetActive(_petEntity.CanUnLock());
			// e_redPointGo.SetActive(isUnlock && _petEntity.CanUpStarLv()); 
			e_petLvTxt.text = isUnlock ? ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, _petEntity.Lv) : string.Empty;
			GameUtils.SetTmpTextQltColor(e_petNameTxt, petEntity.PartnerCfg.Qlt);

			e_fragSliderGo.gameObject.SetActive(!isUnlock);
			e_starGo.SetActive(isUnlock);
			e_possBgGo.SetActive(isUnlock && _petEntity.BuffLv > 0);
			if (isUnlock)
			{
				PetController.Instance.SetStar(e_starGo.transform,_petEntity.StarLv,baseUI);
			}
			else
			{
				var ownFragNum = _petEntity.GetAllNum();
				e_fragNumTxt.text = $"{ownFragNum}/{_petEntity.UnLockFragNum}";
				e_fragSlider.value = 1 - (float)ownFragNum / _petEntity.UnLockFragNum;
			}
			e_possessTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText17")+"+"+petEntity.BuffLv;
			e_fughtImg.gameObject.SetActive(petEntity.IsBattle);
			RefreshSpine(); 
			CheckRed();
		}

		public void CheckRed()
		{
			e_redPointGo.SetActive(false);
			if(_petEntity == null)
				return;
			bool isRed = _petEntity.CanUnLock() || DataCenter.PetData.IsUpLv(_petEntity);
            if(_petEntity.IsUpStarRed())
                isRed = true;
            bool isUPPossion = DataCenter.PetData.IsUPPossion(_petEntity);
            if(isUPPossion && _petEntity.IsUnlock() && _petEntity.IsBattle)
                isRed = true;
            //洗练
			bool isRefine = DataCenter.PetData.IsRefine(_petEntity);
            if (isRefine && _petEntity.IsUnlock() && _petEntity.IsBattle)
                isRed = true;
            e_redPointGo.SetActive(isRed);
        }

		private void RefreshTxt()
		{
			// e_canUnlockTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPartner5);
		}

		private void RefreshSpine()
		{
			if (string.Equals(_petEntity.PartnerCfg.Model, _spineModel))
			{
				return;
			}
			baseUI.InstantiateGameObjectAsync($"prefabs/model/ui_partner/{_petEntity.PartnerCfg.Model}.prefab", (obj) =>
			{
				if (_heroSpine != null)
				{
					baseUI.ReleaseGameObject(_heroSpine);
					_heroSpine = null;
				}
				_heroSpine = obj;
				_spineModel = _petEntity.PartnerCfg.Model;
				_heroSpine.transform.SetParent(e_spineNodeRtf);
				if (_heroSpine.transform is RectTransform rectTransform)
				{
					rectTransform.anchoredPosition3D = Vector2.zero;
					rectTransform.localScale = Vector3.one;
				}
			});
		}

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWashPetTalent, HandleWashPetTalent);
            DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWashPetTalent, HandleWashPetTalent);
            DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
        }

        private void HandleItemNumChange(int itemId)
        {
            if (itemId == ItemConst.TrainPoint || itemId == ItemConst.AdvanceSummon || itemId == ItemConst.Pession || itemId == ItemConst.ReFine)
            {
                CheckRed();
            }
            else
            {
                PartnerCfg partnerCfg = ConfigCenter.PartnerCfgColl.GetDataById(itemId);
                if (partnerCfg != null)
                    CheckRed();
            }
        }

        private void HandleWashPetTalent(IMessage message)
        {
            var data = message as RspWashPetTalent;
            if (data.Status != 0)
            {
                return;
            }
            CheckRed();
        }

        protected override void OnPetBtn()
		{
			if (_petEntity.CanUnLock())
			{
				PetController.Instance.SendUpStarLvPet(_petEntity.CfgId,_petEntity.StarLv + 1);
				return;
			}
			if(!_petEntity.IsUnlock())
			{
                //long fragNum = _petEntity.GetAllNum() - _petEntity.UnLockFragNum;
                //fragNum = Math.Abs(fragNum);
                //ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfPartnerText42",fragNum));
                RoleInfoController.Instance.OpenActPetDetailUI(_petEntity.CfgId);
                return;
			}
			PetController.Instance.OpenPetUpgradeUI(_petEntity);
		}
	}
}
