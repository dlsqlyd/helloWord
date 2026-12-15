using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using Slot.Data;
using Slot.Config;
using Google.Protobuf.Collections;
using System.Collections.Generic;
using Qd.Proto;

namespace Slot.Game
{
	public class SkillSummonResultUI : SkillSummonResultUIBase
	{
		private List<SkillPer> SkillRewards = new List<SkillPer>();
		public GameObject e_safeGo;
		public RectTransform contentTransform;
		public SkillSummonResultUICellObj skillItem;
		
		public override void Init()
		{
			base.Init();
			e_Scroll.SetOnInstantiateCellAction(OnScrollInit);
			e_Scroll.SetRefreshAction(OnScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
	
		protected virtual void OnScrollInit(BaseCell baseCell)
		{
			var cell = baseCell as SkillSummonResultUICellObj;
			cell.Init();
			cell.SetParentUI(this);
		}
		
		protected virtual void OnScrollRefresh(int idx, BaseCell baseCell)
		{
			
			var cell = baseCell as SkillSummonResultUICellObj;
			cell.Refresh(SkillRewards[idx]);
		}
		
		protected override void OnCloseBtn()
		{
			CloseUI();
		}

		public override void Refresh()
		{
			SkillRewards.Clear();
			MapField<int, SkillPer> skills = (MapField<int, SkillPer>)this.uiParams[0];
			foreach (var item in skills)
			{
				SkillRewards.Add(item.Value);
			}
			e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText39);
			e_oneSummonBtnFreeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText29);
			e_oneSummonBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText30);
			e_tenSummonBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText31);
			e_topConsume1.SetData(ItemConst.SkillSummonItemId);
			e_topConsume2.SetData(ItemConst.DiamondId);
			RefreshGaCgaContent();
			HandleTimeTick();
			// e_Scroll.RefillCells(SkillRewards.Count);
			if (SkillRewards.Count >=16)
			{
				e_Scroll.gameObject.SetActive(true);
				contentTransform.gameObject.SetActive(false);
				e_Scroll.RefillCells(SkillRewards.Count);
			}
			else
			{
				e_Scroll.gameObject.SetActive(false);
				contentTransform.gameObject.SetActive(true);
				for (int i = 0; i < contentTransform.childCount; i++)
				{
					contentTransform.GetChild(i).gameObject.SetActive(false);
				}
				for (int i = 0; i < SkillRewards.Count; i++)
				{
					SetItemData(i, SkillRewards[i]);
				}
				LayoutRebuilder.ForceRebuildLayoutImmediate(contentTransform);
			}
		}
		
		private void SetItemData(int index, SkillPer skill)
		{
			SkillSummonResultUICellObj skillObj = null;
			if (index < contentTransform.childCount)
				skillObj = contentTransform.GetChild(index).GetComponent<SkillSummonResultUICellObj>();
			else
				skillObj = Instantiate(skillItem, contentTransform, false);
			skillObj.SetParentUI(this);
			skillObj.gameObject.SetActive(true);
			skillObj.Refresh(skill);
		}

		public void RefreshGaCgaContent()
		{
			SummonGachaCfg cfg = ConfigCenter.SummonGachaCfgColl.GetDataById(101);
			int itemId = ItemConst.SkillSummonItemId;
			long num = DataCenter.BagData.GetItemNum(itemId);
			if (num >= 1)
				e_oneConsume.Refresh(itemId, 1,showOwnNum: false,showItemTips: false);
			else
			
				e_oneConsume.Refresh(ItemConst.DiamondId, cfg.ItemCost1,showOwnNum: false,showItemTips: false);
			

			bool isUseMoreTime = DataCenter.SkillData.IsOpenMoreSkillGaChaTime;
			if (isUseMoreTime)
			{
				if (num >= 50)
					e_tenConsume.Refresh(itemId, 50,showOwnNum: false,showItemTips: false);
				else
			
					e_tenConsume.Refresh(ItemConst.DiamondId, cfg.ItemCost1 * 50,showOwnNum: false,showItemTips: false);
				e_tenSummonBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText32);
			}
			else
			{
				if (num >= 10)
					e_tenConsume.Refresh(itemId, 10,showOwnNum: false,showItemTips: false);
				else
			
					e_tenConsume.Refresh(ItemConst.DiamondId, cfg.ItemCost1 * 10,showOwnNum: false,showItemTips: false);
				e_tenSummonBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText31);
			}
		}

		public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
        }

        
        private void HandleTimeTick()
        {
	        if (DataCenter.SkillData.IsFreeGachaTime())
	        {
		        e_summonFreeCountTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText27),
			        DataCenter.SkillData.ConstDailyFreeCount - DataCenter.SkillData.DailyFreeGaChaTimes);
		        if (DataCenter.SkillData.DailyFreeGaChaTimes >= DataCenter.SkillData.ConstDailyFreeCount)
				{
					e_oneSummonBtnFreeTxt.gameObject.SetActive(false);
		        	e_oneConsume.gameObject.SetActive(true);
				}
				else
				{
		        	e_oneSummonBtnFreeTxt.gameObject.SetActive(true);
		        	e_oneConsume.gameObject.SetActive(false);
				}
	        }
	        else
	        {
		        e_summonFreeCountTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText28),
			        GameUtils.FormatTime(DataCenter.SkillData.GetFreeGachaRemianTime()));
		        e_oneSummonBtnFreeTxt.gameObject.SetActive(false);
		        e_oneConsume.gameObject.SetActive(true);
	        }
        }

		private void RefreshScroll()
		{
			
		}
		
		
		protected override void OnOneSummonBtn()
		{
			if (DataCenter.SkillData.IsFreeGachaTime())
			{
				if (DataCenter.SkillData.DailyFreeGaChaTimes < DataCenter.SkillData.ConstDailyFreeCount)
				{
					SkillController.Instance.SendSkillGaCha(SkillGaChaTyp.Free, 1);
					return;
				}
			}
			int itemId = ItemConst.SkillSummonItemId;
			long num = DataCenter.BagData.GetItemNum(itemId);
			if (num >= 1)
			{
				SkillController.Instance.SendSkillGaCha(SkillGaChaTyp.Item, 1);
				return;
			}
			long diamondNum = DataCenter.BagData.GetItemNum(ItemConst.DiamondId);
			SummonGachaCfg cfg = ConfigCenter.SummonGachaCfgColl.GetDataById(101);
			if (diamondNum >= cfg.ItemCost1)
			{
				SkillController.Instance.SendSkillGaCha(SkillGaChaTyp.Diamond, 1);
				return;
			}
			GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText40));
		}
		
		protected override void OnTenSummonBtn()
		{
			bool isUseMoreTime = DataCenter.SkillData.IsOpenMoreSkillGaChaTime;
			int summonCount = isUseMoreTime ? 50 : 10;
			int itemId = ItemConst.SkillSummonItemId;
			long num = DataCenter.BagData.GetItemNum(itemId);
			if (num >= summonCount)
			{
				SkillController.Instance.SendSkillGaCha(SkillGaChaTyp.Item, summonCount);
				return;
			}
			long diamondNum = DataCenter.BagData.GetItemNum(ItemConst.DiamondId);
			SummonGachaCfg cfg = ConfigCenter.SummonGachaCfgColl.GetDataById(101);
			if (diamondNum >= cfg.ItemCost1 * summonCount)
			{
				SkillController.Instance.SendSkillGaCha(SkillGaChaTyp.Diamond, summonCount);
				return;
			}
			GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText40));
		}

	}
}
