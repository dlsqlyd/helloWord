using Slot.Data;
using SP.Framework;

namespace Slot.Game
{
    public class InitDataTask : TaskBase
    {
        public override void StartTask()
        {
            DataCenter.Init();

            IsDone = true;
        }
    }
}