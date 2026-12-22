#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using SP.Framework;
using Qd.Proto;
using System.Collections.Generic;
using Slot.Data;
using Google.Protobuf;
using System;
using Slot.Config;
using Slot.Game;
using UnityEngine;
using SP.Base;
using BGame.Battle;
using Google.Protobuf.Collections;


namespace Slot.Game
{
    public class GuildController : BaseController<GuildController>
    {
        //public const string GuildJoinUIPath = "prefabs/ui/guild/guild_join_ui.prefab";
        //public const string GuildMainUIPath = "prefabs/ui/guild/guild_main_ui.prefab";
        public const string GuildFlagUIPath = "prefabs/ui/guild/guild_flag_ui.prefab";
        public const string GuildNameUIPath = "prefabs/ui/guild/guild_name_ui.prefab";
        public const string GuildNoticeUIPath = "prefabs/ui/guild/guild_notice_ui.prefab";
        public const string GuildBossUIPath = "prefabs/ui/guild/guild_boss_ui.prefab";
        public const string GuildBossDailyRewardUIPath = "prefabs/ui/guild/guild_boss_daily_reward_ui.prefab";
        public const string GuildDonationUIPath = "prefabs/ui/guild/guild_donation_ui.prefab";
        public const string GuildDonationMainUIPath = "prefabs/ui/guild/guild_donation_main_ui.prefab";
        public const string GuildManagerUIPath = "prefabs/ui/guild/guild_manager_ui.prefab";
        public const string GuildBossRankUIPath = "prefabs/ui/guild/guild_boss_rank_ui.prefab";
        public const string GuildBossBattleSettlementUIPath = "prefabs/ui/guild/guild_boss_battle_settlement_ui.prefab";

        public const string GUILD_BOSS_ATK_FORMATION = "guild_boss_atk_formation_";

        private GuildDataHub dataHub => DataCenter.GuildData;

        public bool isForceKicked; //被强制踢出公会
        private bool isForceOpenMain; //是否强制打开公会Main界面
        private Action openGuildCallBack;

        private bool isAdChallenge;
        private int curDmgPart;
        private GuildMainTabType forceOpenSubTab; // 强制打开公会的子页签类型
        public Action GuildPVPBattleEndHoldCallBack; // 公会乱斗战斗结束回调
        private bool isClickBattle = false;
        private long totalDmg;

        public override void InitController()
        {
            isForceKicked = false;
        }

        //// 打开还未加入联盟界面
        //private void OpenGuildJoinUI(GuildJoinUISubType subType = GuildJoinUISubType.Join)
        //{
        //    ManagerCenter.UiMgr.OpenUI<GuildJoinUI>(GuildJoinUIPath, subType);
        //}

        //// 打开已经有公会界面
        //private void OpenGuildMainUI()
        //{
        //    ManagerCenter.UiMgr.OpenUI<GuildMainUI>(GuildMainUIPath);
        //}

        public void OpenGuildBossRankUI()
        {
            ManagerCenter.UiMgr.OpenUI<GuildBossRankUI>(GuildBossRankUIPath);
        }

        public void OpenGuildFlagUI(int flagId)
        {
            ManagerCenter.UiMgr.OpenUI<GuildFlagUI>(GuildFlagUIPath, flagId);
        }

        public void OpenGuildNameUI()
        {
            ManagerCenter.UiMgr.OpenUI<GuildNameUI>(GuildNameUIPath);
        }

        public void OpenGuildNoticeUI()
        {
            ManagerCenter.UiMgr.OpenUI<GuildNoticeUI>(GuildNoticeUIPath);
        }

        public void OpenGuildBossUI()
        {
            ManagerCenter.UiMgr.OpenUI<GuildBossUI>(GuildBossUIPath);
        }

        public void OpenGuildBossDailyRewardUI()
        {
            ManagerCenter.UiMgr.OpenUI<GuildBossDailyRewardUI>(GuildBossDailyRewardUIPath);
        }

        // 联盟捐献界面
        public void OpenGuildDonationMainUI()
        {
            ManagerCenter.UiMgr.OpenUI<GuildDonationMainUI>(GuildDonationMainUIPath);
        }

        public void OpenGuildDonationUI()
        {
            ManagerCenter.UiMgr.OpenUI<GuildDonationUI>(GuildDonationUIPath);
        }

        public void OpenGuildManagerUI(BottomPageTag pageTag = BottomPageTag.GuildManagerMember)
        {
            ManagerCenter.UiMgr.OpenUI<GuildManagerUI>(GuildManagerUIPath, pageTag);
        }

        // 公会boss结算界面
        public void OpenGuildBossBattleSettlementUI(bool isWin, List<RewardData> list, long dmg)
        {
            ManagerCenter.UiMgr.OpenUI<GuildBossBattleSettlementUI>(GuildBossBattleSettlementUIPath, isWin, list, dmg);
        }

        // 退出公会
        public void CloseAllGuildUI()
        { 
            ManagerCenter.UiMgr.CloseAllUIFilterOther(MainController.Instance.uiPath);
            GameEvent.MainUIContainer.TriggerEvent(MainUIType.SwitchTag, MainUITagType.Guild, 0, 0);
        }

        public string GetGuildJoinTypeName(GuildJoinType joinType)
        {
            if (joinType == GuildJoinType.Direct)
            {
                return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild11);
            }
            if (joinType == GuildJoinType.Apply)
            {
                return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild12);
            }
            return string.Empty;
        }

        // 同步公会数据、打开公会界面
        public void SendGuildSync(bool isOpenUI, Action openCallBack = null)
        {
            if (isOpenUI)
            {
                bool isUnLock = GameUtils.CheckModuleIsOpen(FunctionType.Guild, true);
                if (!isUnLock) return;
                openGuildCallBack = openCallBack;
            }

            isForceOpenMain = isOpenUI;
            var data = new ReqGuildSync();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGuildSync, data);
        }

        public void SendGuildCreate(string name, string notice, int iconId, GuildJoinType joinType)
        {
            var data = new ReqGuildCreate();
            data.Name = name;
            data.Notice = notice;
            data.IconId = iconId;
            data.Type = (int)joinType;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGuildCreate, data);
        }

        /// <summary>
        /// 申请加入公会
        /// </summary>
        /// <param name="guildId">公会id</param>
        /// <param name="typ">//1 申请 2 撤回</param>
        public void SendGuildApply(long guildId, GuildApplyType applyType)
        {
            var data = new ReqGuildApply();
            data.GuildId = guildId;
            data.Type = (int)applyType;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGuildApply, data);
        }

        /// <summary>
        /// 处理申请
        /// </summary>
        /// <param name="targetId">成员Id</param>
        /// <param name="op">操作类型 1同意 2拒绝</param>
        public void SendGuildApplyCheck(int targetId, int op)
        {
            var data = new ReqGuildApplyCheck();
            data.TargetId = targetId;
            data.Op = op;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGuildApplyCheck, data);
        }

        // 踢人
        public void SendGuildKick(long targetId)
        {
            var data = new ReqGuildKick();
            data.TargetId = targetId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGuildKick, data);
        }

        // 退出公会
        public void SendGuildQuit()
        {
            var data = new ReqGuildQuit();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGuildQuit, data);
        }

        // 修改公会信息
        public void SendGuildModify(string name, string notice, int iconId,  GuildJoinType joinType, GuildModifyType modifyType)
        {
            var data = new ReqGuildModify();
            data.Name = name;
            data.Notice = notice;
            data.IconId = iconId;
            data.Type = (int)joinType;
            data.ModifyType = (int)modifyType;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGuildModify, data);
        }

        // 修改职位
        public void SendGuildPos(long targetId, GuildPos title)
        {
            var data = new ReqGuildPos();
            data.TargetId = targetId;
            data.Pos = (int)title;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGuildPos, data);
        }

        /// <summary>
        /// 公会推荐
        /// </summary>
        public void SendGuildRecommend()
        {
            var data = new ReqGuildRecommend();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGuildRecommend, data);
        }

        public void SendGuildSearch(string name)
        {
            var data = new ReqGuildSearch();
            data.Name = name;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGuildSearch, data);
        }

        public void SendGuildLogs()
        {
            var data = new ReqGuildLogs();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGuildLogs, data);
        }

        public void SendGuildJoin(long guildId)
        {
            var data = new ReqGuildJoin();
            data.GuildId = guildId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGuildJoin, data);
        }

        // 公会boss战斗
        public void SendGuildBossBattle(EntityWorld entityWorld)
        {
            var data = new ReqGuildBossBattle();
            data.IsWin = false;
            long bossDmg = entityWorld.HeroEntity.BattleStatComponent.TotalDamageDealt;
            data.BossDmg = bossDmg;
            data.Typ = isAdChallenge ? 2 : 1;
            data.Signature = ProgramHash.Hash($"bossDmg={bossDmg}&iswin={data.IsWin.ToString().ToLower()}");

            DataCenter.GuildData.CurBattelDmg = bossDmg;
            data.VerifyData = BattleController.Instance.GetBattleVerifyData();
             data.VerifyData.IsSettle = true;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGuildBossBattle, data);
            totalDmg = bossDmg;
        }

        // 公会boss排行榜
        public void SendGuildBossRank()
        {
            var data = new ReqGuildBossRank();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGuildBossRank, data);
        }

        // 公会商店购买
        public void SendGuildShopBuy(int goodId, int nums)
        {
            var data = new ReqGuildShopBuy();
            data.GoodId = goodId;
            data.Nums = nums;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGuildShopBuy, data);
        }

        // 公会捐赠
        public void SendGuildDonate(GuildDonationType donationType, long num)
        {
            var data = new ReqGuildDonate();
            data.Typ = (int)donationType;
            data.Num = num;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGuildDonate, data);
        }

        public void SendGuildDonateReward(List<int> ids)
        {
            var data = new ReqGuildDonateReward();
            data.Idx.AddRange(ids);
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGuildDonateReward, data);
        }

        public void SendGuildBossLookAdv()
        {
            var data = new ReqGuildBossLookAdv();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGuildBossLookAdv, data);
        }


        // 设置boss进攻阵容
        public void SetBossAtkForm(int heroId, List<int> skillIds)
        {
            if (skillIds == null || skillIds.Count == 0) return;
            string key = $"{GUILD_BOSS_ATK_FORMATION}{heroId}";
            string skillIdsString = string.Join(",", skillIds);
            DataUtils.SetLocalPrivateStrData(key, skillIdsString);
        }

        // 获取世界boss进攻阵容
        public FormInfo GetGuildBossAtkForm(int heroId)
        {
            string key = $"{GUILD_BOSS_ATK_FORMATION}{heroId}";
            string skillIdsString = DataUtils.GetLocalPrivateStrData(key, "");
            if (string.IsNullOrEmpty(skillIdsString)) return null;

            List<int> skillIds = new List<int>();
            string[] idArray = skillIdsString.Split(',');
            foreach (string idStr in idArray)
            {
                if (int.TryParse(idStr, out int skillId))  // 安全转换
                {
                    skillIds.Add(skillId);
                }
            }

            FormInfo formInfo = new FormInfo();
            formInfo.LeaderId = heroId;
            formInfo.SkillIds.AddRange(skillIds);
            return formInfo;
        }

           /// <summary>
        /// 世界boss开始挑战 
        /// </summary>
        /// <param name="typ">typ: 1=免费 2=广告</param>
        public void SendGuildBossChallenge(bool isUseAd, FormInfo atkForm, int dmgPart)
        {
            if (atkForm.SkillIds.Count <= 0)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaTips2));
                return;
            }
            isAdChallenge = isUseAd;
            curDmgPart = dmgPart;
            var data = new ReqGuildBossChallenge();
            data.Typ = isUseAd ? 2 : 1;
            data.AtkForm.Add(atkForm);
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGuildBossChallenge, data);
        }

        private void StartGuildChallenge(CampDigestDetail digest)
        {
            GoGuildBossBattle(DataCenter.GuildData.SelfGuild.BossLevel, digest);
        }


        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildSync, HandleGuildSync);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildCreate, HandleGuildCreate);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildApply, HandleGuildApply);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildApplyCheck, HandleGuildApplyCheck);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildKick, HandleGuildKick);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildQuit, HandleGuildQuit);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildModify, HandleGuildModify);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildPos, HandleGuildPos);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildRecommend, HandleGuildRecommend);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildSearch, HandleGuildSearch);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildLogs, HandleGuildLogs);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildJoin, HandleGuildJoin);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildBossBattle, HandleGuildBossBattle);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildBossRank, HandleGuildBossRank);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildPush, HandleRspGuildPush);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildShopBuy, HandleGuildShopBuy);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildDonate, HandleGuildDonate);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildDonateReward, HandleGuildDonateReward);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildBossLookAdv, HandleRspGuildBossLookAdv);

            DataEvent.GuildContainer.AddListener(GuildEventDataType.RemoveSelfHelp, RemoveSelfHelp);
            GameEvent.BattleContainer.AddListener<int, long, HURT_TYPE, int>(BattleEventType.DamageHurt, OnDamageHurt);
            GameEvent.BattleContainer.AddListener<BattleMode, JInt>(BattleEventType.BattleEnd, OnBattleEnd);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildBossChallenge, HandleRspGuildBossChallenge);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildSync, HandleGuildSync);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildCreate, HandleGuildCreate);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildApply, HandleGuildApply);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildApplyCheck, HandleGuildApplyCheck);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildKick, HandleGuildKick);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildQuit, HandleGuildQuit);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildModify, HandleGuildModify);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildPos, HandleGuildPos);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildRecommend, HandleGuildRecommend);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildSearch, HandleGuildSearch);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildLogs, HandleGuildLogs);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildJoin, HandleGuildJoin);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildBossBattle, HandleGuildBossBattle);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildBossRank, HandleGuildBossRank);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildPush, HandleRspGuildPush);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildShopBuy, HandleGuildShopBuy);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildDonate, HandleGuildDonate);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildDonateReward, HandleGuildDonateReward);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildBossLookAdv, HandleRspGuildBossLookAdv);

            DataEvent.GuildContainer.RemoveListener(GuildEventDataType.RemoveSelfHelp, RemoveSelfHelp);
            GameEvent.BattleContainer.RemoveListener<int, long, HURT_TYPE, int>(BattleEventType.DamageHurt, OnDamageHurt);
            GameEvent.BattleContainer.RemoveListener<BattleMode, JInt>(BattleEventType.BattleEnd, OnBattleEnd);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildBossChallenge, HandleRspGuildBossChallenge);
        }
        
        private void HandleRspGuildBossChallenge(IMessage message)
        {
            RspGuildBossChallenge data = message as RspGuildBossChallenge;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGuildBossChallenge, data.Status);
                return;
            }

            StartGuildChallenge(data.AtkCamp);
        }

        private void HandleCrossDay()
        {
            SendGuildSync(false);
        }

        private void HandleGuildSync(IMessage message)
        {
            var data = message as RspGuildSync;
            if (data.Status == 0 || data.Status == 10) // 10 没有公会
            {
                if (isForceOpenMain)
                {
                    isForceOpenMain = false;
                    if (dataHub.HaveGuild)
                    {
                        GameEvent.MainUIContainer.TriggerEvent(MainUIType.SwitchTag, MainUITagType.Guild, 0, 0);
                        openGuildCallBack?.Invoke();
                        openGuildCallBack = null;
                    }
                    else
                    {
                        GameEvent.MainUIContainer.TriggerEvent(MainUIType.SwitchTag, MainUITagType.Guild, 0, 0);
                    }
                }
            }
            else
            {
                if (isForceOpenMain)
                {
                    isForceOpenMain = false;
                    GameUtils.ShowServerCode(RspGameMsg.RspGuildSync, (int)data.Status);
                }
            }
        }

        private void HandleGuildCreate(IMessage message)
        {
            var data = message as RspGuildCreate;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGuildCreate, (int)data.Status);
                return;
            }
            SendGuildSync(true);
        }


        private void HandleGuildApply(IMessage message)
        {
            var data = message as RspGuildApply;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGuildApply, (int)data.Status);
                return;
            }
            SendGuildSync(false);
        }

        private void HandleGuildApplyCheck(IMessage message)
        {
            var data = message as RspGuildApplyCheck;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGuildApplyCheck, (int)data.Status);
                return;
            }

            // 重新刷新一下公会数据
            SendGuildSync(false);
        }

        private void HandleGuildKick(IMessage message)
        {
            var data = message as RspGuildKick;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGuildKick, (int)data.Status);
                return;
            }
        }

        private void HandleGuildQuit(IMessage message)
        {
            var data = message as RspGuildQuit;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGuildQuit, (int)data.Status);
                return;
            }
            CloseAllGuildUI();
        }

        private void HandleGuildModify(IMessage message)
        {
            var data = message as RspGuildModify;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGuildModify, (int)data.Status);
                return;
            }

            //SendGuildSync(false, false); // TODO
        }

        private void HandleGuildPos(IMessage message)
        {
            var data = message as RspGuildPos;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGuildPos, (int)data.Status);
                return;
            }
            SendGuildSync(false);
        }

        private void HandleGuildRecommend(IMessage message)
        {
            var data = message as RspGuildRecommend;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGuildRecommend, (int)data.Status);
                return;
            }
        }

        private void HandleGuildSearch(IMessage message)
        {
            var data = message as RspGuildSearch;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGuildSearch, (int)data.Status);
                return;
            }
        }

        private void HandleGuildLogs(IMessage message)
        {
            var data = message as RspGuildLogs;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGuildLogs, (int)data.Status);
                return;
            }
        }

        private void HandleGuildJoin(IMessage message)
        {
            var data = message as RspGuildJoin;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGuildJoin, (int)data.Status);
                return;
            }

            CloseAllGuildUI();
            SendGuildSync(false);
        }

        private void HandleGuildBossBattle(IMessage message)
        {
            var data = message as RspGuildBossBattle;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGuildBossBattle, data.Status, () => {
                    BattleController.Instance.GotoMainBattle(FunctionType.Guild, false, null, (int)GuildMainTabType.Boss);
                }, () => {
                    BattleController.Instance.GotoMainBattle(FunctionType.Guild, false, null, (int)GuildMainTabType.Boss);
                });
                return;
            }
            List<RewardData> list = DataUtils.ServerRewardsConvertReward( data.Rewards);

            OpenGuildBossBattleSettlementUI(true, list, totalDmg);
            // var curCfg = ConfigCenter.GuildBossCfgColl.GetDataById(DataCenter.GuildData.SelfGuild.BossCfgId);
            // int contributeReward = curCfg?.ContributeReward ?? 0;
            // if (contributeReward > 0)
            // {
            //     data.Rewards.Items.Add(ItemConst.GuildContribId, contributeReward);
            // }

            // GameUtils.ShowServerRewards(data.Rewards, () => {
            //     BattleController.Instance.GotoMainBattle(FunctionType.Guild, false, null, (int)GuildMainTabType.Boss);
            // }, false, true);



            DataEvent.FossilTaskContainer.TriggerEvent(FossilEventType.DoTask, FossilTaskType.GuildBossChallengeTask, 1);
        }

        private void HandleGuildBossRank(IMessage message)
        {
            var data = message as RspGuildBossRank;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGuildBossRank, (int)data.Status);
                return;
            }
        }

        private void HandleRspGuildPush(IMessage message)
        {
            var data = message as RspGuildPush;
            if (data.Type == GuildNotifyType.Sync)
            {
                SendGuildSync(false);
            }
            else if (data.Type == GuildNotifyType.Join)
            {
                bool bInBattle = ManagerCenter.SceneMgr.CurrentScene is BattleScene; // 战斗中不打开界面
                if (bInBattle)
                {
                    SendGuildSync(false);
                    return;
                }

                CloseAllGuildUI();
                SendGuildSync(true);
            }
            else if (data.Type == GuildNotifyType.Kick)
            {
                bool bInBattle = ManagerCenter.SceneMgr.CurrentScene is BattleScene; // 战斗中不打开界面
                if (bInBattle)
                {
                    SendGuildSync(false);
                    return;
                }

                CloseAllGuildUI();
                SendGuildSync(true);
            }
            else if (data.Type == GuildNotifyType.Apply)
            {
                SendGuildSync(false);
            }
            else if (data.Type == GuildNotifyType.Refuse)
            {
                GameEvent.GuildContainer.TriggerEvent(GuildEventType.Refused);
            }
        }

        private void HandleGuildShopBuy(IMessage message)
        {
            var data = message as RspGuildShopBuy;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGuildShopBuy, (int)data.Status);
                return;
            }
            GameUtils.ShowServerRewards(data.Rewards);
        }

        private void HandleGuildDonate(IMessage message)
        {
            var data = message as RspGuildDonate;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGuildDonate, (int)data.Status);
                return;
            }
            SendGuildSync(false);
        }

        private void HandleGuildDonateReward(IMessage message)
        {
            var data = message as RspGuildDonateReward;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGuildDonateReward, (int)data.Status);
                return;
            }
            GameUtils.ShowServerRewards(data.Rewards);
            SendGuildSync(false);
        }

        private void HandleRspGuildBossLookAdv(IMessage message)
        {
            var data = message as RspGuildBossLookAdv;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGuildBossLookAdv, (int)data.Status);
                return;
            }
        }

        private void RemoveSelfHelp()
        {
            ChatGuildBridge.dirtyCallback?.Invoke(DataCenter.RoleData.CurRole.Id);
        }

        private void OnDamageHurt(int entityId, long hp, HURT_TYPE hurtType, int extraNum)
        {

        }

        private void OnBattleEnd(BattleMode battleMode, JInt isWin)
        {
            if (battleMode != BattleMode.GuildBoss)
                return;
            BattleStatComponent battleStatComponent = BattleDataManager.Instance.GetWorld().HeroEntity.BattleStatComponent;
            BattleController.Instance.AddStatisticsToBattleVerifyData(BattleDataManager.Instance.GetWorld(), battleStatComponent);
            SendGuildBossBattle(BattleDataManager.Instance.GetWorld());
        }
        
        private void GoGuildBossBattle(int bossLevel, CampDigestDetail digest)
        {
            if (isClickBattle)
                return;
            isClickBattle = true;
            RETime.Instance.CreateSchedule(() =>
            {
                isClickBattle = false;
            }, 2.55f);
            BattleController.Instance.OpenSceneTransUI();
            EntityWorld world = BattleDataManager.Instance.GetWorld();
            if (world != null)
            {
                world.IsStart = false;
                world.CurTime = 0;
            }
            PlayerInfoEntity atkinfo = new PlayerInfoEntity(digest.RoleId);
            atkinfo.SetDetailInfo(digest);
            
            BattleDataManager.Instance.BattleMode = BattleMode.GuildBoss;
            BattleController.Instance.InitBattleSkill(1);
            DataCenter.AdventureData.DropRewardDatas.Clear();
            bool isAuto = AdventureController.Instance.MainBossAutoUseSkill;
            BattleController.Instance.CreateBattleVerifyData(isAuto, BattleDataManager.Instance.BattleMode, bossLevel);
            RETime.Instance.CreateSchedule(() =>
            {
                ManagerCenter.SceneMgr.ChangeScene<BattleScene>("battle_scene.unity", (scene) =>
                {
                    ManagerCenter.UiMgr.CloseAllUI();
                    EntityWorld entityWorld = BattleDataManager.Instance.GetWorld();
                    Simulation Sim = entityWorld.Sim;
                    MonsterGenerateSingletonComponent monsterGenerateComp = entityWorld.GetSingletonComp<MonsterGenerateSingletonComponent>();
                    monsterGenerateComp.DataLevelId = bossLevel;
                    monsterGenerateComp.ExtraParam = curDmgPart;
                    // BattleController.Instance.CreateMainHero(Sim, skills);
                    entityWorld.HeroEntity = BattleController.Instance.CreateHero(Sim, atkinfo, CAMP_TYPE.CampAttack, 1);
                    BattleUIController.Instance.OpenBattleUI();
                    entityWorld.IsStart = true;
                });
            }, 0.32f);
        }

    }
}

#endif  // [disabled]
