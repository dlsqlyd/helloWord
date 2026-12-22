using SP.Framework;

namespace Slot.Game
{
    public class ClearDataTask : TaskBase
    {
        public override void StartTask()
        {
            // Slot.Data 已删除，清理数据逻辑注解
            IsDone = true;
        }
    }
}
