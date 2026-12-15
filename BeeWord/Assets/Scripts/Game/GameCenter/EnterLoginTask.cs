using SP.Framework;

namespace Slot.Game
{
    public class EnterLoginTask : TaskBase
    {
        public override void StartTask()
        {
            LoginController.Instance.OpenLoginUI((loginUI) =>
            {
                IsDone = true;
            });
        }
    }
}