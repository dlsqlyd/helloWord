using System;
using System.Collections.Generic;
using Google.Protobuf;
using Slot.Config;
using Slot.Data;
using Qd.Proto;
using SP.Framework;
using SP.Base;
using BGame.Battle;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Diagnostics;

namespace Slot.Game
{
    public class ActivityShadowController : BaseController<ActivityShadowController>
    {
        private const string EventMonsterUI = "prefabs/ui/activity/activity_shadow/activityshadow_event_monster_ui.prefab";
        private const string EventPvpUI = "prefabs/ui/activity/activity_shadow/activityshadow_event_pvp_ui.prefab";
        private const string MainUI = "prefabs/ui/activity/activity_shadow/activityshadow_main_ui.prefab";
        private const string NextLevelUI = "prefabs/ui/activity/activity_shadow/activityshadow_next_level_ui.prefab";
        private const string RankUI = "prefabs/ui/activity/activity_shadow/activityshadow_rank_ui.prefab";
        private const string StaminaUI = "prefabs/ui/activity/activity_shadow/activityshadow_stamina_ui.prefab";
        private const string EventGiftUI = "prefabs/ui/activity/activity_shadow/activityshadow_shop_ui.prefab";
        private const string GiftUI = "prefabs/ui/activity/activity_shadow/activityshadow_gift_ui.prefab";
        private const string PreviewUI = "prefabs/ui/activity/activity_shadow/activityshadow_award_preview_ui.prefab";
        private const string BagUI = "prefabs/ui/activity/activity_shadow/activityshadow_bag_ui.prefab";
        private const string EventBoxUI = "prefabs/ui/activity/activity_shadow/activityshadow_event_box_ui.prefab";
        private const string RecordUI = "prefabs/ui/activity/activity_shadow/activityshadow_record_ui.prefab";
        private const string MarkUI = "prefabs/ui/activity/activity_shadow/activityshadow_mark_ui.prefab";
        private const string AssistUI = "prefabs/ui/activity/activity_shadow/activityshadow_assist_ui.prefab";

        private bool openUI = false;
        private MarkEntity markEntity;
        public bool IsOpenAssist;
        private Dictionary<int, long> TotalDmgDic = new Dictionary<int, long>();
        private Dictionary<int, long> BeginHpDic = new Dictionary<int, long>();
        private JInt IsWin;
        private bool isClickBattle = false;

        public void OpenEventMonsterUI(MonsterShadowEvent monsterShadowEvent)
        {
            ManagerCenter.UiMgr.OpenUI<ActivityshadowEventMonsterUI>(EventMonsterUI, monsterShadowEvent);
        }

        public void OpenEventPvpUI(PvpShadowEvent pvpShadowEvent)
        {
            ManagerCenter.UiMgr.OpenUI<ActivityshadowEventPvpUI>(EventPvpUI, pvpShadowEvent);
        }

        public void OpenMainUI()
        {
            // ManagerCenter.UiMgr.OpenUI<ActivityshadowMainUI>(MainUI);
        }

        public void OpenNextLevelUI(int layer)
        {
            ManagerCenter.UiMgr.OpenUI<ActivityshadowNextLevelUI>(NextLevelUI, layer);
        }

        public void OpenRankUI(RspRankShadow data)
        {
            ManagerCenter.UiMgr.OpenUI<ActivityshadowRankUI>(RankUI, data);
        }

        public void OpenStaminaUI(Action<int> action)
        {
            ManagerCenter.UiMgr.OpenUI<ActivityshadowStaminaUI>(StaminaUI, action);
        }

        // 流浪商人商店(弹窗)
        public void OpenEventGiftUI()
        {
            ManagerCenter.UiMgr.OpenUI<ActivityshadowShopUI>(EventGiftUI);
        }

        /// <summary>普通地牢商店</summary>
        public void OpenGiftUI()
        {
            bool showEventGift = DataCenter.ActivityShadowData.EventGiftCd > 0;
            ManagerCenter.UiMgr.OpenUI<ActivityshadowGiftUI>(GiftUI, showEventGift);
        }

        // 宝箱界面
        public void OpenEventBoxUI()
        {
            ManagerCenter.UiMgr.OpenUI<ActivityshadowEventBoxUI>(EventBoxUI);
        }

        /// <summary>打开奖励预览</summary>
        /// <param name="layer"> 地牢层数配置id</param>
        public void OpenAwardPreviewUI(int layer)
        {
            ManagerCenter.UiMgr.OpenUI<ActivityshadowAwardPreviewUI>(PreviewUI, layer);
        }

        // 战报界面
        public void OpenRecordUI(List<PVPBattleLog> battleLogs, List<PVPBattleLog> globalBattleLogs)
        {
            IsOpenAssist = false;
            ManagerCenter.UiMgr.OpenUI<ActivityshadowRecordUI>(RecordUI, battleLogs, globalBattleLogs);
        }

        public void OpenMarkUI(MarkEntity markEntity)
        {
            ManagerCenter.UiMgr.OpenUI<ActivityshadowMarkUI>(MarkUI, markEntity);
        }

        public void OpenAssistUI(IList<ActShadowDefFlagLog> data)
        {
            ManagerCenter.UiMgr.OpenUI<ActivityshadowAssistUI>(AssistUI, data);
        }

        public void SendSyncShadow(int actId, bool openUI = false)
        {
            var data = new ReqSyncShadow();
            this.openUI = openUI;

            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSyncShadow, data);
        }

        public void SendNextEventShadow(int actId)
        {
            var data = new ReqNextEventShadow();

            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqNextEventShadow, data);
        }

        public void SendDoEventShadow(int id)
        {
            var data = new ReqDoEventShadow();

            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqDoEventShadow, data);
        }

        public void SendRankShadow(int id)
        {
            var data = new ReqRankShadow();

            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqRankShadow, data);
        }

        public void SendNextFloorShadow(int actId, bool isUsePassItem)
        {
            var data = new ReqNextFloorShadow();
            data.IsUsePassItem = isUsePassItem;

            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqNextFloorShadow, data);
        }

        public void SendBattleLog(int actId)
        {
            var data = new ReqBattleLogShadow();

            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqBattleLogShadow, data);
        }

        public void SendOpenFolderBox(int actId, int boxIndex)
        {
            var data = new ReqOpenFolderBoxShadow();
            data.BoxIndex = boxIndex;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqOpenFolderBoxShadow, data);
        }

        public void SendSettleShadow(JInt isWin)
        {
            IsWin = isWin;
            var data = new ReqSettleShadow();
            data.BtInfo = GenerateBattleSettle(isWin);
            string result = JsonConvert.SerializeObject(data.BtInfo, Formatting.None).Replace(" ", "").ToLower();
            data.Sign = ProgramHash.Hash(result);
            RELog.Log("str = " + result + " / Signature = " + data.Sign);
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSettleShadow, data);
        }

        private BattleSettle GenerateBattleSettle(JInt isWin)
        {
            BattleSettle battleSettle = new BattleSettle();
            battleSettle.IsWin = isWin == BattleUtils.GetBoolTrueValue();
            EntityBase atk = BattleDataManager.Instance.GetWorld().HeroEntity;
            EntityBase def = BattleDataManager.Instance.GetWorld().DefHeroEntity;
            battleSettle.AtkDmgTotal = TotalDmgDic.ContainsKey(atk.ID) ? TotalDmgDic[atk.ID] : 0;
            battleSettle.AtkDmgTotal = TotalDmgDic.ContainsKey(def.ID) ? TotalDmgDic[def.ID] : 0;
            battleSettle.AtkObj.Add(EntityToBtObject(atk));
            battleSettle.DefObj.Add(EntityToBtObject(def));
            return battleSettle;
        }

        private BtObject EntityToBtObject(EntityBase entity)
        {
            BtObject btObject = new BtObject();
            btObject.Id = 1;
            if (entity.CampComponent.ObjectType == OBJECT_TYPE.Hero)
                btObject.Type = BattleTargetType.BttHero;
            else if (entity.CampComponent.ObjectType == OBJECT_TYPE.Partner)
                btObject.Type = BattleTargetType.BttPet;
            else if (entity.CampComponent.ObjectType == OBJECT_TYPE.Monster)
                btObject.Type = BattleTargetType.BttMonster;
            else
                UnityEngine.Debug.LogWarning(" error OBJECT_TYPE type = " + entity.CampComponent.ObjectType);
            btObject.Dmg = TotalDmgDic.ContainsKey(entity.ID) ? TotalDmgDic[entity.ID] : 0;
            btObject.NowHp = entity.LifeComponent.LifeHP;
            btObject.OldHp = BeginHpDic.ContainsKey(entity.ID) ? BeginHpDic[entity.ID] : 0;
            return btObject;
        }

        public void SendSettleFlagShadow(JInt isWin)
        {
            IsWin = isWin;
            var data = new ReqBattleSettleFlagShadow();
            data.BtSettle = GenerateBattleSettle(isWin);
            string result = JsonConvert.SerializeObject(data.BtSettle, Formatting.None).Replace(" ", "").ToLower();
            data.Sign = ProgramHash.Hash(result);
            RELog.Log("str222 = " + result + " / Signature = " + data.Sign);
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqBattleSettleFlagShadow, data);
        }

        public void SendSyncCampDigestBuffShadow(MarkEntity entity)
        {
            int curfreeNum = DataCenter.SoulGearData.GetBagEmptyCount();
            int num = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.activity_shadow_fight_dinosoul_bag).Value;
            if (curfreeNum < num)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDinoSoul_Tips25));
                return;
            }

            this.markEntity = entity;
            var data = new ReqSyncCampDigestBuffShadow();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSyncCampDigestBuffShadow, data);
        }

        public void SendFlagShadow(int actId)
        {
            var data = new ReqFlagShadow();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqFlagShadow, data);
        }

        public void SendAllFlagsShadow(int actId)
        {
            var data = new ReqAllFlagsShadow();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqAllFlagsShadow, data);
        }

        public void SendSyncFlagCampShadow(int actId, int roleId, MarkEntity markEntity)
        {
            var data = new ReqSyncFlagCampShadow();
            data.FlagRoleId = roleId;
            this.markEntity = markEntity;

            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSyncFlagCampShadow, data);
        }

        public void SendLookFlagLogShadow(int actId, int roleId)
        {
            var data = new ReqLookFlagLogShadow();
            data.FlagRoleId = roleId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqLookFlagLogShadow, data);
        }

        public void SendLookOneFlagInfoShadow(int actId)
        {
            var data = new ReqLookOneFlagInfoShadow();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqLookOneFlagInfoShadow, data);
        }

        public void SendReqDrawFreeShadow(int pkId)
        {
            var data = new ReqDrawFreeShadow();
            data.PkId = pkId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqDrawFreeShadow, data);
        }

        public void CloseAll()
        {
            ManagerCenter.UiMgr.CloseUI(EventMonsterUI);
            ManagerCenter.UiMgr.CloseUI(EventPvpUI);
            ManagerCenter.UiMgr.CloseUI(MainUI);
            ManagerCenter.UiMgr.CloseUI(NextLevelUI);
            ManagerCenter.UiMgr.CloseUI(RankUI);
            ManagerCenter.UiMgr.CloseUI(StaminaUI);
            ManagerCenter.UiMgr.CloseUI(EventGiftUI);
            ManagerCenter.UiMgr.CloseUI(GiftUI);
            ManagerCenter.UiMgr.CloseUI(PreviewUI);
            ManagerCenter.UiMgr.CloseUI(BagUI);
            ManagerCenter.UiMgr.CloseUI(EventBoxUI);
            ManagerCenter.UiMgr.CloseUI(RecordUI);
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncShadow, HandleSyncShadow);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspNextEventShadow, HandleNextEventShadow);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDoEventShadow, HandleDoEventShadow);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRankShadow, HandleRankShadow);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspNextFloorShadow, HandleNextFloorShadow);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBattleLogShadow, HandleBattleLog);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspOpenFolderBoxShadow, HandleOpenFolderBox);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRestoreTpowerShadow, HandleRestoreTpower);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncCampDigestBuffShadow, HandleSyncCampDigestBuffShadow);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFlagShadow, HandleFlagShadow);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncFlagCampShadow, HandleSyncFlagCampShadow);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspLookOneFlagInfoShadow, HandleLookOneFlagInfoShadow);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspLookFlagLogShadow, HandleLookFlagLogShadow);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSettleShadow, HandleSettleShadow);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBattleSettleFlagShadow, HandleSettleFlagShadow);
            GameEvent.BattleContainer.AddListener<int, long, HURT_TYPE, int>(BattleEventType.DamageHurt, OnDamageHurt);
            GameEvent.BattleContainer.AddListener<BattleMode, JInt>(BattleEventType.BattleEnd, OnBattleEnd);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncShadow, HandleSyncShadow);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspNextEventShadow, HandleNextEventShadow);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDoEventShadow, HandleDoEventShadow);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRankShadow, HandleRankShadow);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspNextFloorShadow, HandleNextFloorShadow);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBattleLogShadow, HandleBattleLog);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspOpenFolderBoxShadow, HandleOpenFolderBox);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRestoreTpowerShadow, HandleRestoreTpower);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncCampDigestBuffShadow, HandleSyncCampDigestBuffShadow);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFlagShadow, HandleFlagShadow);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncFlagCampShadow, HandleSyncFlagCampShadow);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspLookOneFlagInfoShadow, HandleLookOneFlagInfoShadow);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspLookFlagLogShadow, HandleLookFlagLogShadow);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSettleShadow, HandleSettleShadow);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBattleSettleFlagShadow, HandleSettleFlagShadow);
            GameEvent.BattleContainer.RemoveListener<int, long, HURT_TYPE, int>(BattleEventType.DamageHurt, OnDamageHurt);
            GameEvent.BattleContainer.RemoveListener<BattleMode, JInt>(BattleEventType.BattleEnd, OnBattleEnd);
        }


        private void OnDamageHurt(int entityId, long hp, HURT_TYPE hurtType, int extraNum)
        {
        }


        private void HandleSyncShadow(IMessage message)
        {
            var data = message as RspSyncShadow;
            if (data.Status != 0)
            {
                if (data.Status == 1 && ManagerCenter.UiMgr.GetUI("prefabs/ui/main/main_ui.prefab"))  // 在主界面，如果活动结束不提示
                {
                    return;
                }

                GameUtils.ShowServerCode(RspGameMsg.RspSyncShadow, data.Status);
                return;
            }
        }

        private void HandleNextEventShadow(IMessage message)
        {
            var data = message as RspNextEventShadow;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspNextEventShadow, data.Status);
                return;
            }
        }

        private void HandleDoEventShadow(IMessage message)
        {
            var data = message as RspDoEventShadow;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspDoEventShadow, data.Status);
                return;
            }
        }

        private void HandleRankShadow(IMessage message)
        {
            var data = message as RspRankShadow;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspRankShadow, data.Status);
                return;
            }

            OpenRankUI(data);
        }

        private void HandleNextFloorShadow(IMessage message)
        {
            var data = message as RspNextFloorShadow;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspNextFloorShadow, data.Status);
                return;
            }
        }

        private void HandleBattleLog(IMessage message)
        {
            var data = message as RspBattleLogShadow;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspBattleLogShadow, data.Status);
                return;
            }

            List<PVPBattleLog> personalLogs = new List<PVPBattleLog>();
            for (int i = 0; i < data.Logs.Count; i++)
            {
                var log = data.Logs[i];
                if (log.DefDigest.RoleId == DataCenter.RoleData.CurRole.Id && !log.IsWin) continue; // 如果自己是防守方，并且防守成功则不显示这条战报
                personalLogs.Add(log);
            }

            List<PVPBattleLog> globalLogs = new List<PVPBattleLog>();
            for (int i = 0; i < data.GlobalLogs.Count; i++)
            {
                var log = data.GlobalLogs[i];
                //if (log.DefDigest.RoleId == DataCenter.RoleData.CurRole.Id && !log.IsWin) continue; // 如果自己是防守方，并且防守成功则不显示这条战报
                globalLogs.Add(log);
            }

            OpenRecordUI(personalLogs, globalLogs);
        }

        private void HandleOpenFolderBox(IMessage message)
        {
            var data = message as RspOpenFolderBoxShadow;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspOpenFolderBoxShadow, data.Status);
                return;
            }
        }

        private void HandleRestoreTpower(IMessage message)
        {
            var data = message as RspRestoreTpowerShadow;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspRestoreTpowerShadow, data.Status);
                return;
            }
        }

        private void HandleSyncCampDigestBuffShadow(IMessage message)
        {
            var data = message as RspSyncCampDigestBuffShadow;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspSyncCampDigestBuffShadow, data.Status);
                return;
            }
            EnterShadowBattle(markEntity, markEntity.MarkType);
        }

        private void HandleFlagShadow(IMessage message)
        {
            var data = message as RspFlagShadow;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspFlagShadow, data.Status);
                return;
            }
        }

        private void HandleSyncFlagCampShadow(IMessage message)
        {
            var data = message as RspSyncFlagCampShadow;
            if (data.Status == 0)
            {
                if (markEntity.MarkType == MarkEnum.Pve)
                    markEntity.MarkType = MarkEnum.FlagPve;
                if (markEntity.MarkType == MarkEnum.Pvp)
                    markEntity.MarkType = MarkEnum.FlagPvp;
                EnterShadowBattle(markEntity, markEntity.MarkType);
            }
            else if (data.Status == 2) //标记的被其他人打败
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips65));
                GameEvent.ActivityContainer.TriggerEvent(ActivityGameEventType.ShadowFlagDefeated);
                IsOpenAssist = false;
            }
            else
            {
                GameUtils.ShowServerCode(RspGameMsg.RspSyncFlagCampShadow, data.Status);
                IsOpenAssist = false;
            }
        }

        private void HandleLookOneFlagInfoShadow(IMessage message)
        {
            var data = message as RspLookOneFlagInfoShadow;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspLookOneFlagInfoShadow, data.Status);
                return;
            }
        }

        private void HandleLookFlagLogShadow(IMessage message)
        {
            var data = message as RspLookFlagLogShadow;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspLookOneFlagInfoShadow, data.Status);
                return;
            }

            OpenAssistUI(data.List);
        }



        #region 战斗相关
        private const float showWinTime = 1.2f;
        private const float showFailTime = 0.5f;

        private int battleEndSid;
        private int checkActionEndSid;


        public override void ClearController()
        {
            ClearSid();
            TotalDmgDic.Clear();
            BeginHpDic.Clear();
        }

        public void EnterShadowBattle(MarkEntity markEntity, MarkEnum markType)
        {
            if (isClickBattle)
                return;
        }

        public void ClearSid()
        {
            if (battleEndSid > 0)
            {
                RETime.Instance.UnSchedule(battleEndSid);
                battleEndSid = 0;
            }

            if (checkActionEndSid > 0)
            {
                RETime.Instance.UnSchedule(checkActionEndSid);
                checkActionEndSid = 0;
            }
        }

        private void HandleSettleShadow(IMessage message)
        {
           /* var data = message as RspSettleShadow;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspSettleShadow, data.Status, () =>
                {
                    BattleController.Instance.GotoMainBattle(FunctionType.Shadow);
                }, () =>
                {
                    BattleController.Instance.GotoMainBattle(FunctionType.Shadow);
                });
                return;
            }
            ShowReward(data.Rewards, IsWin);
            DataEvent.FossilTaskContainer.TriggerEvent(FossilEventType.DoTask, FossilTaskType.ShadowChallengeTask, 1);*/
        }

        private void HandleSettleFlagShadow(IMessage message)
        {
           /* var data = message as RspBattleSettleFlagShadow;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspBattleSettleFlagShadow, data.Status, () =>
                {
                    BattleController.Instance.GotoMainBattle(FunctionType.Shadow);
                }, () =>
                {
                    BattleController.Instance.GotoMainBattle(FunctionType.Shadow);
                });
                return;
            }
            ShowReward(data.Rewards, IsWin);

            DataEvent.FossilTaskContainer.TriggerEvent(FossilEventType.DoTask, FossilTaskType.ShadowChallengeTask, 1);*/

        }

        private void ShowReward(Rewards rewards, JInt isWin)
        {
           /* if (isWin == BattleUtils.GetBoolTrueValue())
            {
                GameUtils.ShowServerRewards(rewards, () =>
                {
                    BattleController.Instance.GotoMainBattle(FunctionType.Shadow, false);
                }, strTitle: "win_img_title");
            }
            else
            {
                GameUtils.ShowServerRewards(rewards, () =>
                {
                    BattleController.Instance.GotoMainBattle(FunctionType.Shadow, false);
                }, strTitle: "defeat_img_title");
            }*/
        }

        private void OnBattleEnd(BattleMode battleMode, JInt isWin)
        {
           
        }

        #endregion
    }
}