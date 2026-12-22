using System;
using SP.Framework;

namespace Slot.Game
{
    public class InitNetTask : TaskBase
    {
        private Action<bool> onConnectEvent;

        public override void StartTask()
        {
            // Qd.Proto/Slot.Data/Slot.Config 已删除，网络初始化逻辑注解
            IsDone = true;
        }

        public void SetConnectEvent(Action<bool> connectEvent)
        {
            this.onConnectEvent = connectEvent;
        }
    }
}
