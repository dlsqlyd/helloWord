using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using System.Collections.Generic;
using Slot.Config;
using Qd.Proto;
using Google.Protobuf;
using System;

namespace Slot.Game
{
	public class ActivityCastleMainUIGiftObj : ActivityCastleMainUIGiftObjBase
	{
        private ActivityCastleDataHub dataHub => DataCenter.ActivityCastleData;
        private List<PackageCfg> pkgCfgs;

        public override void Init()
        {
            base.Init();
            AdaptUI();
        }

        public override void Refresh()
        {
            RefreshTexts();
        }

        public override void RefreshContent()
        {
            var sortHelper = gameObject.GetComponent<UISortObjHelper>();
            sortHelper?.SortObjList(baseUI.BaseCanvas.sortingOrder);

            pkgCfgs = dataHub.giftPackageCfgs;
            e_giftScroll.RefillCells(pkgCfgs.Count);
        }

        private void AdaptUI()
        {
            var scrollRect = e_giftScroll.GetComponent<ScrollRect>();
            var rectScroll = e_giftScroll.GetComponent<RectTransform>();
            var rectViewPort = scrollRect.viewport;
            rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
            rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y));
      /*      e_paperBgRtf.sizeDelta = new Vector2(e_paperBgRtf.sizeDelta.x, GameUtils.GetAdaptHeight(e_paperBgRtf.sizeDelta.y));*/
        }

        protected override void OnGiftScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as ActivityCastleMainUIGiftCell;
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
            var packageCfg = pkgCfgs[idx];
            baseCell.gameObject.SetActive(true);
            var rechargeCfg = ConfigCenter.RechargeCfgColl.GetDataById(packageCfg.RechargeId);
            var cell = baseCell as ActivityCastleMainUIGiftCell;
            int buyTimes = dataHub.GetPackageBuyTimes(packageCfg.Id);
            cell.Refresh(rechargeCfg, packageCfg, dataHub.ActType, buyTimes);
        }

        private void RefreshTexts()
        {
            GameUtils.SetLanImage(baseUI, e_languageImg, "activity_castle", (img)=>
            {
                img.SetNativeSize();
            });
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, RefreshRemainTime);
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
            GameEvent.PayContainer.AddListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawFreePkgAct, HandleRspDrawFreePkgAct);
        }

        private void HandleCrossDay()
        {
            e_giftScroll.RefreshAll();
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, RefreshRemainTime);
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
            GameEvent.PayContainer.RemoveListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawFreePkgAct, HandleRspDrawFreePkgAct);
        }

        private void RefreshRemainTime()
        {
            string formatTime = GameUtils.FormatTime(DataCenter.DayTimeData.crossDayRefreshCd);
            string time = string.Format("<color={0}>{1}</color>", GameConst.Green1Golor, formatTime);
            // string time1 = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText12, time);
            // e_timeTxt.text = time1;
        }

        private void HandlePayReward(int id, Rewards reward)
        {
            var packageCfgList = ConfigCenter.PackageCfgColl.GetDataByRechargeId(id);
            if (DataUtils.IsNull(packageCfgList))
            {
                return;
            }

            var packageCfg = packageCfgList[0];
            if (packageCfg.Rule == (int)PackageRuleType.ActCastleGift)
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
