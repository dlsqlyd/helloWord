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
using UnityEngine;


namespace Slot.Game
{
    // 累充活动
    public partial class ActivityController : BaseController<ActivityController>
    {
        public const string ActLuckyEggUI = "prefabs/ui/activity/activity_lucky_egg/activityLuckyEgg_ui.prefab";

        public void OpenActLuckyEggUI()
        {
            ManagerCenter.UiMgr.OpenUI<ActivityLuckyEggUI>(ActLuckyEggUI);
        }

        public void SendSyncCalRecharge()
        {
            var data = new ReqSyncCalRecharge();
            data.ActId = DataCenter.ActivityLuckyEggData.ActId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSyncCalRecharge, data);
        }

        public void SendGachaCalRecharge(int eggId)
        {
            var data = new ReqGachaCalRecharge();
            data.EggId = eggId;
            data.ActId = DataCenter.ActivityLuckyEggData.ActId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGachaCalRecharge, data);
        }

        private void HandleRspGachaCalRecharge(IMessage message)
        {
            var data = message as RspGachaCalRecharge;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGachaCalRecharge, data.Status);
                return;
            }
        }
    }
}