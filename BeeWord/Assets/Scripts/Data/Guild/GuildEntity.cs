using System;
using System.Collections.Generic;
using System.Security.Policy;
using Slot.Config;
using Qd.Proto;
using SP.Base;
using UnityEngine;

namespace Slot.Data
{
    public class GuildEntity
    {
        public long Id { get; private set; }
        public string Name { get; private set; }
        public int Logo { get; private set; }
        public int Level { get; private set; }
        public long Exp { get; private set; }
        public long Power { get; private set; }
        public string Notice { get; private set; }
        public GuildJoinType JoinType { get; private set; }
        public long PresidentId { get; private set; }
        public List<long> VicePresidentId { get; private set; }
        public List<GuildRoleEntity> Members { get; private set; }
        public List<GuildRoleEntity> Applies { get; private set; }
        public GuildRoleEntity LeaderRoleEntity { get; private set; }
        public GuildRoleEntity SelfRoleEntity { get; private set; }
        public int BossMonsterId { get; private set; }
        public int BossLevel { get; private set; }
        public long BossDailyDmg { get; private set; }
        public long ServerId { get; private set; }
        public int MaxMemberCount { get; private set; }
        public int MemberCount { get; private set; } // 当前成员数量
        public string LeaderName { get; private set; } // 会长名字
        public int Title;
        public IList<long> ApplyRoleIds { get; private set; }

        public GuildEntity()
        {
        }

        public void SetData(Guild data)
        {
            Id = data.Id;
            Name = data.Name;
            JoinType = (GuildJoinType)data.Type;
            Logo = data.IconId;
            Level = data.Lv;
            Exp = data.Exp;
            Notice = data.Notice;
            Power = data.Power;
            PresidentId = data.Boss;
            ServerId = data.Sid;
            MaxMemberCount = data.MaxNum;
            SetBossLevel(data.BossLv);
            SetBossDailyDmg(data.BossDailyDmg);
            VicePresidentId = new List<long>();

            if (Members == null) Members = new List<GuildRoleEntity>();
            else Members.Clear();
            if (Applies == null) Applies = new List<GuildRoleEntity>();
            else Applies.Clear();
            if (ApplyRoleIds == null) ApplyRoleIds = new List<long>();
            else ApplyRoleIds.Clear();

            var vices = data.Vice;
            if (vices != null)
            {
                for (int i = 0; i < vices.Count; i++)
                { 
                    var vice = vices[i];
                    VicePresidentId.Add(vice);
                }
            }

            var members = data.Members;
            if (members != null)
            {
                for (int i = 0; i < members.Count; i++)
                {
                    var member = members[i];
                    var memberRole = new GuildRoleEntity(member);
                    Members.Add(memberRole);
                    if (memberRole.RoleId == PresidentId) LeaderRoleEntity = memberRole;
                    if (memberRole.RoleId == DataCenter.RoleData.CurRole.Id) SelfRoleEntity = memberRole;
                }
            }

            var applies = data.Applies;
            if (applies != null)
            {
                for (int i = 0; i < applies.Count; i++)
                {
                    var apply = applies[i];
                    Applies.Add(new GuildRoleEntity(apply));
                    ApplyRoleIds.Add(apply.RoleId);
                }
            }

            if (LeaderRoleEntity == null)
            {
                LeaderRoleEntity = SelfRoleEntity;
                RELog.LogError($"公会成员数据中找不到会长角色数据, roleId = {DataCenter.RoleData.CurRole.Id}  会长Id = {PresidentId}");
            }
        }

        public GuildEntity(GuildDigest data) : this()
        {
            Id = data.GuildId;
            Name = data.Name;
            Logo = data.IconId;
            JoinType = (GuildJoinType)data.Type;
            Level = data.Lv;
            MemberCount = data.Num;
            Notice = data.Notice;
            ServerId = data.Sid;
            Power = data.Power;
            LeaderName = data.BossName;
            ApplyRoleIds = data.Applies;
            MaxMemberCount = data.MaxNum;
        }

        public void RemoveMember(int roleId)
        {
            var member = Members.Find(m => m.RoleId == roleId);
            if (member != null) Members.Remove(member);
        }

        public void SetName(string name)
        {
            this.Name = name;
        }

        public void SetNotice(string notice)
        {
            this.Notice = notice;
        }

        public void SetJoinType(int type)
        {
            this.JoinType = (GuildJoinType)type;
        }

        public void SetIcon(int icon)
        {
            Logo = icon;
        }

        public void SetExp(long value)
        {
            this.Exp = value;
        }

        public void SetLv(int value)
        {
            this.Level = value;
        }

        public void SetBossLevel(int bossLevel)
        {
            if (bossLevel == 0) bossLevel = 1;
            BossLevel = bossLevel;
            var cfg = ConfigCenter.GuildBossCfgColl.DataItems[bossLevel];
            BossMonsterId = cfg.MonsterId;
        }

        public void SetBossDailyDmg(long dmg)
        {
            BossDailyDmg = dmg;
        }

        public int GetOnLineMemberCount()
        {
            int num = 0;
            for (int i = 0; i < Members.Count; i++)
            {
                var member = Members[i];
                if (member.State == OnlineType.Online) num++;
            }
            return num;
        }

    }
}