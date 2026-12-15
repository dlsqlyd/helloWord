using System.Collections.Generic;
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
	public enum ShopGiftTabType
	{
		DayGift,
		WeekGift,
		DiamondGift,
        NewPlayerGift
    }
	
	public class ShopGiftObj : ShopGiftObjBase
	{
        private List<UIClickEvent> tabBtns;
		private List<Transform> scrollObjs;

		private ShopGiftTabType curTab;

		private Color color, selctColor;

        public override void Init()
		{
			base.Init();
			tabBtns = new List<UIClickEvent>();
			//tabBtns.Add(e_newPlayerGiftBtn);
			tabBtns.Add(e_dayGiftBtn);
			tabBtns.Add(e_weekGiftBtn);
			tabBtns.Add(e_diamondGiftBtn);
			
			scrollObjs = new List<Transform>();
			//scrollObjs.Add(e_newPlayerScroll.transform);
			scrollObjs.Add(e_dailyScroll.transform);
			scrollObjs.Add(e_weekScroll.transform);
			scrollObjs.Add(e_diamondScroll.transform);

			//e_newPlayerScroll.baseUI = baseUI;
			e_dailyScroll.baseUI = baseUI;
			e_weekScroll.baseUI = baseUI;
			e_diamondScroll.baseUI = baseUI;
			//InitScrollSize(e_newPlayerScroll);
			InitScrollSize(e_dailyScroll);
			InitScrollSize(e_weekScroll);
			InitScrollSize(e_diamondScroll);

            ColorUtility.TryParseHtmlString("#b5968b", out color);
            ColorUtility.TryParseHtmlString("#fff6d6", out selctColor);
        }

		private void InitScrollSize(REScrollRectBase scrollRectBase)
		{
			var scrollRect = scrollRectBase.GetComponent<ScrollRect>();
			var rectScroll = scrollRectBase.GetComponent<RectTransform>();
			var rectViewPort = scrollRect.viewport;
			rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
			rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y));
		}

		public override void Refresh()
		{
			base.Refresh();
			RefreshTxt();
		}

		public override void RefreshContent()
		{
			if (DataCenter.GiftData.NewPlayerGiftCd <= 0)
			{
				e_newPlayerGiftBtn.gameObject.SetActive(false);
				ChangeTab();
				return;
			}
			RefreshTxt();
			ChangeTab();
		}

		private void RefreshTxt()
		{
			//e_newPlayerGiftTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShop8);
			e_dayGiftTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallPackage2);
			e_weekGiftTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallPackage3);
			e_diamondGiftTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallPackage4);
            //GameUtils.SetLanImage(baseUI, e_giftNameImg, "shop_img_beginner");
            GameUtils.SetLanImage(baseUI, e_dailyLanguageTitleImg, "package_daily");
            GameUtils.SetLanImage(baseUI, e_weekLanguageTitleImg, "package_weekly");
            GameUtils.SetLanImage(baseUI, e_diamondLanguageTitleImg, "package_diamond");
        }

		private void RefreshColor()
		{
			//e_newPlayerGiftTxt.color = color;
			e_dayGiftTxt.color = color;
			e_weekGiftTxt.color = color;
			e_diamondGiftTxt.color = color;
			switch(curTab)
			{
				//case ShopGiftTabType.NewPlayerGift:
				//	e_newPlayerGiftTxt.color = selctColor;
    //                break;
				case ShopGiftTabType.DayGift:
					e_dayGiftTxt.color = selctColor;
                    break;
				case ShopGiftTabType.WeekGift:
					e_weekGiftTxt.color = selctColor;
                    break;
				case ShopGiftTabType.DiamondGift:
					e_diamondGiftTxt.color = selctColor;
                    break;
			}
		}
		
		private void ChangeTab()
		{
			RefreshTabs();
			RefreshGiftsList();
			RefreshGiftTime();
			RefreshColor();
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
		
		private void RefreshGiftsList()
		{
			//e_newPlayerScroll.gameObject.SetActive(curTab == TabType.NewPlayerGift);
			e_dailyNodeGo.SetActive(curTab == ShopGiftTabType.DayGift);
			e_weekNodeGo.SetActive(curTab == ShopGiftTabType.WeekGift);
			e_diamondNodeGo.SetActive(curTab == ShopGiftTabType.DiamondGift);

			RefreshRefillScroll();
		}
		
		private void RefreshRefillScroll()
		{
			switch (curTab)
			{
				//case TabType.NewPlayerGift:
				//	e_newPlayerScroll.RefillCells(DataCenter.GiftData.GetGiftsNum(PackageType.NewPlayer));
				//	break;
				case ShopGiftTabType.DayGift:
					e_dailyScroll.RefillCells(DataCenter.GiftData.GetGiftsNum(PackageType.Daily));
					break;
				case ShopGiftTabType.WeekGift:
					e_weekScroll.RefillCells(DataCenter.GiftData.GetGiftsNum(PackageType.Week));
					break;
				case ShopGiftTabType.DiamondGift:
					e_diamondScroll.RefillCells(DataCenter.GiftData.GetDiamondGiftsNum());
					break;
			}
		}
		
		private void RefreshGiftTime()
		{
			e_timeNodeRtf.gameObject.SetActive(curTab != ShopGiftTabType.DiamondGift);
			switch (curTab)
			{
				case ShopGiftTabType.NewPlayerGift:
					RefreshTimeText(DataCenter.GiftData.NewPlayerGiftCd);
					break;
				case ShopGiftTabType.DayGift:
					RefreshTimeText(DataCenter.DayTimeData.crossDayRefreshCd);
					break;
				case ShopGiftTabType.WeekGift:
					RefreshTimeText(DataCenter.DayTimeData.crossWeekRefreshCd);
					break;
			}
		}
		
		private void RefreshTimeText(float cd)
		{
			string formatTime = GameUtils.FormatTime(cd);
			string time = string.Format("<color={0}>{1}</color>", GameConst.Green1Golor, formatTime);
			e_timeTxt.text = time;
			LayoutRebuilder.ForceRebuildLayoutImmediate(e_timeNodeRtf);
		}
		
		private void RefreshScrollView()
		{
			switch (curTab)
			{
				case ShopGiftTabType.NewPlayerGift:
					e_newPlayerScroll.RefreshAll();
					break;
				case ShopGiftTabType.DayGift:
					e_dailyScroll.RefreshAll();
					break;
				case ShopGiftTabType.WeekGift:
					e_weekScroll.RefreshAll();
					break;
				case ShopGiftTabType.DiamondGift:
					e_diamondScroll.RefreshAll();
					break;
			}
		}

		public void SetTabType(int typ)
		{
            curTab = (ShopGiftTabType)typ;
            /*if (typ == 0) curTab = DataCenter.GiftData.NewPlayerGiftCd <= 0 ? TabType.DayGift : TabType.NewPlayerGift;
			else curTab = (TabType)typ;*/
        }

		protected override void OnNewPlayerScrollInit(BaseCell baseCell)
		{
			var cell = baseCell as ShopGiftCell;
			cell.SetParentUI(baseUI);
			cell.Init();
		}

		protected override void OnNewPlayerScrollRefresh(int idx, BaseCell baseCell)
		{
			var packageCfg = DataCenter.GiftData.GetGiftPackagesCfg(PackageType.NewPlayer, idx);
			if (packageCfg == null)
			{
				baseCell.gameObject.SetActive(false);
				return;
			}
			baseCell.gameObject.SetActive(true);
			var rechargeCfg = ConfigCenter.RechargeCfgColl.GetDataById(packageCfg.RechargeId);
			int times = DataCenter.GiftData.GetBuyTimes(PackageType.NewPlayer, packageCfg.Id);
			var cell = baseCell as ShopGiftCell;
			cell.Refresh(rechargeCfg, packageCfg, times);
		}

		protected override void OnDailyScrollInit(BaseCell baseCell)
		{
			var cell = baseCell as ShopGiftCell;
			cell.SetParentUI(baseUI);
			cell.Init();
		}

		protected override void OnDailyScrollRefresh(int idx, BaseCell baseCell)
		{
			var packageCfg = DataCenter.GiftData.GetGiftPackagesCfg(PackageType.Daily, idx);
			if (packageCfg == null)
			{
				baseCell.gameObject.SetActive(false);
				return;
			}
			baseCell.gameObject.SetActive(true);
			var rechargeCfg = ConfigCenter.RechargeCfgColl.GetDataById(packageCfg.RechargeId);
			int times = DataCenter.GiftData.GetBuyTimes(PackageType.Daily, packageCfg.Id);
			var cell = baseCell as ShopGiftCell;
			cell.Refresh(rechargeCfg, packageCfg, times);
		}

		protected override void OnWeekScrollInit(BaseCell baseCell)
		{
			var cell = baseCell as ShopGiftCell;
			cell.SetParentUI(baseUI);
			cell.Init();
		}

		protected override void OnWeekScrollRefresh(int idx, BaseCell baseCell)
		{
			var packageCfg = DataCenter.GiftData.GetGiftPackagesCfg(PackageType.Week, idx);
			if (packageCfg == null)
			{
				baseCell.gameObject.SetActive(false);
				return;
			}
			baseCell.gameObject.SetActive(true);
			var rechargeCfg = ConfigCenter.RechargeCfgColl.GetDataById(packageCfg.RechargeId);
			int times = DataCenter.GiftData.GetBuyTimes(PackageType.Week, packageCfg.Id);
			var cell = baseCell as ShopGiftCell;
			cell.Refresh(rechargeCfg, packageCfg, times);
		}

		protected override void OnDiamondScrollInit(BaseCell baseCell)
		{
			var cell = baseCell as ShopGiftObjDiamondCell;
			cell.SetParentUI(baseUI);
			cell.Init();
		}

		protected override void OnDiamondScrollRefresh(int idx, BaseCell baseCell)
		{
			var cfg = DataCenter.GiftData.GetRechargeCfg(idx);
			bool isFirstBuy = DataCenter.GiftData.GetIsFirstBuy(idx);

			var cell = baseCell as ShopGiftObjDiamondCell;
			cell.Refresh(cfg, isFirstBuy);
		}
		
		public override void InitEventListener()
		{
			GameEvent.PayContainer.AddListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGiftSync, HandleGiftSync);
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGiftFree, HandleGiftFree);
			DataEvent.ShopContainer.AddListener(ShopEventType.RefreshGiftPackageCd, HandleRefreshGiftPackageCd);
			DataEvent.ShopContainer.AddListener(ShopEventType.CloseGiftPackage, HandleCloseGiftPackage);
			DataEvent.TimeContainer.AddListener(TimeEventType.Tick, RefreshGiftTime);
		}

		public override void RemoveEventListener()
		{
			GameEvent.PayContainer.RemoveListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGiftSync, HandleGiftSync);
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGiftFree, HandleGiftFree);
			DataEvent.ShopContainer.RemoveListener(ShopEventType.RefreshGiftPackageCd, HandleRefreshGiftPackageCd);
			DataEvent.ShopContainer.RemoveListener(ShopEventType.CloseGiftPackage, HandleCloseGiftPackage);
			DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, RefreshGiftTime);
		}
		
		private void HandlePayReward(int id, Rewards reward)
		{
			GameUtils.ShowServerRewards(reward);
			RefreshScrollView();
		}
		
		private void HandleGiftSync(IMessage message)
		{
			var data = message as RspGiftSync;
			if (data?.Status != 0)
			{
				return;
			}
			RefreshScrollView();
		}

		private void HandleGiftFree(IMessage message)
		{
			var data = message as RspGiftFree;
			if (data?.Status != 0)
			{
				return;
			}
			RefreshScrollView();
		}
		
		private void HandleRefreshGiftPackageCd()
		{
			RefreshGiftTime();
		}

		private void HandleCloseGiftPackage()
		{
			OnDayGiftBtn();
			e_newPlayerGiftBtn.gameObject.SetActive(false);
		}

		protected override void OnNewPlayerGiftBtn()
		{
			if (curTab == ShopGiftTabType.NewPlayerGift) return;

			curTab = ShopGiftTabType.NewPlayerGift;
			ChangeTab();
		}

		protected override void OnDayGiftBtn()
		{
			if (curTab == ShopGiftTabType.DayGift) return;
			curTab = ShopGiftTabType.DayGift;
			ChangeTab();
		}

		protected override void OnWeekGiftBtn()
		{
			if (curTab == ShopGiftTabType.WeekGift) return;
			curTab = ShopGiftTabType.WeekGift;
			ChangeTab();
		}

		protected override void OnDiamondGiftBtn()
		{
			if (curTab == ShopGiftTabType.DiamondGift) return;
			curTab = ShopGiftTabType.DiamondGift;
			ChangeTab();
		}
	}
}
