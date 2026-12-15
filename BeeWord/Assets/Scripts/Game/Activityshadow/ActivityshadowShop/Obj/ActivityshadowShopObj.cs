using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Spine.Unity;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto;
using System.Collections.Generic;
using SP.Base;

namespace Slot.Game
{
	public class ActivityshadowShopObj : ActivityshadowShopObjBase
	{

        private readonly string spineName = "sprite_3501";

        private ActivityShadowDataHub dataHub => DataCenter.ActivityShadowData;

        private List<PackageCfg> packageCfgs;
        
        public override void Init()
        {
            base.Init();

            packageCfgs = new List<PackageCfg>();
            var cfgList = ConfigCenter.PackageCfgColl.GetDataByRule((int)PackageRuleType.ActShadowEventGift);
            if (cfgList == null)
            {
                RELog.LogError($"PackageCfg is null，rule = {(int)PackageRuleType.ActShadowEventGift}");
                return;
            }
            for (int i = 0; i < cfgList.Count; i++)
            {
                packageCfgs.Add(cfgList[i]);
            }
            packageCfgs.Sort((a, b) => a.Id.CompareTo(b.Id));
        }

        public override void Refresh()
        {
            RefreshTime();
            RefreshTexts();
            //RefreshSpine();
            e_giftScroll.baseUI = baseUI;
            e_giftScroll.RefillCells(packageCfgs.Count);
        }

        protected override void OnGiftScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as ActivityshadowShopObjGiftScrollCell;
            cell.SetParentUI(baseUI);
            cell.Init();
        }

        protected override void OnGiftScrollRefresh(int idx, BaseCell baseCell)
        {
            if (idx == packageCfgs.Count)
            {
                baseCell.gameObject.SetActive(false);
                return;
            }
            var packageCfg = packageCfgs[idx];
            baseCell.gameObject.SetActive(true);
            dataHub.EventGiftDic.TryGetValue(packageCfg.Id, out int buyTimes);
            var cell = baseCell as ActivityshadowShopObjGiftScrollCell;
            var rechargeCfg = ConfigCenter.RechargeCfgColl.GetDataById(packageCfg.RechargeId);
            cell.Refresh(rechargeCfg, packageCfg, ActivityType.Shadow, buyTimes);
        }

        private void RefreshTexts()
        {
            // e_descTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips25);
            GameUtils.SetLanImage(baseUI, e_titleImg, "shadow_title1");
        }

        private void RefreshSpine()
        {
           
        }

        private void RefreshTime()
        {
            int time = dataHub.EventGiftCd;
            if (time < 0) time = 0;

            string formatTime = GameUtils.FormatTime(time);
            e_timeTxt.text = string.Format("<color={0}>{1}</color>", GameConst.Green1Golor, formatTime);
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, RefreshTime);
            GameEvent.PayContainer.AddListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawFreePkgAct, HandleRspDrawFreePkgAct);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncShadow, HandleSyncShadow);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, RefreshTime);
            GameEvent.PayContainer.RemoveListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawFreePkgAct, HandleRspDrawFreePkgAct);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncShadow, HandleSyncShadow);
        }

        private void HandlePayReward(int id, Rewards reward)
        {
            e_giftScroll.RefreshAll();
        }

        private void HandleRspDrawFreePkgAct(IMessage message)
        {
            var data = message as RspDrawFreePkgAct;
            if (data.Status != 0 || data.ActType != (int)dataHub.ActType) return;

            e_giftScroll.RefreshAll();
        }

        private void HandleSyncShadow(IMessage message)
        {
            var data = message as RspSyncShadow;
            if (data.Status != 0 || !dataHub.Open)
            {
                return;
            }
            e_giftScroll.RefreshAll();
        }

    }
}
