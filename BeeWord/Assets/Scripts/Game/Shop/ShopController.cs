using System;
using System.Collections.Generic;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Base;
using SP.Framework;
using UnityEngine;
using UnityEngine.Scripting;

namespace Slot.Game
{
    public class ShopController : BaseController<ShopController>
    {
        [Preserve]
        public ShopController() { }
        public const string ShopWatchAdUIPath = "prefabs/ui/shop/shop_watchAd_ui.prefab";
        public const string ShopBuyMonthCardUIPath = "prefabs/ui/shop/shop_buyCard_ui.prefab";
        public const string ShopPurchaseTipsUI = "prefabs/ui/shop/shop_purchase_tips_ui.prefab";
        //public const string ShopMainUIPath = "prefabs/ui/shop/shop_main_ui.prefab";
        public const string ShopBuyMultiUIPath = "prefabs/ui/shop/shop_buy_multi_ui.prefab";
        public const string MainReviewUIPath = "prefabs/ui/shop/shop_review_ui.prefab";


//        public void OpenShopMainUI(BottomPageTag pageTag = BottomPageTag.ShopGift, int subTab = 0)
//        {
//#if (UNITY_WEBGL && WECHAT_MINI)
//            ManagerCenter.UiMgr.OpenUI<ShopMainUI>(ShopMainUIPath, pageTag, subTab);
//#else
//            if (PayController.Instance.IsIOSExamine)
//                ManagerCenter.UiMgr.OpenUI<UIReviewShopUI>(MainReviewUIPath);
//            else
//                ManagerCenter.UiMgr.OpenUI<ShopMainUI>(ShopMainUIPath, pageTag, subTab);
//#endif
//        }

        public void OpenShopBuyMultiUI(object shopCfg, int goodsIndex, int buyTimes)
        {
            ManagerCenter.UiMgr.OpenUI<ShopBuyMultiUI>(ShopBuyMultiUIPath, shopCfg, goodsIndex, buyTimes);
        }
        
        /// <summary>
        /// 打开观看广告确认窗口
        /// </summary>
        /// <param name="watchedTimes">已经刷新的次数</param>
        /// <param name="maxWatchTimes">总共可以刷新的次数</param>
        /// <param name="callBack">确认回调</param>
        public void OpenWatchAdUI(int watchedTimes, int maxWatchTimes, Action callBack)
        {
            // ManagerCenter.UiMgr.OpenUI<ShopWatchAdUI>(ShopWatchAdUIPath, watchedTimes, maxWatchTimes, callBack);
        }

        /// <summary>
        /// 关闭观看广告确认窗口
        /// </summary>
        public void CloseWatchAdUI()
        {
            ManagerCenter.UiMgr.CloseUI(ShopWatchAdUIPath);
        } 
        
        /// <summary>
        /// 关闭购买月卡窗口
        /// </summary>
        public void CloseBuyMonthCardUI()
        {
            ManagerCenter.UiMgr.CloseUI(ShopBuyMonthCardUIPath);
        }

        /// <summary>
        /// 打开购买二次弹窗
        /// </summary>
        /// <param name="currencyId">货币id</param>
        /// <param name="price">价格</param>
        /// <param name="reward">物品</param>
        /// <param name="callback">确认回调</param>
        public void OpenPurchaseTipsUI(int currencyId, int price, Reward reward, Action callback)
        {
            // ManagerCenter.UiMgr.OpenUI<ShopPurchaseTipsUI>(ShopPurchaseTipsUI, currencyId, price, reward, callback);
        }

        /// <summary>
        /// 关闭购买二次弹窗
        /// </summary>
        public void ClosePurchaseTipsUI()
        {
            ManagerCenter.UiMgr.CloseUI(ShopPurchaseTipsUI);
        }

        /// <summary>
        /// 同步礼包数据
        /// </summary>
        /// <param name="giftSyncType"></param>
        public void SendGiftSync(int giftSyncType)
        {
            var data = new ReqGiftSync();
            data.GiftType = giftSyncType;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGiftSync, data);
        }

        /// <summary>
        /// 同步登录奖励
        /// </summary>
        //public void SendActLoginSync()
        //{
        //    var data = new ReqActLoginSync();
        //    ManagerCenter.NetMgr.Send(ReqGameMsg.ReqActLoginSync, data);
        //}

        /// <summary>
        /// 同步月卡数据
        /// </summary>
        /// <param name="monthCardType"></param>
        public void SendMonthCardSync(int monthCardType)
        {
            var data = new ReqMonthCardSync();
            data.CardTyp = monthCardType;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqMonthCardSync, data);
        }

        /// <summary>
        /// 月卡领奖
        /// </summary>
        /// <param name="cardType">月卡类型：1-普通卡 2-高级卡 3-可叠加月卡</param>
        public void SendMonthCardDraw(int cardType)
        {
            var data = new ReqMonthCardDraw();
            data.CardTyp = cardType;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqMonthCardDraw, data);
        }

        /// <summary>
        /// 商店购买
        /// </summary>
        /// <param name="shopId"></param>
        public void SendShopBuy(int shopType, int shopId, int buyCount = 1)
        {
            ReqShopBuy req = new ReqShopBuy();
            req.ShopType = (int)shopType;
            req.ShopId = shopId;
            req.Count = buyCount;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqShopBuy, req);
        }

        /// <summary>
        /// 商店同步数据
        /// </summary>
        /// <param name="type"></param>
        public void SendShopSync(ShopType type)
        {
            ReqShopSync req = new ReqShopSync();
            req.ShopType = (int)type;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqShopSync, req);
        }

        /// <summary>
        /// 领取免费礼包
        /// </summary>
        /// <param name="packageType"></param>
        /// <param name="pkgId"></param>
        public void SendGiftFree(int packageType, int pkgId)
        {
            var giftSyncType = DataCenter.GiftData.GetGiftSyncType((PackageType)packageType);
            if (giftSyncType == GiftSyncType.None)
            {
                return;
            }
            var data = new ReqGiftFree()
            {
                GiftType = (int)giftSyncType,
                PkgId = pkgId,
            };
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGiftFree, data);
        }

        public void SendDrawBattlePassReward(int passType, List<int> battlePassIds)
        {
            var data = new ReqDrawBattlePassReward()
            {
                PassType = passType,
            };
            foreach (var id in battlePassIds)
            {
                data.LvIds.Add(id, 0);
            }
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqDrawBattlePassReward, data);
        }

        public void SendReqBattlePassSync(int passType)
        {
            var data = new ReqBattlePassSync()
            {
                PassType = passType,
            };
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqBattlePassSync, data);
        }

        public void SendGuildShopBuy(int goodId, int num)
        {
             var data = new ReqGuildShopBuy();
            data.GoodId = goodId;
            data.Nums = num;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGuildShopBuy, data);
        }

        public void SendNormalShopSync()
        {
            var data = new ReqSyncNormalShop();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSyncNormalShop, data);
        }

        public void SendNormalShopBuy(int goodId, int num)
        {
            var data = new ReqBuyNormalShop();
            data.GoodId = goodId;
            data.Nums = num;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqBuyNormalShop, data);
        }

        /// <summary>
        /// 获取普通商店商品列表配置
        /// </summary>
        /// <param name="normalShopType">普通商店类型</param>
        /// <returns></returns>
        public List<NormalShopCfg> GetNormalShopCfgByType(NormalShopType normalShopType)
        {
            var cfgList = new List<NormalShopCfg>();

            var type = (int)normalShopType;
            foreach (var normalShopCfg in ConfigCenter.NormalShopCfgColl.DataItems)
            {
                if (normalShopCfg.Type != type)
                {
                    continue;
                }

                cfgList.Add(normalShopCfg);
            }

            return cfgList;
        }


        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossWeek, HandleCrossWeek);
            GameEvent.PayContainer.AddListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGiftSync, HandleGiftSync);
            // GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspActDrawLogin, HandleActDrawLogin);
            // GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGiftRefresh, HandleGiftRefresh);
            // GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGiftChoice, HandleGiftChoice);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMonthCardSync, HandleMonthCardSync);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMonthCardDraw, HandleMonthCardDraw);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGiftDraw, HandleRspGiftDraw);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGiftFree, HandleRspGiftFree);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspShopBuy, HandleShopBuy);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildShopBuy, HandleGuildShopBuy);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspShopRefresh, HandleShopRefresh);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspShopSync, HandleShopSync);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBattlePassSync, HandleBattlePassSync);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawBattlePassReward, HandleDrawBattlePassReward);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBuyNormalShop, HandleBuyNormalShop);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossWeek, HandleCrossWeek);
            GameEvent.PayContainer.RemoveListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGiftSync, HandleGiftSync);
            // GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspActDrawLogin, HandleActDrawLogin);
            // GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGiftRefresh, HandleGiftRefresh);
            // GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGiftChoice, HandleGiftChoice);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMonthCardSync, HandleMonthCardSync);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMonthCardDraw, HandleMonthCardDraw);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGiftDraw, HandleRspGiftDraw);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGiftFree, HandleRspGiftFree);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspShopBuy, HandleShopBuy);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildShopBuy, HandleGuildShopBuy);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspShopRefresh, HandleShopRefresh);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspShopSync, HandleShopSync);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBattlePassSync, HandleBattlePassSync);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawBattlePassReward, HandleDrawBattlePassReward);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBuyNormalShop, HandleBuyNormalShop);
        }
        
        private void HandlePayReward(int id, Rewards rewards)
        {
            var rechargeCfg = ConfigCenter.RechargeCfgColl.GetDataById(id);
            if (DataUtils.IsNull(rechargeCfg))
            {
                return;
            }
            var actType = (RechargeActType)rechargeCfg.ActType;
            if (actType is RechargeActType.DailyGift
                or RechargeActType.WeekGift
                or RechargeActType.DiamondGift
                or RechargeActType.NewSignGift
                or RechargeActType.AdCard
                or RechargeActType.MonthCard
                or RechargeActType.LevelPass
                or RechargeActType.MachinePass
                or RechargeActType.ChapterPass
                or RechargeActType.ArenaPass)
            {
                if (actType == RechargeActType.DailyGift)
                {
                    SendGiftSync((int)GiftSyncType.Daily);
                }
                else if (actType == RechargeActType.MonthCard)
                {
                    // CloseBuyMonthCardUI();
                    // SendMonthCardSync((int)MonthCardType.Stackable);
                }
                GameUtils.ShowServerRewards(rewards);
            }
        }

        private void HandleCrossWeek()
        {
            RETime.Instance.CreateSchedule(() =>
            {
                // 商店
                SendShopSync(ShopType.Arena);
            }, 0.4f);
        }
        
        private void HandleCrossDay()
        {
            CloseWatchAdUI();
            //SendActLoginSync();
            RETime.Instance.CreateSchedule(() =>
            {
                // 礼包
                SendGiftSync((int)GiftSyncType.Daily);
                SendGiftSync((int)GiftSyncType.Week);
                //SendGiftSync((int)GiftSyncType.NewPlayer);
            }, 0.2f);

            RETime.Instance.CreateSchedule(() =>
            {
                // 商店
                SendShopSync(ShopType.Grocery);
                // SendShopSync(ShopType.Boss);
            }, 0.4f);

            RETime.Instance.CreateSchedule(() =>
            {
                // 月卡
                SendMonthCardSync((int)MonthCardType.Normal);
                SendMonthCardSync((int)MonthCardType.Forever);
            }, 0.6f);

            RETime.Instance.CreateSchedule(() =>
            {
                SendNormalShopSync();
            }, 0.8f);
        }

        private void HandleGiftSync(IMessage message)
        {
            var data = message as RspGiftSync;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGiftSync, data.Status);
                return;
            }
        }


        private void HandleMonthCardSync(IMessage message)
        {
            
        }
        
        private void HandleMonthCardDraw(IMessage message)
        {
            var data = message as RspMonthCardDraw;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspMonthCardDraw, data.Status);
                return;
            }
            GameUtils.ShowServerRewards(data.Rewards);
            SendMonthCardSync((int)MonthCardType.Stackable);
        }

        private void HandleRspGiftDraw(IMessage message)
        {
            RspGiftDraw data = message as RspGiftDraw;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGiftDraw, data.Status);
                return;
            }
            GameUtils.ShowServerRewards(data.Rewards);
        }

        private void HandleRspGiftFree(IMessage message)
        {
            var data = message as RspGiftFree;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGiftFree, data.Status);
                return;
            }
            GameUtils.ShowServerRewards(data.Rewards);
        }

        private void HandleShopBuy(IMessage message)
        {
            RspShopBuy data = message as RspShopBuy;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspShopBuy, data.Status);
                return;
            }
            GameUtils.ShowServerRewards(data.Rewards);
        }
        private void HandleGuildShopBuy(IMessage message)
        {
            RspGuildShopBuy data = message as RspGuildShopBuy;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGuildShopBuy, data.Status);
                return;
            }
            GameUtils.ShowServerRewards(data.Rewards);
        }

        private void HandleShopRefresh(IMessage message)
        {
            RspShopRefresh data = message as RspShopRefresh;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspShopRefresh, data.Status);
                return;
            }
        }

        private void HandleShopSync(IMessage message)
        {
            RspShopSync data = message as RspShopSync;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspShopSync, data.Status);
                return;
            }
        }
        
        private void HandleBattlePassSync(IMessage message)
        {
            var data = message as RspBattlePassSync;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspBattlePassSync, data.Status);
                return;
            }
        }

        private void HandleDrawBattlePassReward(IMessage message)
        {
            var data = message as RspDrawBattlePassReward;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspDrawBattlePassReward, data.Status);
                return;
            }
            GameUtils.ShowServerRewards(data.Rewards);
        }

        private void HandleBuyNormalShop(IMessage message)
        {
            var data = message as RspBuyNormalShop;
            if (data.Status == 0)
            {
                GameUtils.ShowServerRewards(data.Rewards);
            }
            else
            {
                GameUtils.ShowServerCode(RspGameMsg.RspShopBuy, data.Status);
            }
        }
    }
}