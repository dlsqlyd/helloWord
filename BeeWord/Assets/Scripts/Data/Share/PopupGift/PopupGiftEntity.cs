using System.Collections.Generic;
using Slot.Config;
using UnityEngine;

namespace Slot.Data
{
    public class PopupGiftEntity
    {
        public enum StateType
        {
            SelectType,
            StableType
        }
        public int key { get; private set; }
        public int ruleLevel { get; private set; }
        public long countDown { get; private set; }
        public int trigger { get; private set; }
        public int triggerValue { get; private set; } //触发的条件参数
        public int countDownSId { get; private set; }
        public bool seen { get; private set; }
        public List<Entity> entities;

        public PopupGiftEntity(int key, int ruleLevel, long countDown, int trigger, int triggerValue, bool seen, List<Entity> entities)
        {
            this.key = key;
            this.ruleLevel = ruleLevel;
            this.countDown = countDown;
            this.trigger = trigger;
            this.triggerValue = triggerValue;
            this.seen = seen;
            this.entities = entities;
        }

        public void SetCountDown(long value)
        {
            countDown = value;
        }

        public void SetCountDownSId(int value)
        {
            countDownSId = value;
        }

        public void SetSeen(bool value)
        {
            seen = value;
        }

        public class Entity
        {
            public int PackageId { get; private set; }
            public int CurBuyNum { get; set; }
            public int TotalBuyNum { get; private set; }
            public int RechargeId { get; private set; }
            public string Discount { get; private set; }
            public int Sort { get; private set; }
            public StateType type { get; private set; }
            public SelectTypeClass SelectType { get; private set; }
            public StableTypeClass StableType { get; private set; }

            public Entity(int packageId, int curBuyNum, StateType type, SelectTypeClass selectType, StableTypeClass stableType)
            {
                var packageCfg = ConfigCenter.PackageCfgColl.GetDataById(packageId);
                this.PackageId = packageId;
                this.CurBuyNum = curBuyNum;
                this.TotalBuyNum = packageCfg.BuyLimit;
                this.RechargeId = packageCfg.RechargeId;
                this.Discount = packageCfg.Value;
                this.Sort = packageCfg.Num;
                this.type = type;
                this.SelectType = selectType;
                this.StableType = stableType;
            }
        }

        public class SelectTypeClass
        {
            public enum SelectStateType
            {
                SelfSelect, AntiSelfSelect
            }

            public int selfSelectIndex = -1;
            public List<Reward> selfSelectRewards;
            public List<Reward> antiSelfSelectRewards;
        }

        public class StableTypeClass
        {
            public List<Reward> antiSelfSelectRewards;
        }
    }
}
