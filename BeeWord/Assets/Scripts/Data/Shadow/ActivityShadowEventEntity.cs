using System.Collections.Generic;
using Slot.Config;
using Qd.Proto;
using SP.Base;
using UnityEngine;

namespace Slot.Data
{
    public class ShadowEvent
    {
        public enum BoxEnum
        {
            Normal, //普通宝箱
            Senior, //高级宝箱
        }

        public enum EventEnum
        {
            Monster = 1, //怪物
            Hole = 2, //魔窟
            Box = 3, //宝箱
            Shop = 4, //流浪商人
            Pvp = 5, //狭路相逢
            Rest = 6, //休息中
            Idle = 7, //等待探索
        }

        public int Id { get; private set; }
        public int Type { get; private set; }
        public EventEnum EventType { get; private set; }
        public bool Complete { get; set; }
        public ActivityShadowEventCfg EventCfg { get; private set; }
        public bool IsFlag { get; private set; }

        public ShadowEvent(shadowEvent data)
        {
            Id = data.EventId;
            EventCfg = ConfigCenter.ActivityShadowEventCfgColl.GetDataById(data.EventId);
            Type = EventCfg.Type;
            EventType = (EventEnum)Type;
            Complete = data.EventOk;
            IsFlag = data.IsFlag;
        }
    }

    public class MonsterShadowEvent : ShadowEvent //怪物事件
    {
        public ActivityShadowEventMonsterCfg ShadowMonsterCfg { get; private set; }
        public MonsterCfg MonsterCfg { get; private set; }
        public int MonsterId => MonsterCfg.Id;
        public int Cd { get; private set; }
        public long CurHp { get; private set; }
        public long TotalHp { get; private set; }

        private int sid = 0;

        public MonsterShadowEvent(shadowEvent data) : base(data)
        {
            ShadowMonsterCfg = ConfigCenter.ActivityShadowEventMonsterCfgColl.GetDataById(DataCenter.ActivityShadowData.Floor * 1000 + data.EventId);
            if (ShadowMonsterCfg == null)
            {
                Debug.LogError("ShadowMonsterCfg is null and data.EventId = " + data.EventId + " / floor = " + DataCenter.ActivityShadowData.Floor + " ret = " + (DataCenter.ActivityShadowData.Floor * 1000 + data.EventId));

            }
            MonsterCfg = ConfigCenter.MonsterCfgColl.GetDataById(ShadowMonsterCfg.Monster);
            long curHp = 0;
            data.DefDigest?.HpNow.TryGetValue((int)BattleTargetType.BttMonster, out curHp);
            CurHp = curHp;
            TotalHp = ConfigCenter.TemplateCfgColl.GetDataById(MonsterCfg.AttrbTemp).HpBasic;
            CurHp = CurHp < TotalHp ? CurHp : TotalHp;
            CreateSchedule(data.FightCd);
        }

        ~MonsterShadowEvent()
        {
            UnSchedule();
        }

        private void CreateSchedule(int cd)
        {
            Cd = cd;
            if (Cd == 0)
                return;
            sid = RETime.Instance.CreateSchedule(() =>
            {
                Cd--;
                if (Cd == 0)
                    UnSchedule();
            }, 1, true);
        }

        private void UnSchedule()
        {
            if (sid != 0)
            {
                RETime.Instance.UnSchedule(sid);
                sid = 0;
            }
        }

        public List<BattleObject> GetDefObjs()
        {
            var battleHeros = new List<BattleObject>();
            var bHero = new BattleObject();
            bHero.Id = MonsterId; // 怪物id
            bHero.Lv = 0; // 怪物等级
            bHero.Pos = 0; // 英雄站位
            bHero.Type = BattleTargetType.BttMonster;
            bHero.Hp = CurHp;
            var attrs = new List<BattleAttribute>();
            Dictionary<int, long> tempAttr = GetMonsterOriginAttr();
            foreach (var attr in tempAttr)
            {
                var battleAttr = new BattleAttribute();
                battleAttr.Id = attr.Key;
                battleAttr.Val = attr.Value;
                attrs.Add((battleAttr));
            }

            bHero.Attr.AddRange(attrs);
            battleHeros.Add(bHero);
            bHero.Skills.AddRange(GetBattleSkill());
            return battleHeros;
        }

        public Dictionary<int, long> GetMonsterOriginAttr()
        {
            var dict = new Dictionary<int, long>();
            // if (MonsterId > 0)
            // {
            //     MonsterCfg monsterCfg = ConfigCenter.MonsterCfgColl.GetDataById(MonsterId);
            //     TemplateCfg baseTemp = ConfigCenter.TemplateCfgColl.GetDataById(monsterCfg.AttrbTemp[0]);

            //     var tempDict = AttributeCollection.GetAttr(baseTemp);
            //     dict = AttributeCollection.MergeAttrDict(dict, tempDict);
            // }

            return dict;
        }

        public List<BattleSkill> GetBattleSkill()
        {
            List<BattleSkill> list = new List<BattleSkill>();
            MonsterCfg monsterCfg = ConfigCenter.MonsterCfgColl.GetDataById(MonsterId);
            foreach (var skillId in monsterCfg.SkillGroup)
            {
                var skill = new BattleSkill();
                skill.Id = skillId;
                skill.Lv = 1;
                list.Add(skill);
            }

            return list;
        }
    }

    public class HoleShadowEvent : ShadowEvent //魔窟事件
    {
        public HoleShadowEvent(shadowEvent data) : base(data)
        {
        }
    }

    public class BoxShadowEvent : ShadowEvent //宝箱事件
    {
        public BoxEnum BoxType { get; private set; }
        public ActivityShadowEventBoxCfg BoxCfg { get; private set; }
        public int OpenItemId { get; private set; }
        public List<Reward> Rewards { get; private set; }

        public BoxShadowEvent(shadowEvent data) : base(data)
        {
            BoxCfg = ConfigCenter.ActivityShadowEventBoxCfgColl.GetDataById(data.EventId);
            if (BoxCfg == null)
            {
                Debug.LogError("BoxCfg is null and data.EventId = " + data.EventId);
            }
            OpenItemId = BoxCfg.Item;
            Rewards = BoxCfg.Reward;
            BoxType = BoxCfg.Id == 22 ? BoxEnum.Normal : BoxEnum.Senior;
        }
    }

    public class ShopShadowEvent : ShadowEvent //流浪商人
    {
        public ShopShadowEvent(shadowEvent data) : base(data)
        {
        }
    }

    public class PvpShadowEvent : ShadowEvent //狭路相逢
    {
        public EventDefDigest PlayerInfo { get; private set; }
        public ActivityShadowEventPvpCfg pvpCfg { get; private set; }
        public int Cd { get; private set; }
        public long CurHp
        {
            get
            {
                PlayerInfo.HpNow.TryGetValue((int)BattleTargetType.BttHero, out var hp);
                return hp < TotalHp ? hp : TotalHp;
            }
        }
        public long TotalHp = 0; // 1:血量属性

        private int sid = 0;

        public PvpShadowEvent(shadowEvent data) : base(data)
        {
            int floor = DataCenter.ActivityShadowData.Floor;
            pvpCfg = ConfigCenter.ActivityShadowEventPvpCfgColl.GetDataById(floor);
            PlayerInfo = data.DefDigest;
            CreateSchedule(data.FightCd);
            if ((data.DefDigest == null || data.DefDigest.DefDigest == null || data.DefDigest.RoleDigest == null) && !Complete)
            {
                RELog.LogError("魔影地牢Pvp，对方没有数据");
                Complete = true;
            }
            TotalHp = PlayerInfo.DefDigest.Leader.Attrs[10]; //基础生命属性
        }

        ~PvpShadowEvent()
        {
            UnSchedule();
        }

        private void CreateSchedule(int cd)
        {
            Cd = cd;
            if (Cd == 0)
                return;
            sid = RETime.Instance.CreateSchedule(() =>
            {
                Cd--;
                if (Cd == 0)
                    UnSchedule();
            }, 1, true);
        }

        private void UnSchedule()
        {
            if (sid != 0)
            {
                RETime.Instance.UnSchedule(sid);
                sid = 0;
            }
        }

        public List<BattleObject> CreateBattleHeroData()
        {
            var data = PlayerInfo.DefDigest;
            var battleHeros = new List<BattleObject>();
            var bHero = new BattleObject();
            int pos = 0;

            return battleHeros;
        }

        private int CreateBattlePetData(UpPet data, List<BattleObject> battleHeros, int pos)
        {
            return pos + 1;
        }

        private void CreatePvpHelpPetData(UpPet data, List<BattleObject> battleHeros, int heroPos)
        {
       
        }

        // 创建2号助战宠物数据
        public static void CreateBattleHelpPetData2(UpPet data, List<BattleObject> battleHeros, int heroPos)
        {
          
        }

    }
}