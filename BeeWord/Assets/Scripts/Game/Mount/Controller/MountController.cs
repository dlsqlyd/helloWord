using System.Collections;
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Framework;
using UnityEngine;

public class MountController : BaseController<MountController>
{
    public const string mountInfoUIPath = "prefabs/ui/mount/mount_info_ui.prefab";
    public const string mountRearingUIPath = "prefabs/ui/mount/mount_rearing_ui.prefab";
    
    public void InitMount()
    {
        //����û�г�ʼ��
     /*   if (DataCenter.MountData.MountEntity == null)
        {
            //�����Ѿ�����
            if (FunctionOpenController.Instance.IsUnlock(FunctionType.Mount, false))
            {
                if (!DataCenter.MountData.IsUnlock(1))
                    SendUnlockMount(1);
                SendWearMount(1);
            }
        }*/
    }

    public override void ClearController()
    {
        //DataCenter.MountData.MountEntity = null;
    }

    public void OpenMountInfoUI(bool isPrew, MountEntity mount)
    {
        ManagerCenter.UiMgr.OpenUI<MountInfoUI>(mountInfoUIPath, isPrew, mount);
    }

    public void OpenMountRearingUI(MountEntity mount)
    {
        ManagerCenter.UiMgr.OpenUI<MountRearingUI>(mountRearingUIPath, mount);
    }

    //public override void InitEventListener()
    //{
    //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUnlockMount, HandleUnlockMount);
    //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpLvMount, HandleUpLvMount);
    //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpStageMount, HandleUpStarMount);
    //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWearMount, HandleWearMount);
    //    DataEvent.FunctionOpenContainer.AddListener(FunctionOpenType.UnlockCaseTriger, UnlockCaseTriger);
    //}

    //public override void RemoveEventListener()
    //{
    //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUnlockMount, HandleUnlockMount);
    //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpLvMount, HandleUpLvMount);
    //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpStageMount, HandleUpStarMount);
    //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWearMount, HandleWearMount);
    //    DataEvent.FunctionOpenContainer.RemoveListener(FunctionOpenType.UnlockCaseTriger, UnlockCaseTriger);
    //}

    private void UnlockCaseTriger()
    {
      /*  if(FunctionOpenController.Instance.IsUnlock(Slot.Config.FunctionType.Mount,false))
        {
            FunctionOpenCfg openCfg = ConfigCenter.FunctionOpenCfgColl.GetDataById((int)Slot.Config.FunctionType.Mount);
            if (DataCenter.AdventureData.PassLevel == openCfg.Stage)
            {
                if (!DataCenter.MountData.IsUnlock(1))
                    SendUnlockMount(1);
                SendWearMount(1);
            }
        }*/
    }

    private void HandleUnlockMount(IMessage message)
    {
        RspUnlockMount data = message as RspUnlockMount;
        if (data.Status != 0)
        {
            GameUtils.ShowServerCode(RspGameMsg.RspUnlockMount, data.Status);
            return;
        }
    }

    private void HandleUpLvMount(IMessage message)
    {
        RspUpLvMount data = message as RspUpLvMount;
        if (data.Status != 0)
        {
            GameUtils.ShowServerCode(RspGameMsg.RspUpLvMount, data.Status);
            return;
        }
    }

    private void HandleUpStarMount(IMessage message)
    {
        RspUpStageMount data = message as RspUpStageMount;
        if (data.Status != 0)
        {
            GameUtils.ShowServerCode(RspGameMsg.RspUpStageMount, data.Status);
            return;
        }
    }
    private void HandleWearMount(IMessage message)
    {
        RspWearMount data = message as RspWearMount;
        if (data.Status != 0)
        {
            GameUtils.ShowServerCode(RspGameMsg.RspWearMount, data.Status);
            return;
        }
    }
    //װ��
    public void SendWearMount(int id)
    {
        ReqWearMount reqWear = new ReqWearMount();
        reqWear.Id = id;
        ManagerCenter.NetMgr.Send(ReqGameMsg.ReqWearMount, reqWear);
    }
    //����
    public void SendUnlockMount(int id)
    {
        ReqUnlockMount reqUnlock = new ReqUnlockMount();
        reqUnlock.Id = id;
        ManagerCenter.NetMgr.Send(ReqGameMsg.ReqUnlockMount, reqUnlock);
    }
    //����
    public void SendUpLvMount()
    {
        ReqUpLvMount reqUpLv = new ReqUpLvMount();
        ManagerCenter.NetMgr.Send(ReqGameMsg.ReqUpLvMount, reqUpLv);
    }
    //����
    public void SendUpStageMount()
    {
        ReqUpStageMount reqUpStage = new ReqUpStageMount();
        ManagerCenter.NetMgr.Send(ReqGameMsg.ReqUpStageMount, reqUpStage);
    }
}
