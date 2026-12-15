using System;
using System.Collections.Generic;
using System.Security.Policy;
using Slot.Config;
using Qd.Proto;
using SP.Base;
using UnityEngine;

namespace Slot.Data {

    public class GuildRoleEntity 
    {
        public int RoleId { get; private set; }
        public int Level { get; private set; }
        public int ServerId { get; private set; }
        public int HeadId { get; private set; }
        public string Name { get; private set; }
        public OnlineType State { get; private set; } // 在线状态
        public long OfflineTime { get; private set; } // 离线时间
        public long ApplyTime { get; private set; } // 申请时间
        public long Power { get; private set; } // 玩家实力
        public long JoinTime { get; private set; } // 加入时间
        public int DailyContrib { get; private set; }
        public int WeeklyContrib { get; private set; }
        public int Position { get; private set; }
        public int Title { get; private set; } // 称号
        private GuildRoleEntity()
        {
        }

        public GuildRoleEntity(GuildRoleDigest data)
        {
            RoleId = data.RoleId;
            ServerId = data.Sid;
            Level = data.LeaderLv;
            Name = data.Name;
            Power = data.Power;
            HeadId = data.Avatar;
            State = (OnlineType)data.Status;
            OfflineTime = data.LastOfflineTime;
            ApplyTime = data.OpTime;
            DailyContrib = data.DailyContrib;
            WeeklyContrib = data.WeeklyContrib;
            JoinTime = data.JoinTime;
            Position = data.Position;
            Title = data.Title;
            if (HeadId == 0)
            {
                RELog.LogWarning("同步数据头像为0");
                HeadId = 1;
            }
        }

        public void SetPosition(int pos)
        {
            Position = pos;
        }

        public void SetDailyContrib(int value)
        {
            DailyContrib = value;
        }

        public void SetWeeklyContrib(int value)
        {
            WeeklyContrib = value;
        }

    }
}