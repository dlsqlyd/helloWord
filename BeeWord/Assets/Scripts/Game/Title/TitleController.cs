using System.Collections;
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Base;
using SP.Framework; 
using UnityEngine.Scripting;

public class TitleController : BaseController<TitleController>
{
    [Preserve]
    public TitleController() { }

    public const string TitleMainUIPath = "prefabs/ui/title/title_main_ui.prefab";
    public const string TitleDetailUIPath = "prefabs/ui/title/title_detail_ui.prefab";
    public const string TitleGetUIPath = "prefabs/ui/title/title_get_ui.prefab";
    public const string TitleTaskUIPath = "prefabs/ui/title/title_task_ui.prefab";

    private bool openUI;

    public override void InitController()
    {

    }

    public override void ClearController()
    {
    }

    public void OpenTitleMainUI()
    {
        bool isUnLock = GameUtils.CheckModuleIsOpen((int)FunctionType.Title, true);
        if (!isUnLock) return;
        SendTitleSync(true);
    }

    public void OpenTitleDetailUI(int titleId)
    {
        ManagerCenter.UiMgr.OpenUI<TitleDetailUI>(TitleDetailUIPath, titleId);
    }

    public void OpenTitleGetUI(int titleId)
    {
        ManagerCenter.UiMgr.OpenUI<TitleGetUI>(TitleGetUIPath, titleId);
    }

    public void OpenTitleTaskUI()
    {
        ManagerCenter.UiMgr.OpenUI<TitleTaskUI>(TitleTaskUIPath);
    }

    public void SendTitleSync(bool openUI = false)
    {
        this.openUI = openUI;
        var data = new ReqTitleSync();
        ManagerCenter.NetMgr.Send(ReqGameMsg.ReqTitleSync, data);
    }

    public void SendWearTitle(int id)
    {
        var data = new ReqWearTitle();
        data.Id = id;

        ManagerCenter.NetMgr.Send(ReqGameMsg.ReqWearTitle, data);
    }

    public void SendTaskReward(int id)
    {
        var data = new ReqTaskReward();
        data.Id = id;

        ManagerCenter.NetMgr.Send(ReqGameMsg.ReqTaskReward, data);
    }

    public void SendUnlockPath(int level)
    {
        var data = new ReqUnlockPath();
        data.Level = level;

        ManagerCenter.NetMgr.Send(ReqGameMsg.ReqUnlockPath, data);
    }

    private void CheckNeedUnlockNewPath()
    {
        int nextLv = DataCenter.TitleData.CurTitlePathLv + 1;
        TitleMasterPathCfg pathCfg = ConfigCenter.TitleMasterPathCfgColl.GetDataById(nextLv);
        int totalExp = 0;
        if (pathCfg == null)
        {
            RELog.LogWarning("==is max lv==");
            return;
        }
        if (pathCfg != null)
            totalExp = pathCfg.TitleExp;
        if (DataCenter.TitleData.CurTitlePathExp < totalExp)
        {
            RELog.LogWarning("==CheckNeedUnlockNewPath==" + DataCenter.TitleData.CurTitlePathExp + "  /  " + totalExp);
            return;
        }
        SendUnlockPath(nextLv);
    }

    public override void InitEventListener()
    {
        DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);
        GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspTitleSync, HandleTitleSync);
        GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspTaskReward, HandleTaskReward);
        GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUnlockPath, HandleUnlockPath);
        GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWearTitle, HandleRspWearTitle);
    }

    public override void RemoveEventListener()
    {
        DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
        GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspTitleSync, HandleTitleSync);
        GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspTaskReward, HandleTaskReward);
        GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUnlockPath, HandleUnlockPath);
        GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWearTitle, HandleRspWearTitle);
    }

    private void HandleTimeTick()
    { 
    
    }

    private void HandleTitleSync(IMessage message)
    {
        var data = message as RspTitleSync;
        if (data.Status != 0) return;

        if (openUI)
        {
            openUI = false;
            ManagerCenter.UiMgr.OpenUI<TitleMainUI>(TitleMainUIPath);
        }
    }

    private void HandleTaskReward(IMessage message)
    {
        var data = message as RspTaskReward;
        if (data.Status == 0)
        {
            GameUtils.ShowServerRewards(data.Rewards, () =>
            {
                CheckNeedUnlockNewPath();
            });
        }
        else
        {
            GameUtils.ShowServerCode(RspGameMsg.RspTaskReward, data.Status);
        }
    }

    private void HandleUnlockPath(IMessage message)
    {
        var data = message as RspUnlockPath;
        if (data.Status == 0)
        {
            //GameUtils.ShowServerRewards(data.Rewards);
            var rewards = data.Rewards;
            var titles = rewards.Title;
            int titleId = 0;
            foreach (var item in titles)
            {
                titleId = item.Value.CfgId;
            }

            if (titleId > 0)
            {
                TitleController.Instance.OpenTitleGetUI(titleId);
            }
        }
        else
        {
            GameUtils.ShowServerCode(RspGameMsg.RspUnlockPath, data.Status);
        }
    }

    private void HandleRspWearTitle(IMessage message)
    {
        var data = message as RspWearTitle;
        if (data.Status != 0)
        {
            GameUtils.ShowServerCode(RspGameMsg.RspWearTitle, data.Status);
            return;
        }
    }
}
