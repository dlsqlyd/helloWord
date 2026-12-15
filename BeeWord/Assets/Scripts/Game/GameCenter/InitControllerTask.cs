using Slot.Game;
using Slot.Data;

namespace SP.Framework
{
    public class InitControllerTask : TaskBase
    {
        public override void StartTask()
        {
            ManagerCenter.ControllerMgr.Init();
            //初始化UI控制器
            _ = CommonPopUIController.Instance;

            var roleController = RoleInfoController.Instance;
            DataCenter.RoleData.SetSyncCampDigestAction(roleController.SendSyncCampDigest);
            IsDone = true;
        }
    }
}