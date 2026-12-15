using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Framework;
using UnityEngine;
using UnityEngine.Scripting;

namespace Slot.Game
{
    public class DailyTaskController : BaseController<DailyTaskController>
    {
        [Preserve]
        public DailyTaskController()
        {
        }

        public const string DailyTaskUIPath = "prefabs/ui/daily_task/dailyTask_ui.prefab";

        public override void InitController()
        {
        }

        public override void ClearController()
        {
        }

        public override void InitEventListener()
        {
            base.InitEventListener();
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawDailyTask, HandleRspDrawDailyTask);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawDailyProgress, HandleRspDrawDailyProgress);
        }

        public override void RemoveEventListener()
        {
            base.RemoveEventListener();
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawDailyTask, HandleRspDrawDailyTask);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawDailyProgress, HandleRspDrawDailyProgress);
        }

        public void OpenDailyTaskUI()
        {
            ManagerCenter.UiMgr.OpenUI<DailyTaskUI>(DailyTaskUIPath);
        }

        public void SendDrawDailyTask(int taskId)
        {
            var data = new ReqDrawDailyTask();
            data.TaskId = taskId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqDrawDailyTask, data);
        }

        public void SendDrawDailyProgress(int progressId)
        {
            var data = new ReqDrawDailyProgress();
            data.ProgressId = progressId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqDrawDailyProgress, data);
        }

        private void HandleRspDrawDailyTask(IMessage message)
        {
            var data = message as RspDrawDailyTask;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspDrawDailyTask, data.Status);
                return;
            }

            var list = DataUtils.ServerRewardsConvertReward(data.Rewards);
            var point = ConfigCenter.TaskDailyCfgColl.GetDataById(data.TaskId).ActivePoint;
            list.Add(new RewardData(RewardType.Item, ItemConst.ActivePointId, point));
            GameUtils.ShowRewards(list);
        }

        private void HandleRspDrawDailyProgress(IMessage message)
        {
            var data = message as RspDrawDailyProgress;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspDrawDailyProgress, data.Status);
                return;
            }

            GameUtils.ShowServerRewards(data.Rewards);
        }
    }
}