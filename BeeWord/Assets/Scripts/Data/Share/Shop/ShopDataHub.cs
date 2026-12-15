using System;
using System.Collections.Generic;
using System.Linq;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Qd.Proto;
using Slot.Config;
using UnityEngine;

namespace Slot.Data
{
    public class ShopDataHub : BaseData
    {
        /// <summary>
        /// 杂货商店的商品
        /// key：shopId  value：商品索引
        /// </summary>
        private readonly Dictionary<int, int> _groceryShopGoodsMap = new();
        
        /// <summary>
        /// 杂货商店的商品购买次数
        /// key: 商品id   value：购买次数
        /// </summary>
        private readonly Dictionary<int, int> _groceryShopBuyTimesMap = new();
        
        /// <summary>
        /// 竞技场商店的商品
        /// key：shopId  value：商品索引
        /// </summary>
        private readonly Dictionary<int, int> _arenaShopGoodsMap = new();
        
        /// <summary>
        /// 竞技场商店的商品购买次数
        /// key: 商品id   value：购买次数
        /// </summary>
        private readonly Dictionary<int, int> _arenaShopBuyTimesMap = new();
        
        /// <summary>
        /// Boss商店的商品
        /// key：shopId  value：商品索引
        /// </summary>
        private readonly Dictionary<int, int> _bossShopGoodsMap = new();
        
        /// <summary>
        /// Boss商店的商品购买次数
        /// key: 商品id   value：购买次数
        /// </summary>
        private readonly Dictionary<int, int> _bossShopBuyTimesMap = new();

        private MapField<int, int> guildDrawGoodIds;  // 公会商店商品  k-id v-购买次数

        private Dictionary<int, int> normalCommonDrawGoodIds;  // 通用商店商品  k-id v-购买次数

        protected override void InitData()
        {
            if (normalCommonDrawGoodIds == null)
                normalCommonDrawGoodIds = new Dictionary<int, int>();
            else
                normalCommonDrawGoodIds.Clear();

            if (guildDrawGoodIds == null)
                guildDrawGoodIds = new MapField<int, int>();
            else
                guildDrawGoodIds.Clear();
        }

        public override void HandleSync(RspSync syncData)
        {
            var shopMgr = syncData.ShopMgr;
            SyncShopGrocery(shopMgr.ShopGrocery);
            SyncShopArena(shopMgr.ShopSingle);
            // SyncShopGuild(syncData.ShopMgr);
          /*  SyncShopBoss(shopMgr.ShopBoss);*/
            RefreshOrderlyGoodsMap(syncData.NormalShopMgr.BuyTimes, normalCommonDrawGoodIds);
            RefreshShopRedPoint();
        }

        private void SyncShopGrocery(ShopGrocery shopGrocery)
        {
            _groceryShopGoodsMap.Clear();
            List<ShopCfg> cfgs = ConfigCenter.ShopCfgColl.GetDataByType((int)ShopType.Grocery);
            if (cfgs == null)
            {
                return;
            }
            var goodsList = new List<int>(shopGrocery.Shop.Keys);
            goodsList.Sort((a, b) =>
            {
                var cfgA = ConfigCenter.ShopCfgColl.GetDataById(a);
                var cfgB = ConfigCenter.ShopCfgColl.GetDataById(b);
                return cfgA.Order - cfgB.Order;
            });
            foreach (var shopId in goodsList)
            {
                _groceryShopGoodsMap.Add(shopId, shopGrocery.Shop[shopId]);
            }
            _groceryShopBuyTimesMap.Clear();
            foreach (var pair in shopGrocery.Draw)
            {
                _groceryShopBuyTimesMap.Add(pair.Key, pair.Value);
            }
        }

        private void SyncShopGuild(RspGuildSync guildSync)
        {
            guildDrawGoodIds.Clear();
            RefreshOrderlyGoodsMap(guildSync.Shop, guildDrawGoodIds);
        }

        private void SyncShopArena(ShopGrocery shopArena)
        {
            _arenaShopGoodsMap.Clear();
            List<ShopCfg> cfgs = ConfigCenter.ShopCfgColl.GetDataByType((int)ShopType.Arena);
            if (cfgs == null)
            {
                return;
            }
            var goodsList = new List<int>(shopArena.Shop.Keys);
            goodsList.Sort((a, b) =>
            {
                var cfgA = ConfigCenter.ShopCfgColl.GetDataById(a);
                var cfgB = ConfigCenter.ShopCfgColl.GetDataById(b);
                return cfgA.Order - cfgB.Order;
            });
            foreach (var shopId in goodsList)
            {
                _arenaShopGoodsMap.Add(shopId, shopArena.Shop[shopId]);
            }
            _arenaShopBuyTimesMap.Clear();
            foreach (var pair in shopArena.Draw)
            {
                _arenaShopBuyTimesMap.Add(pair.Key, pair.Value);
            }
        }
        
        private void SyncShopBoss(ShopBoss shopBoss)
        {
            /*
            _bossShopGoodsMap.Clear();
            List<ShopCfg> cfgs = ConfigCenter.ShopCfgColl.GetDataByType((int)ShopType.Boss);
            if (cfgs == null)
            {
                return;
            }
            var goodsList = new List<int>(shopBoss.Shop.Keys);
            goodsList.Sort();
            foreach (var shopId in goodsList)
            {
                _bossShopGoodsMap.Add(shopId, shopBoss.Shop[shopId]);
            }
            _bossShopBuyTimesMap.Clear();
            foreach (var pair in shopBoss.Draw)
            {
                _bossShopBuyTimesMap.Add(pair.Key, pair.Value);
            }
        */
        }

        private void SetNormalShop(MapField<int, NormalShopPer> buyTimes)
        {
            var result = from pair in buyTimes orderby pair.Key ascending select pair;
            foreach (var item in result)
            {
                normalCommonDrawGoodIds.Add(item.Key, item.Value.Times);
            }
        }

        private void AddShopBuyTimes(int id, ShopType type, int buyCount)
        {
            if (type == ShopType.Grocery)
            {
                if (_groceryShopBuyTimesMap.TryGetValue(id, out var times))
                    _groceryShopBuyTimesMap[id] = times + buyCount;
                else
                    _groceryShopBuyTimesMap.Add(id, buyCount);
            }
            else if (type == ShopType.Arena)
            {
                if (_arenaShopBuyTimesMap.TryGetValue(id, out var times))
                    _arenaShopBuyTimesMap[id] = times + buyCount;
                else
                    _arenaShopBuyTimesMap.Add(id, buyCount);
            }
            else if (type == ShopType.Guild)
            {
                if (guildDrawGoodIds.TryGetValue(id, out var times))
                    guildDrawGoodIds[id] = times + buyCount;
                else
                    guildDrawGoodIds.Add(id, buyCount);
            }

            DataEvent.ShopContainer.TriggerEvent(ShopEventType.UpdateGoodsBuyCount, type);
        }
        
        private void RefreshShopRedPoint()
        {
            if (IsExitClaimableAdGoods(_groceryShopGoodsMap))
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.GroceryShopAdsReward);
            else
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.GroceryShopAdsReward);

            // if (DataUtils.CheckModuleIsOpen((int)FunctionType.BossBattle))
            // {
            //     if (IsExitClaimableAdGoods(_bossShopGoodsMap))
            //         DataCenter.RedPointData.AddTriggerId(RPTrigerId.BossShopAdsReward);
            //     else
            //         DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.BossShopAdsReward);
            // }
            // else
            // {
            //     DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.BossShopAdsReward);
            // }
        }

        private bool IsExitClaimableAdGoods(Dictionary<int, int> goodsMap)
        {
            foreach (var shopId in goodsMap.Keys)
            {
                var shopCfg = ConfigCenter.ShopCfgColl.GetDataById(shopId);
                if (shopCfg.BuyType is (int)ShopPaymentMode.Ads or (int)ShopPaymentMode.Free)
                {
                    return GetBuyTimes((ShopType)shopCfg.Type, shopId) < shopCfg.Limit;
                }
            }
            return false;
        }
        
        public int GetGoodsCount(ShopType shopType)
        {
            if (shopType == ShopType.Grocery)
            {
                return _groceryShopGoodsMap.Keys.Count;
            }
            if (shopType == ShopType.Arena)
            {
                return _arenaShopGoodsMap.Keys.Count;
            }
            if (shopType == ShopType.Guild)
            {
                return guildDrawGoodIds.Keys.Count;
            }
            return 0;
        }
        
        public ShopCfg GetShopGoods(ShopType shopType, int index, out int goodsIndex)
        {
            if (shopType == ShopType.Grocery)
            {
                var pair = _groceryShopGoodsMap.ElementAt(index);
                goodsIndex = pair.Value;
                return ConfigCenter.ShopCfgColl.GetDataById(pair.Key);
            }
            if (shopType == ShopType.Arena)
            {
                var pair = _arenaShopGoodsMap.ElementAt(index);
                goodsIndex = pair.Value;
                return ConfigCenter.ShopCfgColl.GetDataById(pair.Key);
            }

            if (shopType == ShopType.Guild)
            {
                var pair = guildDrawGoodIds.ElementAt(index);
                goodsIndex = 0;
                return ConfigCenter.ShopCfgColl.GetDataById(pair.Key);
            }
            goodsIndex = -1;
            return default;
        }

        public int GetBuyTimes(ShopType shopType, int shopId)
        {
            if (shopType == ShopType.Grocery)
            {
                return _groceryShopBuyTimesMap.GetValueOrDefault(shopId);
            }
            if (shopType == ShopType.Arena)
            {
                return _arenaShopBuyTimesMap.GetValueOrDefault(shopId);
            }

            if (shopType == ShopType.Guild)
            {
                return guildDrawGoodIds.GetValueOrDefault(shopId);
            }
            return 0;
        }

        public int GetGuildBuyTimes(int cfgId)
        {
            if (!guildDrawGoodIds.ContainsKey(cfgId))
                return 0;
            return guildDrawGoodIds[cfgId];
        }

        public int GetNormalBuyTimes(int cfgId)
        {
            if (!normalCommonDrawGoodIds.ContainsKey(cfgId))
                return 0;
            return normalCommonDrawGoodIds[cfgId];
        }

        private void RefreshOrderlyGoodsMap(MapField<int, int> goodsMap, IDictionary<int, int> map)
        {
            var result = from pair in goodsMap orderby pair.Key ascending select pair;
            foreach (var item in result)
            {
                map.Add(item.Key, item.Value);
            }
        }

        private void RefreshOrderlyGoodsMap(MapField<int, NormalShopPer> goodsMap, IDictionary<int, int> map)
        {
            var result = from pair in goodsMap orderby pair.Key ascending select pair;
            foreach (var item in result)
            {
                map.Add(item.Key, item.Value.Times);
            }
        }

        protected override void InitEventListener()
        {
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspShopSync, HandleShopSync);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspShopBuy, HandleShopBuy);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildSync, HandleGuildSync);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildShopBuy, HandleGuildShopBuy);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncNormalShop, HandleSyncNormalShop);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBuyNormalShop, HandleBuyNormalShop);
            // DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncSingleArena, HandleSyncSingleArenaSync);
        }

        protected override void RemoveEventListener()
        {
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspShopSync, HandleShopSync);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspShopBuy, HandleShopBuy);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildSync, HandleGuildSync);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildShopBuy, HandleGuildShopBuy);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncNormalShop, HandleSyncNormalShop);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBuyNormalShop, HandleBuyNormalShop);
        }
        
        private void HandleShopSync(IMessage message)
        {
            RspShopSync data = message as RspShopSync;
            if (data?.Status != 0)
            {
                return;
            }
            ShopType type = (ShopType)data.ShopType;
            if (type == ShopType.Grocery)
            {
                SyncShopGrocery(data.ShopData.ShopGrocery);
            }
            else if (type == ShopType.Arena)
            {
                SyncShopArena(data.ShopData.ShopSingle);
            }
            RefreshShopRedPoint();
            DataEvent.ShopContainer.TriggerEvent(ShopEventType.RefreshShop, type);
        }
        
        private void HandleShopBuy(IMessage message)
        {
            RspShopBuy data = message as RspShopBuy;
            if (data?.Status != 0)
            {
                return;
            }
            DataUtils.AddReward(data.Rewards);
            var cfg = ConfigCenter.ShopCfgColl.GetDataById(data.ShopId);
            DataCenter.BagData.ReduceItem(cfg.BuyType, cfg.PriceDimond * data.Count);
            AddShopBuyTimes(data.ShopId, (ShopType)data.ShopType, data.Count);
            RefreshShopRedPoint();
            DataEvent.ActivityAgencyTaskContainer.TriggerEvent(ActivityAgencyEventType.DoTask, ActivityAgencyTaskType.BuyShopTimesTask, 1);
            DataEvent.DailyTaskContainer.TriggerEvent(DailyTaskEventType.DoTask, DailyTaskType.ShopBuyTimesTask, 1);
        }

        private void HandleGuildSync(IMessage message)
        {
            var msg = message as RspGuildSync;
            if (msg?.Status != 0)
            {
                return;
            }
            SyncShopGuild(msg);
        }

        // private void HandleSyncSingleArenaSync(IMessage message)
        // {
        //     var msg = message as RspSyncSingleArena;
        //     if (msg?.Status != 0)
        //     {
        //         return;
        //     }
        //     SyncShopArena();
        // }

        private void HandleGuildShopBuy(IMessage message)
        {
            var data = message as RspGuildShopBuy;
            // var data = message as RspGuildSync;
            if (data.Status == 0)
            {
                DataUtils.AddReward(data.Rewards);
                int goodId = data.GoodId;
                // if (guildDrawGoodIds.ContainsKey(goodId))
                //     guildDrawGoodIds[goodId] += data.Nums;
                // else
                //     guildDrawGoodIds.Add(goodId, data.Nums);
                var cfg = ConfigCenter.ShopCfgColl.GetDataById(goodId);
                AddShopBuyTimes(data.GoodId, ShopType.Guild, data.Nums);
                DataCenter.BagData.ReduceItem(cfg.BuyType, cfg.PriceDimond * data.Nums);
                DataEvent.ActivityAgencyTaskContainer.TriggerEvent(ActivityAgencyEventType.DoTask, ActivityAgencyTaskType.BuyShopTimesTask, 1);
                DataEvent.DailyTaskContainer.TriggerEvent(DailyTaskEventType.DoTask, DailyTaskType.ShopBuyTimesTask, 1);
            }
        }

        private void HandleSyncNormalShop(IMessage message)
        {
            var msg = message as RspSyncNormalShop;
            if (msg.Status != 0) return;

            var dataShop = msg.BuyTimes;
            normalCommonDrawGoodIds.Clear();
            RefreshOrderlyGoodsMap(dataShop, normalCommonDrawGoodIds);
        }

        private void HandleBuyNormalShop(IMessage message)
        {
            var data = message as RspBuyNormalShop;
            if (data.Status == 0)
            {
                int goodId = data.GoodId;
                if (normalCommonDrawGoodIds.ContainsKey(goodId))
                    normalCommonDrawGoodIds[goodId] = data.Times;  // Times 当前已经购买的总次数   Nums 本次购买的数量
                else
                    normalCommonDrawGoodIds.Add(goodId, data.Times);
                var cfg = ConfigCenter.NormalShopCfgColl.GetDataById(goodId);
                var price = cfg.Price[0];
                DataCenter.BagData.ReduceItem(price.Id, price.Count * data.Nums);
                DataUtils.AddReward(data.Rewards);
            }
        }

    }
}