using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using Google.Protobuf;
using Qd.Proto;
using System.Collections.Generic;

namespace Slot.Game
{
	public class ShopGuildObj : ShopGuildObjBase
	{
        public CommonResObj resObj1;
        public CommonResObj resObj2;

        private IReadOnlyList<GuildShopCfg> cfgList;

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

        public override void OnShow()
        {
            Refresh();
            RefreshContent();
            InitEventListener();
        }

        public override void OnHide()
        {
            RemoveEventListener();
        }

        public override void Refresh()
        {
            resObj1.Refresh();
            resObj2.Refresh();
            // e_dialogTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildText2);
            RefreshTime();
        }

        public override void RefreshContent()
        {
            RefreshList();
        }

        private void RefreshList()
        {
            cfgList = ConfigCenter.GuildShopCfgColl.DataItems;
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
            var cell = baseCell as ShopGuildObjShopCell;
            cell.SetParentUI(baseUI);
            cell.Init();
        }

        protected override void OnGoodsScrollRefresh(int idx, BaseCell baseCell)
        {
            var cfg = cfgList[idx];
            int times = DataCenter.ShopData.GetGuildBuyTimes(cfg.Id);
            var cell = baseCell as ShopGuildObjShopCell;
            cell.Refresh(cfg, times, 0);
        }

        public override void InitEventListener()
        {
            resObj1.InitEventListener();
            resObj2.InitEventListener();
            /*GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildShopBuyRank, HandleGuildShopBuy);*/
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildSync, HandleShopSync);
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, RefreshTime);
        }

        public override void RemoveEventListener()
        {
            resObj1.RemoveEventListener();
            resObj2.RemoveEventListener();
           /* GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildShopBuyRank, HandleGuildShopBuy);*/
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildSync, HandleShopSync);
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, RefreshTime);
        }

        private void HandleGuildShopBuy(IMessage message)
        {
           /* var data = message as RspGuildShopBuyRank;
            if (data.Status == 0)
            {
                GameUtils.ShowServerRewards(data.Rewards);
                e_goodsScroll.RefreshAll();
            }
            else
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGuildShopBuyRank, data.Status);
            }*/
        }

        private void HandleShopSync(IMessage message)
        {
            RefreshList();
        }
    }
}
