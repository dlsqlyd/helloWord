using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Framework;
using UnityEngine.Scripting;

namespace Slot.Game
{
    public class TalentController : BaseController<TalentController>
    {
        [Preserve]
        public TalentController() { }

        public const string TalentMainUIPath = "prefabs/ui/talent/talent_main_ui.prefab";

        public override void InitController()
        {
            base.InitController();
        }

        public void OpenTalentMainUI(BottomPageTag bottomPage = BottomPageTag.TalentTree)
        {
            ManagerCenter.UiMgr.OpenUI<TalentMainUI>(TalentMainUIPath, bottomPage);
        }

        // 天赋数据同步
        public void SendTalentSync()
        {
            ReqTalentSync data = new ReqTalentSync();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqTalentSync, data);
        }

        // 养成天赋树 index:对应TalentTree的treeGrowth字段索引
        public void SendUpTalentTree(int treeGrowthIndex)
        {
            ReqUpTalentTree data = new ReqUpTalentTree();
            data.Index = treeGrowthIndex;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqUpTalentTree, data);
        }

        // 天赋点设置
        public void SendSetPointTalent(IDictionary<int, int> points)
        {
            ReqSetPointTalent data = new ReqSetPointTalent();
            data.Point.Add(points);
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSetPointTalent, data);
        }


        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspTalentSync, HandleRspTalentSync);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpTalentTree, HandleRspUpTalentTree);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSetPointTalent, HandleRspSetPointTalent);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspTalentSync, HandleRspTalentSync);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpTalentTree, HandleRspUpTalentTree);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSetPointTalent, HandleRspSetPointTalent);
        }


        private void HandleRspTalentSync(IMessage message)
        {
            var data = message as RspTalentSync;
            if (data.Status != 0)
            { 
            }
        }

        private void HandleRspUpTalentTree(IMessage message)
        {
            var data = message as RspUpTalentTree;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspUpTalentTree, data.Status);
            }
            else
            {
                GameUtils.ShowServerRewards(data.Rewards);
            }
        }

        private void HandleRspSetPointTalent(IMessage message)
        {
            var data = message as RspSetPointTalent;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspSetPointTalent, data.Status);
            }
        }
    }
}