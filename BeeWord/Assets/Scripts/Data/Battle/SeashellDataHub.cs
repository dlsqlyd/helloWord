using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Framework;
using UnityEngine;

public class SeashellDataHub : BaseData
{
    private Dictionary<int, int> seashells = new Dictionary<int, int>();
    public ICollection<int> SeaShell => seashells.Keys;
    public override void HandleSync(RspSync syncData)
    {
        // foreach (int id in syncData.ShellMgr.Shells)
        //     seashells.Add(id, 1);
    }

    //protected override void InitEventListener()
    //{
    //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspShellSync, OnRspShellSync);
    //}

    //protected override void RemoveEventListener()
    //{
    //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspShellSync, OnRspShellSync);
    //}

    protected override void ClearData()
    {
        seashells.Clear();
    }

    private void OnRspShellSync(IMessage message)
    {
        RspShellSync rspShellSync = message as RspShellSync;
        if (rspShellSync.Status == 0)
        {
            seashells.Clear();
            foreach (int id in rspShellSync.Shells)
                seashells.Add(id, 1);

        }
    }

    public void AddSeashell(int id)
    {
        seashells.Add(id, 1);
        DataEvent.BattleContainer.TriggerEvent(BattleHubEventType.SyncCollecAttr);
    }

    public bool IsHaveSeashell(int id)
    {
        return seashells.ContainsKey(id);
    }

    public int GetHangupAddValue()
    {
        var value = 0;
       /* if (DataUtils.CheckModuleIsOpen((int)FunctionType.Fossil))
        {
            foreach (var id in SeaShell)
            {
                var shellCfg = ConfigCenter.ShellCfgColl.GetDataById(id);
                value += shellCfg.Reward;
            }
        }*/
        return value;
    }

    public void SyncData()
    {
        ReqShellSync reqShellSync = new ReqShellSync();
        ManagerCenter.NetMgr.Send(ReqGameMsg.ReqShellSync, reqShellSync);
    }
}
