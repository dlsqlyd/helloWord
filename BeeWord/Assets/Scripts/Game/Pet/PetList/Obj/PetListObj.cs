using System.Collections.Generic;
using Slot.Data;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto; 
using SP.Framework;
using UnityEngine.UI;
using UnityEngine;
using SP.Base;

namespace Slot.Game
{
	public class PetListObj : PetListObjBase
	{
        public PetCarryObj[] petCarryObjs;
        //private List<PetListItemObj> _petListItemObjs = new List<PetListItemObj>();
        private List<PetEntity> _petList;
        public override void Init()
        {
            base.Init();
			e_listScroll.baseUI = this.baseUI;
            e_listScroll.SetOnInstantiateCellAction(OnScrollInit);
            e_listScroll.SetRefreshAction(OnScrollRefresh);
			InitScrollSize(e_listScroll);
        }

        public override void LanguageChange()
		{   
			e_boundsTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText4");
		}

        public override void RefreshContent()
        {
            RefreshPet();
        }

        private void InitScrollSize(REScrollRectBase scrollRectBase)
        {
            var scrollRect = scrollRectBase.GetComponent<ScrollRect>();
            var rectScroll = scrollRectBase.GetComponent<RectTransform>();
            var rectViewPort = scrollRect.viewport;
            rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
            rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y));
        }

        private void RefreshPet()
        {  
			e_hpTxt.text =  "0%";
			e_atkTxt.text =  "0%";
			e_defTxt.text =  "0%";
			//获取加成
			Dictionary<int, int> attrs = PetController.Instance.GetAllPetAttrAdd();
			List<int> attributeGive = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_attribute_give).ValueList;
			for(int i=0;i<attributeGive.Count;i++)
			{	
				int attrId = attributeGive[i];
				AttributesCfg attributesCfg = ConfigCenter.AttributesCfgColl.GetDataById(attrId); 
				if(attrs.TryGetValue(attrId,out int attrVal))
				{
					switch(i)
					{
						case 0:
							e_hpTxt.text = (attrVal/10f) +"%";
							baseUI.SetImageSprite(e_hpImg,GameConst.IconAttributePath,attributesCfg.Icon);
							break;
						case 1:
							e_atkTxt.text = (attrVal/10f) +"%";
							baseUI.SetImageSprite(e_atkImg,GameConst.IconAttributePath,attributesCfg.Icon);
							break;
						case 2:
							e_defTxt.text = (attrVal/10f) +"%";
							baseUI.SetImageSprite(e_defImg,GameConst.IconAttributePath,attributesCfg.Icon);
							break;
					}
				}
			}
            _petList = DataCenter.PetData.GetPetList(true);
			e_listScroll.RefillCells(_petList.Count);
            for(int i=0;i<petCarryObjs.Length;i++)
            {
				PetEntity petEntity = DataCenter.PetData.GetCarryPetBySlot(i);
                PetCarryObj petCarryObj = petCarryObjs[i];
                petCarryObj.Refresh(petEntity,i);
            } 
            petCarryObjs[1].SetLock();
			var lockNum = _petList.FindAll(p=>p.IsUnlock());
			e_ownTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText5",lockNum.Count,_petList.Count);
			//微信小程序特殊处理
			//RETime.Instance.CreateSchedule(() => { e_listScroll.RefillCells(_petList.Count); },0.5f);
        }

		private void OnScrollInit(BaseCell baseCell)
		{
            PetListItemCell listItemCell = baseCell as PetListItemCell;
			listItemCell.SetParentUI(this.baseUI);
            listItemCell.Init();
        }

        private void OnScrollRefresh(int index,BaseCell baseCell)
        {
            PetListItemCell listItemCell = baseCell as PetListItemCell;
            PetEntity petEntity = _petList[index];
			listItemCell.Refresh(petEntity);
        }

        //private async UniTask<PetListItemObj> GetPetListItemObj(int index)
        //{
        //	if (index >= _petListItemObjs.Count)
        //	{
        //		PetListItemObj obj = await baseUI.LoadUIObject<PetListItemObj>("prefabs/ui/pet/object/pet_list_item_obj.prefab", e_petRootRtf);
        //		_petListItemObjs.Add(obj);
        //	}
        //	return _petListItemObjs[index];
        //}

        public override void InitEventListener()
		{
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpLvPet, HandleUpLvPet);
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpStarLvPet, HandleUpLvStarPet);
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspCarryPet, HandleCarryPet);
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRemovePet, HandleRemovePet);
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspResetPet, HandleResetPet);
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGachaShop, HandleGachaShop); 
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpBuffLvPet, HandleUpBuffLvPet); 
			DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange,HandleItemNumChange);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWashPetTalent, HandleWashPetTalent);
        }

		public override void RemoveEventListener()
		{
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpLvPet, HandleUpLvPet);
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpStarLvPet, HandleUpLvStarPet);
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspCarryPet, HandleCarryPet);
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRemovePet, HandleRemovePet);
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspResetPet, HandleResetPet);
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGachaShop, HandleGachaShop); 
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpBuffLvPet, HandleUpBuffLvPet);
			DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange,HandleItemNumChange);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWashPetTalent, HandleWashPetTalent);
        }

        private void HandleWashPetTalent(IMessage message)
        {
            var data = message as RspWashPetTalent;
            if (data.Status != 0)
            {
                return;
            }
			e_listScroll.RefreshAll();
        }

        private void HandleItemNumChange(int itemId)
        {
			if (itemId == ItemConst.TrainPoint || itemId == ItemConst.AdvanceSummon || itemId == ItemConst.Pession || itemId == ItemConst.ReFine)
			{
                e_listScroll.RefreshAll();
            }
			else
			{
				PartnerCfg partnerCfg = ConfigCenter.PartnerCfgColl.GetDataById(itemId);
				if (partnerCfg != null)
                    e_listScroll.RefreshAll();
            }
		}

        private void HandleUpBuffLvPet(IMessage message)
		{
			var data = message as RspUpBuffLvPet;
			if (data?.Status != 0)
			{
				return;
			} 
			RefreshPet();
		}

        private void HandleUpLvPet(IMessage message)
		{
			var data = message as RspUpLvPet;
			if (data?.Status != 0)
			{
				return;
			} 
			RefreshPet();
		}

        private void HandleUpLvStarPet(IMessage message)
		{
			var data = message as RspUpStarLvPet;
			if (data?.Status != 0)
			{
				return;
			}
			int id = data.PetPer.Id;
			PetEntity petEntity = DataCenter.PetData.GetPet(id);
			if (petEntity.StarLv == 1)
				PetController.Instance.OpenPetUnlockUI(petEntity);
			else
				PetController.Instance.OpenPetUPStarSuccessUI(petEntity);
			RefreshPet();
		}

        private void HandleGachaShop(IMessage message)
		{
			var data = message as RspGachaShop;
			if (data?.Status != 0)
			{
				return;
			} 
			RefreshPet();
		}

        private void HandleRemovePet(IMessage message)
		{
			var data = message as RspRemovePet;
			if (data?.Status != 0)
			{
				return;
			} 
			RefreshPet(); 
		}

        private void HandleResetPet(IMessage message)
		{
			var data = message as RspResetPet;
			if (data?.Status != 0)
			{
				return;
			} 
			RefreshPet(); 
		}

        private void HandleCarryPet(IMessage message)
        {
            var data = message as RspCarryPet;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspCarryPet, data.Status);
                return;
            }
            RefreshPet();
        }

        protected override void OnPetSkillTipsBtn()
        {
			
        }

    }
}
