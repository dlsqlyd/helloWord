using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
	public class ActivityRebateUI : ActivityRebateUIBase
	{
        public CommonResObj ResCell;
        public CommonResObj ResCell2;
        private IReadOnlyList<NormalShopCfg> cfgList;
        private ActivityRebateDataHub dataHub => DataCenter.ActivityRebateData;

        public override void Init()
        {
            base.Init();
            AdaptUI();
            cfgList = ShopController.Instance.GetNormalShopCfgByType(NormalShopType.RebateShop);
            ResCell.SetBaseUI(this);
            ResCell2.SetBaseUI(this);
            ResCell.Init();
            ResCell2.Init();
            ResCell.e_itemAddBtn.AddClickListener(OnResClick);
            ResCell2.e_itemAddBtn.AddClickListener(OnResClick);
            ResCell.SetData(ItemConst.ActRebateScore);
            ResCell2.SetData(ItemConst.DiamondId);
        }

        private void AdaptUI()
        {
            var rankScrollRect = e_shopScroll.GetComponent<ScrollRect>();
            var rankRectScroll = e_shopScroll.GetComponent<RectTransform>();
            var rankRectViewPort = rankScrollRect.viewport;
            rankRectScroll.sizeDelta = new Vector2(rankRectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rankRectScroll.sizeDelta.y));
            rankRectViewPort.sizeDelta = new Vector2(rankRectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rankRectViewPort.sizeDelta.y));
        }

        public override void Refresh()
        {
            ActivityController.Instance.SendReqSyncActSuperRet(); // 同步一下数据
            RefreshDesc();
            ResCell.Refresh();
            ResCell2.Refresh();
            e_shopScroll.RefillCells(cfgList.Count, 0);
            RefreshSignBtn();
            RefreshTime();
            // e_signDescTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ActivitySuperRebate_tips3);
            e_signNumTxt.text = $"+{dataHub.Rebate_Sign_Score}";
            GameUtils.SetLanImage(this, e_titleImg, "rebate_title");
        }

        private void RefreshDesc()
        {
            // e_descTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ActivitySuperRebate_tips2, dataHub.ShopScore); //商店描述
        }

        private void RefreshSignBtn()
        {
            var isSign = dataHub.IsSign;
            // e_signBtnTxt.text = isSign ? ConfigCenter.GetGlobalString(GlobalLanguageId.ActivitySuperRebate_tips6) : null; //ConfigCenter.GetGlobalString(isSign ? GlobalLanguageId.ActivitySuperRebate_tips6 : GlobalLanguageId.ActivitySuperRebate_tips3);//签到
            e_signGreyGo.SetActive(isSign);
            e_signNormalGo.SetActive(!isSign);

            e_notSignNodeGo.SetActive(!isSign);
        }

        private void RefreshTime()
        {
            string formatTime = GameUtils.FormatTime(dataHub.Cd);
            string time = string.Format("<color={0}>{1}</color>", GameConst.Green1Golor, formatTime);
            e_timeTxt.text = time;
        }

        // 打开商城
        private void OnResClick()
        {
           /* SkipController.Instance.SkipByFuntionType(FunctionType.Shop, new List<string>() { "3" });*/
        }

        protected override void OnHelpBtn()
        {
        }

        protected override void OnBackBtn()
        {
            CloseUI();
        }

        protected override void OnSignBtn()
        {
            if (dataHub.IsSign) return;
            ActivityController.Instance.SendReqCheckActSuperRet();
        }

        protected override void OnShopScrollInit(BaseCell baseCell)
        {
            var shopCell = baseCell as ActivityRebateUIShopCell;
            shopCell.SetParentUI(this);
            shopCell.Init();
        }

        protected override void OnShopScrollRefresh(int idx, BaseCell baseCell)
        {
            var cfg = cfgList[idx];
            int times = DataCenter.ShopData.GetNormalBuyTimes(cfg.Id);
            var shopCell = baseCell as ActivityRebateUIShopCell;
            shopCell.Refresh(cfg, times);
        }

        public override void InitEventListener()
        {
            ResCell.InitEventListener();
            ResCell2.InitEventListener();
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBuyNormalShop, HandleBuyNormalShop);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncNormalShop, HandleSyncNormalShop);

            DataEvent.AllActivityContainer.AddListener<int>(AllActivityEventType.ActivityEnd, HandleActivityEnd);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncActSuperRet, HandleRspSyncActSuperRet);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspCheckActSuperRet, HandleRspCheckActSuperRet);
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, RefreshTime);
        }

        public override void RemoveEventListener()
        {
            ResCell.RemoveEventListener();
            ResCell2.RemoveEventListener();
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBuyNormalShop, HandleBuyNormalShop);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncNormalShop, HandleSyncNormalShop);

            DataEvent.AllActivityContainer.RemoveListener<int>(AllActivityEventType.ActivityEnd, HandleActivityEnd);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncActSuperRet, HandleRspSyncActSuperRet);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspCheckActSuperRet, HandleRspCheckActSuperRet);
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, RefreshTime);
        }

        private void HandleBuyNormalShop(IMessage message)
        {
            var data = message as RspBuyNormalShop;
            if (data.Status == 0)
            {
                GameUtils.ShowServerRewards(data.Rewards);
                e_shopScroll.RefreshAll();
            }
            else
            {
                GameUtils.ShowServerCode(RspGameMsg.RspBuyNormalShop, data.Status);
            }
        }

        private void HandleSyncNormalShop(IMessage message)
        {
            var data = message as RspSyncNormalShop;
            if (data.Status != 0) return;
            e_shopScroll.RefreshAll();
        }

        private void HandleActivityEnd(int actId)
        {
            if (actId == DataCenter.ActivityRebateData.ActId && !ManagerCenter.UiMgr.messageBoxUI.canvas.enabled)
            {
                GameUtils.ShowActivityEndTipUI(() =>
                {
                    CloseUI();
                });
            }
        }

        private void HandleRspCheckActSuperRet(IMessage message)
        {
            var data = message as RspCheckActSuperRet;
            if (data.Status != 0) return;
            RefreshDesc();
            RefreshSignBtn();
            e_shopScroll.RefreshAll();
        }

        private void HandleRspSyncActSuperRet(IMessage message)
        {
            var data = message as RspSyncActSuperRet;
            if (data.Status != 0) return;
            RefreshDesc();
            RefreshSignBtn();
            e_shopScroll.RefreshAll();
        }
    }
}
