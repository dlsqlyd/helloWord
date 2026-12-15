using System.Collections.Generic;
using Slot.Config;

namespace Slot.Data
{
    public class ReputationLevelDataEntity
    {
        public int Id { get; private set; } // level id
        public int ItemId { get; private set; } // 声望点关联的道具id
        public int Level { get; private set; }
        public int MaxLevel { get; private set; }
        public int CurExp { get; private set; } // 声望点
        public int MaxExp { get; private set; }
        public int TotalExp { get; private set; }
        public ChapterCfg ChapterConfig { get; private set; }
        public List<ReputationShopDataEntity> ShopDataList { get; private set; }

        public ReputationLevelDataEntity(int id)
        {
            Id = id;
            ChapterConfig = ConfigCenter.ChapterCfgColl.GetDataById(Id);
            // ItemId = ChapterConfig.Reputation;
            // MaxLevel = ChapterConfig.ReputationCost.Count + 1;
            
            ShopDataList = new List<ReputationShopDataEntity>();
            var shopCfgList = ConfigCenter.ReputationShopCfgColl.GetDataByChapter(Id);
            if(shopCfgList!= null)
            {
                shopCfgList.Sort((left, right) => left.Id.CompareTo(right.Id));
                for (int i = 0; i < shopCfgList.Count; i++)
                {
                    ReputationShopDataEntity shopData = new ReputationShopDataEntity(shopCfgList[i].Id);
                    ShopDataList.Add(shopData);
                }
            }
            
            SetLevel(1);
        }

        public ReputationShopDataEntity GetShopDataWithId(int id)
        {
            for (int i = 0; i < ShopDataList.Count; i++)
            {
                if (ShopDataList[i].Id == id)
                    return ShopDataList[i];
            }

            return null;
        }

        public void ResetDailyBuyTimes()
        {
            for (int i = 0; i < ShopDataList.Count; i++)
            {
                if (ShopDataList[i].LimitType == ReputationShopLimitType.Daily)
                    ShopDataList[i].SetBuyTimes(0);
            }
        }

        public void SetBuyTimes(int id, int times)
        {
            var shopData = GetShopDataWithId(id);
            if(shopData == null)
                return;
            
            shopData.SetBuyTimes(times);
        }

        public void AddBuyTimes(int id, int addTimes)
        {
            var shopData = GetShopDataWithId(id);
            if(shopData == null)
                return;
            
            shopData.SetBuyTimes(shopData.BuyTimes + addTimes);
        }

        public void SetLevel(int level)
        {
            Level = level;
            SetExp(TotalExp);
            
            for (int i = 0; i < ShopDataList.Count; i++)
            {
                ShopDataList[i].SetReputationLevel(Level);
            }
        }

        public void SetExp(int exp)
        {
            TotalExp = exp;
            CurExp = TotalExp;
            // for (int i = 0; i < ChapterConfig.ReputationCost.Count; i++)
            // {
            //     if (TotalExp >= ChapterConfig.ReputationCost[i])
            //     {
            //         CurExp = TotalExp - ChapterConfig.ReputationCost[i];
            //     }
            //     else
            //     {
            //         int preExp = i <= 0 ? 0 : ChapterConfig.ReputationCost[i - 1];
            //         MaxExp = ChapterConfig.ReputationCost[i] - preExp;
            //         break;
            //     }
            // }
        }

        public void ExpChange(int exp)
        {
            TotalExp = exp;
            CurExp = TotalExp;
            int tempLevel = 1;
            // for (int i = 0; i < ChapterConfig.ReputationCost.Count; i++)
            // {
            //     if (TotalExp >= ChapterConfig.ReputationCost[i])
            //     {
            //         tempLevel++;
            //         CurExp = TotalExp - ChapterConfig.ReputationCost[i];
            //     }
            //     else
            //     {
            //         int preExp = i <= 0 ? 0 : ChapterConfig.ReputationCost[i - 1];
            //         MaxExp = ChapterConfig.ReputationCost[i] - preExp;
            //         break;
            //     }
            // }

            if(tempLevel > Level)
            {
                SetLevel(tempLevel);
                DataEvent.MapReputationContainer.TriggerEvent(MapReputationEventType.ReputationLevelUp, Id);
            }
        }
    }

    public class ReputationShopDataEntity
    {
        public int Id { get; private set; } // ReputationShop表id
        public int BuyTimes { get; private set; }
        public ReputationShopCfg ShopConfig { get; private set; }
        public ReputationShopLimitType LimitType { get; private set; }
        public ShopState SoldState { get; private set; }

        public ReputationShopDataEntity(int id)
        {
            Id = id;
            ShopConfig = ConfigCenter.ReputationShopCfgColl.GetDataById(Id);
            LimitType = (ReputationShopLimitType)ShopConfig.LimitType;
            BuyTimes = 0;
        }

        public void SetBuyTimes(int buyTimes)
        {
            BuyTimes = buyTimes;
            
            if(BuyTimes >= ShopConfig.Limit)
                SetSoldState(ShopState.SoldOut);
        }

        public void SetReputationLevel(int curLevel)
        {
            if(SoldState == ShopState.Lock)
            {
                if (curLevel >= ShopConfig.ReputationLevel)
                    SoldState = ShopState.Solding;
            }
        }

        public void SetSoldState(ShopState soldState)
        {
            SoldState = soldState;
        }
    }
}