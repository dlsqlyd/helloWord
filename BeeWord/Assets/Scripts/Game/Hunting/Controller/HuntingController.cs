using System.Collections;
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Base;
using SP.Framework;
using UnityEngine;
namespace Slot.Game
{
    public class HuntingController : BaseController<HuntingController>
    {
        public const string HuntingUI = "prefabs/ui/hunting/hunting_ui.prefab";             //狩猎主页
        public const string HuntingAttriUI = "prefabs/ui/hunting/hunting_attri_ui.prefab";  //加成预览
        public const string HuntingBagUI = "prefabs/ui/hunting/hunting_bag_ui.prefab";      //仓库
        public const string HuntingResolveUI = "prefabs/ui/hunting/hunting_resolve_ui.prefab";  //猎物分解界面
        public const string HuntingStatueUI = "prefabs/ui/hunting/hunting_statue_ui.prefab";    //雕像界面
        public const string HuntingSvipUI = "prefabs/ui/hunting/hunting_svip_ui.prefab";        //狩猎特权界面
        public const string HuntingGuildUI = "prefabs/ui/hunting/hunting_guild_ui.prefab";      //狩猎图鉴界面
        public const string HuntingGuildDescUI = "prefabs/ui/hunting/hunting_guildDesc_ui.prefab";  //狩猎图鉴详情
        public int CostNum { get; private set; } //消耗数量
        public int[] RestoreItem { get; private set; } //每X秒回复x个箭矢
        public override void InitController()
        {
            base.InitController(); 
            CostNum = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.hunt_cost_item).Value;
            RestoreItem = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.hunt_restore_item).ValueList.ToArray();
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntPrey, HandleHuntPrey);                           //狩猎
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntRecovery, HandleHuntRecovery);                   //狩猎回收
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntOrderDailyReward, HandleHuntOrderDailyReward);   //狩猎特权每日奖励领取
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntStatueUnlock, HandleHuntStatueUnlock);           //狩猎雕像解锁
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntStatueLvUp, HandleHuntStatueLvUp);               //狩猎雕像升级
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntChangeStatus, HandleHuntChangeStatus);           //狩猎状态切换
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntActiveBook, HandleHuntActiveBook);               //狩猎激活图鉴
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntStatueLvUpReward, HandleHuntStatueLvUpReward);           //狩猎雕像升级奖励 
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntPrey, HandleHuntPrey);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntRecovery, HandleHuntRecovery);                   //狩猎回收
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntOrderDailyReward, HandleHuntOrderDailyReward);   //狩猎特权每日奖励领取
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntStatueUnlock, HandleHuntStatueUnlock);           //狩猎雕像解锁
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntStatueLvUp, HandleHuntStatueLvUp);               //狩猎雕像升级
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntChangeStatus, HandleHuntChangeStatus);           //狩猎状态切换
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntActiveBook, HandleHuntActiveBook);               //狩猎激活图鉴
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntStatueLvUpReward, HandleHuntStatueLvUpReward);           //狩猎雕像升级奖励 
        }

        private void HandleHuntStatueLvUpReward(IMessage message)
        {
            RspHuntStatueLvUpReward data = message as RspHuntStatueLvUpReward;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspHuntStatueLvUpReward, data.Status);
                return;
            }
            GameUtils.ShowServerRewards(data.Rewards);
        }

        private void HandleHuntActiveBook(IMessage message)
        {
            RspHuntActiveBook data = message as RspHuntActiveBook;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspHuntActiveBook, data.Status);
                return;
            }
        }

        private void HandleHuntChangeStatus(IMessage message)
        {
            RspHuntChangeStatus data = message as RspHuntChangeStatus;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspHuntChangeStatus, data.Status);
                return;
            }
        }

        private void HandleHuntStatueLvUp(IMessage message)
        {
            RspHuntStatueLvUp data = message as RspHuntStatueLvUp;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspHuntStatueLvUp, data.Status);
                return;
            }
        }

        private void HandleHuntStatueUnlock(IMessage message)
        {
            RspHuntStatueUnlock data = message as RspHuntStatueUnlock;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspHuntStatueUnlock, data.Status);
                return;
            }
        }

        private void HandleHuntOrderDailyReward(IMessage message)
        {
            RspHuntOrderDailyReward data = message as RspHuntOrderDailyReward;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspHuntOrderDailyReward, data.Status);
                return;
            }
            GameUtils.ShowServerRewards(data.Rewards);
        }

        private void HandleHuntRecovery(IMessage message)
        {
            RspHuntRecovery data = message as RspHuntRecovery;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspHuntRecovery, data.Status);
                return;
            }
            GameUtils.ShowServerRewards(data.Rewards);
        }

        private void HandleHuntPrey(IMessage message)
        {
            RspHuntPrey data = message as RspHuntPrey;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspHuntPrey, data.Status);
                return;
            }
            if(data.HuntStatus == 0 && data.Rewards != null)
            {
                RETime.Instance.CreateSchedule(() =>
                {
                    GameUtils.ShowServerRewards(data.Rewards);
                },1f);
            }
        }

        public void OpenHuntingUI()
        {
            ManagerCenter.UiMgr.OpenUI<HuntingUI>(HuntingUI);
        }
        public void OpenHuntingAttriUI(int id)
        {
            ManagerCenter.UiMgr.OpenUI<HuntingAttriUI>(HuntingAttriUI,id);
        }

        public void OpenHuntingBagUI()
        {
            ManagerCenter.UiMgr.OpenUI<HuntingBagUI>(HuntingBagUI);
        }

        public void OpenHuntingResolveUI(int id)
        {
            ManagerCenter.UiMgr.OpenUI<HuntingResolveUI>(HuntingResolveUI, id);
        }

        public void OpenHuntingStatueUI(int id)
        {
            ManagerCenter.UiMgr.OpenUI<HuntingStatueUI>(HuntingStatueUI,id);
        }

        public void OpenHuntingSvipUI()
        {
            ManagerCenter.UiMgr.OpenUI<HuntingSvipUI>(HuntingSvipUI);
        }

        public void OpenHuntingGuildUI()
        {
            ManagerCenter.UiMgr.OpenUI<HuntingGuildUI>(HuntingGuildUI);
        }

        public void OpenHuntingGuildDescUI(List<HuntBookCfg> bookCfgs)
        {
            ManagerCenter.UiMgr.OpenUI<HuntingGuildDescUI>(HuntingGuildDescUI, bookCfgs);
        }

        //单次狩猎
        public void SendReqHuntPrey(int huntStatus)
        {
            ReqHuntPrey reqHuntPrey = new ReqHuntPrey();
            reqHuntPrey.HuntStatus = huntStatus;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqHuntPrey, reqHuntPrey);
        }

        //狩猎回收
        public void SendReqHuntRecovery(IDictionary<int, int> data)
        {
            ReqHuntRecovery huntRecovery = new ReqHuntRecovery();
            huntRecovery.Product.Add(data);
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqHuntRecovery, huntRecovery);
        }

        //狩猎特权每日奖励
        public void SendReqHuntOrderDailyReward()
        {
            ReqHuntOrderDailyReward reqHuntOrder = new ReqHuntOrderDailyReward();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqHuntOrderDailyReward, reqHuntOrder);
        }

        //雕像解锁
        public void SendReqHuntStatueUnlock(int id)
        {
            ReqHuntStatueUnlock statueUnlock = new ReqHuntStatueUnlock();
            statueUnlock.StatueId = id;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqHuntStatueUnlock, statueUnlock);
        }

        //狩猎雕像升级
        public void SendReqHuntStatueLvUp(int id,int itemNum)
        {
            ReqHuntStatueLvUp huntStatueLvUp = new ReqHuntStatueLvUp();
            huntStatueLvUp.StatueId = id;
            huntStatueLvUp.ItemNum = itemNum;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqHuntStatueLvUp, huntStatueLvUp);
        }

        //狩猎状态切换
        public void SendReqHuntChangeStatus(int val)
        {
            ReqHuntChangeStatus huntChangeStatus = new ReqHuntChangeStatus();
            huntChangeStatus.HuntStatus = val;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqHuntChangeStatus, huntChangeStatus);
        }

        //狩猎激活图鉴
        public void SendReqHuntActiveBook(int bookId)
        {
            ReqHuntActiveBook reqHuntActive = new ReqHuntActiveBook();
            reqHuntActive.BookId = bookId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqHuntActiveBook, reqHuntActive);
        }

        //狩猎雕像升级奖励
        public void SendReqHuntStatueLvUpReward(int id,List<int>lvs)
        {
            ReqHuntStatueLvUpReward reqHuntStatue = new ReqHuntStatueLvUpReward();
            reqHuntStatue.StatueId = id;
            reqHuntStatue.Lv.Add(lvs);
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqHuntStatueLvUpReward, reqHuntStatue);
        }

        //获取雕像附加属性
        public int GetStatueEffect(List<int> lvs, List<int> effect, int slv)
        {
            int val = 0;
            for (int i = 0; i < lvs.Count; i++)
            {
                int lv = lvs[i];
                if (lv > slv)
                    break;
                val = effect[i];
            }
            return val;
        }

        public void SendReqHuntSync()
        {
            ReqHuntSync huntSync = new ReqHuntSync();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqHuntSync, huntSync);
        }

        private string hungtingKey = "hungting_key";
        public bool IsHunting()
        {
            return DataUtils.GetLocalPrivateIntData(hungtingKey, 0) == 1;
        }

        public void SaveHunting()
        {
            DataUtils.SetLocalPrivateIntData(hungtingKey, 1);
        }
    }
}