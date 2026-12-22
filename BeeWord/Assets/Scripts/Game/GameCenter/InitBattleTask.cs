using SP.Framework;

namespace Slot.Game
{
    public class InitBattleTask : TaskBase
    {
        public override void StartTask()
        {
            // Qd.Proto/Slot.Data 已删除，战斗初始化逻辑注解
            IsDone = true;
        }
    }
}
