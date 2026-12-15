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
    public partial class ActivityController : BaseController<ActivityController>
    {
        [Preserve]
        public ActivityController() { }

        public const string ActivitySeventUiPath = "prefabs/ui/activity/seven/activitySeven_ui.prefab";
        public const string ActivitySevenLoginUIPath = "prefabs/ui/activity/seven_login/activitySevenLogin_ui.prefab";
        public const string OptionalChooseUIPath = "prefabs/ui/activity/activity_optional/activity_optional_choose_ui.prefab";
        public const string ActivityOptionalPath = "prefabs/ui/activity/activity_optional/activity_optional_ui.prefab";
        public const string ActivityMainUIPath = "prefabs/ui/activity/activity_main_ui.prefab";
        public override void InitController()
        {
            DataCenter.ActivitySevenData.SetIsIOSExamine(PayController.Instance.IsIOSExamine);
        }
        
        public void OpenActivityMainUI(BottomPageTag pageTag = BottomPageTag.ActivitySevenLogin, int subTab = 0)
        {
// #if (UNITY_WEBGL && WECHAT_MINI)
//             ManagerCenter.UiMgr.OpenUI<ShopMainUI>(ShopMainUIPath, pageTag, subTab);
// #else
//             if (PayController.Instance.IsIOSExamine)
//                 ManagerCenter.UiMgr.OpenUI<UIReview>(MainReviewUIPath);
//             else
                ManagerCenter.UiMgr.OpenUI<ActivityMainUI>(ActivityMainUIPath, pageTag, subTab);
// #endif
        }
        
        public void OpenActivityOptionalUI()
        {
            ManagerCenter.UiMgr.OpenUI<ActivityOptionalUI>(ActivityOptionalPath);
        }

        public void OpenOptionalChooseUI(ActivityType actType, int pkgId, List<ActOptionalRewardEntity> entities, int idx = 0)
        {
            ManagerCenter.UiMgr.OpenUI<ActivityOptionalChooseUI>(OptionalChooseUIPath, actType, pkgId, entities, idx);
        }

        public void CloseOptionalChooseUI()
        {
            ManagerCenter.UiMgr.CloseUI(OptionalChooseUIPath);
        }

        public void CloseActivityMainUI()
        {
            ManagerCenter.UiMgr.CloseUI(ActivityMainUIPath);
        }

        /// <summary>
        /// 打开七日活动
        /// </summary>
        /// <param name="subTyp">1：奖励页签</param>
        public void OpenActivitySevenUI()
        {
            ManagerCenter.UiMgr.OpenUI<ActivitySevenUI>(ActivitySeventUiPath);
        }

        public void OpenActivitySevenLoginUI()
        {
            ManagerCenter.UiMgr.OpenUI<ActivitySevenLoginUI>(ActivitySevenLoginUIPath);
        }

        public void CloseActivitySevenUI()
        {
            ManagerCenter.UiMgr.CloseUI(ActivitySeventUiPath);
        }

        public void SendSyncAfterLogin()
        {
            //SendGetAgencySync();
            //SendSyncActCastle();
            //SendSyncScoreCastle();
            //SendSyncActTurkey();
            //SendSyncCalRecharge();
            //SendReqSyncActSuperRet();
        }

        // 发送需要同步的活动数据
        public void SendSyncAllActivity()
        {
            var baseDataDic = DataCenter.AllActivityData.GetAllActivityData();
            List<int> reqActTyps = new List<int>();
            foreach (var item in baseDataDic)
            {
                ActivityType actType = item.Key;
                var actData = item.Value;
                if (actData?.ActivityCfg != null && !string.IsNullOrEmpty(actData.ActivityCfg.OpenTime) && !string.IsNullOrEmpty(actData.ActivityCfg.EndTime))
                {
                    reqActTyps.Add((int)actType);
                }
            }

            List<int> extarActTypes = new List<int>();
            reqActTyps.AddRange(extarActTypes);

            if (reqActTyps.Count > 0)
            {
                var data = new ReqSyncActivity();
                data.ActType.AddRange(reqActTyps);
                ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSyncActivity, data);
            }
        }

        /// <summary>
        /// 领取免费礼包
        /// </summary>
        public void SendDrawFreePkgAct(int packageId, ActivityType actType)
        {
            var data = new ReqDrawFreePkgAct();
            data.PkgId = packageId;
            data.ActType = (int)actType;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqDrawFreePkgAct, data);
        }


        //七日登陆奖励领取
        public void SendActDrawLogin(int day)
        {
            var data = new ReqDrawLoginGift();
            data.GiftId = day;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqDrawLoginGift, data);
        }

        // 同步七日活动数据
        public void SendSyncActActiveTask()
        {
            if (DataCenter.ActivitySevenData.Open)
            {
                var data = new ReqSyncActActiveTask();
                ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSyncActActiveTask, data);
            }
        }

        // 七日活动领取任务奖励
        public void SendActActiveTaskReward(int taskId)
        {
            var data = new ReqActActiveTaskReward();
            data.TaskId = taskId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqActActiveTaskReward, data);
        }

        // 七日活动领取进度奖励
        public void SendActActiveProgressReward(int progressId)
        {
            var data = new ReqActActiveProgressReward();
            data.LvId = progressId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqActActiveProgressReward, data);
        }

        /// <summary>
        /// 七日活动领取免费礼包
        /// </summary>
        public void SendDrawActivFreePkgAct(int packageId)
        {
            var data = new ReqDrawFreeActiveTask();
            data.PkId = packageId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqDrawFreeActiveTask, data);
        }



        #region 达标活动
        public const string ActivitySummonUiPath = "prefabs/ui/activity/summon/activitySummon_ui.prefab";

        /// <summary>
        /// 打开达标活动, 图腾召唤  随从召唤
        /// </summary>
        public void OpenActivitySummonUI()
        {
            ManagerCenter.UiMgr.OpenUI<ActivitySummonUI>(ActivitySummonUiPath);
        }

        public void SendReqSummonStandardSync()
        {
            var data = new ReqSummonStandardSync();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSummonStandardSync, data);
        }

        public void SendReqSummonStandardReward(int actId, int taskId)
        {
            var data = new ReqSummonStandardReward();
            data.Typ = actId;
            data.LevelId = taskId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSummonStandardReward, data);
        }

        // 下一回合
        public void SendReqSummonStandardNextRound(int actId, int round)
        {
            var data = new ReqSummonStandardNextRound();
            data.Typ = actId;
            data.Round = round;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSummonStandardNextRound, data);
        }

        // 召唤达标免费礼包
        public void SendReqSummonStandardFreePkg(int pkgId)
        {
            var data = new ReqSummonStandardFreePkg();
            data.Typ = DataCenter.ActivitySummonStandardData.ActId;
            data.PkgId = pkgId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSummonStandardFreePkg, data);
        }


        private void HandleTaskRoundChanged(ActivityType actType)
        {
            SendReqSummonStandardNextRound(DataCenter.ActivitySummonStandardData.ActId, DataCenter.ActivitySummonStandardData.CurRound);
        }


        #endregion

        #region 调查协会

        public const string AgencyMainUIPath = "prefabs/ui/activity/activity_agencyclue/activityagencyclue_main_ui.prefab";

        public void OpenAgencyMainUI()
        {
            ManagerCenter.UiMgr.OpenUI<ActivityagencyclueMainUI>(AgencyMainUIPath);
        }

        /// <summary>
        /// 调查协会活动数据sync
        /// </summary>
        /// <param name="taskId"></param>
        public void SendGetAgencySync()
        {
            var data = new ReqAgencySync();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqAgencySync, data);
        }

        /// <summary>
        /// 调查协会调查令领奖
        /// </summary>
        /// <param name="actId">调查令ID</param>
        /// <param name="typ">1普通奖励 2付费奖励</param>
        public void SendAgencyClueReward(int lvId, int typ)
        {
            var data = new ReqAgencyClueReward();
            data.LvId = lvId;
            data.Type = typ;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqAgencyClueReward, data);
        }

        /// <summary>调查协会活动任务奖励</summary>
        public void SendAgencyTaskReward(int taskId)
        {
            var data = new ReqAgencyTaskReward();
            data.TaskId = taskId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqAgencyTaskReward, data);
        }

        /// <summary>调查协会活动自选礼包</summary>
        public void SendAgencyChoiceGift(int pkgId, int rewardIndex)
        {
            var data = new ReqAgencyChoiceGift();
            data.PkgId = pkgId;
            data.OptionRewardIndex = rewardIndex;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqAgencyChoiceGift, data);
        }

        private void HandleAgencySync(IMessage message)
        {
            var data = message as RspAgencySync;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspAgencySync, data.Status);
            }
        }

        private void HandleAgencyClueReward(IMessage message)
        {
            var data = message as RspAgencyClueReward;
            if (data.Status == 0)
            {
                GameUtils.ShowServerRewards(data.Rewards);
            }
            else
            {
                GameUtils.ShowServerCode(RspGameMsg.RspAgencyClueReward, data.Status);
            }
        }

        private void HandleAgencyTaskReward(IMessage message)
        {
            var data = message as RspAgencyTaskReward;
            if (data.Status == 0)
            {
                GameUtils.ShowServerRewards(data.Rewards);
            }
            else
            {
                GameUtils.ShowServerCode(RspGameMsg.RspAgencyTaskReward, data.Status);
            }
        }

        private void HandleAgencyChoiceGift(IMessage message)
        {
            var data = message as RspAgencyChoiceGift;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspAgencyChoiceGift, data.Status);
            }
        }

        #endregion

        #region 特惠活动
        // 自选礼包选择
        public void SendOptionalSelectActChoiceGift(int actID, int pkgId, Dictionary<int, int> choices)
        {
            var data = new ReqSelectActChoiceGift();
            data.ActId = actID;
            data.PkgId = pkgId;
            foreach (var choice in choices)
            {
                data.Choices.Add(choice.Key, choice.Value);
            }
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSelectActChoiceGift, data);
        }

        // 自选礼包活动同步
        public void SendOptionalSyncActChoiceGift()
        {
            var data = new ReqSyncActChoiceGift();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSyncActChoiceGift, data);
        }
        #endregion

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
            GameEvent.PayContainer.AddListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);

            DataEvent.MainContainer.AddListener<int>(MainDataType.PlayerUP, HandleRoleLvUp);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSettleMainLevel, HandleRspSettleMainLevel);

            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncActivity, HandleRspSyncActivity);

            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncActActiveTask, HandleRspSyncActActiveTask);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawFreePkgAct, HandleRspDrawFreePkgAct);

            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspActActiveTaskReward, HandleRspActActiveTaskReward);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspActActiveProgressReward, HandleRspActActiveProgressReward);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawFreeActiveTask, HandleRspDrawFreeActiveTask);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawLoginGift, HandleDrawLoginGift);

            DataEvent.AllActivityContainer.AddListener<ActivityType>(AllActivityEventType.ActRoundChanged, HandleTaskRoundChanged);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSummonStandardReward, HandleRspSummonStandardReward);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSummonStandardFreePkg, HandleRspSummonStandardFreePkg);

            //// 调查协会活动
            //GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspAgencySync, HandleAgencySync);
            //GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspAgencyClueReward, HandleAgencyClueReward);
            //GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspAgencyTaskReward, HandleAgencyTaskReward);
            //GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspAgencyChoiceGift, HandleAgencyChoiceGift);

            //GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspStoneGaCha, HandleRspStoneGaCha);
            //GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspStoneGaChaChoiceGift, HandleRspStoneGaChaChoiceGift);

            //// 古堡争夺战
            //GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncActCastle, HandleRspSyncActCastle);
            //GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMatchPvpCastle, HandleRspMatchPvpCastle);
            //GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBtSettlePveCastle, HandleBtSettlePveCastle);
            //GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBtSettlePvpCastle, HandleRspBtSettlePvpCastle);
            //GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncScoreCastle, HandleRspSyncScoreCastle);
            //GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspLookRankCastle, HandleRspLookRankCastle);
            //GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspJoinCastle, HandleRspJoinCastle);
            //GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspInitMonsterCastle, HandleRspInitMonsterCastle);
            //GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFirstJoinCastle, HandleRspFirstJoinCastle);
            //GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspCastlePassReward, HandleRspCastlePassReward);
            //GameEvent.BattleContainer.AddListener<BattleMode, JInt>(BattleEventType.BattleEnd, _OnBattleEnd);

            // 自选礼包活动
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSelectActChoiceGift, HandleSelectActChoiceGift);

            //// 感恩节活动
            //GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncActTurkey, HandleRspSyncActTurkey);
            //GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSettleActTurkey, HandleRspSettleActTurkey);
            //GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspActiveBuffActTurkey, HandleRspActiveBuffActTurkey);
            //GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncFightActTurkey, HandleRspSyncFightActTurkey);
            //GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspLookRankActTurkey, HandleRspLookRankActTurkey);
            //GameEvent.BattleContainer.AddListener<int, long, HURT_TYPE, int>(BattleEventType.DamageHurt, OnDamageHurt);

            //// 累充活动
            //GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGachaCalRecharge, HandleRspGachaCalRecharge);

            ////超级返利活动
            //GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspCheckActSuperRet, HandleRspCheckActSuperRet);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
            GameEvent.PayContainer.RemoveListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);

            DataEvent.MainContainer.RemoveListener<int>(MainDataType.PlayerUP, HandleRoleLvUp);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSettleMainLevel, HandleRspSettleMainLevel);

            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncActivity, HandleRspSyncActivity);

            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncActActiveTask, HandleRspSyncActActiveTask);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawFreePkgAct, HandleRspDrawFreePkgAct);

            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspActActiveTaskReward, HandleRspActActiveTaskReward);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspActActiveProgressReward, HandleRspActActiveProgressReward);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawFreeActiveTask, HandleRspDrawFreeActiveTask);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawLoginGift, HandleDrawLoginGift);

            DataEvent.AllActivityContainer.RemoveListener<ActivityType>(AllActivityEventType.ActRoundChanged, HandleTaskRoundChanged);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSummonStandardReward, HandleRspSummonStandardReward);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSummonStandardFreePkg, HandleRspSummonStandardFreePkg);

            //// 调查协会活动
            //GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspAgencySync, HandleAgencySync);
            //GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspAgencyClueReward, HandleAgencyClueReward);
            //GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspAgencyTaskReward, HandleAgencyTaskReward);
            //GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspAgencyChoiceGift, HandleAgencyChoiceGift);

            //GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspStoneGaCha, HandleRspStoneGaCha);
            //GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspStoneGaChaChoiceGift, HandleRspStoneGaChaChoiceGift);

            //// 古堡争夺战
            //GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncActCastle, HandleRspSyncActCastle);
            //GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMatchPvpCastle, HandleRspMatchPvpCastle);
            //GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBtSettlePveCastle, HandleBtSettlePveCastle);
            //GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBtSettlePvpCastle, HandleRspBtSettlePvpCastle);
            //GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncScoreCastle, HandleRspSyncScoreCastle);
            //GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspLookRankCastle, HandleRspLookRankCastle);
            //GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspJoinCastle, HandleRspJoinCastle);
            //GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspInitMonsterCastle, HandleRspInitMonsterCastle);
            //GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFirstJoinCastle, HandleRspFirstJoinCastle);
            //GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspCastlePassReward, HandleRspCastlePassReward);
            //GameEvent.BattleContainer.RemoveListener<BattleMode, JInt>(BattleEventType.BattleEnd, _OnBattleEnd);

            // 自选礼包活动
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSelectActChoiceGift, HandleSelectActChoiceGift);

            //// 感恩节活动
            //GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncActTurkey, HandleRspSyncActTurkey);
            //GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSettleActTurkey, HandleRspSettleActTurkey);
            //GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspActiveBuffActTurkey, HandleRspActiveBuffActTurkey);
            //GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncFightActTurkey, HandleRspSyncFightActTurkey);
            //GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspLookRankActTurkey, HandleRspLookRankActTurkey);
            //GameEvent.BattleContainer.RemoveListener<int, long, HURT_TYPE, int>(BattleEventType.DamageHurt, OnDamageHurt);

            //// 累充活动
            //GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGachaCalRecharge, HandleRspGachaCalRecharge);

            ////超级返利活动
            //GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspCheckActSuperRet, HandleRspCheckActSuperRet);
        }

        private void HandleSelectActChoiceGift(IMessage message)
        {
            var data = message as RspSelectActChoiceGift;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspSelectActChoiceGift, data.Status);
            }
        }

        private void _OnBattleEnd(BattleMode battleMode, JInt isWin)
        {
            OnBattleEnd(battleMode, isWin);
        }

        protected void OnBattleEnd(BattleMode battleMode, JInt isWin)
        {
          
        }

        private void HandleDrawLoginGift(IMessage message)
        {
            RspDrawLoginGift data = message as RspDrawLoginGift;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspDrawLoginGift, data.Status);
                return;
            }
            GameUtils.ShowServerRewards(data.Rewards);
        }

        private void HandleCrossDay()
        {
            SendSyncActActiveTask(); // 跨天需要同步数据
            //SendGetAgencySync();
            //SendReqSummonStandardSync();
            //SendSyncActCastle();
            //SendSyncScoreCastle();
            //SendSyncActTurkey();
            //SendSyncCalRecharge();
            SendSyncAllActivity();
            SendOptionalSyncActChoiceGift();
            //SendReqSyncActSuperRet();
        }

        private void HandlePayReward(int id, Rewards rewards)
        {
            //if (DataCenter.ActivityLuckyEggData.Open)
            //{
            //    if (!DataCenter.ActivityLuckyEggData.IsTodayCharge)
            //    {
            //        SendSyncCalRecharge();
            //    }
            //}
            var packageCfgList = ConfigCenter.PackageCfgColl.GetDataByRechargeId(id);
            if (DataUtils.IsNull(packageCfgList))
            {
                return;
            }
            var packageCfg = packageCfgList[0];
            if (packageCfg.Rule == (int)PackageRuleType.ActSevenGift)
            {
                GameUtils.ShowServerRewards(rewards);
            }
        }

        private void HandleRoleLvUp(int lv)
        {
            DataEvent.AllActivityContainer.TriggerEvent(AllActivityEventType.Refresh);
        }

        private void HandleRspSettleMainLevel(IMessage message)
        {
            var rsp = message as RspSettleMainLevel;
            if (!rsp.IsWin)
            {
                //什么都不处理 服务器打点试用
                return;
            }
            if (rsp?.Status != 0)
                return;

            DataEvent.AllActivityContainer.TriggerEvent(AllActivityEventType.Refresh);
        }

        private void HandleRspSyncActivity(IMessage message)
        {
            var data = message as RspSyncActivity;
            if (data.Status != 0)
            {
                return;
            }
            DataEvent.AllActivityContainer.TriggerEvent(AllActivityEventType.Refresh);
        }

        private void HandleRspSyncActActiveTask(IMessage message)
        {
            var data = message as RspSyncActActiveTask;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspSyncActActiveTask, data.Status);
                return;
            }

            //var tasks = data.Data.Tasks;
            //foreach (var item in tasks)
            //{
            //    RELog.LogWarning($"===>>>>七日目标任务进度  taskId = {item.Key}   taskValue = {item.Value}");
            //}

        }

        private void HandleRspDrawFreePkgAct(IMessage message)
        {
            var data = message as RspDrawFreePkgAct;
            if (data.Status == 0)
            {
                GameUtils.ShowServerRewards(data.Rewards);
            }
            else
            {
                GameUtils.ShowServerCode(RspGameMsg.RspDrawFreePkgAct, data.Status);
            }
        }


        private void HandleRspActActiveTaskReward(IMessage message)
        {
            var data = message as RspActActiveTaskReward;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspActActiveTaskReward, data.Status);
                return;
            }

            var list = DataUtils.ServerRewardsConvertReward(data.Rewards);
            var point = ConfigCenter.ActivityActiveTaskCfgColl.GetDataById(data.TaskId).RewardPoint;
            list.Add(new RewardData(RewardType.Item, ItemConst.SevenTaskActivePoint, point));
            GameUtils.ShowRewards(list);
        }

        private void HandleRspActActiveProgressReward(IMessage message)
        {
            var data = message as RspActActiveProgressReward;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspActActiveProgressReward, data.Status);
                return;
            }

            GameUtils.ShowServerRewards(data.Rewards);
        }

        private void HandleRspDrawFreeActiveTask(IMessage message)
        {
            var data = message as RspDrawFreeActiveTask;
            if (data.Status == 0)
            {
                GameUtils.ShowServerRewards(data.Rewards);
            }
            else
            {
                GameUtils.ShowServerCode(RspGameMsg.RspDrawFreeActiveTask, data.Status);
            }
        }


        private void HandleRspSummonStandardReward(IMessage message)
        {
            var data = message as RspSummonStandardReward;
            if (data.Status == 0)
            {
                GameUtils.ShowServerRewards(data.Rewards);
            }
            else
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGlyphsSummonMasterReward, data.Status);
            }
        }

        private void HandleRspSummonStandardFreePkg(IMessage message)
        {
            var data = message as RspSummonStandardFreePkg;
            if (data.Status == 0)
            {
                GameUtils.ShowServerRewards(data.Rewards);
            }
            else
            {
                GameUtils.ShowServerCode(RspGameMsg.RspSummonStandardFreePkg, data.Status);
            }
        }
    }
}