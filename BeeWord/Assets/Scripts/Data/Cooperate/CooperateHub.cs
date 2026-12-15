using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using System.Collections.Generic;

namespace Slot.Data {

    public enum CooperaBattleType
    {
        Free = 1,
        Ad,     //广告
        Help,   //协力
    }

    public class CooperateHub : BaseData 
    {
        /// <summary>免费合作模式次数</summary>
        public int FreeCoopTime = 10;//ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.FreeCoopTime).Value;
        /// <summary>广告合作模式次数</summary>
        public int AdCoopTime = 10;//ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.AdCoopTime).Value;
        /// <summary>协力合作模式次数</summary>
        public int HelpCoopTime = 10;//ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.HelpCoopTime).Value;
        /// <summary>合作模式奖励波次限制</summary>
        public int CoopWaveRewardLimit = 10;//ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.CoopWaveRewardLimit).Value;
        /// <summary>合作模式排行榜主界面显示人数</summary>
        public int CoopRankNum = 10;//ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.CoopRankNum).Value;
        /// <summary>合作房间分享cd（秒）</summary>
        public int CoopRoomShareCD = 10;//ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.CoopRoomShareCD).Value;

        /// <summary>合作模式机器人奖杯区间</summary>
        public List<int> CoopRobotTrophy = null;//ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.CoopRobotTrophy).ValueList;
        /// <summary>合作模式机器人胜利场次区间</summary>
        public List<int> CoopRobotWin = null;//ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.CoopRobotWin).ValueList;
        /// <summary>合作模式机器人失败场次区间</summary>
        public List<int> CoopRobotLose = null;//ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.CoopRobotLose).ValueList;

        private CooperateInfoMgr cooperateMgr;
        /// <summary>历史最大关卡</summary>
        public int MaxLevel{get;private set;}

        /// <summary>剩余免费次数</summary>
        public int DayNum;
        /// <summary>当天看广告获得到次数</summary>
        public int AdvertiseNum { get; private set; }
        /// <summary>当天最大波次</summary>
        public int DayCooperateMaxNum { get; private set; }
        /// <summary>当天协作次数</summary>
        public int DayCollaborateNum { get; private set; }

        /// <summary>广告模式剩余次数</summary>
        public int AdvertiseResidueNum;

        public List<CooperateRankInfoList> RankInfoList { get; private set; } = new();
        public CooperateRankInfoList SelfInfo { get; private set; }

        public override void HandleSync(RspSync syncData)
        {
            cooperateMgr = syncData.CooperateInfoMgr;
            SyncCooperateData(syncData.CooperateInfoMgr);
        }

        private void SyncCooperateData(CooperateInfoMgr cooperateMgr)
        {
            MaxLevel = cooperateMgr.MaxLevel;
            DayNum = cooperateMgr.DayNum;
            AdvertiseNum = cooperateMgr.AdvertiseNum;
            DayCooperateMaxNum = cooperateMgr.DayCooperateMaxNum;
            DayCollaborateNum = cooperateMgr.DayCollaborateNum;
            AdvertiseResidueNum = cooperateMgr.AdvertiseResidueNum;
        }

        /// <summary>
        /// 当天合作模式次数上限
        /// </summary>
        public int GetCooperateTopLimitTimes()
        {
            return FreeCoopTime + AdvertiseNum;
        }

        /// <summary>
        /// 当天合作模式剩余次数
        /// </summary>
        public int GetCooperateRemainTimes()
        {
            return DayNum + AdvertiseResidueNum;
        }

        /// <summary>
        /// 剩余协力奖励次数
        /// </summary>
        public int GetRemainHelpCoopTime()
        {
            return DayCollaborateNum;
        }

        /// <summary>
        /// 能否观看广告
        /// </summary>
        public bool CanWatchAdv()
        {
            return AdCoopTime - AdvertiseNum > 0;
        }

        /// <summary>
        /// 是否能扫荡
        /// </summary> 
        public bool IsCanSweep()
        {
            return DayCooperateMaxNum >= CoopWaveRewardLimit;
        }

        public CooperaBattleType GetCooperaBattleType()
        {
            return DayNum > 0 ? CooperaBattleType.Free : CooperaBattleType.Ad;
        }

        public CooperateRankInfoList GetRankInfo(int rank)
        {
            if (rank < 0 || rank >= RankInfoList.Count)
            {
                return default;
            }
            return RankInfoList[rank];
        }

        protected override void InitEventListener()
        {
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspCooperateGetInfo, HandleCooperateGetInfo);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspCooperateRankShadow, HandleCooperateRankShadow);
        }

        protected override void RemoveEventListener()
        {
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspCooperateGetInfo, HandleCooperateGetInfo);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspCooperateRankShadow, HandleCooperateRankShadow);
        }

        private void HandleCooperateGetInfo(IMessage message)
        {
            var data = message as RspCooperateGetInfo;
            if (data?.Status != 0)
            {
                return;
            }
            SyncCooperateData(data.Data);
        }

        private void HandleCooperateRankShadow(IMessage message)
        {
            var data = message as RspCooperateRankShadow;
            if (data?.Status != 0)
            {
                return;
            }
            RankInfoList.Clear();
            RankInfoList.AddRange(data.RankList);
            SelfInfo = data.RankSelf;
        }
    }
}