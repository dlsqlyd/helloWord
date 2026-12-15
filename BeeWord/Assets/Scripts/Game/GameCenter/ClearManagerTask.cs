using SP.Framework;

namespace Slot.Game
{
    public class ClearManagerTask : TaskBase
    {
        public override void StartTask()
        {
            ManagerCenter.Clear();

            IsDone = true;
        }
    }
}