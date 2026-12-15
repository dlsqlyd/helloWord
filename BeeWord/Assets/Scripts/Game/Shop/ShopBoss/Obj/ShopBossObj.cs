using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{
	public class ShopBossObj : ShopBossObjBase
	{
		private List<int> _goodsList;
		
		public override void Init()
		{
			base.Init();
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
			// e_dialogTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips1);
			RefreshTime();
		}

		public override void RefreshContent()
		{
			var goodsCount = DataCenter.ShopData.GetGoodsCount(ShopType.Grocery);
			e_goodsScroll.RefillCells(goodsCount, 0);
			e_goodsScroll.gameObject.SetActive(true);
		}
		
		private void RefreshTime()
		{
			string formatTime = GameUtils.FormatTime(DataCenter.DayTimeData.crossDayRefreshCd);
			string time = string.Format("<color={0}>{1}</color>", GameConst.Green1Golor, formatTime);
			e_timeTxt.text = time;
		}

		protected override void OnGoodsScrollInit(BaseCell baseCell)
		{
			var cell = baseCell as ShopNormalGroceryCell;
			cell.SetParentUI(baseUI);
			cell.Init();
		}

		protected override void OnGoodsScrollRefresh(int idx, BaseCell baseCell)
		{
			// var cfg = DataCenter.ShopData.GetShopGoods(ShopType.Boss, idx, out var goodsIndex);
			// int times = DataCenter.ShopData.GetBuyTimes(ShopType.Boss, cfg.Id);
			// var cell = baseCell as ShopNormalGroceryCell;
			// cell.Refresh(cfg, times, goodsIndex, ShopType.Boss);
		}

		public override void InitEventListener()
		{
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspShopBuy, HandleShopBuy);
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspShopSync, HandleShopSync);
			DataEvent.TimeContainer.AddListener(TimeEventType.Tick, RefreshTime);
		}

		public override void RemoveEventListener()
		{
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspShopBuy, HandleShopBuy);
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspShopSync, HandleShopSync);
			DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, RefreshTime);
		}

		private void HandleShopBuy(IMessage message)
		{
			var data = message as RspShopBuy;
			if (data.Status == 0)
			{
				GameUtils.ShowServerRewards(data.Rewards);
				e_goodsScroll.RefreshAll();
			}
			else
			{
				GameUtils.ShowServerCode(RspGameMsg.RspShopBuy, data.Status);
			}
		}

		private void HandleShopSync(IMessage message)
		{
			RefreshContent();
		}
	}
}
