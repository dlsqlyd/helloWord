using SP.Framework;

namespace Slot.Game
{
    public class InitDataTask : TaskBase
    {
        public override void StartTask()
        {
            // Slot.Data 已删除，数据初始化逻辑注解
            IsDone = true;
        }
    }
}
