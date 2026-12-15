using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using UnityEngine; 

public class FunctionDataHub : BaseData
{ 
    public Dictionary<int,FunctionPreviewEntity> PreviewEntities = new Dictionary<int, FunctionPreviewEntity>(30);
    private IList<int> getFuncReward;
    public override void HandleSync(RspSync syncData)
    {
        base.HandleSync(syncData);
        getFuncReward = syncData.RoleMgr.FuncReward;
        SyncData(getFuncReward);
        CheckRed();
    }

    public IList<FunctionPreviewEntity> GetSortData()
    {
        var datas = PreviewEntities.Values.ToList();
        // datas.Sort((a, b) =>
        // {
        //     bool aCanGet = a.CanGetReward();
        //     bool bCanGet = b.CanGetReward();
        //     if (aCanGet || bCanGet)
        //     {
        //         if(aCanGet == bCanGet)
        //             return a.Cfg.PreviewSequence - b.Cfg.PreviewSequence;
        //         return aCanGet ? -1 : 1;
        //     }
        //     if(a.IsGetReward || b.IsGetReward)
        //     {
        //         if(a.IsGetReward == b.IsGetReward)
        //             return a.Cfg.PreviewSequence - b.Cfg.PreviewSequence;
        //         return a.IsGetReward ? 1 : -1;
        //     }
        //     return a.Cfg.PreviewSequence - b.Cfg.PreviewSequence;
        // });
        return datas;
    }

    private void SyncData(IList<int> getFuncReward)
    {
        PreviewEntities.Clear();
        var functions = ConfigCenter.FunctionOpenCfgColl.DataItems;
        // foreach (FunctionOpenCfg cfg in functions)
        // {
        //     if(cfg.PreviewReward != null)
        //     {
        //         bool isGet = getFuncReward.Contains(cfg.Id);
        //         FunctionPreviewEntity previewEntity = new FunctionPreviewEntity(cfg, isGet);
        //         PreviewEntities.Add(cfg.Id, previewEntity);
        //     }
        // }
    }

    //protected override void InitEventListener()
    //{
    //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFunctionReward, HandleFunctionReward);
    //    DataEvent.FunctionOpenContainer.AddListener(FunctionOpenType.UnlockCaseTriger, HandleUnlockCaseTriger);
    //}

    //protected override void RemoveEventListener()
    //{
    //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFunctionReward, HandleFunctionReward);
    //    DataEvent.FunctionOpenContainer.RemoveListener(FunctionOpenType.UnlockCaseTriger, HandleUnlockCaseTriger);
    //}

    private void HandleUnlockCaseTriger()
    {
        CheckRed();
    }

    private void HandleFunctionReward(IMessage message)
    {
        RspFunctionReward data = message as RspFunctionReward;
        if (data.Status != 0)
            return; 
        getFuncReward.Add(data.FuncId);
        DataUtils.AddReward(data.Rewards);
        PreviewEntities[data.FuncId].SetReward(true);
        CheckRed();
    }

    private void CheckRed()
    {
        bool isRedData = false;
        foreach (int id in PreviewEntities.Keys)
        {
            FunctionPreviewEntity entity = PreviewEntities[id];
            bool isOpen = DataUtils.CheckModuleIsOpen(entity.Cfg.Id);
            //打开和领奖不一直
            if(isOpen != entity.IsGetReward)
            {
                isRedData = true;
                break;
            }
        }
    }

    //是否开启
    public bool Open()
    {
        return PreviewEntities.Count != getFuncReward.Count;
    }
}
