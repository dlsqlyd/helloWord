using SP.Base;
using Qd.Proto;

namespace Slot.Data
{
    public static partial class DataEvent
    {
        internal static EventContainer<RspGameMsg> GameMsgContainer = new EventContainer<RspGameMsg>(); // 逻辑服协议事件
        internal static EventContainer<RspBattleMsg> BattleMsgContainer = new EventContainer<RspBattleMsg>(); // 战斗协议事件
        internal static EventContainer<GMType> GmContainer = new EventContainer<GMType>();  // gm事件
        internal static EventContainer<ServerTimeEventType> ServerTimeContainer = new EventContainer<ServerTimeEventType>(); // 服务器时间事件

        private static void RemoveInternalListener()
        {
            GameMsgContainer.RemoveAllListeners();
            BattleMsgContainer.RemoveAllListeners();
            GmContainer.RemoveAllListeners();
            ServerTimeContainer.RemoveAllListeners();
        }

        public static void Clear()
        {
            RemoveInternalListener();
            RemoveExportListener();
        }
    }
}