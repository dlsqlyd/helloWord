using SP.Framework;

namespace Slot.Game
{
    public class InitConfigTask : TaskBase
    {
        public override void StartTask()
        {
            // Slot.Config 已删除，配置初始化逻辑注解
            IsDone = true;
        }
    }
}
