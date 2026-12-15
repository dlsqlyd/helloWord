using Qd.Proto;
using Slot.Config;
using Google.Protobuf;
using System.Collections.Generic;
using SP.Base;
using Google.Protobuf.Collections;


namespace Slot.Data
{
    public class GuildPVPDataHub : BaseData
    {        

        public bool IsGuildWar { get; private set; }  //公会战是否报名
        public int GwSeason { get; private set; }  //当前赛季
        public long GwSeasonCd { get; private set; }//赛季倒计时
        public int GwSeasonState { get; private set; } // 赛季状态 1战斗期 2休赛期
        public Dictionary<int, int> GwPackages = new Dictionary<int, int>();//公会战礼包
        public List<int> GwMatchRoles;//公会战挑战过的人
        public Dictionary<int, int> GotPackageDic { get; private set; } // 当前已经购买过的礼包
        public List<GuildRoleEntity> CurMatchRoles;//被选中锁定的战挑对手 都战胜后才会刷新
        public int GwChallenge { get; private set; } //剩余可挑战次数
        public long GwLastRcvAt { get; private set; } //挑战次数上次恢复时间蹉
        public long GwLastRcvCd { get; private set; } //挑战次数上次恢复时间倒计时
        public GuildEntity DefGuildEntity; //匹配到的公会数据
        public List<BattleObject> defObj = new List<BattleObject>(); //战斗对方玩家的信息
        public long SelfScore; //个人积分
        public long GuildScore; //公会积分
        public long TotalChangeScore; //变化积分
        public long TargetTeamScore; //对手的积分
        public int CurFightRoleId; //当前正在挑战的人
        public int CurSelfRank; //自己的排名
        public int CurTeamRank; //当前公会的排名

        private int MAX_COUNT;
        private int DELAT_TIME;
        private int ADD_NUM;
        private int autoSid;
        public bool IsWin;


        public override void HandleSync(RspSync syncData)
        {
            MAX_COUNT = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.guild_fight_free).Value;
            DELAT_TIME = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.guild_fight_add).ValueList[0];
            ADD_NUM = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.guild_fight_add).ValueList[1];
        }
        
        //protected override void ClearData() 
        //{ 
        //     if (autoSid > 0)
        //    {
        //        RETime.Instance.UnSchedule(autoSid);
        //        autoSid = 0;
        //    }
        //    GwPackages?.Clear();
        //    GwMatchRoles?.Clear();
        //    GotPackageDic?.Clear();
        //    CurMatchRoles?.Clear();
        //    defObj?.Clear();
        //    DefGuildEntity = null;
        //    TotalChangeScore = 0;
        //    CurFightRoleId = 0;
        //    CurSelfRank = 0;
        //    CurTeamRank = 0;
        //    TargetTeamScore = 0;
        //    GwLastRcvAt = 0;
        //    GwLastRcvCd = 0;
        //}

        //protected override void InitEventListener()
        //{
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildWarSync, HandleGuildWarSync);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildWarApply, HandleGuildWarApply);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildWarMatch, HandleGuildWarMatch);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildWarChallenge, HandleGuildWarChallenge);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildWarBattle, HandleGuildWarBattle);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildWarRank, HandleGuildWarRank);
        //    DataEvent.PayContainer.AddListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildPush, HandleGuildPush);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildWarAbandon, HandleGuildWarAbandon);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildWarDrawPackage, HandleRspGuildWarDrawPackage);
        //}
        
        //protected override void RemoveEventListener()
        //{
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildWarSync, HandleGuildWarSync);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildWarApply, HandleGuildWarApply);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildWarMatch, HandleGuildWarMatch);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildWarChallenge, HandleGuildWarChallenge);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildWarBattle, HandleGuildWarBattle);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildWarRank, HandleGuildWarRank);
        //    DataEvent.PayContainer.RemoveListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildPush, HandleGuildPush);
        //     DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildWarAbandon, HandleGuildWarAbandon);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildWarDrawPackage, HandleRspGuildWarDrawPackage);
        //}

        private void HandleGuildWarAbandon(IMessage message)
        {
          /*  var data = message as RspGuildWarAbandon;
            if (data.Status == 0)
            {
                DefGuildEntity = null;
                GwMatchRoles?.Clear();
                CurMatchRoles?.Clear();
            }*/
        }

        private void HandleGuildPush(IMessage message)
        {
           /* var data = message as RspGuildPush;
            if (data.Type == GuildNotifyType.Sync)
            {
                if (IsGuildWar != data.Guild.GuildWar)
                {
                    IsGuildWar = data.Guild.GuildWar;
                    DataEvent.GuildContainer.TriggerEvent(GuildEventDataType.GuildPVPSignUpSuccess);
                }
            }*/
        }

        private void HandleGuildWarSync(IMessage message)
        {
           /* var data = message as RspGuildWarSync;
            if (data.Status == 0)
            {
                IsGuildWar = data.GuildWar;
                GwSeason = data.GwSeason;
                GwSeasonCd = data.GwSeasonCd;
                GwSeasonState = data.GwSeasonState;
                SelfScore = data.SelfPersonScore;
                GwPackages.Clear();
                foreach(var item in data.GwPackage)
                {
                    GwPackages.Add(item.Key, item.Value);
                }
                GwChallenge = data.GwMatch;
                GwLastRcvAt = data.GwLastRcvAt;
                if (data.GwMatchGuild != null)
                {
                    DefGuildEntity = new GuildEntity(data.GwMatchGuild);
                    bool isRemoveWrongMember = false;
                    for (int i = 0; i < DefGuildEntity.Members?.Count; i++)
                    { 
                        var member = DefGuildEntity.Members[i];
                        if (member.Id == DataCenter.RoleData.CurRole.Id)
                        {
                            isRemoveWrongMember = true;
                            break;
                        }
                    }

                    if (isRemoveWrongMember)
                    {
                        DefGuildEntity.RemoveMember(DataCenter.RoleData.CurRole.Id);
                    }
                }
      
                if (GwMatchRoles == null)
                    GwMatchRoles = new List<int>();
                else
                    GwMatchRoles.Clear();

                for (int i = 0; i < data.GwMatchRole.Count; i++)
                {
                    int roleId = data.GwMatchRole[i];
                    if (roleId != DataCenter.RoleData.CurRole.Id) // 如果挑战过的人是自己，则排除自己，此时玩家可能已经退出进入到其他公会
                    {
                        GwMatchRoles.Add(roleId);
                    }
                }

                if (autoSid > 0)
                {
                    RETime.Instance.UnSchedule(autoSid);
                    autoSid = 0;
                }
                autoSid = RETime.Instance.CreateSchedule(() =>
                {
                    RefreshFightCount();
                }, 1f, true);
                InitPackageData(data.GwPackage);
            }*/
        }

        private void RefreshFightCount()
        {
            GwSeasonCd--;
            if (IsMaxChallengeCount())
                return;
            long localTime = DataUtils.GetClientUTCTime();
            if (localTime > GwLastRcvAt + DELAT_TIME)
            {
                //GwChallenge++;
                GwLastRcvAt = localTime;
            }
            GwLastRcvCd = GwLastRcvAt + DELAT_TIME - localTime;
        }

        private void HandleGuildWarApply(IMessage message)
        {
           /* var data = message as RspGuildWarApply;
            if (data.Status == 0)
            {
                IsGuildWar = true;
            }*/
        }

        private void HandleGuildWarMatch(IMessage message)
        {
          /*  var data = message as RspGuildWarMatch;
            if (data.Status == 0)
            {
                if (data.Typ == (int)GuildPVPMatchType.UseItem)
                {
                    DataCenter.BagData.ReduceItem(ItemConst.GuildPVPMatchItem, 1);
                }
                DefGuildEntity = new GuildEntity(data.Guild);
                GwChallenge = data.GwMatch;
                GwLastRcvAt = data.GwLastRcvAt;  
                GwMatchRoles?.Clear();
                CurMatchRoles?.Clear();
                TotalChangeScore = 0;
                TargetTeamScore = data.TargetTeamScore;
                SelfScore = data.SelfPersonScore;
            }*/
        }

        private void HandleGuildWarChallenge(IMessage message)
        {
         /*   var data = message as RspGuildWarChallenge;
            if (data.Status == 0)
            {
                CurFightRoleId = data.FightRoleId;
            }*/
        }

        private void HandleGuildWarBattle(IMessage message)
        {
           /* var data = message as RspGuildWarBattle;
            if (data.Status == 0)
            {
                DataUtils.AddReward(data.Rewards);
                if (data.IsWin)
                    GwMatchRoles.Add(data.FightRoleId);
                SelfScore = data.SelfScore;
                GuildScore = data.TeamScore;
                TotalChangeScore += data.ChangeScore;
                IsWin = data.IsWin;
            }*/
        }

        private void HandleGuildWarRank(IMessage message)
        {
           /* var data = message as RspGuildWarRank;
            if (data.Status == 0)
            {
                CurSelfRank = data.RankSelfRoleInfo.Index;
                CurTeamRank = data.RankSelfGuildInfo.Index;
            }*/
        }

        public bool IsMaxChallengeCount()
        {
            return GwChallenge >= MAX_COUNT;
        }
        
        public List<GuildRoleEntity> GetFightPlayers()
        {
            bool isNeedRefresh = true;
            if (CurMatchRoles != null)
            {
                foreach(var entity in CurMatchRoles)
                {
                    if (!IsBattleWin(entity.RoleId))
                    {
                        isNeedRefresh = false;
                        break;
                    }
                } 
            }
            if (!isNeedRefresh)
            {
                return CurMatchRoles;
            }
           
            if (CurMatchRoles == null)
                CurMatchRoles = new List<GuildRoleEntity>();
            else
                CurMatchRoles.Clear();
            if (DefGuildEntity == null)
                return CurMatchRoles;
            int count = 0;
            DefGuildEntity.Members.Sort((x, y) => x.Level.CompareTo(y.Level));
            bool isHaveCanFight = false;
            for (int i = 0; i < DefGuildEntity.Members.Count; i++)
            {
                var entity = DefGuildEntity.Members[i];
                if (count < 3)
                {
                    if (!IsBattleWin(entity.RoleId))
                        isHaveCanFight = true;
                    count++;
                    CurMatchRoles.Add(entity);
                }
                if (count >= 3 && !isHaveCanFight)
                {
                    CurMatchRoles.Clear();
                    count = 0;
                }
            }
            return CurMatchRoles;
        }

        public bool IsBattleWin(int roleid)
        {
            foreach(var id in GwMatchRoles)
            {
                if (roleid == id)
                    return true;
            }
            return false;
        }

        public bool IsWinAllPlayerInGuild()
        {
            if (DefGuildEntity == null)
                return true;
            foreach(var entity in DefGuildEntity.Members)
            {
                if (!IsBattleWin(entity.RoleId))
                    return false;
            }
            return true;
        }
        
        public bool IsMatching()
        {
            if (DefGuildEntity == null)
                return false;
            if (IsWinAllPlayerInGuild())
                return false;
            return true;
        }

        public int GetBattleRewardScore(int playerLv)
        {
            foreach(var cfg in ConfigCenter.GuildFightRewardPointCfgColl.DataItems)
            {
                if (playerLv >= cfg.LevelNum[0] && playerLv <= cfg.LevelNum[1])
                {
                    return cfg.RewardPointWin;
                }
            }
            return 0;
        }


        private void HandlePayReward(int id, bool isUseCard, Rewards rewards)
        {
            var packageCfgList = ConfigCenter.PackageCfgColl.GetDataByRechargeId(id);
            if (DataUtils.IsNull(packageCfgList))
            {
                return;
            }
            var packageCfg = packageCfgList[0];
            if (packageCfg.Rule == (int)PackageRuleType.GuildPVPGift)
            {
                DataUtils.AddReward(rewards);
                RecordPackageBuyTime(packageCfg.Id);
            }
        }

        private void HandleRspGuildWarDrawPackage(IMessage message)
        {
          /*  var data = message as RspGuildWarDrawPackage;
            if (data.Status != 0) return;

            DataUtils.AddReward(data.Rewards);
            RecordPackageBuyTime(data.PkId);*/
        }

         public int GetPackageBuyTimes(int packageId)
        {
            if (GotPackageDic.TryGetValue(packageId, out int times))
            {
                return times;
            }
            return 0;
        }

        private void InitPackageData(MapField<int, int> gotPackages)
        {
            if (GotPackageDic == null) 
                GotPackageDic = new Dictionary<int, int>();
            else 
                GotPackageDic.Clear();
            foreach (var item in gotPackages)
            {
                GotPackageDic.Add(item.Key, item.Value);
            }
            CheckGiftRedPoint();
        }

        private void RecordPackageBuyTime(int packageCfgId)
        {
            if (GotPackageDic.ContainsKey(packageCfgId))
            {
                GotPackageDic[packageCfgId]++;
            }
            else
            {
                GotPackageDic.Add(packageCfgId, 1);
            }
            CheckGiftRedPoint();
        }

        private void CheckGiftRedPoint()
        {
            bool bUnLock = DataUtils.CheckModuleIsOpen((int)FunctionType.Guild);
            if (!bUnLock)
            {
                return;
            }

            if (GwSeasonState != (int)GuildPVPState.Battle)
            {
                return;
            }


            var cfgList = ConfigCenter.PackageCfgColl.GetDataByRule((int)PackageRuleType.GuildPVPGift);
            var freePackages = cfgList.FindAll(p => p.RechargeId <= 0);
            bool haveFreeReward = false;
            for (int i = 0; i < freePackages.Count; i++)
            {
                var packageCfg = freePackages[i];
                GotPackageDic.TryGetValue(packageCfg.Id, out int buyTimes);
                if (buyTimes < packageCfg.BuyLimit) haveFreeReward = true;
                if (haveFreeReward) break;
            }

            if (haveFreeReward)
            {
            }
            else
            {
            }
        }

    }
}