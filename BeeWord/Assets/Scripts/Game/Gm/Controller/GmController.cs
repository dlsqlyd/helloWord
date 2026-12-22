#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using SP.Framework;
using Google.Protobuf;
using Qd.Proto;
using Slot.Data; 
using BGame.Battle;
using UnityEngine.Scripting;

namespace Slot.Game
{
    public class GmController : BaseController<GmController>
    {
        [Preserve]
        public GmController() { }

        private enum GMSendType
        {
            AddItem = 1,
            AddEquip = 2,
            LeaderUpLv = 3,
            SkipMainLevel = 4,
            TestGachaShop = 5,
            TestOrnaments = 6,
        }

        public string GmUiPath = "prefabs/ui/gm/gm_ui.prefab";
        public const string GmSendUiPath = "prefabs/ui/gm/gm_send_ui.prefab";
        public const string GmBtnUIPath = "prefabs/ui/gm/gm_btn_ui.prefab";
        public string BattleGmUiPath = "prefabs/ui/gm/battle_gm_ui.prefab";

        public override void InitController()
        { 
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGm, HandleGm);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGm, HandleGm);
        }

        public void OpenGmUI()
        {
            ManagerCenter.UiMgr.OpenUI<GmUI>(GmUiPath);
        }

        public void OpenBattleGmUI()
        {
            ManagerCenter.UiMgr.OpenUI<BattleGmUI>(BattleGmUiPath);
        }

        public void OpenGmSendUi(int index)
        {
            ManagerCenter.UiMgr.OpenUI<GmSendUI>(GmSendUiPath, index);
        }  

        private void HandleGm(IMessage message)
        {
            var data = message as RspGm;
            if (data.Status == 0)
            {
                // 触发gm使用成功事件
                GameEvent.GmContainer.TriggerEvent(DataCenter.GmData.CurGmType);
                // 奖励表现
                GameUtils.ShowServerRewards(data.Rewards);
                // 打印测试额外数据
                if (!string.IsNullOrEmpty(data.ExtData))
                {
                    SP.Base.RELog.LogWarning(data.ExtData);
                }
                // 跳关踢人
                if ((int)data.Type == (int)GMSendType.SkipMainLevel || (int)data.Type == (int)GMSendType.LeaderUpLv)
                {
                    ManagerCenter.NetMgr.Close();
                    InitNetTask.ClearAndEnterRelogin();
                }

                if (data.Type == GMType.AddTopBot)
                {
                    GameUtils.ShowToast("巅峰竞技场机器人添加成功");
                }

                if (data.Type == GMType.ClearModData)
                {
                    GameUtils.ShowToast("模块数据清空成功");
                }

                if (data.Type == GMType.AddAllDress)
                {
                    GameUtils.ShowToast("所有时装解锁成功,请重新登录获取最新数据");
                }
            }
        }

        public void SendGm(GMType gmType, string param)
        {
            var reqGm = new ReqGm();
            reqGm.Type = gmType;
            reqGm.Data = param;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGm, reqGm);
        }
    }
}
#endif  // [disabled]
