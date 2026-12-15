using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto;
using Slot.Data;

namespace Slot.Game
{
    public class ActivityTurkeyShopObj : ActivityTurkeyShopObjBase
    {
        public CommonResObj resObj1;
        public CommonResObj resObj2;

        private IReadOnlyList<NormalShopCfg> cfgList;

        public override void Init()
        {
            base.Init();
            resObj1.SetBaseUI(baseUI);
            resObj1.Init();
            resObj2.SetBaseUI(baseUI);
            resObj2.Init();
            e_goodsScroll.baseUI = baseUI;
            var scrollRect = e_goodsScroll.GetComponent<ScrollRect>();
            var rectScroll = e_goodsScroll.GetComponent<RectTransform>();
            var rectViewPort = scrollRect.viewport;
            rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
            rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y));
        }

        public override void RefreshContent()
        {
            resObj1.Refresh();
            resObj2.Refresh();
            // e_dialogTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips1);
            RefreshTime();

            RefreshList();
        }

        private void RefreshList()
        {
            cfgList = ShopController.Instance.GetNormalShopCfgByType(NormalShopType.TurkeyShop);
            e_goodsScroll.RefillCells(cfgList.Count, 0);
            e_goodsScroll.gameObject.SetActive(true);
        }


        private void RefreshTime()
        {
            string formatTime = GameUtils.FormatTime(DataCenter.DayTimeData.crossWeekRefreshCd);
            string time = string.Format("<color={0}>{1}</color>", GameConst.Green1Golor, formatTime);
            e_timeTxt.text = time;
        }

        protected override void OnGoodsScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as ActivityTurkeyShopObjShopCell;
            cell.SetParentUI(baseUI);
            cell.Init();
        }

        protected override void OnGoodsScrollRefresh(int idx, BaseCell baseCell)
        {
            var cfg = cfgList[idx];
            int times = DataCenter.ShopData.GetNormalBuyTimes(cfg.Id);
            var cell = baseCell as ActivityTurkeyShopObjShopCell;
            cell.Refresh(cfg, times);
        }

        public override void InitEventListener()
        {
            resObj1.InitEventListener();
            resObj2.InitEventListener();
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBuyNormalShop, HandleBuyNormalShop);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncNormalShop, HandleSyncNormalShop);
        }

        public override void RemoveEventListener()
        {
            resObj1.RemoveEventListener();
            resObj2.RemoveEventListener();
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBuyNormalShop, HandleBuyNormalShop);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncNormalShop, HandleSyncNormalShop);
        }

        private void HandleBuyNormalShop(IMessage message)
        {
            var data = message as RspBuyNormalShop;
            if (data.Status == 0)
            {
                e_goodsScroll.RefreshAll();
            }
        }

        private void HandleSyncNormalShop(IMessage message)
        {
            var data = message as RspSyncNormalShop;
            if (data.Status != 0) return;

            RefreshList();
        }
    }
}
