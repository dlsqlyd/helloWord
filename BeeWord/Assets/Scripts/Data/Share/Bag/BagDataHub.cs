using Qd.Proto; 
using Google.Protobuf;
using System.Collections.Generic;
using System;
using System.Linq;
using Slot.Config;


namespace Slot.Data
{
    public class BagDataHub : BaseData
    {
        private Dictionary<int, ItemEntity> itemDict = new Dictionary<int, ItemEntity>();
        public readonly List<ItemEntity> itemList = new List<ItemEntity>();
        public Dictionary<int, List<ItemCfg>> showTypeItems = new Dictionary<int, List<ItemCfg>>();
        protected override void InitData()
        {
            //对显示类型进行分类。
            var datas = ConfigCenter.ItemCfgColl.DataItems;
            for(int i=0;i<datas.Count;i++)
            {
                ItemCfg itemCfg = datas[i];
                if(!showTypeItems.TryGetValue(itemCfg.ShowType,out var itemDatas))
                {
                    itemDatas = new List<ItemCfg>();
                    showTypeItems.Add(itemCfg.ShowType,itemDatas);
                }
                itemDatas.Add(itemCfg);
            }
        }

        protected override void ClearData()
        {
            if (itemDict != null)
                itemDict.Clear();
            if (itemList != null)
                itemList.Clear();
            if(showTypeItems != null)
                showTypeItems.Clear();
        }

        public List<ItemCfg> GetShowType(int showType)
        {
            if(showTypeItems.TryGetValue(showType,out var datas))
                return datas;
            return null;
        }

        public override void HandleSync(RspSync syncData)
        {
            HandleSyncItem(syncData);
        }

        private void HandleSyncItem(RspSync syncData)
        {
            var serverBag = syncData.Bag;
            foreach (var item in serverBag.Items)
            {
                if (item.Value == 0)
                    continue;
                if (itemDict.TryGetValue(item.Key, out ItemEntity entity))
                {
                    entity.AddNum(item.Value);
                }
                else
                {
                    var itemEntity = new ItemEntity(item.Key, item.Value);
                    itemDict.Add(item.Key, itemEntity);
                    itemList.Add(itemEntity);
                }
            }

            var comparison = new Comparison<ItemEntity>(CompareItem);
            itemList.Sort(comparison);
        }

        private int CompareItem(ItemEntity obj1, ItemEntity obj2)
        {
            if (obj2.Quality == obj1.Quality)
            {
                if (obj2.Id > obj1.Id)
                {
                    return 1;
                }
                else
                {
                    return -1;
                }
            }
            if (obj2.Quality > obj1.Quality)
            {
                return 1;
            }
            else
            {
                return -1;
            }
        }
        
        protected override void InitEventListener()
        {
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRecoveryItem, HandleRecoveryItem);
        }

        protected override void RemoveEventListener()
        {
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRecoveryItem, HandleRecoveryItem);
        }

        private void HandleRecoveryItem(IMessage message)
        {
            var data = message as RspRecoveryItem;
            if (data?.Status != 0)
            {
                return;
            }
            ReduceItem(data.ItemId, data.Num);
            DataUtils.AddReward(data.Rewards);
        }

        public long GetItemNum(int itemId)
        {
            if (itemDict.TryGetValue(itemId, out ItemEntity item))
            {
                return item.Num;
            }
            return 0;
        }

        //强制覆盖背包数量（慎用）
        public void RecoverItemNum(int itemId, long totalNum)
        {
            if (itemDict.TryGetValue(itemId, out ItemEntity itemEntity))
            {
                itemEntity.SetNum(totalNum);
                if (itemEntity.Num <= 0)
                {
                    itemDict.Remove(itemId);
                    itemList.Remove(itemEntity);
                    DataEvent.BagContainer.TriggerEvent(BagEventType.BagItemChange, itemId);
                }
            }
            else
            {
                itemEntity = new ItemEntity(itemId, totalNum);
                itemDict.Add(itemId, itemEntity);
                InsertItem(itemEntity);
                itemEntity.SetNewCanUseItemFlag(true);
                itemEntity.TriggerNumChangeEvent();
                DataEvent.BagContainer.TriggerEvent(BagEventType.BagItemChange, itemId);
            } 
        }

        /// <summary>
        /// 减少item数量
        /// </summary> 
        public void ReduceItem(int itemId, long reduceNum)
        {
            if (itemDict.TryGetValue(itemId, out ItemEntity itemEntity))
            {
                itemEntity.ReduceNum(reduceNum);

                if (itemEntity.Num <= 0)
                {
                    itemDict.Remove(itemId);
                    itemList.Remove(itemEntity);
                    DataEvent.BagContainer.TriggerEvent(BagEventType.BagItemChange, itemId);
                }

                if (itemId == ItemConst.ReleaseSkillCost)
                {
                    // DataEvent.MainTaskContainer.TriggerEvent(MainTaskEventType.DoTask, MainTaskType.CostItem17Num, (int)reduceNum);
                    // DataEvent.ActivityTaskContainer.TriggerEvent(ActivityEventType.DoTask, ActivityTaskType.CostItem17Num, (int)reduceNum);
                    DataEvent.ActivityAgencyTaskContainer.TriggerEvent(ActivityAgencyEventType.DoTask, ActivityAgencyTaskType.CostItem17Num, (int)reduceNum);
                }
            }
        }

        /// <summary>
        /// 移除物品
        /// </summary> 
        public void RemoveItem(int itemId)
        {
            if (itemDict.TryGetValue(itemId, out ItemEntity itemEntity))
            {
                itemDict.Remove(itemId);
                itemList.Remove(itemEntity);
                DataEvent.BagContainer.TriggerEvent(BagEventType.BagItemChange, itemId);
            }
        }

        /// <summary>
        /// 获取物品
        /// </summary> 
        public ItemEntity GetItemEntity(int itemId)
        {
            if (itemDict.TryGetValue(itemId, out ItemEntity item))
            {
                return item;
            }
            return null;
        }

        /// <summary>
        /// 增加物品
        /// </summary> 
        public void AddItem(int itemId, long num)
        {
            if (num <= 0)
            {
                return;
            }

            if (itemId == ItemConst.BattlePowerItemId)
            {
                DataCenter.AdventureData.AddPower((int)num);
                return;
            }
            if (itemDict.TryGetValue(itemId, out ItemEntity item))
            {
                item.AddNum(num);
                DataEvent.BagContainer.TriggerEvent(BagEventType.BagItemChange, itemId);
            }
            else
            {
                var itemEntity = new ItemEntity(itemId, num);
                itemDict.Add(itemId, itemEntity);
                InsertItem(itemEntity);
                itemEntity.SetNewCanUseItemFlag(true);
                itemEntity.TriggerNumChangeEvent();
                DataEvent.BagContainer.TriggerEvent(BagEventType.BagItemChange, itemId);
            } 
        }

        private void InsertItem(ItemEntity itemEntity)
        {
            int index = 0;
            for (int i = 0; i < itemList.Count; i++)
            {
                if (CompareItem(itemEntity, itemList[i]) == -1)
                {
                    break;
                }
                index++;
            }
            itemList.Insert(index, itemEntity);
        }  
    }
}
