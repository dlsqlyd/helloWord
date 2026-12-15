using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using System.Linq;
using DH.UIFramework.Proxy.Targets;
using DH.UIFramework;
using Google.Protobuf;
using Qd.Proto;
using System.Collections.Generic;
using SP.Base;

namespace Slot.Game
{
	public class PetRefineObj : PetRefineObjBase
	{
		public CommonRes1Obj commonRes1Obj;
		public RefineAttrItemObj[]refineAttrItemObjs;
		private PetEntity _petEntity;

		private bool clicked;

		public void Refresh(PetEntity petEntity, bool first = false)
		{
			this._petEntity = petEntity;
			if (first) clicked = false;
			for(int i=0;i<refineAttrItemObjs.Length;i++)
			{
				RefineAttrItemObj attrItemObj = refineAttrItemObjs[i];
				attrItemObj.Init();
				attrItemObj.SetBaseUI(baseUI);
				int slotIndex = i+1;
				if(_petEntity.Talent.TryGetValue(slotIndex,out var talentData))
					attrItemObj.SetData(_petEntity.CfgId,slotIndex,talentData,baseUI);
				else
					attrItemObj.SetData(_petEntity.CfgId,slotIndex,null,baseUI);
			}
			int cost = GetCost();
			commonRes1Obj.SetData(ItemConst.ReFine,cost,baseUI);
			e_origna1Txt.text = ConfigCenter.GetGlobalString("ConfPartnerText29");
			e_newbuff1Txt.text = ConfigCenter.GetGlobalString("ConfPartnerText30");
			e_origna2Txt.text = ConfigCenter.GetGlobalString("ConfPartnerText29");
			e_newbuff2Txt.text = ConfigCenter.GetGlobalString("ConfPartnerText30");
			e_newbuff1Txt.gameObject.SetActive(false);
			e_newbuff2Txt.gameObject.SetActive(false);
			
			e_dropTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText32");
			e_refineTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText18");
			e_saveTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText33");
			ShowDrop();
		}

		private int GetCost()
		{
			List<int> signalCount = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_talent_Refine_cost).ValueList;
			int lockNum = 0;
			foreach (var talentData in _petEntity.Talent.Values)
			{
				if(!talentData.IsLock && talentData.Id != 0)
					lockNum+=1;
			}
			if(lockNum == 0)
				lockNum = 1;
			return signalCount[lockNum-1];
		}

		private void ShowDrop()
		{
			bool showDrop = false;
			foreach(int key in _petEntity.Talent.Keys)
			{
				var talen = _petEntity.Talent[key];
				if(talen.WashId != 0)
				{
					showDrop = true;
					break;
				}
			}
			e_newbuff1Txt.gameObject.SetActive(showDrop);
			e_newbuff2Txt.gameObject.SetActive(showDrop);
			e_dropBtn.gameObject.SetActive(showDrop);
			e_saveBtn.gameObject.SetActive(showDrop);
			e_refineBtn.gameObject.SetActive(!showDrop);
			commonRes1Obj.gameObject.SetActive(!showDrop);

			e_tipsTxt.text = showDrop ? ConfigCenter.GetGlobalString("ConfPartnerText31"):ConfigCenter.GetGlobalString("ConfPartnerText27");
		}

        public override void InitEventListener()
        {
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspLockPetTalent, HandleLockPetTalent);
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWashPetTalent, HandleWashPetTalent);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSaveWashPetTalent, HandleSaveWashPetTalent);
        }

        public override void RemoveEventListener()
        {
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspLockPetTalent, HandleLockPetTalent);
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWashPetTalent, HandleWashPetTalent);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSaveWashPetTalent, HandleSaveWashPetTalent);
        }

		private void HandleWashPetTalent(IMessage message)
        {
             var data = message as RspWashPetTalent;
            if (data.Status != 0)
            { 
                return;
            }
            PetEntity petEntity = DataCenter.PetData.GetPet(data.PetId);
            Refresh(petEntity);
        }

		private void HandleSaveWashPetTalent(IMessage message)
        {
             var data = message as RspSaveWashPetTalent;
            if (data.Status != 0)
            { 
                return;
            }
            PetEntity petEntity = DataCenter.PetData.GetPet(data.PetId);
            Refresh(petEntity);
        }

		private void HandleLockPetTalent(IMessage message)
        {
             var data = message as RspLockPetTalent;
            if (data.Status != 0)
            { 
                return;
            }
            PetEntity petEntity = DataCenter.PetData.GetPet(data.PetId);
            Refresh(petEntity);
        }

		private List<int> GetSlotIndexs(bool isRefine)
		{
			List<int>slotIndexs = new List<int>();
			foreach(int slotIndex in _petEntity.Talent.Keys)
			{
				var talent = _petEntity.Talent[slotIndex];
				if(isRefine)
				{
					if(!talent.IsLock && talent.Id != 0)
						slotIndexs.Add(slotIndex);
				}
				else
				{
					if(talent.WashId != 0)
						slotIndexs.Add(slotIndex);
				}
			}
			return slotIndexs;
		}

        protected override void OnDropBtn()
        {
			List<int>slotIndexs = GetSlotIndexs(false); 
			PetController.Instance.SendSaveWashPetTalent(_petEntity.CfgId,slotIndexs,2);
        }

        protected override void OnRefineBtn()
        {
			int cost = GetCost();
			long count = DataCenter.BagData.GetItemNum(ItemConst.ReFine);
			if(cost > count)
			{
				ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfCommon3"));
				return;
			}
			List<int>slotIndexs = GetSlotIndexs(true); 
			PetController.Instance.SendWashPetTalent(_petEntity.CfgId,slotIndexs);
        }

        protected override void OnSaveBtn()
        {
            if (clicked) return;
            RETime.Instance.CreateSchedule(() =>
            {
                clicked = false;
            }, 0.5f);

            clicked = true;
            List<int>slotIndexs = GetSlotIndexs(false);
			PetController.Instance.SendSaveWashPetTalent(_petEntity.CfgId, slotIndexs, 1);
        }
    }
}
