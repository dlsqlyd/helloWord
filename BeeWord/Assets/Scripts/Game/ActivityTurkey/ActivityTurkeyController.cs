using Google.Protobuf;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using Qd.Proto;
using SP.Framework;
using System;
using System.Collections.Generic;
using BGame.Battle;
using SP.Base;
using UnityEngine;


namespace Slot.Game
{
    // 火鸡大作战
    public partial class ActivityController : BaseController<ActivityController>
    {
        public const string ActTurkeyMainUI = "prefabs/ui/activity/activity_turkey/activityTurkey_main_ui.prefab";
        public const string ActTurkeyRewardUI = "prefabs/ui/activity/activity_turkey/activityTurkey_reward_ui.prefab";
        public const string ActTurkeyTipsUI = "prefabs/ui/activity/activity_turkey/activityTurkey_tips_ui.prefab";
        public const string ActTurkeyRankUI = "prefabs/ui/activity/activity_turkey/activityTurkey_rank_ui.prefab";

        private int syncTurkeyDataType;
        private bool isClickBattle = false;
        public JLong totalDamage;
        private JLong beginMonsterHp;

        public void OpenActTurkeyMainUI()
        {
            syncTurkeyDataType = 1;
            SendSyncActTurkey();
        }

        public void OpenActTurkeyRewardUI()
        {
            ManagerCenter.UiMgr.OpenUI<ActivityTurkeyRewardUI>(ActTurkeyRewardUI);
        }

        public void OpenActTurkeyBuffTipsUI()
        {
            ManagerCenter.UiMgr.OpenUI<ActivityTurkeyTipsUI>(ActTurkeyTipsUI);
        }

        public void OpenActTurkeyRankUI()
        {
            ManagerCenter.UiMgr.OpenUI<ActivityTurkeyRankUI>(ActTurkeyRankUI);
        }

        public void CloseAllTurkeyUI()
        {
            ManagerCenter.UiMgr.CloseUI(ActTurkeyTipsUI);
            ManagerCenter.UiMgr.CloseUI(ActTurkeyRewardUI);
            ManagerCenter.UiMgr.CloseUI(ActTurkeyMainUI);
            ManagerCenter.UiMgr.CloseUI(ActTurkeyRankUI);
        }

        public void SendSyncActTurkey()
        {
            var data = new ReqSyncActTurkey();
            data.ActId = DataCenter.ActivityTurkeyData.ActId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSyncActTurkey, data);
        }

        /// <summary>buff激活 </summary>
        /// <param name="useAd">是否看广告激活</param>
        public void SendActiveBuffActTurkey(bool useAd)
        {
            var data = new ReqActiveBuffActTurkey();
            data.ActId = DataCenter.ActivityTurkeyData.ActId;
            data.UseAdv = useAd;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqActiveBuffActTurkey, data);
        }

        /// <summary>挑战前信息同步</summary>
        public void SendSyncFightActTurkey()
        {
            if (isClickBattle)
                return;
            isClickBattle = true;
            RETime.Instance.CreateSchedule(() =>
            {
                isClickBattle = false;
            }, 2.55f);
            var data = new ReqSyncFightActTurkey();
            data.ActId = DataCenter.ActivityTurkeyData.ActId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSyncFightActTurkey, data);
        }

        // 战斗 结算
        public void SendSettleActTurkey(JInt isWin)
        {
            var data = new ReqSettleActTurkey();
            data.ActId = DataCenter.ActivityTurkeyData.ActId; ;
            data.IsWin = isWin == BattleUtils.GetBoolTrueValue();
            data.AtkSendDmg = totalDamage;
            LifeComponent component = BattleDataManager.Instance.GetWorld().DefHeroEntity.LifeComponent;
            data.DefTakeDmg = beginMonsterHp - component.LifeHP;
            EntityWorld world = BattleDataManager.Instance.GetWorld();
            data.Round = world.CurTime / 1000;
                        // Debug.LogError(" ==== data.Round = " + data.Round);

            data.Signature = ProgramHash.Hash($"atkSendDmg={data.AtkSendDmg}&defTakeDmg={data.DefTakeDmg}&round={data.Round}&iswin={(isWin == BattleUtils.GetBoolTrueValue()).ToString().ToLower()}");  // 签名字段 atkSendDmg=1001&defTakeDmg=1001&round=1001&iswin=false
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSettleActTurkey, data);
        }

        /// <summary>查看排行榜</summary>
        public void SendLookRankActTurkey()
        {
            var data = new ReqLookRankActTurkey();
            data.ActId = DataCenter.ActivityTurkeyData.ActId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqLookRankActTurkey, data);
        }

        private void HandleRspSyncActTurkey(IMessage message)
        {
            var data = message as RspSyncActTurkey;
            if (syncTurkeyDataType == 1)
            {
                syncTurkeyDataType = 0;
                if (data.Status == 0)
                {
                    ManagerCenter.UiMgr.OpenUI<ActivityTurkeyMainUI>(ActTurkeyMainUI);
                }
                else
                {
                    GameUtils.ShowServerCode(RspGameMsg.RspSyncActTurkey, data.Status);
                }
            }
        }

        private void HandleRspSettleActTurkey(IMessage message)
        {
            var data = message as RspSettleActTurkey;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspSettleActTurkey, data.Status, () =>
                {
                    BattleController.Instance.GotoMainBattle(FunctionType.None, false, () =>
                    {
                        OpenTurkeyMainUI();
                    });
                }, () =>
                {
                    BattleController.Instance.GotoMainBattle(FunctionType.None, false, () =>
                   {
                       OpenTurkeyMainUI();
                   });
                });
                return;
            }

            GameUtils.ShowServerRewards(data.Rewards, () =>
            {
                BattleController.Instance.GotoMainBattle(FunctionType.None, false, () =>
                {
                    OpenTurkeyMainUI();
                });
            }, false, true);

            void OpenTurkeyMainUI()
            {
                if (!DataCenter.ActivityTurkeyData.Open)
                {
                    GameUtils.ShowActivityEndTipUI();
                    return;
                }

                OpenActTurkeyMainUI();
            }
        }

        private void HandleRspActiveBuffActTurkey(IMessage message)
        {
            var data = message as RspActiveBuffActTurkey;
            if (data.Status != 0) GameUtils.ShowServerCode(RspGameMsg.RspActiveBuffActTurkey, data.Status);
        }

        private void HandleRspSyncFightActTurkey(IMessage message)
        {
            var data = message as RspSyncFightActTurkey;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspSyncFightActTurkey, data.Status);
                return;
            }
        }

        private void HandleRspLookRankActTurkey(IMessage message)
        {
            var data = message as RspLookRankActTurkey;
            if (data.Status != 0) GameUtils.ShowServerCode(RspGameMsg.RspLookRankActTurkey, data.Status);
        }


        void OnTurkeyBattleEnd(JInt isWin)
        {
            SendSettleActTurkey(isWin);
        }

        private void OnDamageHurt(int entityId, long hp, HURT_TYPE hurtType, int extraNum)
        {
            
        }

    }
}