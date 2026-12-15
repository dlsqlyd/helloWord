using SP.Framework;

namespace Slot.Game
{
    public class InitUiTask : TaskBase
    {
        public override void StartTask()
        {
            ManagerCenter.UiMgr.Init(OnInit);
        }

        private void OnInit()
        {
            IsDone = true;
        }
    }
}