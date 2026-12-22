using SP.Framework;

namespace Slot.Game
{
    public class ClearGameTask : TaskBase
    {
        public override void StartTask()
        {
            // GameEvent（GameEvent 目录）已整体注解
            // GameEvent.Clear();
            IsDone = true;
        }
    }
}