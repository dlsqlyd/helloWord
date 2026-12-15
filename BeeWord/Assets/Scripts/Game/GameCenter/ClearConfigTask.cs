using SP.Framework;
using Slot.Config;

namespace Slot.Game
{
    public class ClearConfigTask : TaskBase
    {
        public override void StartTask()
        {
            ConfigCenter.Clear();

            IsDone = true;
        }
    }
}