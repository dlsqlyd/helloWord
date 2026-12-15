using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
	public class ActivityTurkeyGiftObj : ActivityTurkeyGiftObjBase
	{
        private ActivityTurkeyDataHub dataHub => DataCenter.ActivityTurkeyData;
        private List<PackageCfg> pkgCfgs;

        public override void Init()
        {
            base.Init();
            e_giftScroll.baseUI = baseUI;
            AdaptUI();
        }


        public override void Refresh()
        {
            base.Refresh();
        }

        public override void RefreshContent()
        {
            var sortHelper = gameObject.GetComponent<UISortObjHelper>();
            sortHelper?.SortObjList(baseUI.BaseCanvas.sortingOrder);
            GameUtils.SetLanImage(baseUI, e_titleImg, "turkey_gift");

            pkgCfgs = dataHub.giftPackageCfgs;
            e_giftScroll.RefillCells(pkgCfgs.Count);

            RefreshTime();

            var rectTran = e_timeTxt.transform.parent as RectTransform;
            LayoutRebuilder.ForceRebuildLayoutImmediate(rectTran);
        }

        private void AdaptUI()
        {
            var scrollRect = e_giftScroll.GetComponent<ScrollRect>();
            var rectScroll = e_giftScroll.GetComponent<RectTransform>();
            var rectViewPort = scrollRect.viewport;
            rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
            rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y));
            //e_paperBgRtf.sizeDelta = new Vector2(e_paperBgRtf.sizeDelta.x, GameUtils.GetAdaptHeight(e_paperBgRtf.sizeDelta.y));
        }

        private void RefreshTime()
        {
            string formatTime = GameUtils.FormatTime(DataCenter.DayTimeData.crossDayRefreshCd);
            string time = string.Format("<color={0}>{1}</color>", GameConst.Green1Golor, formatTime);
            // e_timeTxt.text = $"{ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS135)}{time}";
        }

        protected override void OnGiftScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as ActivityTurkeyGiftObjGiftCell;
            cell.Init();
            cell.SetParentUI(baseUI);
        }

        protected override void OnGiftScrollRefresh(int idx, BaseCell baseCell)
        {
            if (idx == pkgCfgs.Count)
            {
                baseCell.gameObject.SetActive(false);
                return;
            }

            var cell = baseCell as ActivityTurkeyGiftObjGiftCell;
            var packageCfg = pkgCfgs[idx];
            baseCell.gameObject.SetActive(true);
            var rechargeCfg = ConfigCenter.RechargeCfgColl.GetDataById(packageCfg.RechargeId);
            int buyTimes = dataHub.GetPackageBuyTimes(packageCfg.Id);
            cell.Refresh(rechargeCfg, packageCfg, dataHub.ActType, buyTimes);
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
            GameEvent.PayContainer.AddListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawFreePkgAct, HandleRspDrawFreePkgAct);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
            GameEvent.PayContainer.RemoveListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawFreePkgAct, HandleRspDrawFreePkgAct);
        }

        private void HandleTimeTick()
        {
            RefreshTime();
        }

        private void HandleCrossDay()
        {
            e_giftScroll.RefreshAll();
        }

        private void HandlePayReward(int id, Rewards reward)
        {
            var packageCfgList = ConfigCenter.PackageCfgColl.GetDataByRechargeId(id);
            if (DataUtils.IsNull(packageCfgList))
            {
                return;
            }

            var packageCfg = packageCfgList[0];
            if (packageCfg.Rule == (int)PackageRuleType.ActTurkeyGift)
            {
                e_giftScroll.RefreshAll();
                GameUtils.ShowServerRewards(reward);
            }
        }

        private void HandleRspDrawFreePkgAct(IMessage message)
        {
            var data = message as RspDrawFreePkgAct;
            if (data.Status != 0 || data.ActType != (int)dataHub.ActType) return;

            e_giftScroll.RefreshAll();
        }
    }
}
