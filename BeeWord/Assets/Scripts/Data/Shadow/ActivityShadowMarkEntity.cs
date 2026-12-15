using System.Collections.Generic;
using Slot.Config;
using Qd.Proto;
using SP.Base;

namespace Slot.Data
{
    public class MarkEntity
    {
        public int EnemyLv { get; private set; } //敌人等级
        public string EnemyName //敌人名称
        {
            get
            {
                return "";
            }
        }
        public int Layer { get; private set; } //所在层数
        public int FinderRoleId { get; private set; } //发布者Id
        public string FinderName { get; private set; } //发布者者名称
        public int Cd { get; private set; } //挑战倒计时
        public long Time { get; private set; } //发布时间
        public bool IsSelf { get; private set; } //发布协助的是否是自己
        public long CurHp { get; private set; } //当前血量
        public long TotalHp { get; private set; } //总血量
        public MarkEnum MarkType { get; set; } //敌人类型
        public List<Reward> KillRewards { get; private set; } //击杀奖励
        public CampDigestDetail CharacterDetail { get; private set; } //pvp详细信息
        public Qd.Proto.RoleDigest CharacterInfo { get; private set; } //pvp玩家信息
        public ActivityShadowEventCfg EventCfg { get; private set; }
        public MonsterCfg MonsterCfg { get; private set; } //pve
        public ActivityShadowEventMonsterCfg EventMonsterCfg { get; private set; }
        public ActivityShadowEventPvpCfg EventPvpCfg { get; private set; }

        private int sid;

        public MarkEntity(ActShadowDefFlag data)
        {
            Layer = data.Floor;
            IsSelf = data.RoleId == DataCenter.RoleData.CurRole.Id;
            EventCfg = ConfigCenter.ActivityShadowEventCfgColl.GetDataById(data.EvenId);
            FinderRoleId = data.RoleId;
            Time = data.CreateAt;
            if (EventCfg.Type == (int)ShadowEvent.EventEnum.Monster)
            {
                MarkType = MarkEnum.Pve;
                EventMonsterCfg = ConfigCenter.ActivityShadowEventMonsterCfgColl.GetDataById(data.Floor * 1000 + data.EvenId);
                EnemyLv = EventMonsterCfg.Lv;
                KillRewards = EventMonsterCfg.RewardKillhelped;
                CurHp = data.DefHpTargets[(int)BattleTargetType.BttMonster];
                TotalHp = data.DefMaxHpTargets[(int)BattleTargetType.BttMonster];
                MonsterCfg = ConfigCenter.MonsterCfgColl.GetDataById(EventMonsterCfg.Monster);
            }
            else
            {
                MarkType = MarkEnum.Pvp;
                CharacterDetail = data.CampDigest;
                EventPvpCfg = ConfigCenter.ActivityShadowEventPvpCfgColl.DataItems[0];
                EnemyLv = CharacterDetail.Leader.LeaderLv;
                KillRewards = EventPvpCfg.RewardKillhelped;
                CurHp = data.DefHpTargets[(int)BattleTargetType.BttHero];
                TotalHp = data.DefMaxHpTargets[(int)BattleTargetType.BttHero];
            }
        }

        public MarkEntity(MonsterShadowEvent data)
        {
            Layer = DataCenter.ActivityShadowData.Floor;
            IsSelf = true;
            EventCfg = data.EventCfg;
            FinderRoleId = DataCenter.RoleData.CurRole.Id;
            MarkType = MarkEnum.Pve;
            EnemyLv = data.ShadowMonsterCfg.Lv;
            KillRewards = data.ShadowMonsterCfg.RewardKillhelped;
            CurHp = data.CurHp;
            TotalHp = data.TotalHp;
            MonsterCfg = data.MonsterCfg;
            EventMonsterCfg = data.ShadowMonsterCfg;
        }

        public MarkEntity(PvpShadowEvent data)
        {
            Layer = DataCenter.ActivityShadowData.Floor;
            IsSelf = true;
            EventCfg = data.EventCfg;
            FinderRoleId = DataCenter.RoleData.CurRole.Id;
            MarkType = MarkEnum.Pvp;
            CharacterDetail = data.PlayerInfo.DefDigest;
            CharacterInfo = data.PlayerInfo.RoleDigest;
            var eventPvpCfg = ConfigCenter.ActivityShadowEventPvpCfgColl.DataItems[0];
            EnemyLv = CharacterDetail.Leader.LeaderLv;
            KillRewards = eventPvpCfg.RewardKillhelped;
            CurHp = data.CurHp;
            TotalHp = data.TotalHp;
            EventPvpCfg = data.pvpCfg;
        }

        public void SetCd(IDictionary<int, int> data)
        {
            if (data.TryGetValue(FinderRoleId, out var value))
            {
                CreateSchedule(value);
            }
        }

        public void SetRoleInfo(IDictionary<int, Qd.Proto.RoleDigest> data)
        {
            if (MarkType == MarkEnum.Pvp && data.TryGetValue(CharacterDetail.RoleId, out var value1))
            {
                CharacterInfo = value1;
            }

            if (data.TryGetValue(FinderRoleId, out var value2))
            {
                FinderName = value2.Name;
            }
        }

        ~MarkEntity()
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

        public List<BattleObject> CreatePveData()
        {
            var battleHeros = new List<BattleObject>();
            var bHero = new BattleObject();
            bHero.Id = MonsterCfg.Id; // 怪物id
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
            // if (MonsterCfg.Id > 0)
            // {
            //     MonsterCfg monsterCfg = ConfigCenter.MonsterCfgColl.GetDataById(MonsterCfg.Id);
            //     TemplateCfg baseTemp = ConfigCenter.TemplateCfgColl.GetDataById(monsterCfg.AttrbTemp[0]);

            //     var tempDict = AttributeCollection.GetAttr(baseTemp);
            //     dict = AttributeCollection.MergeAttrDict(dict, tempDict);
            // }

            return dict;
        }

        public List<BattleSkill> GetBattleSkill()
        {
            List<BattleSkill> list = new List<BattleSkill>();
            MonsterCfg monsterCfg = ConfigCenter.MonsterCfgColl.GetDataById(MonsterCfg.Id);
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

    public class AssistEntity
    {
        public int RoleId { get; private set; }
        public Qd.Proto.RoleDigest RoleInfo { get; private set; }
        public int HeadId { get; private set; }
        public string Name { get; private set; }
        public int Title { get; private set; }
        public long Dmg { get; private set; }

        public AssistEntity(ActShadowDefFlagLog data)
        {
            RoleId = data.HelpRoleInfo.RoleId;
            RoleInfo = data.HelpRoleInfo;
            HeadId = RoleInfo.Avatar;
            Name = RoleInfo.Name;
            Title = RoleInfo.Title;
            Dmg = data.Damage;
        }
    }
}