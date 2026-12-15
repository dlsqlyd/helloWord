using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using SP.Framework;
using UnityEngine.Scripting;

namespace Slot.Game
{
    public class HangUpController : BaseController<HangUpController>
    {
        [Preserve]
        public HangUpController() { }
        public const string HangUpMainUIPath = "prefabs/ui/hangUp/hangUp_main_ui.prefab"; 

        public void OpenHangUpMainUI()
        {
            ManagerCenter.UiMgr.OpenUI<HangUpMainUI>(HangUpMainUIPath);
        }

        // 主线战斗切换挂机状态
        public void SendReqMainLevelSwitchState(int state)
        {
            //var data = new ReqMainLevelSwitchState();
            //data.State = state;
            //ManagerCenter.NetMgr.Send(ReqGameMsg.ReqMainLevelSwitchState, data);
        }

        // 主线战斗领取挂机奖励
        public void SendReqMainLevelHangUpReward()
        {
            //var data = new ReqMainLevelHangUpReward();
            //ManagerCenter.NetMgr.Send(ReqGameMsg.ReqMainLevelHangUpReward, data);
        }

        public void BattleRest(bool rest)
        {
            /*if (!GameUtils.CheckModuleIsOpen((int)FunctionType.HangUp))
            {
                return;
            }*/

            if (rest)
            {
                SendReqMainLevelSwitchState(0); // 休息
            }
            else
            {
                SendReqMainLevelSwitchState(1); // 战斗
            }
        }

        public override void InitEventListener()
        {
            //GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMainLevelSwitchState, HandleRspMainLevelSwitchState);
            //GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMainLevelHangUpReward, HandleRspMainLevelHangUpReward);
        }

        public override void RemoveEventListener()
        {
            //GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMainLevelSwitchState, HandleRspMainLevelSwitchState);
            //GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMainLevelHangUpReward, HandleRspMainLevelHangUpReward);
        }

        //private void HandleRspMainLevelSwitchState(IMessage message)
        //{
        //    var data = message as RspMainLevelSwitchState;
        //    if (data.Status != 0)
        //    {
        //        GameUtils.ShowServerCode(RspGameMsg.RspMainLevelSwitchState, data.Status);
        //        return;
        //    }
        //}

        //private void HandleRspMainLevelHangUpReward(IMessage message)
        //{
        //    var data = message as RspMainLevelHangUpReward;
        //    if (data.Status != 0)
        //    {
        //        GameUtils.ShowServerCode(RspGameMsg.RspMainLevelHangUpReward, data.Status);
        //        return;
        //    }
        //    GameUtils.ShowServerRewards(data.Rewards);
        //}
    }
}