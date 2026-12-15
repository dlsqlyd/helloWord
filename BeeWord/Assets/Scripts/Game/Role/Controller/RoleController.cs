using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoleController : BaseController<RoleController>
{
    //public const string RoleMainUIPath = "prefabs/ui/role/role_main_ui.prefab";
    public const string RoleAttributeDetailsUI = "prefabs/ui/role/role_attribute_details_ui.prefab";

    public override void InitController()
    {
        base.InitController();
    }

    public override void ClearController()
    {
        base.ClearController();
    }

    //public void OpenRoleMainUI(BottomPageTag tag = BottomPageTag.TagRoleEquip, int subTag = 0)
    //{
    //    ManagerCenter.UiMgr.OpenUI<RoleMainUI>(RoleMainUIPath, tag, subTag);
    //}

    // 打开属性详情界面
    public void OpenAttributeDetailsUI(PlayerType type, int extraId = 0)
    {
        ManagerCenter.UiMgr.OpenUI<RoleAttributeDetailsUI>(RoleAttributeDetailsUI, type, extraId);
    }

    // 主角升级同步
    public void SendSyncLeader()
    {
        var data = new ReqSyncLeader();
        ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSyncLeader, data);
    }

    // 切换职业
    public void SendSelectLeader(int heroId)
    {
        var data = new ReqSelectLeader();
        data.LeaderId = heroId;
        ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSelectLeader, data);
    }

    // 获取角色升级进度值
    public float GetPlayerUpProgress()
    {
        int curLevel = DataCenter.RoleData.RoleLv;
        int upgradeLevel = curLevel + 1;

        var levelCfg = ConfigCenter.PlayerLevelCfgColl.GetDataById(curLevel);
        var nextLevel = ConfigCenter.PlayerLevelCfgColl.GetDataById(upgradeLevel);
        if (nextLevel == null)
            return 1;

        long exp = DataCenter.BagData.GetItemNum(ItemConst.PlayerAdvanceExp)-levelCfg.Allitem;
        long needExp = nextLevel.Allitem-levelCfg.Allitem;
        double r = (double)exp / needExp;
        float rr = (float)r;
        rr = Mathf.Clamp(rr, 0, 1);
        return rr;
    }

    public override void InitEventListener()
    {
        DataEvent.MainContainer.AddListener(MainDataType.RefreshExp, HandleRefreshExp);
        GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncLeader, HandleSyncLeader);
        GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSelectLeader, HandleSelectLeader);
    }

    public override void RemoveEventListener()
    {
        DataEvent.MainContainer.RemoveListener(MainDataType.RefreshExp, HandleRefreshExp);
        GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncLeader, HandleSyncLeader);
        GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSelectLeader, HandleSelectLeader);
    }

    private void HandleRefreshExp()
    {
        int curLevel = DataCenter.RoleData.RoleLv;
        int upgradeLevel = curLevel + 1;

        var levelCfg = ConfigCenter.PlayerLevelCfgColl.GetDataById(upgradeLevel);
        if (levelCfg == null)
            return;

        long exp = DataCenter.BagData.GetItemNum(ItemConst.PlayerAdvanceExp);
        long needExp = levelCfg.Allitem;
        if (exp >= needExp)
        {
            SendSyncLeader(); // 同步角色等级
        }
    }

    private void HandleSelectLeader(IMessage message)
    {
        var data = message as RspSelectLeader;
        if (data.Status != 0)
        {
            GameUtils.ShowServerCode(RspGameMsg.RspSelectLeader, data.Status);
            return;
        }
    }

    private void HandleSyncLeader(IMessage message)
    {
        var data = message as RspSyncLeader;
        if (data.Status != 0) return;
    }

}
