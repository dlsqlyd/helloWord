using Slot.Game;

namespace SP.Framework
{
    public class InitControllerTask : TaskBase
    {
        public override void StartTask()
        {
            ManagerCenter.ControllerMgr.Init();
            //初始化UI控制器
            // CommonPopUIController 在 Common 目录，已随 Config/Data 删除整体注解
            // _ = CommonPopUIController.Instance;

            // Slot.Data 已删除，以下逻辑注解
            // var roleController = RoleInfoController.Instance;
            // DataCenter.RoleData.SetSyncCampDigestAction(roleController.SendSyncCampDigest);
            IsDone = true;
        }
    }
}
