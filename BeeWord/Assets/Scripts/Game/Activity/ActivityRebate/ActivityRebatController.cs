using Google.Protobuf;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using Qd.Proto;
using SP.Framework;
using System;
using System.Collections.Generic;
using BGame.Battle;
using SP.Base;


namespace Slot.Game
{
    // 超级返利活动
    public partial class ActivityController : BaseController<ActivityController>
    {
        public const string ActRebateUI = "prefabs/ui/activity/activity_rebate/activity_rebate_ui.prefab";

        public void OpenRebateUI()
        {
            ManagerCenter.UiMgr.OpenUI<ActivityRebateUI>(ActRebateUI);
        }

        /// <summary>同步活动数据</summary>
        public void SendReqSyncActSuperRet()
        {
            var data = new ReqSyncActSuperRet();
            data.ActId = DataCenter.ActivityRebateData.ActId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSyncActSuperRet, data);
        }

        /// <summary>签到</summary>
        public void SendReqCheckActSuperRet()
        {
            var data = new ReqCheckActSuperRet();
            data.ActId = DataCenter.ActivityRebateData.ActId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqCheckActSuperRet, data);
        }

        //签到
        private void HandleRspCheckActSuperRet(IMessage message)
        {
            var data = message as RspCheckActSuperRet;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspCheckActSuperRet, data.Status);
                return;
            }
            var rewards = new Rewards();
            rewards.Items.Add(ItemConst.ActRebateScore, DataCenter.ActivityRebateData.Rebate_Sign_Score);
            GameUtils.ShowServerRewards(rewards);
        }
    }
}