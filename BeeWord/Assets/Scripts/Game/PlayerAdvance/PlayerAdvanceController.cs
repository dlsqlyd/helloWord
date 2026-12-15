using System;
using System.Collections.Generic;
using System.Linq;
using BGame.Battle;
using Slot.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Qd.Proto;
using Slot.Config;
using SP.Base;
using SP.Framework;
using UnityEngine.Scripting;

namespace Slot.Game
{
    public class PlayerAdvanceController : BaseController<PlayerAdvanceController>
    {
        [Preserve]
        public PlayerAdvanceController() { }

        public const string PlayerAdvanceMainUIPath = "prefabs/ui/player_advance/player_advance_main_ui.prefab";
        public const string PlayerAdvanceHangUpInfoUIPath = "prefabs/ui/player_advance/player_advance_hangup_info_ui.prefab";
        public const string PlayerAdvanceRankUpUIPath = "prefabs/ui/player_advance/player_advance_rankup_ui.prefab";



        public override void InitController()
        {

        }

        public override void ClearController()
        {
        }

        // 打开角色进阶界面
        public void OpenPlayerAdvanceMainUI()
        {
            bool isUnLock = GameUtils.CheckModuleIsOpen((int)FunctionType.Arena, true);
            if (!isUnLock) return;

            ManagerCenter.UiMgr.OpenUI<PlayerAdvanceMainUI>(PlayerAdvanceMainUIPath);
        }

        // 打开挂机详情界面
        public void OpenPlayerAdvanceHangUpInfoUI()
        {
            ManagerCenter.UiMgr.OpenUI<PlayerAdvanceHangupInfoUI>(PlayerAdvanceHangUpInfoUIPath);
        }

        /// <summary>
        /// 打开升阶进阶成功界面
        /// </summary>
        /// <param name="isRankUp">true:升阶  false:进阶</param>
        public void OpenStageSuccessUI(bool isRankUp, Action closeCallback = null)
        {
            ManagerCenter.UiMgr.OpenUI<PlayerAdvanceRankupUI>(PlayerAdvanceRankUpUIPath, isRankUp, closeCallback);
        }

        // /同步阶级数据
        public void SendPlayerAdvanceSync()
        {
            var data = new ReqPlayerAdvanceSync();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqPlayerAdvanceSync, data);
        }

        // 使用残魂转经验  typ: 1黑色残魂 2红色残魂
        public void SendPlayerAdvanceUse(int typ, long num)
        {
            //RELog.LogWarning($"===>>>>>SendPlayerAdvanceUse  typ:{typ}   num:{num}    发送消息前黑魂数量：BlackSoul: {DataCenter.PlayerAdvanceData.BlackSoul}  RedSoul:{DataCenter.PlayerAdvanceData.RedSoul}   time:{DataUtils.GetClientUTCTime()}");
            var data = new ReqPlayerAdvanceUse();
            data.Typ = typ;
            data.Num = num;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqPlayerAdvanceUse, data);
        }

        // 使用魔核 grp:128,cmd:3
        public void SendPlayerAdvanceCore()
        {
            var data = new ReqPlayerAdvanceCore();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqPlayerAdvanceCore, data);
        }

        // 升阶/进阶 grp:128,cmd:4
        public void SendPlayerAdvanceLvUp()
        {
            var data = new ReqPlayerAdvanceLvUp();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqPlayerAdvanceLvUp, data);
        }

        // 旧魔核转换经验 grp:128,cmd:5
        public void SendPlayerAdvanceConvert()
        {
            var data = new ReqPlayerAdvanceConvert();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqPlayerAdvanceConvert, data);
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspPlayerAdvanceSync, HandleRspPlayerAdvanceSync);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspPlayerAdvanceUse, HandleRspPlayerAdvanceUse);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspPlayerAdvanceCore, HandleRspPlayerAdvanceCore);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspPlayerAdvanceLvUp, HandleRspPlayerAdvanceLvUp);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspPlayerAdvanceConvert, HandleRspPlayerAdvanceConvert);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspPlayerAdvanceSync, HandleRspPlayerAdvanceSync);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspPlayerAdvanceUse, HandleRspPlayerAdvanceUse);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspPlayerAdvanceCore, HandleRspPlayerAdvanceCore);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspPlayerAdvanceLvUp, HandleRspPlayerAdvanceLvUp);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspPlayerAdvanceConvert, HandleRspPlayerAdvanceConvert);
        }

        private void HandleCrossDay()
        {
            SendPlayerAdvanceSync();
        }

        private void HandleRspPlayerAdvanceSync(IMessage message)
        {
            //var data = message as RspPlayerAdvanceSync;
            //SetData(data.Data);
        }

        private void HandleRspPlayerAdvanceUse(IMessage message)
        {
            var data = message as RspPlayerAdvanceUse;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspPlayerAdvanceUse, data.Status);
                return;
            }
        }

        private void HandleRspPlayerAdvanceCore(IMessage message)
        {
            var data = message as RspPlayerAdvanceCore;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspPlayerAdvanceCore, data.Status);
                return;
            }
        }

        private void HandleRspPlayerAdvanceLvUp(IMessage message)
        {
            var data = message as RspPlayerAdvanceLvUp;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspPlayerAdvanceLvUp, data.Status);
                return;
            }
        }

        private void HandleRspPlayerAdvanceConvert(IMessage message)
        {
            var data = message as RspPlayerAdvanceConvert;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspPlayerAdvanceConvert, data.Status);
                return;
            }
        }
    }
}