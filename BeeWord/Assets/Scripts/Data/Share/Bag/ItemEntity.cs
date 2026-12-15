using Slot.Config;
using System;
using UnityEngine;
using SP.Base;


namespace Slot.Data
{
    public class ItemEntity
    {
        public int Id{get; private set;}
        public int Quality{get; private set;}
        public long Num{get; private set;}
        public string Icon{get; private set;}
        private static Type typeOfItemEventType = typeof(ItemEventType); 
        public ItemCfg ItemCfg { get; private set; }
        public bool NewCanUseItemFlag { get; private set; }

        public ItemEntity(int configId, long num)
        {
            Init(configId, num);
        }

        private void Init(int id, long num)
        {
            Id = id;
            Num = num;
            ItemCfg = ConfigCenter.ItemCfgColl.GetDataById(id);
            if (DataUtils.IsNull(ItemCfg))
            {
                RELog.LogError($"物品{id}无法找到配置表");
                return;
            }

            Quality = ItemCfg.Qlt;
            Icon = ItemCfg.Icon;
            NewCanUseItemFlag = false;
        }

        public void ReduceNum(long num)
        {
            Num = Math.Max(0, Num - num);
            DataEvent.ItemContainer.TriggerEvent(ItemEventType.ItemNumReduce, Id, num);
            TriggerNumChangeEvent();
        }

        public void AddNum(long num)
        {
            Num += num;

            TriggerNumChangeEvent();
        }

        public void SetNum(long num)
        {
            Num = num;
            TriggerNumChangeEvent();
        }

        public void SetNewCanUseItemFlag(bool flag)
        {
            NewCanUseItemFlag = flag;
        }

        public  bool CanSell()
        {
            return ItemCfg.Recovery == 1;
        }

        public long GetSellNum()
        {
            if (CanSell())
            {
                return ItemCfg.Recovery;
            }

            return 0;
        }

        public bool IsRandomChest()
        {
            return ItemCfg.RandomChest > 0;
        }

        internal void TriggerNumChangeEvent()
        {
            if (Enum.TryParse(Id.ToString(), out ItemEventType itemEventType) && Enum.IsDefined(typeOfItemEventType, itemEventType))
            {
                DataEvent.ItemContainer.TriggerEvent(itemEventType, Id);
            } 
            DataEvent.ItemContainer.TriggerEvent(ItemEventType.ItemNumChange, Id);
        }
    }
}