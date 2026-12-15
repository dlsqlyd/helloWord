using SP.Framework;

namespace Slot.Game
{
    public class ClearGameTask : TaskBase
    {
        public override void StartTask()
        {
            GameEvent.Clear();
            IsDone = true;
        }
    }
}