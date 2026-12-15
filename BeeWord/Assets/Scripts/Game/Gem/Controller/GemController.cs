using System.Collections.Generic;
using BGame.Battle;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Framework;
using UnityEngine.Scripting;

namespace Slot.Game
{
    public class GemController: BaseController<GemController>
    {
        [Preserve]
        public GemController() { }
        public const string GemMainUIPath = "prefabs/ui/gem/gem_main_ui.prefab";
        public const string GemEquipPopUIPath = "prefabs/ui/gem/gem_equip_pop_ui.prefab";
        public const string GemDetailPopUIPath = "prefabs/ui/gem/gem_detail_pop_ui.prefab";
        public const string GemSummonSelectPopUIPath = "prefabs/ui/gem/gem_summon_select_pop_ui.prefab";
        public const string GemAmuletDetailUIPath = "prefabs/ui/gem/amulet/gem_amulet_detail_ui.prefab";

        public void OpenGemMainUI(GemUITagType subType = GemUITagType.Main)
        {
            ManagerCenter.UiMgr.OpenUI<GemMainUI>(GemMainUIPath, subType);
        }
        
        public void OpenGemEquipPopUI(GemType gemType, int slot)
        {
            ManagerCenter.UiMgr.OpenUI<GemEquipPopUI>(GemEquipPopUIPath, gemType, slot);
        }
        
        public void OpenGemDetailPopUI(int gemId)
        {
            ManagerCenter.UiMgr.OpenUI<GemDetailPopUI>(GemDetailPopUIPath, gemId);
        }

        public void OpenGemSummonSelectPopUI()
        {
            ManagerCenter.UiMgr.OpenUI<GemSummonSelectPopUI>(GemSummonSelectPopUIPath);
        }

        // 打开护符详情界面
        public void OpenGemAmuletDetailUI(GemAmuletEntity entity)
        {
            ManagerCenter.UiMgr.OpenUI<GemAmuletDetailUI>(GemAmuletDetailUIPath, entity);
        }


        //public override void InitEventListener()
        //{
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGemLevelUp, HandleGemLevelUp);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGemWear, HandleGemEquip);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGemRemove, HandleGemTakeOff);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGemAmuletUnlock, HandleRspGemAmuletUnlock);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGemAmuletLvUp, HandleRspGemAmuletLvUp);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGemAmuletStageUp, HandleRspGemAmuletStageUp);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGemAmuletWear, HandleRspGemAmuletWear);
        //}

        //public override void RemoveEventListener()
        //{
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGemLevelUp, HandleGemLevelUp);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGemWear, HandleGemEquip);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGemRemove, HandleGemTakeOff);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGemAmuletUnlock, HandleRspGemAmuletUnlock);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGemAmuletLvUp, HandleRspGemAmuletLvUp);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGemAmuletStageUp, HandleRspGemAmuletStageUp);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGemAmuletWear, HandleRspGemAmuletWear);
        //}

        private void HandleGemLevelUp(IMessage message)
        {
            RspGemLevelUp data = message as RspGemLevelUp;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGemLevelUp, data.Status);
                return;
            }
        }

        private void HandleGemEquip(IMessage message)
        {
            RspGemWear data = message as RspGemWear;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGemWear, data.Status);
                return;
            }
        }

        private void HandleGemTakeOff(IMessage message)
        {
            RspGemRemove data = message as RspGemRemove;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGemRemove, data.Status);
                return;
            }
        }

        private void HandleRspGemAmuletUnlock(IMessage message)
        {
            var data = message as RspGemAmuletUnlock;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGemAmuletUnlock, data.Status);
            }
        }

        private void HandleRspGemAmuletLvUp(IMessage message)
        {
            var data = message as RspGemAmuletLvUp;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGemAmuletLvUp, data.Status);
            }
        }

        private void HandleRspGemAmuletStageUp(IMessage message)
        {
            var data = message as RspGemAmuletStageUp;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGemAmuletStageUp, data.Status);
            }
        }

        private void HandleRspGemAmuletWear(IMessage message)
        {
            var data = message as RspGemAmuletWear;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGemAmuletWear, data.Status);
            }
        }


        public void SendGemLevelUp(int id)
        {
            var data = new ReqGemLevelUp();
            data.GemId = id;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGemLevelUp, data);
        }
        
        public void SendGemEquip(int slot, int id)
        {
            var data = new ReqGemWear();
            data.Slot = slot;
            data.GemId = id;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGemWear, data);
        }
        
        public void SendGemTakeOff(int id)
        {
            var data = new ReqGemRemove();
            data.GemId = id;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGemRemove, data);
        }

        public void SendHopeGem(int id)
        {
            var data = new ReqGemChoice();
            data.GemCfgId = id;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGemChoice, data);
        }

        //ˢ�±�ʯ,1 ���ˢ�� 2 ����ˢ��
        public void SendReqRefreshGem(int type)
        {
            ReqGemRefresh refreshGem = new ReqGemRefresh();
            refreshGem.Typ = type;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGemRefresh, refreshGem);
        }

        //�ٻ���ʯ
        public void SendReqGaChaGem(int id, int idx)
        {
            ReqGemGaCha gaChaGem = new ReqGemGaCha();
            gaChaGem.SummonId = id;
            gaChaGem.Idx = idx;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGemGaCha, gaChaGem);
        }

        // 护符解锁
        public void SendGemAmuletUnLock(int amuletId)
        {
            var data = new ReqGemAmuletUnlock();
            data.AmuletId = amuletId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGemAmuletUnlock, data);
        }

        // 护符升级
        public void SendGemAmuletLvUp(int amuletId)
        {
            var data = new ReqGemAmuletLvUp();
            data.AmuletId = amuletId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGemAmuletLvUp, data);
        }

        // 护符升阶
        public void SendGemAmuletStageUp(int amuletId)
        {
            var data = new ReqGemAmuletStageUp();
            data.AmuletId = amuletId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGemAmuletStageUp, data);
        }

        // 护符穿戴
        public void SendGemAmuletWear(int amuletId)
        {
            var data = new ReqGemAmuletWear();
            data.AmuletId = amuletId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGemAmuletWear, data);
        }
    }
}