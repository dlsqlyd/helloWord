
using System;
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using SP.Base;
using System.Collections;

namespace Slot.Data
{

    public class SkillDataHub : BaseData
    {
        private SkillMgr data;
        private Dictionary<int, SkillEntity> skillEntitys = new Dictionary<int, SkillEntity>();   //所有的技能
        private Dictionary<int, SkillBookEntity> skillBooks = new Dictionary<int, SkillBookEntity>(); 

        public int DailyFreeAdGaChaTimes {private set; get;}//每日广告抽取次数
        public int DailyFreeGaChaTimes {private set; get;}//每日免费抽取次数
        public int TotalGaChaTimes {private set; get;}//总计抽卡的累计次数
        public int GaChaFloors {private set; get;}//保底次数 累加 
        public long LastDailyFreeGaChaAt{private set; get;}//上次每日免费抽取时间蹉
        public List<int> GaChaLvRewarded = new List<int>();//已经领取的抽卡等级奖励


        public int ConstDailyFreeCount => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.SkillSummonDailyFree).Value;// 技能召唤每日免费召唤次数
        public int ConstFreeSummonCd => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.SkillSummonDailyFreeCd).Value;// 技能召唤每日免费召唤CD（秒）
        public int ConstDailyAdsFreeCount => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.SkillSummonDailyAd).Value;// 技能召唤免费广告召唤次数
        

        public const string IS_OPEN_MORE_SKILL_GACHA_TIME = "is_open_more_skill_gacha_time";
        public bool IsOpenMoreSkillGaChaTime => DataUtils.GetLocalPrivateIntData(IS_OPEN_MORE_SKILL_GACHA_TIME, 0) == 1; // 是否启动50连抽


        public override void HandleSync(RspSync syncData)
        {
            data = syncData.SkillMgr;
            //RELog.LogWarning("SkillDataHub.HandleSync.RspSync data:" + (data == null) + ",data.ActSkills:" + (data.ActSkills == null) + ",data.GlyphsTeam:" + (data.GlyphsTeam == null));
            // SyncSkills(data);
        }

        protected override void InitData()
        {
            skillEntitys.Clear();
            skillBooks.Clear();
        }

        public List<SkillBookEntity> GetAllSkillBooks()
        {
            List<SkillBookEntity> list = new List<SkillBookEntity>();
            foreach (var item in skillBooks)
            {
                list.Add(item.Value);
            }
            list.Sort((a, b) => 
            { 
                return a.BookId - b.BookId;
            });
            return list;
        }

        public bool IsFinishLvReward()
        {
            SummonGachaCfg cfg = ConfigCenter.SummonGachaCfgColl.GetDataById(101);
            int maxLv = cfg.LvTimes.Count + 1;
            for (int i = 2; i <= maxLv; i++)
            {
                bool isHave = false;
                for (int j = 0; j < GaChaLvRewarded.Count; j++)
                {
                    if (i == GaChaLvRewarded[j])
                    {
                        isHave = true;
                        continue;
                    }
                }
                if (!isHave)
                {
                    return false;
                }
            }
            return true;
        }

        //0开始
        public List<int> GetGachaProbability(int lv)
        {
            var cfg = ConfigCenter.SummonGachaCfgColl.GetDataById(101);
            if (lv < 0 || cfg.ProbabilityShow.Count<=lv)
            {
                return null;
            }
            else
            {
                return cfg.ProbabilityShow[lv];
            }
        }

        public int GetGachaLevel(out int curValue, out int maxValue, out long nextRewardNum, out bool isMax)
        {
            SummonGachaCfg cfg = ConfigCenter.SummonGachaCfgColl.GetDataById(101);
            int level = 1;
            curValue = 0;
            maxValue = 1;
            nextRewardNum = 0;
            isMax = true;
            int prevTime = 0;
            for (int i = 0; i < cfg.LvTimes.Count; i++)
            {
                int time = cfg.LvTimes[i];
                if (TotalGaChaTimes < time)
                {
                    curValue = TotalGaChaTimes - prevTime;
                    maxValue = time - prevTime;
                    if (curValue < 0) curValue = 0;
                    if (maxValue <= 0) maxValue = 1;
                    level = i+1;
                    isMax = false;
                    break;
                }
                prevTime = time;
            }

            if (isMax)
            {
                level = cfg.LvTimes.Count + 1;
                if (cfg.LvTReward.Count > 0)
                {
                    nextRewardNum = cfg.LvTReward[cfg.LvTReward.Count - 1].Count;
                }
            }
            else if (cfg.LvTReward.Count > 0)
            {
                int rewardIdx = level - 1;
                if (rewardIdx >= cfg.LvTReward.Count)
                {
                    rewardIdx = cfg.LvTReward.Count - 1;
                }
                nextRewardNum = cfg.LvTReward[rewardIdx].Count;
            }
            
            return level;
        }

        public List<int> IsHaveGachaReward()
        {
            List<int> list = new List<int>();
            int curLv = DataCenter.SkillData.GetGachaLevel(out _, out _, out _, out _);
            for (int i = 2; i <= curLv; i++)
            {
                bool isHave = false;
                for (int j = 0; j < DataCenter.SkillData.GaChaLvRewarded.Count; j++)
                {
                    if (i == DataCenter.SkillData.GaChaLvRewarded[j])
                    {
                        isHave = true;
                        continue;
                    }
                }
                if (!isHave)
                    list.Add(i);
            }

            return list;
        }

        public long GetFreeGachaRemianTime()
        {
            long time = DataUtils.GetClientUTCTime();
            return LastDailyFreeGaChaAt + ConstFreeSummonCd - time;
        }

        public bool IsFreeGachaTime()
        {
            long remainTime = GetFreeGachaRemianTime();
            return remainTime <= 0;
        }

        //同步主动技能,默认先放第一个id进去
        private void SyncSkills(SkillMgr data)
        {
            GaChaLvRewarded.Clear();
            foreach (var skill in data.Skills)
            {
                if (skillEntitys.ContainsKey(skill.Key))
                    skillEntitys[skill.Key].UpdateData(skill.Value.Lv, skill.Value.Num);
                else
                    skillEntitys.Add(skill.Key, new SkillEntity(skill.Value.Id, skill.Value.Lv, skill.Value.Num));
            }
             foreach (var book in data.Books)
            {
                if (skillBooks.ContainsKey(book.Key))
                    skillBooks[book.Key].SetBookLv(book.Value);
                else
                    skillBooks.Add(book.Key, new SkillBookEntity(book.Key, book.Value));
            }
            //构建非激活技能
            var list = ConfigCenter.SkillGrowCfgColl.DataItems;
            for (int i = 0; i < list.Count; i++)
            {
                if (skillEntitys.ContainsKey(list[i].Id))
                    continue;
                skillEntitys.Add(list[i].Id, new SkillEntity(list[i].Id, 0, 0));
            }
             //构建非激活技能
            var list2 = ConfigCenter.SkillContractCfgColl.DataItems;
            for (int i = 0; i < list2.Count; i++)
            {
                if (skillBooks.ContainsKey(list2[i].Id))
                    continue;
                skillBooks.Add(list2[i].Id, new SkillBookEntity(list2[i].Id, 0));
            }
            DailyFreeAdGaChaTimes = data.DailyFreeAdGaChaTimes;//每日广告抽取次数
            DailyFreeGaChaTimes = data.DailyFreeGaChaTimes;//每日免费抽取次数
            TotalGaChaTimes = data.TotalGaChaTimes;//总计抽卡的累计次
            LastDailyFreeGaChaAt = data.LastDailyFreeGaChaAt;
            GaChaFloors = data.GaChaFloors;
            GaChaLvRewarded.AddRange(data.GaChaLvRewarded);
            RefreshRedPoint();
        }

        private void RefreshRedPoint()
        {
            RefreshSkillPoint();
            RefreshBookPoint();
            RefreshSummonPoint();
            RefreshRewardPoint();
        }
        
        private void RefreshSkillPoint()
        {
            bool isUnLock = DataUtils.CheckModuleIsOpen((int)FunctionType.Skill);
            if (!isUnLock)
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.SkillCanUpgrade);
                return;
            }

            bool isCan = IsCanUpgradeAnyOne();
            if (isCan)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.SkillCanUpgrade);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.SkillCanUpgrade);
            }
        }

        public bool IsBookPoint(int bookId)
        {
            bool isUnLock = DataUtils.CheckModuleIsOpen((int)FunctionType.Skill);
            if (!isUnLock)
            {
                return false;
            }

            var item = skillBooks[bookId];
            if (item.IsMaxLv())
                return false;
            int totalLv = GetBookSkillLvs(item.BookId);
            int bookLv = item.IsUnLock() ? item.GetBookLv() : item.GetBookLv() - 1;
            int needLv = item.skillContractCfg.Schedule[bookLv];
            Consume consume1 = item.skillContractCfg.ConsumeNum[bookLv][0];
            Consume consume2 = item.skillContractCfg.ConsumeNum[bookLv][1];
            if (totalLv >= needLv && DataCenter.BagData.GetItemNum(consume1.Id) >= consume1.Count && DataCenter.BagData.GetItemNum(consume2.Id) >= consume2.Count)
            {
                return true;
            }
            return false;
        }
        

        private void RefreshBookPoint()
        {
            bool isUnLock = DataUtils.CheckModuleIsOpen((int)FunctionType.Skill);
            if (!isUnLock)
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.SkillIllCanUpgrade);
                return;
            }

            bool isCan = false;
            foreach (var item in skillBooks)
            {
                if (item.Value.IsMaxLv())
                    continue;
                if (IsBookPoint(item.Key))
                {
                    isCan = true;
                    break;
                }
            }
            if (isCan)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.SkillIllCanUpgrade);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.SkillIllCanUpgrade);
            }
        }
        
        private void RefreshSummonPoint()
        {
            bool isUnLock = DataUtils.CheckModuleIsOpen((int)FunctionType.Skill);
            if (!isUnLock)
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.SkillSummonCanAds);
                return;
            }

            bool isAdsCan = ConstDailyAdsFreeCount - DailyFreeAdGaChaTimes > 0;
            if (isAdsCan)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.SkillSummonCanAds);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.SkillSummonCanAds);
            }

            bool isFreeCan = DailyFreeGaChaTimes < ConstDailyFreeCount && IsFreeGachaTime();
            if (isFreeCan)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.SkillSummonCanFree);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.SkillSummonCanFree);
            }

            bool isTenCan = false;
            bool isUseMoreTime = IsOpenMoreSkillGaChaTime;
            int summonCount = isUseMoreTime ? 50 : 10;
            int itemId = ItemConst.SkillSummonItemId;
            long num = DataCenter.BagData.GetItemNum(itemId);
            isTenCan = num >= summonCount;
            if (!isTenCan)
            {
                long diamondNum = DataCenter.BagData.GetItemNum(ItemConst.DiamondId);
                SummonGachaCfg cfg = ConfigCenter.SummonGachaCfgColl.GetDataById(101);
                isTenCan = diamondNum >= cfg.ItemCost1 * summonCount;
            }

            if (isTenCan)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.SkillSummonCanTen);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.SkillSummonCanTen);
            }
        }
        
        private void RefreshRewardPoint()
        {
            bool isUnLock = DataUtils.CheckModuleIsOpen((int)FunctionType.Skill);
            if (!isUnLock)
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.SkillSummonCanReward);
                return;
            }

            List<int> list = DataCenter.SkillData.IsHaveGachaReward();
            if (list.Count > 0)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.SkillSummonCanReward);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.SkillSummonCanReward);
            }
        }

        public void AddSkill(int skillGrowId, SkillPer skillPer)
        {
            skillEntitys[skillGrowId].AddNum(skillPer.Num);
            DataCenter.RoleData.SendSyncCampDigest();
        }

        public List<SkillEntity> GetAllLearnSkill(int curRoleId = 0)
        {
            List<SkillEntity> list = new  List<SkillEntity>();
            foreach (var item in skillEntitys)
            {
                int heroId = item.Value.skillGrowCfg.HeroId;
                if (heroId > 0 && curRoleId > 0 && curRoleId != heroId) continue;
                if (item.Value.SkillLv > 0)
                {
                    list.Add(item.Value);
                }
            }

            return list;
        }
        
        
        public SkillEntity GetSkillEntity(int skillGrowId)
        {
            return skillEntitys[skillGrowId];
        }

        public SkillBookEntity GetBookEntity(int skillactionType)
        {
            return skillBooks[skillactionType];
        }

        protected override void ClearData()
        {
            skillEntitys.Clear();
            skillBooks.Clear();
            GaChaLvRewarded.Clear();
        }

        private void HandleSkillSync(IMessage message)
        {
            RspSkillSync rsp = message as RspSkillSync;
            if (rsp?.Status != 0)
            {
                return;
            }
            SyncSkills(rsp.Data);
        }

     
        public int GetBookSkillLvs(int bookId)
        {
            int totalLv = 0;
            var list = ConfigCenter.SkillGrowCfgColl.DataItems;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].Group == bookId)
                {
                    SkillEntity skillEntity = skillEntitys[list[i].Id];
                    totalLv += skillEntity.SkillLv;
                }
            }

            return totalLv;
        }

        public bool IsCanUpgradeAnyOne()
        {
            foreach (var item in skillEntitys)
            {
                if (!item.Value.IsMaxLevel() && item.Value.Num >= item.Value.GetUpgradeCost())
                    return true;
            }

            return false;
        }

        ///----------------------///----------------------///----------------------///----------------------///----------------------///----------------------

        protected override void InitEventListener()
        {
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSkillSync, HandleSkillSync);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSkillLvUp, HandleSkillLvUp);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSkillGaCha, HandleSkillGaCha);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSkillBookLvUp, HandleSkillBookLvUp); 
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSkillGaChaLvReward, HandleSkillGaChaLvReward); 
            DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);

        }

        protected override void RemoveEventListener()
        {
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSkillSync, HandleSkillSync);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSkillLvUp, HandleSkillLvUp);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSkillGaCha, HandleSkillGaCha);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSkillBookLvUp, HandleSkillBookLvUp); 
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSkillGaChaLvReward, HandleSkillGaChaLvReward);       
            DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);

        }

        private void HandleTimeTick()
        {
            RefreshSummonPoint();
        }

        private void HandleSkillGaCha(IMessage message)
        {
            RspSkillGaCha data = message as RspSkillGaCha;
            if (data.Status != 0)
            {
               return;
            }

            DataUtils.AddReward(data.Rewards);
            if (data.GaChaTyp == (int)SkillGaChaTyp.Free)//1-使用免费次数
                LastDailyFreeGaChaAt = DataUtils.GetClientUTCTime();
            else if (data.GaChaTyp == (int)SkillGaChaTyp.Item)
            {
                DataCenter.BagData.ReduceItem(ItemConst.SkillSummonItemId, data.GaChaTimes);
            }
            else if (data.GaChaTyp == (int)SkillGaChaTyp.Diamond)
            {
                SummonGachaCfg cfg = ConfigCenter.SummonGachaCfgColl.GetDataById(101);
                DataCenter.BagData.ReduceItem(ItemConst.DiamondId, data.GaChaTimes * cfg.ItemCost1);
            }
            DailyFreeAdGaChaTimes = data.DailyFreeAdGaChaTimes;//每日广告抽取次数
            DailyFreeGaChaTimes = data.DailyFreeGaChaTimes;//每日免费抽取次数
            TotalGaChaTimes = data.TotalGaChaTimes;//总计抽卡的累计次
            GaChaFloors = data.GaChaFloors;

            DataCenter.RoleData.SendSyncCampDigest();

            DataEvent.ActivityTaskContainer.TriggerEvent(ActivityEventType.DoTask, ActivityTaskType.SummonSkillTimesTask, data.GaChaTimes);
            DataEvent.DailyTaskContainer.TriggerEvent(DailyTaskEventType.DoTask, DailyTaskType.SummonSkillTimesTask, data.GaChaTimes);
            // DataEvent.MainTaskContainer.TriggerEvent(MainTaskEventType.DoTask, MainTaskType.SummonSkillTimesTask, data.GaChaTimes);
            RefreshRedPoint();
        }


        private void HandleSkillBookLvUp(IMessage message)
        {
            RspSkillBookLvUp data = message as RspSkillBookLvUp;
            if (data.Status != 0)
            {               
                return;
            }
            DataCenter.RoleData.SendSyncCampDigest();
            SkillBookEntity bookEntity = skillBooks[data.BookId];
            int bookLv = bookEntity.IsUnLock() ? bookEntity.GetBookLv() : bookEntity.GetBookLv() - 1;
            Consume consume1 = bookEntity.skillContractCfg.ConsumeNum[bookLv][0];
            Consume consume2 = bookEntity.skillContractCfg.ConsumeNum[bookLv][1];
            DataCenter.BagData.ReduceItem(consume1.Id, consume1.Count);
            DataCenter.BagData.ReduceItem(consume2.Id, consume2.Count);
            bookEntity.SetBookLv(data.BookLv);

            DataEvent.TitleTaskContainer.TriggerEvent(TitleTaskEventType.DoTask, TitleTaskType.OneSkillBookLevelTask, 1);
            RefreshRedPoint();

            DataCenter.RoleData.SendSyncCampDigest();
        }

        private void HandleSkillGaChaLvReward(IMessage message)
        {
            RspSkillGaChaLvReward data = message as RspSkillGaChaLvReward;
            if (data.Status != 0)
            {
               return;
            }
            DataUtils.AddReward(data.Rewards);
            GaChaLvRewarded.Clear();
            GaChaLvRewarded.AddRange(data.Lv);
            RefreshRedPoint();
        }

        private void HandleSkillLvUp(IMessage message)
        {
            RspSkillLvUp data = message as RspSkillLvUp;
            if (data.Status != 0)
            {
               return;
            }
            DataCenter.RoleData.SendSyncCampDigest();
            if (data.Typ == 2)//批量升级
            {
                int oldTotalLv = 0;
                foreach (var item in skillEntitys) oldTotalLv += item.Value.SkillLv;
                SyncSkills(data.Data);
                int newTotalLv = 0;
                foreach (var item in skillEntitys) newTotalLv += item.Value.SkillLv;
                DataEvent.ActivityTaskContainer.TriggerEvent(ActivityEventType.DoTask, ActivityTaskType.SkillUpgradeTimesTask, newTotalLv - oldTotalLv);
                // DataEvent.MainTaskContainer.TriggerEvent(MainTaskEventType.DoTask, MainTaskType.SkillUpgradeTimesTask, newTotalLv - oldTotalLv);
            }
            else
            {
                SkillEntity skillEntity = GetSkillEntity(data.Id);
                int num = skillEntity.GetUpgradeCost() * -1;
                skillEntity.AddNum(num);
                skillEntity.SetSkillLv(skillEntity.SkillLv + 1);
                DataEvent.ActivityTaskContainer.TriggerEvent(ActivityEventType.DoTask, ActivityTaskType.SkillUpgradeTimesTask, 1);
                // DataEvent.MainTaskContainer.TriggerEvent(MainTaskEventType.DoTask, MainTaskType.SkillUpgradeTimesTask, 1);
            }
            DataCenter.RoleData.SendSyncCampDigest();
            DataEvent.TitleTaskContainer.TriggerEvent(TitleTaskEventType.DoTask, TitleTaskType.AnyNumSkillLevelTask, 1);
            RefreshRedPoint();
        }
        
        private void HandleItemNumChange(int itemId)
        {
            RefreshRedPoint();
        }
        

        private static Dictionary<int, Dictionary<int, SkillCfg>> skillData = new Dictionary<int, Dictionary<int, SkillCfg>>();
        //获取技能
        public SkillCfg GetSkillCfg(int id, int lv)
        {
            if (!skillData.TryGetValue(id, out var skillLvData))
            {
                skillLvData = new Dictionary<int, SkillCfg>();
                skillData.Add(id, skillLvData);
            }
            if (skillLvData.TryGetValue(lv, out var skillCfg))
                return skillCfg;
            SkillCfg cfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(id, lv);
            skillLvData.Add(lv, cfg);
            return cfg;
        }

        public List<SkillEntity> GetHeroSkillGrow(int heroId)
        {
            List<SkillEntity> temps = new List<SkillEntity>();
            var list = ConfigCenter.SkillGrowCfgColl.DataItems;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].HeroId == heroId)
                {
                    temps.Add(skillEntitys[list[i].Id]);
                }
            }
            temps.Sort((a, b) => 
            { 
                return b.SkillGrowId - a.SkillGrowId;
            });
            return temps;
        }

         public List<SkillEntity> GetOtherHeroSkillGrow(int heroId, SkillFactionType skillType)
        {
            List<SkillEntity> temps = new List<SkillEntity>();
            var list = ConfigCenter.SkillGrowCfgColl.DataItems;
            int iType = (int)skillType;
            if (skillType == SkillFactionType.All)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].HeroId > 0 && list[i].HeroId != heroId)
                    {
                        temps.Add(skillEntitys[list[i].Id]);
                    }
                }
            }
            else
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].HeroId > 0 && list[i].HeroId != heroId && list[i].Group == iType)
                    {
                        temps.Add(skillEntitys[list[i].Id]);
                    }
                }
            }
            SortSkillList(temps);
            return temps;
        }


        public List<SkillEntity> GetNormalSkillGrow(SkillFactionType skillType)
        {
            List<SkillEntity> temps = new List<SkillEntity>();
            var list = ConfigCenter.SkillGrowCfgColl.DataItems;
            int iType = (int)skillType;
            if (skillType == SkillFactionType.All)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].HeroId <= 0)
                    {
                        temps.Add(skillEntitys[list[i].Id]);
                    }
                }
            }
            else
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].Group == iType && list[i].HeroId <= 0)
                    {
                        temps.Add(skillEntitys[list[i].Id]);
                    }
                }
            }

            SortSkillList(temps);
            return temps;
        }

        private void SortSkillList(List<SkillEntity> skills)
        {
            skills.Sort((a, b) => 
            { 
                if (a.IsUnlock() && !b.IsUnlock())
                    return -1;
                else if (!a.IsUnlock() && b.IsUnlock())
                    return 1;
                else
                {

                    if (a.skillGrowCfg.Qlt != b.skillGrowCfg.Qlt)
                        return b.skillGrowCfg.Qlt - a.skillGrowCfg.Qlt;
                    else
                    {
                        if (a.SkillLv != b.SkillLv)
                            return b.SkillLv - a.SkillLv;
                        else
                        {
                            return b.SkillGrowId - a.SkillGrowId;
                        }
                    }
                }
            });
        }

    }
}
