using BGame.Battle;
using Slot.Config;
using Slot.Data;
using SP.Base;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
namespace Slot.Game
{
	public class PetCarryObj : PetCarryObjBase
	{ 
		private bool _hasPet;
		private int _index;
		private PetEntity _petEntity;
		private GameObject _heroSpine;
		public void Refresh(PetEntity petEntity,int index)
		{
			if(index == 0)
				e_rideTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText1");
			else
				e_rideTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText2");
			_index = index;
			_hasPet = petEntity != null;
			_petEntity = petEntity;
			SetEmpty();
			if(_petEntity == null)
				return;
			e_nameGo.gameObject.CheckSetActive(_hasPet);
			e_petNameTxt.gameObject.CheckSetActive(_hasPet);
			e_petLveTxt.gameObject.CheckSetActive(_hasPet);
			e_redPointGo.CheckSetActive(false); 
			if (_hasPet)
			{
				e_petLveTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, _petEntity.Lv);
				RefreshSpine();
			}
			e_infoGo.SetActive(true);
			e_addBtn.gameObject.SetActive(!_hasPet);
			PetController.Instance.SetStar(e_starGo.transform,petEntity.StarLv,baseUI);
			//
			e_iconMeleeGo.SetActive(_petEntity.PartnerCfg.Class == 1);
			e_iconRemoteGo.SetActive(_petEntity.PartnerCfg.Class != 1);
			if(_petEntity.BuffLv >= 0)
				e_bufflvTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText17") + $"+{_petEntity.BuffLv }";
			e_bufflvGo.SetActive(_petEntity.BuffLv >= 0);
		}

		public void SetLock()
		{
			int part2Unlock = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_2_unloc).Value;
			int roleLv = DataCenter.RoleData.RoleLv;
			// if(roleLv < part2Unlock)
				// e_unlockTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPartnerText3, part2Unlock);
			e_unlockTxt.gameObject.SetActive(roleLv < part2Unlock);
			e_addBtn.gameObject.SetActive(roleLv >= part2Unlock);
			e_addBtn.gameObject.SetActive(!_hasPet && roleLv >= part2Unlock);
		}

		private void SetEmpty()
		{
			e_infoGo.SetActive(false);
			e_unlockTxt.gameObject.SetActive(false);
			e_bufflvGo.SetActive(false);
		}

        protected override void OnAddBtn()
        {
			List<PetEntity> pets = DataCenter.PetData.GetPetList();
			PetEntity petEntity = pets.Find(p=>p.IsUnlock());
			if(petEntity == null)
			{
				ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfPartnerText13"));
				return;
			}
			PetController.Instance.OpenPetFightUI(_index,0);
        }

        public void RefreshLevel(int level)
		{
			e_petLveTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, level);
		}

		private async void RefreshSpine()
		{
			if (_heroSpine != null)
			{
				baseUI.ReleaseGameObject(_heroSpine);
				_heroSpine = null;
			}
			// _heroSpine = await baseUI.InstantiateGameObjectAsync($"prefabs/model/ui_partner/{_petEntity.PartnerCfg.Model}.prefab", e_petNodeRtf);
			// if (_heroSpine.transform is RectTransform rectTransform)
			// {
			// 	rectTransform.anchoredPosition3D = Vector2.zero;
			// 	rectTransform.localScale = Vector3.one;
			// }

			baseUI.InstantiateGameObjectAsync($"prefabs/model/ui_partner/{_petEntity.PartnerCfg.Model}.prefab", (obj) =>
			{
				if (_heroSpine != null)
				{
					baseUI.ReleaseGameObject(_heroSpine);
					_heroSpine = null;
				}
				_heroSpine = obj;
				_heroSpine.transform.SetParent(e_petNodeRtf);
				if (_heroSpine.transform is RectTransform rectTransform)
				{
					rectTransform.anchoredPosition3D = Vector2.zero;
					rectTransform.localScale = Vector3.one;
				}
			});
		}  

		public override void InitEventListener()
		{
			GameEvent.BattleContainer.AddListener<PartnerState, int>(BattleEventType.Partner, HandlePartnerState);
		}

		public override void RemoveEventListener()
		{
			GameEvent.BattleContainer.RemoveListener<PartnerState, int>(BattleEventType.Partner, HandlePartnerState);
		}

		private void HandlePartnerState(PartnerState state, int cfgId)
		{
			if (!_hasPet || cfgId != _petEntity.CfgId)
			{
				return;
			}
		}

		protected override void OnPetBtn()
		{
			if (!_hasPet)
			{
				return;
			}
			PetController.Instance.OpenPetFightUI(_index,_petEntity.CfgId);
		}
	}
}
