using System.Collections.Generic;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto;
using System;
using SP.Base;

namespace Slot.Game
{
	public class SkillMainUISummonObj : SkillMainUISummonObjBase
	{
		public GameObject e_safeGo;
		public GameObject e_finishLvRewardGo;
		// public Animator HammerAnimator;
		public GameObject NormalNpcSpine;
		public GameObject e_finishEffect;
		public GameObject e_NpcEffect;

		private bool IsLockClick = false; 
			
		public override void Init()
		{
			base.Init();
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}

		public override void Refresh()
		{
			
			e_moreTimeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText32);
			e_oneSummonBtnFreeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText29);
			e_oneSummonBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText30);
			e_tenSummonBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText31);
			e_summonTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText33);
			e_topConsume1.SetId(ItemConst.SkillSummonItemId);
			e_topConsume2.SetId(ItemConst.DiamondId);
			RefreshGaCgaContent();
			HandleTimeTick();
			GameUtils.SetSpineAnimation(NormalNpcSpine, 0, "idle", true);
			e_NpcEffect.SetActive(false);
		}
		
		
		private void PlaySummonAnim(Action callback)
		{
			GameUtils.SetSpineAnimation(NormalNpcSpine, 0, "open", false);
			e_NpcEffect.SetActive(true);
			float delayCallTime = 1.65f;
			IsLockClick = true;
			RETime.Instance.CreateSchedule(callback, delayCallTime);
		}

		public void RefreshLvReward()
		{
			int curLv = DataCenter.SkillData.GetGachaLevel(out int cur, out int max, out long nextRewardNum, out bool isMax);
			SummonGachaCfg cfg = ConfigCenter.SummonGachaCfgColl.GetDataById(101);
			List<int> list = DataCenter.SkillData.IsHaveGachaReward();
			long num = 0;
			for (int i = 0; i < list.Count; i++)
			{
				int rewardIdx = list[i] - 2;
				if (rewardIdx < 0 || rewardIdx >= cfg.LvTReward.Count) continue;
				num += cfg.LvTReward[rewardIdx].Count;
			}
			if (num == 0)
			{
				num = nextRewardNum;
			}
			if (isMax)
			{
				e_progressValueImg.fillAmount = 1;
				e_progressValueTxt.text = "MAX";
				e_finishLvRewardGo.SetActive(DataCenter.SkillData.IsFinishLvReward());
			}
			else
			{
				e_finishLvRewardGo.SetActive(false);
				e_progressValueImg.fillAmount = max > 0 ? Mathf.Clamp01(cur * 1.0f / max) : 0;
				e_progressValueTxt.text = string.Format("{0}/{1}", cur, max);
			}
			e_finishEffect.SetActive(list.Count > 0);
			e_lvRewardBtn.gameObject.SetActive(true);
			e_LevelTxt.text = string.Format("Lv.{0}", curLv);
			e_RewardNumTxt.text = "X" + num;
			
			
		}

		public void RefreshGaCgaContent()
		{
			RefreshLvReward();
			SummonGachaCfg cfg = ConfigCenter.SummonGachaCfgColl.GetDataById(101);
			e_ContentTipTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText25), cfg.MmuGuarantee - DataCenter.SkillData.GaChaFloors) ;
			e_adsBtnTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText26),
				DataCenter.SkillData.ConstDailyAdsFreeCount - DataCenter.SkillData.DailyFreeAdGaChaTimes,
				DataCenter.SkillData.ConstDailyAdsFreeCount);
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
			e_moreTimeFlag.SetActive(isUseMoreTime);
		}

		public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSkillGaCha, HandleSkillGaCha);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSkillGaChaLvReward, HandleSkillGaChaLvReward);
            DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemChange);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSkillGaCha, HandleSkillGaCha); //图腾契约升级
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSkillGaChaLvReward, HandleSkillGaChaLvReward); 
            DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleItemChange);

        }
        
        private void HandleItemChange(int id)
        {
	        if (id == ItemConst.SkillSummonItemId)
		        RefreshGaCgaContent();
        }

        
        private void HandleSkillGaCha(IMessage message)
        {
	        RspSkillGaCha data = message as RspSkillGaCha;
	        if (data.Status != 0)
	        {
		        GameUtils.ShowServerCode(RspGameMsg.RspSkillGaCha, data.Status);
		        return;
	        }
	        RefreshGaCgaContent();
	        PlaySummonAnim(() =>
	        {
		        GameUtils.SetSpineAnimation(NormalNpcSpine, 0, "idle", true);
				e_NpcEffect.SetActive(false);
		        IsLockClick = false;
	        });
	        ManagerCenter.SoundMgr.PlayEffect(SoundEffectConst.UiSummon);
        }
        
        private void HandleSkillGaChaLvReward(IMessage message)
        {
	        RspSkillGaChaLvReward data = message as RspSkillGaChaLvReward;
	        if (data.Status != 0)
	        {
		        GameUtils.ShowServerCode(RspGameMsg.RspSkillGaChaLvReward, data.Status);
		        return;
	        }
			RefreshLvReward();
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
		        if (DataCenter.SkillData.DailyFreeGaChaTimes >= DataCenter.SkillData.ConstDailyFreeCount)
			        e_summonFreeCountTxt.text = "";
		        else
					e_summonFreeCountTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText28),
						GameUtils.FormatTime(DataCenter.SkillData.GetFreeGachaRemianTime()));
		        e_oneSummonBtnFreeTxt.gameObject.SetActive(false);
		        e_oneConsume.gameObject.SetActive(true);
	        }
        }

		private void RefreshLan()
		{
			
		}
		protected override void OnMoreTimeBtn()
		{
			if (DataCenter.SkillData.IsOpenMoreSkillGaChaTime)
				DataUtils.SetLocalPrivateIntData(SkillDataHub.IS_OPEN_MORE_SKILL_GACHA_TIME, 0);
			else
				DataUtils.SetLocalPrivateIntData(SkillDataHub.IS_OPEN_MORE_SKILL_GACHA_TIME, 1);
			RefreshGaCgaContent();
		}

		protected override void OnInfoClickBtn()
		{
			// InformController.Instance.OpenInformUI(HelpInfoType.SkillIll);
			SkillController.Instance.OpenSkillSummonInfoUI();
		}

		protected override void OnAdsClickBtn()
		{
			if (DataCenter.SkillData.DailyFreeAdGaChaTimes >= DataCenter.SkillData.ConstDailyAdsFreeCount)
			{
				GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText42));
				return;
			}

			if (IsLockClick)
				return;
			AdsController.Instance.ShowRewardAds("ads_skill_Gacha", () =>
			{
				SkillController.Instance.SendSkillGaCha(SkillGaChaTyp.Ads, 1);
			});
		}
		
		protected override void OnOneSummonBtn()
		{
			if (IsLockClick)
				return;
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
			if (IsLockClick)
				return;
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
		protected override void OnLevelRewardBtn()
		{
			List<int> list = DataCenter.SkillData.IsHaveGachaReward();
			if (list.Count >= 1)
				SkillController.Instance.SendSkillGaChaLvReward(list);
			else
			{
				Debug.Log("没有奖励可以领取");
			}
		}
		
	}
}
