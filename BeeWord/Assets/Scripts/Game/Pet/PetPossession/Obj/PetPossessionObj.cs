using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using System.Collections.Generic;
using Qd.Proto;
using Google.Protobuf;
namespace Slot.Game
{
	public class PetPossessionObj : PetPossessionObjBase
	{ 
		public PetPossessCell petPossessCell;
		public CommonRes1Obj commonRes1Obj;
		private PetEntity _petEntity;
		private List<PartnerTranscendCfg> transcendIds = new List<PartnerTranscendCfg>();
		private int maxLv = 9999; 
        public override void Init()
        {
            base.Init(); 
        }

        public override void InitEventListener()
        {
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpBuffLvPet, HandleUpBuffLvPet);
        }

        public override void RemoveEventListener()
        {
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpBuffLvPet, HandleUpBuffLvPet);
        }

		private void HandleUpBuffLvPet(IMessage message)
		{
			RspUpBuffLvPet rspUpBuff = message as RspUpBuffLvPet;
			if (rspUpBuff.Status != 0)
				return;
			_petEntity = DataCenter.PetData.GetPet(rspUpBuff.PetPer.Id);
			Refresh(_petEntity);
		}

        public void Refresh(PetEntity petEntity,bool first = false)
		{
			this._petEntity = petEntity;
			int nowId = _petEntity.BuffLv == 0 ? _petEntity.GetPossionId(1):_petEntity.GetPossionId();
			PartnerTranscendCfg nextTranscendCfg = ConfigCenter.PartnerTranscendCfgColl.GetDataById(nowId);
			commonRes1Obj.SetBaseUI(this.baseUI);
			int id = _petEntity.GetPossionId(1);
			var transcendCfg = ConfigCenter.PartnerTranscendCfgColl.GetDataById(id);
			if(transcendCfg != null)
				commonRes1Obj.SetData(ItemConst.Pession,transcendCfg.Cost);
			e_possionTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText24");
			e_replaceTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText17");
			e_maxTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText25");
			e_ortherTxt.gameObject.SetActive(false);
			e_maxTxt.gameObject.SetActive(false);

			int buffLv = _petEntity.BuffLv;
			for(int i=0;i<nextTranscendCfg.Attribute.Count;i++)
			{ 
				Attribute attribute = nextTranscendCfg.Attribute[i];
				int count = attribute.Count;
				if(buffLv == 0)
					count = 0;
				switch(i)
				{
					case 0:
						e_atkTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attribute.Id).AttribName + $"+{count/10f}%";
					break;
					case 1:
						e_defTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attribute.Id).AttribName + $"+{count/10f}%";
					break;
					case 2:
						e_hpTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attribute.Id).AttribName + $"+{count/10f}%";
					break;
					case 3:
						e_ortherTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attribute.Id).AttribName + $"+{count/10f}%";
						e_ortherTxt.gameObject.SetActive(true);
					break;
				}
			}
			transcendIds.Clear();
			for(int i=1;i<maxLv;i++)
			{
				int tId = _petEntity.GetPossionIdRe(i);
				var cfg = ConfigCenter.PartnerTranscendCfgColl.GetDataById(tId);
				if(cfg != null)
					transcendIds.Add(cfg);
				else
					break;
			} 
			bool isMax = buffLv >= transcendIds.Count;
			commonRes1Obj.gameObject.SetActive(!isMax);
			e_maxTxt.gameObject.SetActive(isMax);
			e_replaceBtn.gameObject.SetActive(buffLv < transcendIds.Count);
			ShowListVoew(first);
		}

		private void ShowListVoew(bool first)
		{
			e_contentRtf.SetShowChild(false);
			PetPossessCell cell;
			int buffLv = _petEntity.BuffLv;
			int index = 0;
			for(int i=transcendIds.Count - 1;i>=0;i--)
			{
				PartnerTranscendCfg transcendCfg = transcendIds[i];
				int indexs = transcendIds.Count - 1 - i;
				if(indexs<e_contentRtf.childCount)
				{
					cell = e_contentRtf.GetChild(indexs).GetComponent<PetPossessCell>();
				}
				else
				{
					cell = GameObject.Instantiate(petPossessCell,e_contentRtf);
				}
				bool isLeft = i % 2 == 0;
				int id = transcendCfg.Id;
				int lastId = 0;
				if(i != 0)
					lastId = transcendIds[i-1].Id;
				bool isStart = i == transcendIds.Count - 1;
				bool isEnd = i == transcendIds.Count - 1;
				cell.gameObject.CheckSetActive(true);
				cell.SetData(_petEntity,isLeft,id,lastId,isStart,isEnd,first);
				if(buffLv > transcendCfg.Lv)
					index += 1;
			}
			if(first)
			{
				e_contentRtf.anchoredPosition = new Vector2(e_contentRtf.anchoredPosition.x, -index * (150 + -5));
			}
			else
			{
				if(index % 3 == 0)
					e_contentRtf.anchoredPosition = new Vector2(e_contentRtf.anchoredPosition.x, -index * (150 + -5));
			}
			
		} 

        protected override void OnReplaceBtn()
        {
			int id = _petEntity.GetPossionId(1);
			var transcendCfg = ConfigCenter.PartnerTranscendCfgColl.GetDataById(id);
			long num = DataCenter.BagData.GetItemNum(ItemConst.Pession);
			if(num < transcendCfg.Cost)
			{
				ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfEquip29"));
				return;
			}
			PetController.Instance.SendUpBuffLvPet(_petEntity.CfgId,_petEntity.BuffLv + 1);
        }
    }
}
