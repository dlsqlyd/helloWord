using SP.Framework;

namespace Slot.Game
{
    public class ClearConfigTask : TaskBase
    {
        public override void StartTask()
        {
            // Slot.Config 已删除，清理配置逻辑注解
            IsDone = true;
        }
    }
}
