using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using Google.Protobuf;
using Qd.Proto;
using SP.Base;
using System.Collections.Generic;

namespace Slot.Game
{
	public class FossilMainUISummonObj : FossilMainUISummonObjBase
	{
        public CommonRes1Obj SummonOneResObj;
        public CommonRes1Obj SummonTenResObj;
        public Animator SummonAnim;
        private FossilDataHub dataHub => DataCenter.FossilData;

        private List<int> summonCfgIds;
        private SummonType summonType;
        private bool isSummoning;

        private int dailyFreeNum;
        private int maxFreeNum;

        public override void Init()
        {
            base.Init();
            SummonOneResObj.SetBaseUI(baseUI);
            SummonTenResObj.SetBaseUI(baseUI);
            SummonOneResObj.Init();
            SummonTenResObj.Init();
            summonCfgIds = new List<int>();
        }

        public override void RefreshContent()
        {
            SummonOneResObj.SetData(ItemConst.FossilSummonID, 1, baseUI);
            SummonTenResObj.SetData(ItemConst.FossilSummonID, 10, baseUI);
            RefreshInfo();
            isSummoning = false;

            GameUtils.SetLanImage(baseUI, e_languageImg, "fossil_title");
        }

        private void RefreshInfo()
        {
            int remainTime = dataHub.GetRemainAdTime();
            int limitNum = dataHub.SummonFreeAdLimitTimes;
            // e_adNumTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossil18, remainTime, limitNum);
            // e_summon1Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossil19);
            // e_summon10Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossil20);
            int dailyRemainTime = dataHub.GetDailyRemainTime();
            // e_resultSummonTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossil21, dailyRemainTime, dataHub.SummonLimitTimes);
            int remainSuperTime = dataHub.SummonGuaranteedTimes - dataHub.GachaFloors;
            if (remainSuperTime < 0) remainSuperTime = 0;
            // e_descTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossil17, remainSuperTime);
            GameUtils.SetLanImage(this.baseUI, e_languageImg, "fossil_title");

            //每日免费抽取最大次数
            maxFreeNum = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.fossil_summon_free_times).Value;
            dailyFreeNum = dataHub.GetDailyFreeGachaTimes();
            if (maxFreeNum - dailyFreeNum > 0)
            {
                SummonOneResObj.gameObject.SetActive(false);
                e_freeNumTxt.gameObject.SetActive(true);
                e_freeNumTxt.text = ConfigCenter.GetGlobalString("ConfFossil18", maxFreeNum - dailyFreeNum, maxFreeNum);
            }
            else
            {
                SummonOneResObj.gameObject.SetActive(true);
                e_freeNumTxt.gameObject.SetActive(false);
            }
        }

        private void PlayAnim()
        {
            SummonAnim.Rebind();
            if (SummonAnim != null)
            {
                SummonAnim.Play("normalBg");
            }

            RETime.Instance.CreateSchedule(() =>
            {
                OnPlayAnimEnd();
            }, 1.1f);
        }

        private void OnPlayAnimEnd()
        {
            RefreshInfo();
            FossilController.Instance.OpenSummonResultUI((int)summonType, summonCfgIds);
            isSummoning = false;
        }

        protected override void OnAdBtn()
        {
            if (isSummoning) return;

            int remainTime = dataHub.GetRemainAdTime();
            if (remainTime <= 0)
            {
                return;
            }

            summonType = SummonType.SummonAd;
            isSummoning = true;
            // 判断是否有免广告特权
            if (DataCenter.MonthCardData.AdCardIsBuy)
            {
                FossilController.Instance.SendReqFossilGaCha((int)SummonType.SummonAd); 
            }
            else
            {
                AdsController.Instance.ShowRewardAds("ads_fossion_summon_time", () =>
                {
                    FossilController.Instance.SendReqFossilGaCha((int)SummonType.SummonAd);
                });
            }
        }

        protected override void OnSummon1Btn()
        {
            if (isSummoning) return;

            //有免费次数
            if (maxFreeNum - dailyFreeNum > 0)
            {
                FossilController.Instance.SendReqFossilGaCha((int)SummonType.SummonFree);
                return;
            }

            long ownNum = DataCenter.BagData.GetItemNum(ItemConst.FossilSummonID);
            if (ownNum < 1)
            {
                GameUtils.ShowToast(ConfigCenter .GetGlobalString(GlobalLanguageId.ConfCommon3));
                return;
            }
            summonType = SummonType.SummonOne;
            isSummoning = true;
            FossilController.Instance.SendReqFossilGaCha((int)SummonType.SummonOne);
        }

        protected override void OnSummon10Btn()
        {
            if (isSummoning) return;

            long ownNum = DataCenter.BagData.GetItemNum(ItemConst.FossilSummonID);
            if (ownNum < 10)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon3));
                return;
            }
            summonType = SummonType.SummonTen;
            isSummoning = true;
            FossilController.Instance.SendReqFossilGaCha((int)SummonType.SummonTen);
        }


        protected override void OnHelpBtn()
        {
        }

        public override void InitEventListener()
        {
            SummonOneResObj.InitEventListener();
            SummonTenResObj.InitEventListener();
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossyDay);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFossilGaCha, HandleRspFossilGaCha);
        }

        public override void RemoveEventListener()
        {
            SummonOneResObj.RemoveEventListener();
            SummonTenResObj.RemoveEventListener();
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossyDay);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFossilGaCha, HandleRspFossilGaCha);
        }

        private void HandleCrossyDay()
        {
            RefreshInfo();
        }

        private void HandleRspFossilGaCha(IMessage message)
        {
            var data = message as RspFossilGaCha;
            if (data.Status != 0) return;

            var resultUI = ManagerCenter.UiMgr.GetUI(FossilController.FossilSummonResultUIPath);
            if (resultUI != null)
            {
                RefreshInfo();
                isSummoning = false;
                return;
            }

            summonCfgIds.Clear();
            summonCfgIds.AddRange(data.Ids);
            PlayAnim();
        }

    }
}
