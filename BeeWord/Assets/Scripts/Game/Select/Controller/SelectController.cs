using System.Collections;
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Data;
using Slot.Game;
using SP.Framework;
using UnityEngine;

public class SelectController : BaseController<SelectController>
{
    public const string SelectRewardUIPath = "prefabs/ui/select_reward/select_reward_ui.prefab";
    public void OpenSelectRewardUI(int id, bool isPrew)
    {
        ManagerCenter.UiMgr.OpenUI<SelectRewardUI>(SelectRewardUIPath, id, isPrew);
    }

    public void SendReqOptUseItem(int id, int num, int index)
    {
        ReqOptUseItem reqOptUse = new ReqOptUseItem();
        reqOptUse.Num = num;
        reqOptUse.ItemId = id;
        reqOptUse.OptIndex = index;
        ManagerCenter.NetMgr.Send(ReqGameMsg.ReqOptUseItem, reqOptUse);
    }

    public override void InitEventListener()
    {
        GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspOptUseItem, HandleOptUseItem);
    }

    public override void RemoveEventListener()
    {
        GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspOptUseItem, HandleOptUseItem);
    }

    private void HandleOptUseItem(IMessage message)
    {
        RspOptUseItem data = message as RspOptUseItem;
        if (data.Status != 0)
        {
            GameUtils.ShowServerCode(RspGameMsg.RspOptUseItem, data.Status);
            return;
        }
        DataUtils.AddReward(data.Rewards);
        GameUtils.ShowServerRewards(data.Rewards);
        DataCenter.BagData.ReduceItem(data.ItemId, data.Num);
        GameEvent.BagContainer.TriggerEvent(Slot.Game.Bag.InventryMainUI);
    }
}
