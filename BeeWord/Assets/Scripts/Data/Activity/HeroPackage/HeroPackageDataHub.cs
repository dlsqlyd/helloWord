using System.Collections.Generic;
using Qd.Proto;
using Slot.Config;

namespace Slot.Data
{
    public class HeroPackageDataHub : BaseDynamicActivityDataHub
    {
        public override ActivityType ActType => ActivityType.HeroPackage;
        
        // /// <summary>活动英雄礼包购买数据：key:package表的id   value:购买的次数</summary>
        // private Dictionary<int, int> actHeroPackageBought = new();
        public PackageCfg ActivityHeroPackageCfg { get; private set; }
        public int BuyTimes { get; private set; }

        //protected override void InitData()
        //{
        //    base.InitData();
        //    ActivityHeroPackageCfg = ConfigCenter.PackageCfgColl.GetDataByRule((int)PackageType.Daily)[0];
        //}

        public override void HandleSync(RspSync syncData)
        {
            var activityData = syncData.ActivityMgr;
            if (activityData == null)
            {
                return;
            }
            SetActivityData(activityData.All);
            SyncActHeroPackage(syncData.ActLimitBuy);
            DataCenter.AllActivityData.RegisterBaseActivityData(this);
        }
        
        // 同步活动英雄礼包数据
        private void SyncActHeroPackage(ActLimitBuy actLimitBuy)
        {
            BuyTimes = 0;
            foreach (var item in actLimitBuy.Shop)
            {
                if (item.Key != ActivityHeroPackageCfg.Id)
                {
                    continue;
                }
                BuyTimes = item.Value;
                break;
            }
        }
        
        // /// <summary>
        // /// 活动英雄礼包购买次数
        // /// </summary>
        // public int ActHeroPackageBuyTime(int pkgId)
        // {
        //     return actHeroPackageBought.GetValueOrDefault(pkgId);
        // }

        //protected override void InitEventListener()
        //{
        //    DataEvent.PayContainer.AddListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
        //}

        //protected override void RemoveEventListener()
        //{
        //    DataEvent.PayContainer.RemoveListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
        //}
        
        private void HandlePayReward(int id, bool isUseCard, Rewards rewards)
        {
            var rechargeCfg = ConfigCenter.RechargeCfgColl.GetDataById(id);
            if (DataUtils.IsNull(rechargeCfg))
            {
                return;
            }
            var actType = (RechargeActType)rechargeCfg.ActType;
            // if (actType is RechargeActType.ActHeroPackage)
            // {
            //     DataUtils.AddReward(rewards);
            //     BuyTimes++;
            // }
        }
    }
}