using SP.Framework;
using Slot.Data;

namespace Slot.Game
{
    public class ClearDataTask : TaskBase
    {
        public override void StartTask()
        {
            DataCenter.Clear();
            DataEvent.Clear();

            IsDone = true;
        }
    }
}