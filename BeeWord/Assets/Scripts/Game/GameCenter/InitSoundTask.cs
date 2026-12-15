using SP.Framework;

namespace Slot.Game
{
    public class InitSoundTask : TaskBase
    {
        public override void StartTask()
        {
            ManagerCenter.SoundMgr.Init();
            IsDone = true;
        }
    }
}