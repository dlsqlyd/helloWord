#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using SP.Base;
using Qd.Proto; 

namespace Slot.Game
{
    internal static partial class GameEvent
    {
        public static EventContainer<RspGameMsg> GameMsgContainer = new EventContainer<RspGameMsg>(); // 逻辑服务协议事件
        public static EventContainer<RspBattleMsg> BattleMsgContainer = new EventContainer<RspBattleMsg>(); // 战斗协议事件
        public static EventContainer<GMType> GmContainer = new EventContainer<GMType>();  // gm事件
        public static EventContainer<BattleEventType> BattleContainer = new EventContainer<BattleEventType>(); // 战斗事件
        public static EventContainer<PayEventType> PayContainer = new EventContainer<PayEventType>();  // 支付事件
        public static EventContainer<MainUIType> MainUIContainer = new EventContainer<MainUIType>(); // 主界面事件
        public static EventContainer<SettingEventType> SettingContainer = new EventContainer<SettingEventType>();  // 设置事件
        public static EventContainer<CooperaType> CooperaContainer= new EventContainer<CooperaType>();  //合作模式UI事件
        public static EventContainer<GeneralType> GeneralContainer= new EventContainer<GeneralType>();  //合作模式UI事件
        public static EventContainer<GemGameEventType> GemContainer = new EventContainer<GemGameEventType>();   // 宝石事件
        public static EventContainer<AutoSettingEventType> AutoSettingContainer = new EventContainer<AutoSettingEventType>();  // 自动战斗设置事件
        public static EventContainer<ActivityGameEventType> ActivityContainer = new EventContainer<ActivityGameEventType>(); // 活动事件
        public static EventContainer<Bag> BagContainer = new EventContainer<Bag>(); //背包
        public static EventContainer<GuildEventType> GuildContainer = new EventContainer<GuildEventType>(); // 公会UI事件
        public static EventContainer<AdventureEventType> AdventruenContainer = new EventContainer<AdventureEventType>(); // 冒险UI事件

        public static void Clear()
        {
            GameMsgContainer.RemoveAllListeners();
            BattleMsgContainer.RemoveAllListeners();
            GmContainer.RemoveAllListeners();
            BattleContainer.RemoveAllListeners();
            PayContainer.RemoveAllListeners();
            MainUIContainer.RemoveAllListeners();
            SettingContainer.RemoveAllListeners();
            CooperaContainer.RemoveAllListeners();
            GeneralContainer.RemoveAllListeners();
            GemContainer.RemoveAllListeners();
            AutoSettingContainer.RemoveAllListeners();
            ActivityContainer.RemoveAllListeners();
            BagContainer.RemoveAllListeners();
            GuildContainer.RemoveAllListeners();
            AdventruenContainer.RemoveAllListeners();
        }
    }
}
#endif  // [disabled]
