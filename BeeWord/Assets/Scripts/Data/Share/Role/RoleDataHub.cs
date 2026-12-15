using Qd.Proto;
using Slot.Config;
using Google.Protobuf;
using System.Collections.Generic;
using SP.Framework;
using System.Diagnostics;
using System;
using Google.Protobuf.Collections;

namespace Slot.Data 
{
    #region 属性计算数据结构
    public enum AttrOwnerType
    {
        Character = 1,
        Pet = 2,
        Monster = 3,
        GemBook = 4,
    }

    public abstract class AttributeBase
    {
        public int AttrId { get; private set; }
        public AttributesCfg AttrConfig { get; private set; }
        public AttrOwnerType OwnerType { get; private set; }

        public AttributeBase(int attrId, AttrOwnerType ownerType)
        {
            AttrId = attrId;
            OwnerType = ownerType;
            AttrConfig = ConfigCenter.AttributesCfgColl.GetDataById(AttrId);
        }

        public virtual long GetValue() { return 0; }

    }
    #endregion

    /// <summary>
    /// 养成属性
    /// </summary>
    public class AttributeRaise : AttributeBase
    {
        private long attrValue;

        public AttributeRaise(int id, AttrOwnerType ownerType) : base(id, ownerType) { }

        public override long GetValue()
        {
            return attrValue;
        }

        public void AddValue(long value)
        {
            attrValue += value;
        }

        public void ReduceValue(long value)
        {
            attrValue -= value;
            if (attrValue < 0) attrValue = 0;
        }

        public void SetValue(long value)
        {
            attrValue = value;
        }

        public void Reset()
        {
            attrValue = 0;
        }
    }



    public class RoleDataHub : BaseData 
    {
        public Role CurRole { get; private set; }
        public ExRoleDigest ExRoleDigest { get; private set; }
        public bool FirstRename { get; private set; }
        public bool FirstLogin { get; private set; }
        public int RoleLv { get; private set; }
        public int LastRoleLv { get; private set; }
        public int ZoneId { get; private set; } // 赛区

        public long Power { get; private set; } // 玩家当前总战力值

        public long TodayZeroAt { get; private set; } //今天零点的时间戳

        // 锻造台数据
        public int SlotLv { get; private set; } //锻造台等级
        public long LastUpAt { get; set; } //锻造台时间的时间戳
        //public int LastUpTaskIndex { get; set; } //最近升级任务达成阶段，0：还没开始达成任务 >0 达成第N阶段任务
        // public long LastAddPkEqId { get; private set; } //最近产出的装备id
        public long LastWatchAt { get; set; } //锻造台加速 广告cd时间


        // public int CurRoleId { get; private set; } // 当前角色id


        private Dictionary<int, long> unlockAwardRecord = new();

        private Action SendSyncCampDigestAct;
        private List<AttributeRaise> attrs = new List<AttributeRaise>();
        public MapField<int, long> PbAttrs { get; private set; }

        public int CurHeroId { get; private set; } = 1; // 当前选择的英雄Id

        public string GuideInfo { get; private set; }
        public int TotalLoginDay { get; private set; }


        protected override void ClearData()
        {
            if (attrs != null)
                attrs.Clear();
        }

        public int GetCurHeroId()
        {
            return CurHeroId;
        }

        public override void HandleSync(RspSync syncData) 
        {
            CurRole = syncData.RoleMgr.Digest;
            ZoneId = syncData.RoleMgr.ZoneId;
            RoleLv = syncData.Leader.Lv;
            CurHeroId = syncData.Leader.LeaderId;
            LastRoleLv = RoleLv;

            // 锻造台数据
            SlotLv = syncData.Forging.Lv;
            ForgelevelCfg data = ConfigCenter.ForgelevelCfgColl.GetDataById(SlotLv);
            if (syncData.Forging.LastUpAt > 0)
                LastUpAt = syncData.Forging.LastUpAt + data.ConsumeTime;
            else
                LastUpAt = syncData.Forging.LastUpAt;
            //LastUpTaskIndex = syncData.Forging.LastUpTaskIndex;
            // LastAddPkEqId = syncData.Forging.LastAddPkEqId;
            int cfgCdTime = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.forge_lv_ad_cd).Value;
            LastWatchAt = syncData.Forging.LastWatchAt + cfgCdTime;


            unlockAwardRecord.Clear();
            foreach (var pair in syncData.Leader.UnLockIds)
            {
                unlockAwardRecord.Add(pair.Key, pair.Value);
            }

            //引导步骤从服务器获取
            GuideInfo = syncData.RoleMgr.BeginGuideSteps;

            ExRoleDigest = syncData.RoleMgr.ExRoleDigest;
            FirstRename = syncData.RoleMgr.Settings.IsFirstChangeName;
            FirstLogin = syncData.RoleMgr.ExtStatus.IsTodayFirstLogin;
            TodayZeroAt = syncData.RoleMgr.ExtStatus.TodayZeroAt;
            TotalLoginDay = syncData.RoleMgr.ExtStatus.LoginDay;
            //var data = syncData.RoleMgr.ExtStatus;
            //if (data.LoginDay == 0 && data.IsTodayFirstLogin) //首次注册
            //{
            //    TrackEventUtil.TrackEvent(TrackEventUtil.first_registration);
            //} 
            //var biData = syncData.BiMgr?.Afs;
            //if (biData != null) {
            //    if (data.IsTodayFirstLogin && biData.TryGetValue(8, out var value1) && value1 != 1000) //1日留存打点
            //    {
            //        TrackEventUtil.TrackEvent(TrackEventUtil.retention_day_1);
            //    } 

            //    if (data.IsTodayFirstLogin && biData.TryGetValue(8, out var value2) && value2 != 1000) //3日留存打点
            //    {
            //        TrackEventUtil.TrackEvent(TrackEventUtil.retention_day_3);
            //    }

            //    if (data.IsTodayFirstLogin && biData.TryGetValue(8, out var value3) && value3 != 1000) //5日留存打点
            //    {
            //        TrackEventUtil.TrackEvent(TrackEventUtil.retention_day_5);
            //    }

            //    if (data.IsTodayFirstLogin && biData.TryGetValue(8, out var value4) && value4 != 1000) //7日留存打点
            //    {
            //        TrackEventUtil.TrackEvent(TrackEventUtil.retention_day_7);
            //    }
            //}
            CheckSpdRed();
        }


        public override void AfterSync()
        {
            string oldName = CurRole.Name;
            if (oldName.Contains("<#"))
            {
                string newName = "";
                int indexBegin = oldName.IndexOf("<");
                int indexEnd = oldName.IndexOf(">");
                if (indexEnd - indexBegin == 8 || indexEnd - indexBegin == 10)
                {
                    newName = oldName.Remove(indexBegin, indexEnd - indexBegin + 1);
                }
                else
                {
                    newName = oldName.Replace("<#", "");
                }

                var data = new ReqGmChangeName();
                data.Name = newName;
                ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGmChangeName, data);
            }
            StoragePlayerInfo();

            var attrCfgs = ConfigCenter.AttributesCfgColl.DataItems;
            for(int i = 0; i < attrCfgs.Count; i++) 
            {
                var attr = attrCfgs[i];
                var attrData = new AttributeRaise(attr.Id, AttrOwnerType.Character);
                attrData.SetValue(0);
                attrs.Add(attrData);
            }

            SendSyncCampDigest();
        }

        public void SendSyncCampDigest()
        {
            SendSyncCampDigestAct?.Invoke();
        }

        public void SetSyncCampDigestAction(Action action)
        {
            SendSyncCampDigestAct = action;
        }

        // 玩家当前最新属性
        public Dictionary<int, long> GetRoleAttrs()
        {
            Dictionary<int, long> attrs = new Dictionary<int, long>();
            foreach (var attr in this.attrs)
            {
                attrs.Add(attr.AttrId, attr.GetValue());
            }
            return attrs;
        }

        public void AddAttrs(Dictionary<int, long> addAttrs)
        {
            if (addAttrs == null) return;

            foreach (var attr in addAttrs)
            {
                int attrId = attr.Key;
                long attrValue = attr.Value;
                var oldAttr = attrs.Find(r => r.AttrId == attrId);
                if (oldAttr == null)
                {
                    oldAttr = new AttributeRaise(attr.Key, AttrOwnerType.Character);
                    oldAttr.SetValue(attr.Value);
                    attrs.Add(oldAttr);
                }
                else
                {
                    oldAttr.AddValue(attrValue);
                }
            }
        }

        public void ReduceAttrs(Dictionary<int, long> addAttrs)
        {
            if (addAttrs == null) return;

            foreach (var attr in addAttrs)
            {
                int attrId = attr.Key;
                long attrValue = attr.Value;
                var oldAttr = attrs.Find(r => r.AttrId == attrId);
                if (oldAttr != null)
                {
                    oldAttr.ReduceValue(attrValue);
                }
            }
        }

        public bool HasGetUnLockAward(int functionId)
        {
            return unlockAwardRecord.TryGetValue(functionId, out var timeStamp) && timeStamp > 0;
        }

        private void SetUnLockAward(int functionId)
        {
            unlockAwardRecord.TryAdd(functionId, 1);
        }

        public AttributeRaise GetAttrById(int attrId)
        {
            foreach (var data in attrs)
            {
                if (data.AttrId == attrId)
                    return data;
            }

            return null;
        }

        public long GetAttrValueById(int attrId)
        {
            AttributeRaise data = GetAttrById(attrId);
            if (data == null)
                return 0;
            return data.GetValue();
        }

        public void ResetAttrsValue()
        {
            foreach (var data in attrs)
            {
                data.Reset();
            }
        }

        #region 锻造台

        public void SetSlotLv(int lv)
        {
            if (SlotLv != lv)
            {
                SlotLv = lv;
                //DataCenter.GuildData.ClearSelfHelpData(SlotLv);
                DataEvent.EquipContainer.TriggerEvent(EquipEventType.SlotUpgrade);
                DataEvent.TitleTaskContainer.TriggerEvent<TitleTaskType, int>(TitleTaskEventType.DoTask, TitleTaskType.ForgeLevelTask, SlotLv);
                DataEvent.ActivityTaskContainer.TriggerEvent(ActivityEventType.DoTask, ActivityTaskType.ForgeLevelTask, SlotLv);
                // DataEvent.MainTaskContainer.TriggerEvent(MainTaskEventType.DoTask, MainTaskType.ForgeLevelTask, SlotLv);
                //DataEvent.DailyDoTaskContainer.TriggerEvent<MainTaskType, int>(DailyTaskEventType.DoTask, MainTaskType.ForgeLevelTask, SlotLv);
            }
        }

        /// <summary>
        /// 获取锻造台升级时间搓
        /// </summary>
        /// <returns></returns>
        public long GetSlotLastUpAt()
        {
            //if (LastUpAt <= 0)
            //    return LastUpAt;
            //if (!DataCenter.GuildData.HaveGuild)
            //    return LastUpAt;
            //int time = DataCenter.GuildData.GetSelfHelpTime();
            //if (time > 0)
            //    return LastUpAt - time;
            return LastUpAt;
        }

        #endregion

        protected override void InitEventListener() 
        {
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRoleInfo, HandleRspRoleInfo);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspChangeName, HandleRspChangeName);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspChangeAvatar, HandleRspChangeAvatar);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGmChangeName, HandleRspGMChangeName); 
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGetUnLockAward, HandleGetUnLockAward);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncCampDigest, HandleSyncCampDigest);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncLeader, HandleSyncLeader);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSelectLeader, HandleSelectLeader);
        }

        protected override void RemoveEventListener() 
        {
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRoleInfo, HandleRspRoleInfo);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspChangeName, HandleRspChangeName);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspChangeAvatar, HandleRspChangeAvatar);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGmChangeName, HandleRspGMChangeName); 
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGetUnLockAward, HandleGetUnLockAward);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncCampDigest, HandleSyncCampDigest);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncLeader, HandleSyncLeader);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSelectLeader, HandleSelectLeader);
        }

        // 换职业，切换英雄id
        private void HandleSelectLeader(IMessage message)
        {
            var data = message as RspSelectLeader;
            if (data.Status != 0) return;
            int heroId = data.LeaderId;
            if (heroId != CurHeroId)
            {
                CurHeroId = heroId;
                DataEvent.MainContainer.TriggerEvent(MainDataType.HeroChange, heroId);
            }
        }

        private void HandleSyncLeader(IMessage message)
        {
            var data = message as RspSyncLeader;
            if (data.Status != 0) return;
            int nowLevel = data.Lv;
            if (nowLevel > RoleLv)
            {
                for (int i = nowLevel; i > RoleLv; i--)
                {
                    var cfg = ConfigCenter.PlayerLevelCfgColl.GetDataById(i);
                    int juiceNum = cfg?.JuiceReward ?? 0;
                    DataCenter.BagData.AddItem(ItemConst.TalentTreeAttrItemId, juiceNum);
                }

                RoleLv = nowLevel;
                DataEvent.MainContainer.TriggerEvent(MainDataType.PlayerUP, nowLevel);
                DataEvent.ActivityTaskContainer.TriggerEvent(ActivityEventType.DoTask, ActivityTaskType.CharacterLevelTask, 1);
                DataEvent.TitleTaskContainer.TriggerEvent(TitleTaskEventType.DoTask, TitleTaskType.CharacterLevelTask, RoleLv);
                // DataEvent.MainTaskContainer.TriggerEvent(MainTaskEventType.DoTask, MainTaskType.CharacterLevelTask, RoleLv);
                SendSyncCampDigest();
            }

            int heroId = data.LeaderId;
            if (heroId != CurHeroId)
            {
                CurHeroId = heroId;
                DataEvent.MainContainer.TriggerEvent(MainDataType.HeroChange, heroId);
            }
        }

        private void HandleSyncCampDigest(IMessage message)
        {
            var data = message as RspSyncCampDigest;
            if (data.Status != 0) return;

            ResetAttrsValue();
            Power = data.Digest.Power;
            PbAttrs = data.Digest.Leader.Attrs;
            foreach (var attr in data.Digest.Leader.Attrs)
            {
                AttributeRaise attrData = GetAttrById(attr.Key);
                if (attrData == null)
                {
                    attrData = new AttributeRaise(attr.Key, AttrOwnerType.Character);
                    attrData.SetValue(attr.Value);
                    attrs.Add(attrData);
                }
                else
                {
                    attrData.SetValue(attr.Value);
                }

                //UnityEngine.Debug.LogError($"attr.AttrId: {attrData.AttrId}    attrData.GetValue():{attrData.GetValue()} ");
            }
        }

        private void HandleGetUnLockAward(IMessage message)
        {
            var data = message as RspGetUnLockAward;
            if (data?.Status != 0)
            {
                return;
            }
            DataUtils.AddReward(data.Rewards);
            SetUnLockAward(data.Id);
        }

        private void CheckSpdRed()
        {
        }

        private void HandleRspRoleInfo(IMessage message)
        {
            var data = message as RspRoleInfo;
            if (data == null || data.RoleDigest.RoleId != CurRole.Id) 
            {
                return;
            }
            ExRoleDigest = data.ExRoleDigest;
        }

        private void HandleRspGMChangeName(IMessage message) {
            var data = message as RspGmChangeName;
            if (data.Status == 0) {
                CurRole.Name = data.Name;
            }
        }

        private void HandleRspChangeName(IMessage message) {
            var data = message as RspChangeName;
            if (data.Status == 0) 
            {
                CurRole.Name = data.Name;
                if (!FirstRename)
                    DataCenter.BagData.ReduceItem(ItemConst.DiamondId, ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.rename_consume).Value);
                FirstRename = false;
            }
        }

        private void HandleRspChangeAvatar(IMessage message) {
            var data = message as RspChangeAvatar;
            if (data.Status == 0) {
                CurRole.Logo = data.AvatarId;
            }
        }  

        private void StoragePlayerInfo()
        {
        }
    }
}