using System.Collections;
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Game;
using SP.Framework;
using UnityEngine;
using UnityEngine.Scripting;
using Slot.Data;
using BGame.Battle;
using Slot.Config;

public class RoleInfoController : BaseController<RoleInfoController>
{ 
    public const string PlayerInfoUIPath = "prefabs/ui/player_info/player_info_ui.prefab";
    public const string PlayerSimpleInfoUIPath = "prefabs/ui/player/player_simple_info_ui.prefab";
    public const string AtributeDetailUIPath = "prefabs/ui/player_info/attribute_detail_ui.prefab";
    public const string PlayerPetDetailUIPath = "prefabs/ui/player_info/player_pet_detail_ui.prefab";
    public const string PlayerSkillDetailUIPath = "prefabs/ui/player_info/player_skill_detail_ui.prefab";
    public const string ActPetDetailUIPath = "prefabs/ui/player_info/act_pet_detail_ui.prefab";
    private bool openPlayerUI;
    private bool openAttrUI;

    private PlayerInfoType playerInfoType;
    private bool openPlayerSimpleUI;
    public override void InitController()
    {
        openPlayerUI = false;
        openAttrUI = false;
        openPlayerSimpleUI = false;
    }

    // ---------------------new
    public void OpenPlayerSimpleInfoUI(int roleId, PlayerInfoType playerInfoType = PlayerInfoType.Normal)
    {
        this.playerInfoType = playerInfoType;
        openPlayerSimpleUI = true;
        SendRoleInfo(roleId);
    }

    public void OpenPlayerSimpleInfoUI(PlayerInfoEntity playerEntity, PlayerInfoType infoType = PlayerInfoType.Normal)
    {
          if (playerEntity.roleId == DataCenter.RoleData.CurRole.Id)
          {
              //SP.Base.RELog.LogWarning($"不能查看自己 roleId = {playerEntity.roleId}");
              return;
          }
        this.playerInfoType = infoType;
        ManagerCenter.UiMgr.OpenUI<PlayerSimpleInfoUI>(PlayerSimpleInfoUIPath, playerEntity, infoType);
    }
















    // -------------------old
    public void OpenPlayerPetDetailUI(PetEntity petEntity, int slotIndex)
    {
        ManagerCenter.UiMgr.OpenUI<PlayerPetDetailUI>(PlayerPetDetailUIPath, petEntity, slotIndex);
    }

    public void OpenActPetDetailUI(int partnerId)
    {
        ManagerCenter.UiMgr.OpenUI<ActPetDetailUI>(ActPetDetailUIPath, partnerId);
    }


    public void OpenPlayerInfoUI(int roleId)
    {
        openPlayerUI = true;
        SendRoleInfo(roleId);
    }

    public void OpenPlayerAttrDetailUI(int roleId)
    {
        openAttrUI = true;
        SendRoleInfo(roleId);
    }

    public void OpenPlayerInfoUI(RspRoleInfo data)
    {
        ManagerCenter.UiMgr.OpenUI<PlayerInfoUI>(PlayerInfoUIPath, data.RoleDigest, data.CampDigest);
    }

    //public void OpenPlayerInfoUI(RspDefRoleCampSingleArena data)
    //{
    //    ManagerCenter.UiMgr.OpenUI<PlayerInfoUI>(PlayerInfoUIPath, data.RoleDigest, data.CampDigest);
    //}

    public void OpenPlayerInfoUI(RspSingleArenaOtherDigest data)
    {
        //ManagerCenter.UiMgr.OpenUI<PlayerInfoUI>(PlayerInfoUIPath, data.RoleDigest, data.Digest);
    }

    public void OpenPlayerInfoUI(Qd.Proto.RoleDigest roleDigest, CampDigestDetail digest)
    {
        ManagerCenter.UiMgr.OpenUI<PlayerInfoUI>(PlayerInfoUIPath, roleDigest, digest);
    }

    public void OpenPlayerInfoUI(PlayerInfoEntity playerEntity)
    {
        ManagerCenter.UiMgr.OpenUI<PlayerInfoUI>(PlayerInfoUIPath, playerEntity.roleInfo, playerEntity.campDigestDetail);
    }

    public void OpenPlayerSkillDetailUI(int groupId,int index,GlyphsEntity glyphsEntity)
    {
        ManagerCenter.UiMgr.OpenUI<PlayerSkillDetailUI>(PlayerSkillDetailUIPath,groupId,index,glyphsEntity);
    }

    public void OpenPlayerAttrDetailUI(IDictionary<int, long> attrs, long power = -1)
    {
        ManagerCenter.UiMgr.OpenUI<AttributeDetailUI>(AtributeDetailUIPath, attrs, power,false);
    }

    public void OpenPlayerAttrDetailUI()
    {
        EntityBase entity = BattleDataManager.Instance.GetWorld().HeroEntity;
        Dictionary<int, long> attrs = null;
        if (BattleUtils.IsLifeBodyEx(entity))
            attrs = BattleCalcUtils.GetAllAttrDic(entity);
        else
            attrs = DataCenter.RoleData.GetRoleAttrs();
        long power = DataCenter.RoleData.Power;
        ManagerCenter.UiMgr.OpenUI<AttributeDetailUI>(AtributeDetailUIPath, attrs, power,true);
    }

    public void SendRoleInfo(int roleId)
    {
        var reqRoleInfo = new ReqRoleInfo();
        reqRoleInfo.RoleId = roleId;
        reqRoleInfo.IsBot = false;
        reqRoleInfo.BotId = 0;
        ManagerCenter.NetMgr.Send(ReqGameMsg.ReqRoleInfo, reqRoleInfo);
    }

    public void SendReqRevokeRole()
    {
        if (!PayController.Instance.IsIOSExamine)
            return;
        var reqRoleInfo = new ReqRevokeRole();
        ManagerCenter.NetMgr.Send(ReqGameMsg.ReqRevokeRole, reqRoleInfo);
    }

    public void SendReqDefRoleCampSingleArena(int roleId)
    {
        //var reqRoleInfo = new ReqDefRoleCampSingleArena();
        //reqRoleInfo.FightRoleId = roleId;
        //ManagerCenter.NetMgr.Send(ReqGameMsg.ReqDefRoleCampSingleArena, reqRoleInfo);
    }

    public void SendSyncCampDigest()
    {
        var data = new ReqSyncCampDigest();
        ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSyncCampDigest, data);
    }

    public override void InitEventListener()
    {
        GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRoleInfo, OnRspRoleInfo);
        //GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDefRoleCampSingleArena, OnRspDefRoleCampSingleArena);
        GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRevokeRole, OnRspRevokeRole);
    }

    public override void RemoveEventListener()
    {
        GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRoleInfo, OnRspRoleInfo);
        //GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDefRoleCampSingleArena, OnRspDefRoleCampSingleArena);
        GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRevokeRole, OnRspRevokeRole);
    }
    
     private void OnRspRevokeRole(IMessage message)
    {
        RspRevokeRole data = message as RspRevokeRole;
        if (data.Status != 0)
        {
            GameUtils.ShowServerCode(RspGameMsg.RspRevokeRole, data.Status);
            return;
        }
        GameUtils.ShowToast("logout success");
        return;
    }

    private void OnRspRoleInfo(IMessage message)
    {
        RspRoleInfo data = message as RspRoleInfo;
        var entity = new PlayerInfoEntity(data.RoleDigest, -101, data.CampDigest);
        DataCenter.PlayerInfoData.Add(entity);
        if (openPlayerUI)
        {
            openPlayerUI = false;

            OpenPlayerInfoUI(data);
            return;
        }

        if (openAttrUI)
        {
            openAttrUI = false;
            OpenPlayerAttrDetailUI(data.CampDigest.Leader.Attrs, data.RoleDigest.Power);
            return;
        }

        if (openPlayerSimpleUI)
        {
            openPlayerSimpleUI = false;
            OpenPlayerSimpleInfoUI(entity, playerInfoType);
        }
    }

     private void OnRspDefRoleCampSingleArena(IMessage message)
    {
        //RspDefRoleCampSingleArena data = message as RspDefRoleCampSingleArena;
        //if (data.Status != 0)
        //{
        //    GameUtils.ShowServerCode(RspGameMsg.RspDefRoleCampSingleArena, data.Status);
        //    return;
        //}
        //data.RoleDigest.Power = data.CampDigest.Power;
        //var entity = new PlayerInfoEntity(data.RoleDigest, -101, data.CampDigest);
        //DataCenter.PlayerInfoData.Add(entity);
        //OpenPlayerInfoUI(data);
        //return;
    }
}
