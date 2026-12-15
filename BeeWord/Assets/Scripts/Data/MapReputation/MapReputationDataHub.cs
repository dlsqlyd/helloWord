using System.Collections.Generic;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Qd.Proto;
using Slot.Config;
using SP.Framework;

namespace Slot.Data
{
    public class MapReputataionDataHub : BaseData
    {
        // 声望数据key：level id
        public Dictionary<int, ReputationLevelDataEntity> ReputationDataDic { get; private set; }
        // 声望数据key：道具id
        public Dictionary<int, ReputationLevelDataEntity> ReputationItemDataDic { get; private set; }
        // 声望数据key：章节id
        public Dictionary<int, List<ReputationLevelDataEntity>> ReputationChapterDataDic { get; private set; }
        
        //protected override void InitData()
        //{
        //    base.InitData();
        //    ReputationDataDic = new Dictionary<int, ReputationLevelDataEntity>();
        //    ReputationItemDataDic = new Dictionary<int, ReputationLevelDataEntity>();
        //    ReputationChapterDataDic = new Dictionary<int, List<ReputationLevelDataEntity>>();

        //    // for (int i = 0; i < ConfigCenter.ChapterCfgColl.DataItems.Count; i++)
        //    // {
        //    //     var chapterCfg = ConfigCenter.ChapterCfgColl.DataItems[i];
        //    //     var reputationData = new ReputationLevelDataEntity(chapterCfg.Id);
        //    //     ReputationDataDic.Add(chapterCfg.Id, reputationData);
        //    //     ReputationItemDataDic.Add(reputationData.ItemId, reputationData);

        //    //     if (ReputationChapterDataDic.TryGetValue(chapterCfg.Chapter, out var reputationDataList))
        //    //     {
        //    //         reputationDataList.Add(reputationData);
        //    //     }
        //    //     else
        //    //     {
        //    //         reputationDataList = new List<ReputationLevelDataEntity>();
        //    //         reputationDataList.Add(reputationData);
        //    //         ReputationChapterDataDic.Add(chapterCfg.Chapter, reputationDataList);
        //    //     }
        //    // }

        //    // foreach (var dataList in ReputationChapterDataDic.Values)
        //    // {
        //    //     dataList.Sort((left, right) => left.Id.CompareTo(right.Id));
        //    // }
        //}

        public override void HandleSync(RspSync syncData)
        {
            if(syncData.ReputationMgr == null)
                return;

            // UpdateReputationLevelData(syncData.ReputationMgr.Level);
            // UpdateReputationShopData(syncData.ReputationMgr.Shop);
        }

        private void UpdateReputationLevelData(MapField<int, int> levelDic)
        {
            foreach (var levelItem in levelDic)
            {
                if (ReputationDataDic.TryGetValue(levelItem.Key, out var reputationData))
                {
                    reputationData.SetLevel(levelItem.Value);
                }
            }

            foreach (var reputationData in ReputationDataDic.Values)
            {
                long ownNum = DataCenter.BagData.GetItemNum(reputationData.ItemId);
                reputationData.SetExp((int)ownNum);
            }
        }

        private void UpdateReputationShopData(MapField<int, int> shopDic)
        {
            foreach (var reputationData in ReputationDataDic.Values)
            {
                for (int i = 0; i < reputationData.ShopDataList.Count; i++)
                {
                    if (shopDic.TryGetValue(reputationData.ShopDataList[i].Id, out int buyTimes))
                    {
                        reputationData.ShopDataList[i].SetBuyTimes(buyTimes);
                    }
                }
            }
        }

        //protected override void InitEventListener()
        //{
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspReputationSync, HandleReputationSyncData);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspReputationShopBuy, HandleReputationShopBuy);
        //    DataEvent.BagContainer.AddListener<int>(BagEventType.BagItemChange, HandleBagItemChange);
        //    DataEvent.MapReputationContainer.AddListener<int>(MapReputationEventType.ReputationLevelUp, HandleReputationLevelUp);
        //}

        //protected override void RemoveEventListener()
        //{
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspReputationSync, HandleReputationSyncData);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspReputationShopBuy, HandleReputationShopBuy);
        //    DataEvent.BagContainer.RemoveListener<int>(BagEventType.BagItemChange, HandleBagItemChange);
        //    DataEvent.MapReputationContainer.RemoveListener<int>(MapReputationEventType.ReputationLevelUp, HandleReputationLevelUp);
        //}

        private void HandleReputationSyncData(IMessage message)
        {
            var data = message as RspReputationSync;
            if (data?.Status != 0)
                return;
            
            UpdateReputationLevelData(data.Level);
            UpdateReputationShopData(data.Shop);
            
            DataEvent.MapReputationContainer.TriggerEvent(MapReputationEventType.SyncData);
        }

        private void HandleReputationShopBuy(IMessage message)
        {
            var data = message as RspReputationShopBuy;
            if (data?.Status != 0)
                return;

            var shopData = GetShopDataWithId(data.ShopId);
            if (shopData != null)
            {
                shopData.SetBuyTimes(shopData.BuyTimes + data.Num);
                DataCenter.BagData.ReduceItem(shopData.ShopConfig.Price[0].Id, shopData.ShopConfig.Price[0].Count);
            }
            
            DataUtils.AddReward(data.Rewards);
            
            DataEvent.MapReputationContainer.TriggerEvent(MapReputationEventType.BuyShopItem, data.ShopId);
        }

        private void HandleBagItemChange(int itemId)
        {
            if (ReputationItemDataDic.TryGetValue(itemId, out var reputationData))
            {
                long ownNum = DataCenter.BagData.GetItemNum(reputationData.ItemId);
                reputationData.ExpChange((int)ownNum);
                DataEvent.MapReputationContainer.TriggerEvent(MapReputationEventType.ExpChange, reputationData.Id);
            }
        }

        private void HandleReputationLevelUp(int levelId)
        {
            var data = new ReqReputationSync();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqReputationSync, data);
        }

        public ReputationShopDataEntity GetShopDataWithId(int shopId)
        {
            foreach (var reputationData in ReputationDataDic.Values)
            {
                var shopData = reputationData.GetShopDataWithId(shopId);
                if(shopData != null)
                    return shopData;
            }

            return null;
        }

        public ReputationLevelDataEntity GetReputationDataWithId(int levelId)
        {
            if (ReputationDataDic.TryGetValue(levelId, out var reputationData))
            {
                return reputationData;
            }

            return null;
        }

        public List<ReputationLevelDataEntity> GetReputationDataList(int chapterId)
        {
            // List<ReputationLevelDataEntity> tempList = new List<ReputationLevelDataEntity>();
            // if (ReputationChapterDataDic.TryGetValue(chapterId, out var dataList))
            // {
            //     for (int i = 0; i < dataList.Count; i++)
            //     {
            //         if(dataList[i].ChapterConfig.Playerlevel <= DataCenter.RoleData.RoleLv)
            //             tempList.Add(dataList[i]);
            //     }
            //     return tempList;
            // }
            return null;
        }

        public bool IsChapterUnlock(int chapterId,int id)
        {
            // List<ReputationLevelDataEntity> datas = GetReputationAllDataList(chapterId);
            // for (int i = 0; i < datas.Count; i++)
            // {
            //     ReputationLevelDataEntity levelDataEntity = datas[i];
            //     if(levelDataEntity.ChapterConfig.Playerlevel <= DataCenter.RoleData.RoleLv && levelDataEntity.Id == id)
            //         return true;
            // }
            return false;
        }

        public List<ReputationLevelDataEntity> GetReputationAllDataList(int chapterId)
        {
            if (ReputationChapterDataDic.TryGetValue(chapterId, out var dataList))
                return dataList;
            return null;
        }

    }
}