using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using Qd.Proto;
using Google.Protobuf;
using System.Collections.Generic;
using SP.Base;
using System.Linq;
using System;
namespace Slot.Game
{
	public class PetSummonObj : PetSummonObjBase
	{
		public CommonRes1Obj advanceGachaTenResObj;
		public UIEffect advanceSummonEffect;
		public Animator advanceSummonAnim;
		public Transform SafeGo;
		public PetSummonItemObj[] summonItemObjs;
		private int freshCostId;
		private int freshCostNum;
		private PetDataHub DataHub => DataCenter.PetData;
		private int _summonSid;
		private List<int> _summonRewardIds;
		public override void Init()
		{
			base.Init();
			freshCostId = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_refresh_cost).Value;
			freshCostNum = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_refresh_cost_num).Value;
			advanceGachaTenResObj.SetId(freshCostId);
			advanceGachaTenResObj.LimitNum = freshCostNum;
			advanceGachaTenResObj.RefreshData();

			var pos = SafeGo.transform.localPosition;
			SafeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);

		}

        public override void RefreshContent()
        {
            e_stopEffectBtn.gameObject.SetActive(false);
            ClearSid();
            RefreshAdvanceRemainTimes();
            ShowSummon();
            advanceSummonAnim.enabled = false;
            //审核模式
            bool isIOSExamine = PayController.Instance.IsIOSExamine;
            this.e_advanceGacaOneGo.gameObject.SetActive(!isIOSExamine);
            DataHub.Seen();
        }

        //处理新的召唤
        private void ShowSummon()
		{
            IDictionary<int, RefreshPetPer> summonPets = DataCenter.PetData.ReRefreshPets;
			e_summonPetGo.SetActive(summonPets != null && summonPets.Count > 0);
			foreach(int index in summonPets.Keys)
			{
				RefreshPetPer petPer = summonPets[index];
                summonItemObjs[index].SetData(petPer.Id, index);
            }
		}

        protected override void OnMouthBtn()
        {
			ManagerCenter.UiMgr.CloseUI(this.baseUI.UiPath);
            GameEvent.MainUIContainer.TriggerEvent(MainUIType.SwitchTag, MainTagType.Battle);
            //ShopController.Instance.OpenShopMainUI( BottomPageTag.ShopGift, 0);
        }

        public override void LanguageChange()
		{
			// e_advanceGacaOneTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPartnerText53);
			// e_advanceGacaTenTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPartnerText52);
			GameUtils.SetLanImage(this.baseUI, e_advancetitleImg, "summon_img_advancedsumon");
		}

		private void RefreshAdvanceRemainTimes()
		{
			var remainAdvanceTimes = DataHub.GetAdvanceGachaRemainTimes();
			var color = remainAdvanceTimes <= 0 ? GameConst.Red1Color : GameConst.Green2Golor;
			var str = $"<color={color}>{remainAdvanceTimes}</color>";
			// e_advanceTipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPartnerText61, str, DataHub.AdvanceGachaMaxTimes);
			int freeNum = DataCenter.PetData.GetAdGachaRemainTimes();
			int maxFreeRefreshTimes = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_refresh_ad_time).Value;
			e_freeTxt.text = ConfigCenter.GetGlobalString("ConfFossil18", freeNum, maxFreeRefreshTimes);
			if (!DataCenter.MonthCardData.AdCardIsBuy)
				e_advancetitleTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText54", DataHub.GetRemainFloors(SummonGachaType.Advance));
			else
				e_advancetitleTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText55", DataHub.GetRemainFloors(SummonGachaType.Advance));
			e_mouthBtn.gameObject.SetActive(!DataCenter.MonthCardData.AdCardIsBuy);
			e_mouthTxt.text = ConfigCenter.GetGlobalString("ConfHangupText8");
            if (PayController.Instance.IsIOSExamine)
            {
                e_mouthBtn.gameObject.SetActive(false);
                e_advancetitleTxt.text = null;
            }
        }

		private void ClearSid()
		{
			if (_summonSid > 0)
			{
				RETime.Instance.UnSchedule(_summonSid);
				_summonSid = 0;
			}
			advanceSummonEffect.gameObject.CheckSetActive(false);
			advanceSummonAnim.Play("empty");
		}

		public override void InitEventListener()
		{
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGachaShop, HandleGachaShop);
			DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRefreshPet, HandleRspRefreshPet);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGaChaPet, HandleRspGaChaPet);
        }

		public override void RemoveEventListener()
		{
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGachaShop, HandleGachaShop);
			DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRefreshPet, HandleRspRefreshPet);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGaChaPet, HandleRspGaChaPet);
        }

		private void HandleRspGaChaPet(IMessage message)
		{
            RspGaChaPet data = message as RspGaChaPet;
            if (data.Status != 0)
            {
                return;
            }
			ShowSummon();
        }


        private void HandleRspRefreshPet(IMessage message)
		{
			RspRefreshPet data = message as RspRefreshPet;
			if (data.Status != 0)
			{
				return;
			}
            e_summonPetGo.SetActive(false);
            float time = 1f;
			advanceSummonAnim.enabled = true;
            advanceSummonAnim.Play("advancebg", -1, 0);
            advanceSummonEffect.gameObject.CheckSetActive(true);
            advanceSummonEffect.Play();
            e_stopEffectBtn.gameObject.SetActive(true);
            _summonSid = RETime.Instance.CreateSchedule(() =>
            {
                e_stopEffectBtn.gameObject.SetActive(false);
                ShowSummon();
                RefreshAdvanceRemainTimes();
            }, time);
        }


		private void HandleGachaShop(IMessage message)
		{
			var data = message as RspGachaShop;
			if (data?.Status != 0)
			{
				return;
			}
			//RefreshAdvanceRemainTimes();
			//float time = 1.5f;
			//advanceSummonAnim.Play("advancebg", -1, 0);
			//advanceSummonEffect.gameObject.CheckSetActive(true);
			//advanceSummonEffect.Play();

			//_summonRewardIds = data.Ids.ToList();
			//e_stopEffectBtn.gameObject.SetActive(true);
			//_summonSid = RETime.Instance.CreateSchedule(() =>
			//{
			//	e_stopEffectBtn.gameObject.SetActive(false);
			//}, time);
		}

		private void HandleCrossDay()
		{
			RefreshAdvanceRemainTimes();
		}

		protected override void OnStopEffectBtn()
		{
			ClearSid();
			e_stopEffectBtn.gameObject.SetActive(false);
            ShowSummon();
            RefreshAdvanceRemainTimes();
        }

		//检测是否召唤过
		private bool CheckSummon(Action call)
		{
            IDictionary<int, RefreshPetPer> datas = DataCenter.PetData.ReRefreshPets;
			if (datas == null || datas.Count == 0)
			{
				call?.Invoke();
                return false;
            }
			int index = 0;
			bool isHeightQlt = false;
			int qlt = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_refresh_condi_qlt).Value;
			foreach (int key in datas.Keys)
			{
                RefreshPetPer petPer = datas[key];
				if (petPer.GachaAt > 0)
                    index++;
                PartnerSummonCfg summonCfg = ConfigCenter.PartnerSummonCfgColl.GetDataById(petPer.Id);
				int id = summonCfg.Reward[0].Id;
				PartnerCfg partnerCfg = ConfigCenter.PartnerCfgColl.GetDataById(id);
				if (partnerCfg.Qlt >= qlt)
					isHeightQlt = !DataCenter.PetData.IsSummonPet(key);
            }
            if (isHeightQlt)
            {
                // 二次弹窗
                var tipsData = new CommonTipsPopUI.TipsData()
                {
                    ShowBtnState = 1,
                    Title = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips),
                    Content = "",//ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPartnerText59),
                    OkCall = call,
                    CancelCall = () =>
                    {
                    },
                };
                CommonPopUIController.Instance.OpenTips(tipsData);
				return true;
            }
   //         else if (index == 0)
   //         {
			//	// 直接扫荡
   //             var tipsData = new CommonRewardTipsUI.CommonRewardTipUIData();
   //             tipsData.Content = ConfigCenter.GetGlobalString("ConfPartnerText58");
   //             tipsData.RewardItemId = 0;
   //             tipsData.RewardNum = 0;
   //             tipsData.OkCallBack = call;
   //             tipsData.TipsType = CommonTipsType.SummonRefresh;
   //             CommonPopUIController.Instance.OpenSecondTips(tipsData);
   //             return true;
			//}
            call?.Invoke();
            return false;
		}

		protected override void OnAdvanceGacaOneBtn()
		{
			int count = DataCenter.PetData.GetAdGachaRemainTimes();
			if(count <= 0)
			{
				ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfPartnerText62"));
				return;
			}
            int remainAdvanceTimes = DataHub.GetAdvanceGachaRemainTimes();
            if (remainAdvanceTimes <= 0)
            {
                //GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkill20));
                return;
            }
            bool isSummon = CheckSummon(() => 
			{
                // 判断是否有免广告特权
                if (DataCenter.MonthCardData.AdCardIsBuy)
                {
                    PetController.Instance.SendReqRefreshPet(1);
                }
                else
                {
                    AdsController.Instance.ShowRewardAds("Pet_Summon_Ad", () =>
                    {
                        PetController.Instance.SendReqRefreshPet(1);
                    });
                }
            });
            //if (DataCenter.BagData.GetItemNum(_advanceGachaConsume.Id) < _advanceGachaConsume.Count)
            //{
            //	GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkill20));
            //	return;
            //}
            //PetController.Instance.SendGachaShop((int)SummonGachaId.Advance, 1);
            ////播放音效
            //ManagerCenter.SoundMgr.PlayEffect(SoundEffectConst.UIPetSummon);
        }

		protected override void OnAdvanceGacaTenBtn()
		{
			if (DataCenter.BagData.GetItemNum(freshCostId) < freshCostNum)
			{
				// GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkill20));
				return;
			}
            int remainAdvanceTimes = DataHub.GetAdvanceGachaRemainTimes();
            if (remainAdvanceTimes <= 0)
			{
                //GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkill20));
                return;
            }
            bool isSummon = CheckSummon(() => 
			{
                PetController.Instance.SendReqRefreshPet(2);
            });
            if (isSummon)
                return;
            //播放音效
            //ManagerCenter.SoundMgr.PlayEffect(SoundEffectConst.UIPetSummon);
		} 

		protected override void OnAdvanceHelpBtn()
		{
			
		}
	}
}
