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
	public enum ShopNormalTabType
	{
		Grocery,
		Guild,
		Arena
	}
	public class ShopNormalObj : ShopNormalObjBase
	{
		public CommonResObj resObj1;
		public CommonResObj resObj2;
		public CommonResObj resObj3;
		public CommonResObj resObj4;
		public ShopTimeObj timeObj;
		private ShopNormalTabType curTab;
		private List<UIClickEvent> tabBtns;
		private Color color, selctColor;
		
		public override void Init()
		{
			base.Init();
			resObj1.SetBaseUI(baseUI);
			resObj1.Init();
			resObj2.SetBaseUI(baseUI);
			resObj2.Init();
			resObj3.SetBaseUI(baseUI);
			resObj3.Init();
			resObj4.SetBaseUI(baseUI);
			resObj4.Init();
			e_groceryScroll.baseUI = baseUI;
			e_guildScroll.baseUI = baseUI;
			e_arenaScroll.baseUI = baseUI;
			tabBtns = new List<UIClickEvent>();
			//tabBtns.Add(e_newPlayerGiftBtn);
			tabBtns.Add(e_groceryBtn);
			tabBtns.Add(e_guildBtn);
			tabBtns.Add(e_arenaBtn);
			Adapt(e_groceryScroll);
			Adapt(e_guildScroll);
			Adapt(e_arenaScroll);

			ColorUtility.TryParseHtmlString("#b5968b", out color);
			ColorUtility.TryParseHtmlString("#fff6d6", out selctColor);


		}

		private void Adapt(REScrollRectBase rectBase)
		{
			var scrollRect = rectBase.GetComponent<ScrollRect>();
			var rectScroll = rectBase.GetComponent<RectTransform>();
			var rectViewPort = scrollRect.viewport;
			rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
			rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y));
		}
		
		private void RefreshTxt()
		{
			//e_newPlayerGiftTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShop8);
			e_groceryTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallShop1);
			e_guildTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild21);
			e_arenaTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips26);
			//GameUtils.SetLanImage(baseUI, e_giftNameImg, "shop_img_beginner");
			GameUtils.SetLanImage(baseUI, e_groceryLanguageTitleImg, "shop_rarity");
			GameUtils.SetLanImage(baseUI, e_guildLanguageTitleImg, "guild_shop");
			GameUtils.SetLanImage(baseUI, e_arenaLanguageTitleImg, "shop_arena");
		}

		public override void OnShow()
		{
			Refresh();
			RefreshContent();
			// InitEventListener();
		}

		public override void OnHide()
		{
			base.OnHide();
			// RemoveEventListener();
		}
		
		public override void Refresh()
		{
			resObj1.Refresh();
			resObj2.Refresh();
			resObj3.Refresh();
			resObj4.Refresh();
			RefreshRes();
			RefreshTime();
			RefreshTxt();

			switch (DataCenter.GuildData.HaveGuild)
			{
				//加入联盟 && 开启竞技场
				case true when GameUtils.CheckModuleIsOpen(FunctionType.Arena, false):
					e_groceryBtn.gameObject.SetActive(true);
					e_arenaBtn.gameObject.SetActive(true);
					e_guildBtn.gameObject.SetActive(true);
					e_guildNormalMiddleImg.gameObject.SetActive(true);
					e_guildNormalRightImg.gameObject.SetActive(false);
					e_guildSelectMiddleImg.gameObject.SetActive(true);
					e_guildSelectRightImg.gameObject.SetActive(false);
					break;
				//没有加入联盟 && 开启竞技场
				case false when GameUtils.CheckModuleIsOpen(FunctionType.Arena, false):
					e_groceryBtn.gameObject.SetActive(true);
					e_arenaBtn.gameObject.SetActive(true);
					e_guildBtn.gameObject.SetActive(false);
					break;
				//加入联盟 && 没有开启竞技场
				case true when !GameUtils.CheckModuleIsOpen(FunctionType.Arena, false):
					e_groceryBtn.gameObject.SetActive(true);
					e_arenaBtn.gameObject.SetActive(false);
					e_guildBtn.gameObject.SetActive(true);
					e_guildNormalMiddleImg.gameObject.SetActive(false);
					e_guildNormalRightImg.gameObject.SetActive(true);
					e_guildSelectMiddleImg.gameObject.SetActive(false);
					e_guildSelectRightImg.gameObject.SetActive(true);
					break;
				case false when !GameUtils.CheckModuleIsOpen(FunctionType.Arena, false):
					e_arenaBtn.gameObject.SetActive(false);
					e_guildBtn.gameObject.SetActive(false);
					e_groceryBtn.gameObject.SetActive(false);
					break;
			}
		}

		public override void RefreshContent()
		{
			RefreshTxt();
			ChangeTab();
		}
		private void RefreshList()
		{
			//e_newPlayerScroll.gameObject.SetActive(curTab == TabType.NewPlayerGift);
			e_groceryNodeGo.SetActive(curTab == ShopNormalTabType.Grocery);
			e_guildNodeGo.SetActive(curTab == ShopNormalTabType.Guild);
			e_arenaNodeGo.SetActive(curTab == ShopNormalTabType.Arena);

			RefreshRefillScroll();
		}
		
		private void RefreshRefillScroll()
		{
			switch (curTab)
			{
				case ShopNormalTabType.Grocery:
					e_groceryScroll.RefillCells(DataCenter.ShopData.GetGoodsCount(ShopType.Grocery));
					break;
				case ShopNormalTabType.Guild:
					e_guildScroll.RefillCells(DataCenter.ShopData.GetGoodsCount(ShopType.Guild));
					break;
				case ShopNormalTabType.Arena:
					e_arenaScroll.RefillCells(DataCenter.ShopData.GetGoodsCount(ShopType.Arena));
					break;
			}
		}
		
		private void RefreshTime()
		{
			string formatTime = string.Empty;
			if (curTab == ShopNormalTabType.Guild)
			{
				formatTime = GameUtils.FormatTime(DataCenter.DayTimeData.crossWeekRefreshCd);
			}
			else if(curTab == ShopNormalTabType.Grocery)
			{
				formatTime = GameUtils.FormatTime(DataCenter.DayTimeData.crossDayRefreshCd);
			}
			else if (curTab == ShopNormalTabType.Arena)
			{
				formatTime = GameUtils.FormatTime(DataCenter.DayTimeData.crossWeekRefreshCd);
			}
			string time = string.Format("<color={0}>{1}</color>", GameConst.Green1Golor, formatTime);
			timeObj.e_timeTxt.text = time;
		}

		private void RefreshRes()
		{
			if (curTab == ShopNormalTabType.Guild)
			{
				resObj1.gameObject.SetActive(false);
				resObj2.gameObject.SetActive(false);
				resObj3.gameObject.SetActive(true);
				resObj4.gameObject.SetActive(false);
			}
			else if(curTab == ShopNormalTabType.Grocery)
			{
				resObj1.gameObject.SetActive(true);
				resObj2.gameObject.SetActive(true);
				resObj3.gameObject.SetActive(false);
				resObj4.gameObject.SetActive(false);
			}
			else if (curTab == ShopNormalTabType.Arena)
			{
				resObj1.gameObject.SetActive(false);
				resObj2.gameObject.SetActive(false);
				resObj3.gameObject.SetActive(false);
				resObj4.gameObject.SetActive(true);
			}
		}
		
		public void SetTabType(int typ)
		{
			curTab = (ShopNormalTabType)typ;
			/*if (typ == 0) curTab = DataCenter.GiftData.NewPlayerGiftCd <= 0 ? TabType.DayGift : TabType.NewPlayerGift;
			else curTab = (TabType)typ;*/
		}
		private void RefreshTabs()
		{
			for (int i = 0; i < tabBtns.Count; i++)
			{
				var tab = tabBtns[i];
				Transform obj = tab.transform.Find("select");
				if (obj)
					obj.gameObject.SetActive((int)curTab == i);
				obj = tab.transform.Find("normal");
				if (obj)
					obj.gameObject.SetActive((int)curTab != i);
				//obj = tab.transform.Find("icon");
				//if (obj)
				//	obj.localPosition = new Vector3(0, (int)curTab != i ? -8.5f : 0f, 0);
			}
		}
		
		private void ChangeTab()
		{
			RefreshTabs();
			RefreshList();
			// RefreshGiftTime();
			RefreshColor();
			RefreshTime();
			RefreshRes();
		}
		private void RefreshColor()
		{
			e_groceryTxt.color = color;
			e_guildTxt.color = color;
			e_arenaTxt.color = color;
			switch(curTab)
			{
				case ShopNormalTabType.Grocery:
					e_groceryTxt.color = selctColor;
					break;
				case ShopNormalTabType.Guild:
					e_guildTxt.color = selctColor;
					break;
				case ShopNormalTabType.Arena:
					e_arenaTxt.color = selctColor;
					break;
			}
		}

		protected override void OnGroceryBtn()
		{
			if (curTab == ShopNormalTabType.Grocery) return;
			curTab = ShopNormalTabType.Grocery;
			ChangeTab();
		}

		protected override void OnGuildBtn()
		{
			if (curTab == ShopNormalTabType.Guild) return;
			curTab = ShopNormalTabType.Guild;
			ChangeTab();
		}

		protected override void OnArenaBtn()
		{
			if (curTab == ShopNormalTabType.Arena) return;
			curTab = ShopNormalTabType.Arena;
			ChangeTab();
		}

		protected override void OnGroceryScrollInit(BaseCell baseCell)
		{
			var cell = baseCell as ShopNormalGroceryCell;
			cell.SetParentUI(baseUI);
			cell.Init();
		}

		protected override void OnGroceryScrollRefresh(int idx, BaseCell baseCell)
		{
			var cfg = DataCenter.ShopData.GetShopGoods(ShopType.Grocery, idx, out var goodsIndex);
			int times = DataCenter.ShopData.GetBuyTimes(ShopType.Grocery, cfg.Id);
			var cell = baseCell as ShopNormalGroceryCell;
			cell.Refresh(cfg, times, goodsIndex, ShopType.Grocery);
		}

		protected override void OnGuildScrollInit(BaseCell baseCell)
		{
			var cell = baseCell as ShopNormalGroceryCell;
			cell.SetParentUI(baseUI);
			cell.Init();
		}

		protected override void OnGuildScrollRefresh(int idx, BaseCell baseCell)
		{
			var cfg = DataCenter.ShopData.GetShopGoods(ShopType.Guild, idx, out var goodsIndex);
			int times = DataCenter.ShopData.GetBuyTimes(ShopType.Guild, cfg.Id);
			var cell = baseCell as ShopNormalGroceryCell;
			cell.Refresh(cfg, times, goodsIndex, ShopType.Guild);
		}

		protected override void OnArenaScrollInit(BaseCell baseCell)
		{
			var cell = baseCell as ShopNormalGroceryCell;
			cell.SetParentUI(baseUI);
			cell.Init();
		}

		protected override void OnArenaScrollRefresh(int idx, BaseCell baseCell)
		{
			var cfg = DataCenter.ShopData.GetShopGoods(ShopType.Arena, idx, out var goodsIndex);
			int times = DataCenter.ShopData.GetBuyTimes(ShopType.Arena, cfg.Id);
			var cell = baseCell as ShopNormalGroceryCell;
			cell.Refresh(cfg, times, goodsIndex, ShopType.Arena);
		}

		public override void InitEventListener()
		{
			resObj1.InitEventListener();
			resObj2.InitEventListener();
			resObj3.InitEventListener();
			resObj4.InitEventListener();
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspShopBuy, HandleShopBuy);
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspShopSync, HandleShopSync);
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildShopBuy, HandleGuildShopSync);
			DataEvent.TimeContainer.AddListener(TimeEventType.Tick, RefreshTime);
			DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
		}

		public override void RemoveEventListener()
		{
			resObj1.RemoveEventListener();
			resObj2.RemoveEventListener();
			resObj3.RemoveEventListener();
			resObj4.RemoveEventListener();
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspShopBuy, HandleShopBuy);
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspShopSync, HandleShopSync);
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildShopBuy, HandleGuildShopSync);
			DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, RefreshTime);
			DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
		}

		private void HandleCrossDay()
		{
			RefreshContent();
			// Refresh();
		}

		private void HandleShopBuy(IMessage message)
		{
			var data = message as RspShopBuy;
			if (data.Status == 0)
			{
				// GameUtils.ShowServerRewards(data.Rewards);
				switch (data.ShopType)
				{
					case 1:
						e_groceryScroll.RefreshAll();			
						break;
					case 2:
						e_guildScroll.RefreshAll();
						break;
					case 3:
						e_arenaScroll.RefreshAll();
						break;
				}
			} 
		}

		private void HandleGuildShopSync(IMessage message)
		{
			var data = message as RspGuildShopBuy;
			if (data.Status == 0)
			{
				// GameUtils.ShowServerRewards(data.Rewards);
				e_guildScroll.RefreshAll();
			} 
		}

		private void HandleShopSync(IMessage message)
		{
			RefreshContent();
		}
	}
}
