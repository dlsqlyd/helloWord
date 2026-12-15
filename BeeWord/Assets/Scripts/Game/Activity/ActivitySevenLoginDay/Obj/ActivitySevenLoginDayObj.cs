using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
    public class ActivitySevenLoginDayObj : ActivitySevenLoginDayObjBase
    {
        private int day;
        public UIPreRewardsObj UIPreRewardsObj;

        public override void Init()
        {
            base.Init();
            UIPreRewardsObj.baseUI = baseUI;
            UIPreRewardsObj.Init();
        }

        public override void InitEventListener()
        {
            base.InitEventListener();
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, RefreshTime);
            DataEvent.ActivityTaskContainer.AddListener<int>(ActivityEventType.DrawLoginGift, HandleDrawLoginGift);
        }

        public override void RemoveEventListener()
        {
            base.RemoveEventListener();
            DataEvent.ActivityTaskContainer.RemoveListener<int>(ActivityEventType.DrawLoginGift, HandleDrawLoginGift);
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, RefreshTime);
        }

        protected override void OnGetBtn()
        {
            ReqDrawLoginGift req = new ReqDrawLoginGift();
            req.GiftId = day;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqDrawLoginGift, req);
        }
        
        public void Refresh(int day)
        {
            this.day = day;
            e_dayTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips30, day));
            e_signTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSignDone1);
            var isGetReward = DataCenter.SevenLoginDataHub.IsGetReward(day);
            e_maskImg.gameObject.SetActive(isGetReward);
            if (day <= DataCenter.SevenLoginDataHub.DayNow && !isGetReward)
            {
                UIPreRewardsObj.SetShowCellEffect(true);
                e_getBtn.gameObject.SetActive(true);
                e_timeTxt.gameObject.SetActive(false);
            }
            else if (day <= DataCenter.SevenLoginDataHub.DayNow && isGetReward)
            {
                UIPreRewardsObj.SetShowCellEffect(false);
                e_getBtn.gameObject.SetActive(false);
                e_timeTxt.gameObject.SetActive(false);
            }
            else if (day > DataCenter.SevenLoginDataHub.DayNow)
            {
                UIPreRewardsObj.SetShowCellEffect(false);
                e_getBtn.gameObject.SetActive(false);
                if (day == DataCenter.SevenLoginDataHub.DayNow + 1)
                {
                    e_timeTxt.gameObject.SetActive(true);
                    RefreshTime();
                }
                else
                {
                    e_timeTxt.gameObject.SetActive(false);
                }
            }

            UIPreRewardsObj.RefreshRewards(ConfigCenter.ActNoviceLoginCfgColl.GetDataById(day).Reward, center: true,
                select: isGetReward);
        }

        private void RefreshTime()
        {
            if (e_timeTxt.gameObject.activeSelf)
            {
                var formatTime = GameUtils.FormatTime(DataCenter.DayTimeData.crossDayRefreshCd);
                e_timeTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActNoviceLogin4),
                    formatTime);
            }
        }

        private void HandleDrawLoginGift(int giftId)
        {
            if (day != giftId)
            {
                return;
            }
            e_maskImg.gameObject.SetActive(true);
            e_getBtn.gameObject.SetActive(false);
            UIPreRewardsObj.SetShowCellEffect(false);
            UIPreRewardsObj.RefreshRewards(ConfigCenter.ActNoviceLoginCfgColl.GetDataById(day).Reward, center: true,
                select: true);
        }
    }
}