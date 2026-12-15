using SP.Framework;
using Qd.Proto;
using Slot.Data;
using Google.Protobuf;

namespace Slot.Game
{
    public class InitBattleTask : TaskBase
    {
        public override void StartTask()
        {
            //ManagerCenter.BattleMgr.Init(OnReceiveMessage);

            IsDone = true;
        }

        private void OnReceiveMessage(RspBattleMsg messageType, IMessage message)
        {
            DataCenter.BattleMsgContainer.TriggerEvent(messageType, message);
            GameEvent.BattleMsgContainer.TriggerEvent(messageType, message);
        }
    }
}