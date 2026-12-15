using Qd.Proto;
using Slot.Config;
using Google.Protobuf;
using System.Collections.Generic;
using SP.Base;
using UnityEngine;
using System;

namespace Slot.Data
{
    /// <summary>
    /// 主角阶级
    /// </summary>
    public class PlayerAdvanceDataHub : BaseData
    {
        public int AdvancedId { get; private set; }  // 当前阶级配置id
        public long Exp { get; private set; }  // 当前累积经验
        public long BlackSoul { get; private set; }  // 黑色恶魔残魂数量
        public int BlackSoulItemId { get; private set; }  // 黑色恶魔残魂道具id
        public long RedSoul { get; private set; }  // 红色恶魔残魂数量
        public int RedSoulItemId { get; private set; }  // 红色恶魔残魂道具id
        public int DailyCoreTimes { get; private set; }  // 今日已使用魔核次数
        public int DailyCoreMaxTimes { get; private set; }  // 今日魔核最大次数
        public long LastOutputAt { get; private set; } // 上次挂机产出时间戳
        public PlayerAdvanceCfg CurAdvanceCfg { get; private set; } // 当前阶级的配置表


        private Dictionary<int, long> advanceConvertDic; // 就魔核消耗数据

        private int sId;

        protected override void InitData()
        {
            CurAdvanceCfg = null;
            if (advanceConvertDic == null) advanceConvertDic = new Dictionary<int, long>();
            else advanceConvertDic.Clear();
        }

        protected override void ClearData()
        {
            RemoveTime();
        }


        public override void HandleSync(RspSync syncData)
        {
            SetData(syncData.PlayerAdvanceMgr);
        }

        private void SetData(PlayerAdvanceMgr data)
        {
            if (data == null) return;
            AdvancedId = data.AdvanceId;
            Exp = data.Exp;
            BlackSoul = data.BlackSoul;
            BlackSoulItemId = data.BlackSoulItemId;
            RedSoul = data.RedSoul;
            RedSoulItemId = data.RedSoulItemId;
            DailyCoreTimes = data.DailyCoreTimes;
            DailyCoreMaxTimes = data.DailyCoreMaxTimes;
            LastOutputAt = data.LastOutputAt;
            CurAdvanceCfg = ConfigCenter.PlayerAdvanceCfgColl.GetDataById(AdvancedId);

            //RELog.LogWarning($"当前服务器更新黑魂数量:{BlackSoul}    红色残魂数量:{RedSoul}     time:{DataUtils.GetClientUTCTime()}");

            StartHangUpTime();
            CheckStageRedPoint();
        }

        /// <summary>
        /// 检测是否可以进阶/升阶, 检测的是现有经验是否可以升级
        /// </summary>
        /// <param name="progress"></param>
        /// <returns></returns>
        public bool CheckCanStage(out float progress)
        {
            progress = 1;
            long curExp = Exp;
            int nextAdvanceId = AdvancedId + 1;
            var nextCfg = ConfigCenter.PlayerAdvanceCfgColl.GetDataById(nextAdvanceId);
            bool isMax = nextCfg == null;
            if (isMax) return false;

            long nextNeedExp = nextCfg?.Exp ?? 0;
            long ownExp = curExp - CurAdvanceCfg.Exp;
            long needExp = nextNeedExp - CurAdvanceCfg.Exp;
            progress = ownExp * 1.0f / needExp;
            if(progress > 1) progress = 1;
            return ownExp >= needExp;
        }
        
        /// <summary>
        /// 检测是否可以进阶/升阶, 检测的是现有经验加已有的经验球的经验是否可以升级
        /// </summary>
        /// <returns></returns>
        public bool CheckCanStageIncludeExpBall()
        {
            long curExp = Exp;
            int nextAdvanceId = AdvancedId + 1;
            var nextCfg = ConfigCenter.PlayerAdvanceCfgColl.GetDataById(nextAdvanceId);
            bool isMax = nextCfg == null;
            if (isMax) return false;

            long nextNeedExp = nextCfg?.Exp ?? 0;
            long ownExp = curExp - CurAdvanceCfg.Exp;
            long needExp = nextNeedExp - CurAdvanceCfg.Exp;
            return ownExp + BlackSoul + RedSoul >= needExp;
        }

        public void AddConvertOldItem(int itemId, long num)
        {
            if (advanceConvertDic.ContainsKey(itemId))
            {
                advanceConvertDic[itemId] = num;
            }
            else
            {
                advanceConvertDic.Add(itemId, num);
            }
        }

        private void StartHangUpTime()
        {
            int interTime = CurAdvanceCfg.OutputTime;
            int addItemNum = CurAdvanceCfg.Output;
            long limitOutPut = CurAdvanceCfg.OutputLimit;
            int blackSoulItemId = BlackSoulItemId;
            RemoveTime();
            sId = RETime.Instance.CreateSchedule(() =>
            {
                if (BlackSoul == limitOutPut) return;
                BlackSoul += addItemNum;
                if (BlackSoul > limitOutPut)
                {
                    BlackSoul = limitOutPut;
                    return;
                }
            }, interTime, true);
        }

        private void RemoveTime()
        {
            if (sId > 0)
            {
                RETime.Instance.UnSchedule(sId);
                sId = 0;
            }
        }

        private void CheckStageRedPoint()
        {
            if (!DataUtils.CheckModuleIsOpen((int)FunctionType.Arena))
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.PlayerAdvanceCanStage);
                return;
            }
            bool canStage = CheckCanStageIncludeExpBall();
            if (canStage)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.PlayerAdvanceCanStage);
            }
            else
            { 
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.PlayerAdvanceCanStage);
            }
            int itemId = CurAdvanceCfg.ItemId;
            long ownNum = DataCenter.BagData.GetItemNum(itemId);
            if (DailyCoreTimes < DailyCoreMaxTimes && ownNum > 0)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.PlayerAdvanceCanUseItem);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.PlayerAdvanceCanUseItem);
            }

            if (BlackSoul >= CurAdvanceCfg.OutputLimit)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.PlayerAdvanceExpLimit);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.PlayerAdvanceExpLimit);
            }
        }

        protected override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspPlayerAdvanceSync, HandleRspPlayerAdvanceSync);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspPlayerAdvanceUse, HandleRspPlayerAdvanceUse);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspPlayerAdvanceCore, HandleRspPlayerAdvanceCore);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspPlayerAdvanceLvUp, HandleRspPlayerAdvanceLvUp);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspPlayerAdvanceConvert, HandleRspPlayerAdvanceConvert);
        }

        protected override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspPlayerAdvanceSync, HandleRspPlayerAdvanceSync);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspPlayerAdvanceUse, HandleRspPlayerAdvanceUse);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspPlayerAdvanceCore, HandleRspPlayerAdvanceCore);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspPlayerAdvanceLvUp, HandleRspPlayerAdvanceLvUp);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspPlayerAdvanceConvert, HandleRspPlayerAdvanceConvert);
        }
        
        private void HandleTimeTick()
        {
            CheckStageRedPoint();
        }

        private void HandleRspPlayerAdvanceSync(IMessage message)
        {
            var data = message as RspPlayerAdvanceSync;
            SetData(data.Data);
        }

        private void HandleRspPlayerAdvanceUse(IMessage message)
        {
            var data = message as RspPlayerAdvanceUse;
            if (data.Status != 0) return;
            SetData(data.Data);
        }

        private void HandleRspPlayerAdvanceCore(IMessage message)
        {
            var data = message as RspPlayerAdvanceCore;
            if (data.Status != 0) return;

            var itemId = CurAdvanceCfg.ItemId;
            DataCenter.BagData.ReduceItem(itemId, 1);

            SetData(data.Data);
        }

        private void HandleRspPlayerAdvanceLvUp(IMessage message)
        {
            var data = message as RspPlayerAdvanceLvUp;
            if (data.Status != 0) return;
            SetData(data.Data);
            DataCenter.RoleData.SendSyncCampDigest();
            DataEvent.MainTaskContainer.TriggerEvent(MainTaskEventType.DoTask, MainTaskType.CharacterLevelTask, data.Data.AdvanceId);
        }

        private void HandleRspPlayerAdvanceConvert(IMessage message)
        {
            var data = message as RspPlayerAdvanceConvert;
            if (data.Status != 0) return;

            foreach (var item in advanceConvertDic)
            {
                DataCenter.BagData.ReduceItem(item.Key, item.Value);
            }

            advanceConvertDic.Clear();
            SetData(data.Data);
        }
    }
}