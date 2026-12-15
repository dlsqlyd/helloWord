using SP.Framework;
using Qd.Proto;
using System.Collections.Generic;
using Google.Protobuf.Collections;
using Slot.Data;
using UnityEngine.Scripting;
using Google.Protobuf;
using BGame.Battle;
using BGame.Battle.Client;
using System;
using Slot.Config;

namespace Slot.Game
{
    public class FossilController : BaseController<FossilController>
    {
        [Preserve]
        public FossilController()
        {
            
        }

        public const string FossilMainUIPath = "prefabs/ui/fossil/fossil_main_ui.prefab";
        public const string FossilSummonResultUIPath = "prefabs/ui/fossil/fossil_summon_result_ui.prefab";
        public const string FossilCultivateUIPath = "prefabs/ui/fossil/fossil_cultivate_ui.prefab";

        private bool needSyncRoleAttr; // 是否需要同步角色属性

        public override void InitController()
        {
            needSyncRoleAttr = false;
        }

        public void CheckSyncRoleAttr()
        {
            if (needSyncRoleAttr)
            {
                needSyncRoleAttr = false;
                // 同步属性，战力提升飘字
                DataCenter.RoleData.SendSyncCampDigest();
                DataEvent.BattleContainer.TriggerEvent(BattleHubEventType.SyncCollecAttr);
            }
        }

        public void CheckSyncWithSweepBattle()
        {
            DataCenter.RoleData.SendSyncCampDigest();
            DataEvent.BattleContainer.TriggerEvent(BattleHubEventType.SyncCollecAttr);
        }

        public void OpenFossilMainUI(int subType = 0)
        {
            ManagerCenter.UiMgr.OpenUI<FossilMainUI>(FossilMainUIPath, subType);
        }

        public void OpenSummonResultUI(int summonType, List<int> summonCfgIds)
        {
            ManagerCenter.UiMgr.OpenUI<FossilSummonResultUI>(FossilSummonResultUIPath, summonType, summonCfgIds);
        }

        // 打开化石养成界面
        public void OpenCultivateUI(FossilEntity entity, FossilCultivateUI.TabType tabType)
        {
            ManagerCenter.UiMgr.OpenUI<FossilCultivateUI>(FossilCultivateUIPath, entity, tabType);
        }

        // 解锁化石
        public void SendReqFossilUnlock(int fossilId)
        {
            var data = new ReqFossilUnlock();
            data.Id = fossilId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqFossilUnlock, data);
        }

        // 化石升级
        public void SendReqFossilUpLv(int fossilId)
        {
            var data = new ReqFossilUpLv();
            data.Id = fossilId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqFossilUpLv, data);
        }

        // 化石升星
        public void SendReqFossilUpStar(int fossilId)
        {
            var data = new ReqFossilUpStar();
            data.Id = fossilId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqFossilUpStar, data);
        }

        // 化石召唤
        public void SendReqFossilGaCha(int typ)
        {
            var data = new ReqFossilGaCha();
            data.Typ = typ; // 抽奖类型 1-1次 2-10次 3 广告单抽 4 免费单抽
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqFossilGaCha, data);
        }


        //public override void InitEventListener()
        //{
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFossilUnlock, HandleRspFossilUnlock);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFossilUpLv, HandleRspFossilUpLv);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFossilUpStar, HandleRspFossilUpStar);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFossilGaCha, HandleRspFossilGaCha);
        //    DataEvent.FossilTaskContainer.AddListener(FossilEventType.TaskNumRefresh, HandleFossilTaskRefreshNum);
        //}

        //public override void RemoveEventListener()
        //{
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFossilUnlock, HandleRspFossilUnlock);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFossilUpLv, HandleRspFossilUpLv);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFossilUpStar, HandleRspFossilUpStar);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFossilGaCha, HandleRspFossilGaCha);
        //    DataEvent.FossilTaskContainer.RemoveListener(FossilEventType.TaskNumRefresh, HandleFossilTaskRefreshNum);
        //}

        private void HandleRspFossilUnlock(IMessage message)
        {
            var data = message as RspFossilUnlock;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspFossilUnlock, data.Status);
                return;
            }
        }

        private void HandleRspFossilUpLv(IMessage message)
        {
            var data = message as RspFossilUpLv;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspFossilUpLv, data.Status);
                return;
            }
        }

        private void HandleRspFossilUpStar(IMessage message)
        {
            var data = message as RspFossilUpStar;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspFossilUpStar, data.Status);
                return;
            }
        }

        private void HandleRspFossilGaCha(IMessage message)
        {
            var data = message as RspFossilGaCha;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspFossilGaCha, data.Status);
                return;
            }
        }

        private void HandleFossilTaskRefreshNum()
        {
            needSyncRoleAttr = true;
            //再主界面直接执行
            List<BaseUI> baseUIs = ManagerCenter.UiMgr.GetShowUIList();
            for(int i=0; i<baseUIs.Count;i++)
            {
                BaseUI baseUI = baseUIs[i];
                if(baseUI != null && baseUI as MainUI)
                {
                    CheckSyncRoleAttr();
                    break;
                }
            }
        }
    }
}
