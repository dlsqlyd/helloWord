using Qd.Proto;
using Slot.Config;
using Google.Protobuf;
using System.Collections.Generic;
using SP.Base;
using System;

namespace Slot.Data
{
    public class WeaponDataHub : BaseData
    {
        #region const
        public int WeaponSummonDailyFree = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.WeaponSummonDailyFree).Value; // 每日免费召唤次数
        public int WeaponSummonDailyFreeCd = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.WeaponSummonDailyFreeCd).Value; // 召唤每日免费召唤CD（秒）
        public int WeaponSummonDailyAd = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.WeaponSummonDailyAd).Value; // 免费广告召唤次数
        #endregion

        private Dictionary<int, RoleWeaponEntity> allRoleWeapons; // 所有武器  k:角色Id

        public int DailyFreeAdGaChaTimes { get; private set; } //每日广告抽取次数
        public int DailyFreeGaChaTimes { get; private set; } //每日免费抽取次数
        public int TotalGaChaTimes { get; private set; } //总计抽卡的累计次数
        public List<int> GaChaLvRewarded { get; private set; } //已经领取的抽卡等级奖励

        public List<int> SummonNewWeapon { get; private set; } // 召唤出来的新武器

        private int dailyFreeRemainCd; // 每日免费抽下次免费剩余cd

        public bool IsSeenSummonTen; // 是否查看过十连召唤界面

        public List<int> NewWeaponIds; // 新武器，用于武器页签红点展示


        protected override void InitData()
        {
            if (allRoleWeapons == null) allRoleWeapons = new Dictionary<int, RoleWeaponEntity>();
            else allRoleWeapons.Clear();

            if (GaChaLvRewarded == null) GaChaLvRewarded = new List<int>();
            else GaChaLvRewarded.Clear();

            if (SummonNewWeapon == null) SummonNewWeapon = new List<int>();
            else SummonNewWeapon.Clear();

            if (NewWeaponIds == null) NewWeaponIds = new List<int>();
            else NewWeaponIds.Clear();

            InitWeapon();

            IsSeenSummonTen = false;
        }

        public override void HandleSync(RspSync syncData)
        {

        }

        public override void AfterSync()
        {
        }

        private void InitWeapon()
        {
            var cfgs = ConfigCenter.WeaponCfgColl.DataItems;
            for (int i = 0; i < cfgs.Count; i++)
            {
                var cfg = cfgs[i];
                int weaponId = cfg.Id;
                int roleId = cfg.Hero;
                if (!allRoleWeapons.ContainsKey(roleId))
                {
                    var roleEntity = new RoleWeaponEntity(roleId, weaponId);
                    allRoleWeapons.Add(roleId, roleEntity);
                }
                var weaponEntity = new WeaponEntity(weaponId);
                allRoleWeapons[roleId].AddWeapon(weaponEntity);
            }
        }

        private void SetMgrData(WeaponMgr data)
        {
            GaChaLvRewarded.Clear();
            var weaponInfo = data.WeaponInfo;
            foreach (var item in weaponInfo)
            {
                int roleId = item.Key;
                var weaponData = item.Value;
                var roleWeaponEntity = GetRoleWeaponEntity(roleId);
                roleWeaponEntity.SetData(weaponData);
            }

            DailyFreeAdGaChaTimes = data.DailyFreeAdGaChaTimes;
            DailyFreeGaChaTimes = data.DailyFreeGaChaTimes;
            TotalGaChaTimes = data.TotalGaChaTimes;
            GaChaLvRewarded.AddRange(data.GaChaLvRewarded);

            long lastDailyFreeGaChaAt = data.LastDailyFreeGaChaAt;
            var time = DataUtils.GetClientUTCTime();
            var cd = lastDailyFreeGaChaAt + WeaponSummonDailyFreeCd - time;
            if (cd < 0) cd = 0;
            dailyFreeRemainCd = (int)cd;
        }

        // 添加武器
        public void AddWeapon(int weaponId, WeaponPer weaponData)
        {
            var weapon = GetWeapon(weaponId);
            if (!weapon.IsUnLock)
            {
                SummonNewWeapon.Add(weaponId);
                AddNewWeaponRecord(weaponId);
            }
            weapon.SetUnLock(true);
            weapon.AddNum(weaponData.Num); // TODO:这里是否只做加数量操作
        }

        public RoleWeaponEntity GetRoleWeaponEntity(int heroId)
        {
            allRoleWeapons.TryGetValue(heroId, out var weapon);
            return weapon;
        }

        public List<WeaponEntity> GetWeapons(int roleId, bool deepCopy = true)
        {
            allRoleWeapons.TryGetValue(roleId, out var roleWeapon);
            var weapons = roleWeapon.Weapons;
            if (deepCopy)
            {
                List<WeaponEntity> tmp = new List<WeaponEntity>();
                tmp.AddRange(weapons);
                return tmp;
            }
            return weapons;
        }

        public WeaponEntity GetWeapon(int id)
        {
            foreach (var item in allRoleWeapons)
            {
                var weapons = item.Value.Weapons;
                var weapon = weapons.Find(w => w.Id == id);
                if (weapon != null) return weapon;
            }
            return null;
        }

        public int GetWearWeaponId(int heroId, bool useDefaultWeapon = false)
        {
            var roleWeaponEntity = GetRoleWeaponEntity(heroId);
            int weaponId = roleWeaponEntity.CurWeapon;
            if (weaponId == 0 && useDefaultWeapon) return roleWeaponEntity.DefaultShowWeapon;
            return weaponId;
        }

        public bool IsWearedWeapon(int roleId, int weaponId)
        {
            var roleWeaponEntity = GetRoleWeaponEntity(roleId);
            return weaponId > 0 && roleWeaponEntity.CurWeapon == weaponId;
        }

        // 获取装备总等级
        public int GetTotalLevel(int roleId)
        {
            var roleWeaponEntity = GetRoleWeaponEntity(roleId);
            return roleWeaponEntity.GetTotalLevel();
        }

        // 所有总武器等级，不区分英雄
        public int GetTotalLevelWithoutHero()
        {
            int totalLevel = 0;
            foreach (var item in allRoleWeapons)
            {
                int level = item.Value.GetTotalLevel();
                totalLevel += level;
            }
            return totalLevel;
        }

        // 获取最高的专武等级
        public int GetHighLevelWithoutHero()
        {
            int highLevel = 0;
            foreach (var item in allRoleWeapons)
            {
                int level = item.Value.GetHighLevel();
                if (level > highLevel) highLevel = level;
            }
            return highLevel;
        }

        // 判断抽卡等级是否领奖
        public bool CheckSummonLvRewarded(int level)
        {
            return GaChaLvRewarded.Contains(level);
        }

        public bool CheckOneKeyCombine(int roleId)
        {
            bool canCombine = false;
            var weapons = GetWeapons(roleId, false);
            for (int i = 0; i < weapons.Count; i++)
            {
                var weapon = weapons[i];
                bool combine = weapon.IsCanCombine();
                if (combine)
                {
                    canCombine = true;
                    break;
                }
            }

            return canCombine;
        }

        public void AddNewWeaponRecord(int weaponId)
        {
            if (NewWeaponIds.Contains(weaponId)) return;
            NewWeaponIds.Add(weaponId);
            CheckNewWeaponRedPoint();
        }

        public bool IsNewWeapon(int weaponId)
        {
            return NewWeaponIds.Contains(weaponId);
        }

        public void ClearNewWeaponRecord()
        {
            NewWeaponIds.Clear();
            CheckNewWeaponRedPoint();
        }

        public void RemoveNewWeaponRecord(int weaponId)
        {
            if (!NewWeaponIds.Contains(weaponId)) return;
            NewWeaponIds.Remove(weaponId);
            CheckNewWeaponRedPoint();
        }

        // 新获得武器红点
        private void CheckNewWeaponRedPoint()
        {
            bool isUnLock = DataUtils.CheckModuleIsOpen((int)FunctionType.Weapon);
            if (!isUnLock) 
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.HaveNewWeapon);
                return;
            }

            int newWeaponCount = NewWeaponIds.Count;
            if (newWeaponCount > 0)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.HaveNewWeapon);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.HaveNewWeapon);
            }
        }

        #region 抽卡

        // 获取每日免费抽卡剩余Cd
        public long GetFreeSummonRemainCd()
        {
            return dailyFreeRemainCd;
        }

        // 获取每日免费抽卡剩余次数
        public int GetFreeSummonRemainTimes()
        {
            int maxFreeNum = WeaponSummonDailyFree;
            int time = maxFreeNum - DailyFreeGaChaTimes;
            if (time < 0) time = 0;
            return time;
        }

        // 获取广告抽卡剩余次数
        public int GetAdSummonRemainTimes()
        {
            int maxFreeNum = WeaponSummonDailyAd;
            int time = maxFreeNum - DailyFreeAdGaChaTimes;
            if (time < 0) time = 0;
            return time;
        }

        private void ReduceGachaFreeCd()
        {
            if (DailyFreeGaChaTimes >= WeaponSummonDailyFree)
            {
                dailyFreeRemainCd = DataCenter.DayTimeData.crossDayRefreshCd;
            }
            else if (dailyFreeRemainCd > 0)
            {
                dailyFreeRemainCd--;
                if (dailyFreeRemainCd < 0)
                {
                    dailyFreeRemainCd = 0;
                    CheckSummonRedPoint();
                }
            }
        }

        // 召唤红点
        private void CheckSummonRedPoint()
        {
            bool isUnLock = DataUtils.CheckModuleIsOpen((int)FunctionType.Weapon);
            if (!isUnLock)
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.WeaponSummonHaveCanAd);
                return;
            }

            var cfg = ConfigCenter.SummonGachaCfgColl.GetDataById((int)SummonType.Weapon);
            int normalSummonItemId = cfg.ItemCost;
            long ownNum = DataCenter.BagData.GetItemNum(normalSummonItemId); // 召唤道具拥有数量

            // 普通广告召唤
            int remainAdCount = GetAdSummonRemainTimes();
            if (remainAdCount > 0)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.WeaponSummonHaveCanAd);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.WeaponSummonHaveCanAd);
            }

            // 有免费召唤
            int remainFreeCount = GetFreeSummonRemainTimes();
            long remainFreeCd = GetFreeSummonRemainCd();
            if (remainFreeCount > 0 && remainFreeCd == 0)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.WeaponSummonHaveCanFree);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.WeaponSummonHaveCanFree);
            }

            // 普通抽卡召唤道具满足十连召唤
            if (ownNum >= 10 && !IsSeenSummonTen)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.WeaponSummonCanTen);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.WeaponSummonCanTen);
            }
        }

        #endregion

        protected override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
            DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
            DataEvent.FunctionOpenContainer.AddListener<int>(FunctionOpenType.NewFunctionUnLock, HandleFunctionUnLock);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWeaponSync, HandleRspWeaponSync);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWeaponSelect, HandleRspWeaponSelect);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWeaponLvUp, HandleRspWeaponLvUp);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWeaponCombine, HandleRspWeaponCombine);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWeaponGaCha, HandleRspWeaponGaCha);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWeaponGaChaLvReward, HandleRspWeaponGaChaLvReward);
        }

        protected override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
            DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
            DataEvent.FunctionOpenContainer.RemoveListener<int>(FunctionOpenType.NewFunctionUnLock, HandleFunctionUnLock);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWeaponSync, HandleRspWeaponSync);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWeaponSelect, HandleRspWeaponSelect);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWeaponLvUp, HandleRspWeaponLvUp);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWeaponCombine, HandleRspWeaponCombine);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWeaponGaCha, HandleRspWeaponGaCha);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWeaponGaChaLvReward, HandleRspWeaponGaChaLvReward);
        }

        private void HandleTimeTick()
        {
            ReduceGachaFreeCd();
        }

        private void HandleCrossDay()
        {
            DailyFreeGaChaTimes = 0;
            DailyFreeAdGaChaTimes = 0;
            dailyFreeRemainCd = 0;
            CheckSummonRedPoint();
        }

        private void HandleItemNumChange(int itemId)
        {
            CheckSummonRedPoint();
        }

        private void HandleFunctionUnLock(int functionId)
        {
            if (functionId != (int)FunctionType.Weapon) return;
            CheckSummonRedPoint();
            CheckNewWeaponRedPoint();
        }

        private void HandleRspWeaponSync(IMessage message)
        {
            var data = message as RspWeaponSync;
            if (data.Status != 0) return;
            SetMgrData(data.Data);
            CheckSummonRedPoint();
        }

        private void HandleRspWeaponSelect(IMessage message)
        {
            var data = message as RspWeaponSelect;
            if (data.Status != 0) return;
            var roleWeaponEntity = GetRoleWeaponEntity(data.CharacterId);
            roleWeaponEntity.SetWearWeapon(data.Id);
            DataCenter.RoleData.SendSyncCampDigest();
        }

        private void HandleRspWeaponLvUp(IMessage message)
        {
            var data = message as RspWeaponLvUp;
            if (data.Status != 0) return;
            var weapon = GetWeapon(data.Id);
            int cost = weapon.GetUpgradeCost();
            DataCenter.BagData.ReduceItem(ItemConst.WeaponUpgradeItemId, cost);
            weapon.SetLevel(data.NewLv);
            DataCenter.RoleData.SendSyncCampDigest();

            DataEvent.ActivityTaskContainer.TriggerEvent(ActivityEventType.DoTask, ActivityTaskType.WeaponAllLevelTask, 1);
            DataEvent.TitleTaskContainer.TriggerEvent(TitleTaskEventType.DoTask, TitleTaskType.OneWeaponLevelTask, 1);
            DataEvent.TitleTaskContainer.TriggerEvent(TitleTaskEventType.DoTask, TitleTaskType.WeaponTotalLevelTask, 1);
        }

        private void HandleRspWeaponCombine(IMessage message)
        {
            var data = message as RspWeaponCombine;
            if (data.Status != 0) return;

            int combineTyp = data.Typ;
            if (combineTyp == 1) // 单独合成
            {
                int weaponId = data.Id;
                int combineNum = data.Num;

                var costWeapon = GetWeapon(weaponId);
                int costNum = costWeapon.WeaponCfg.ComposeNum * combineNum;
                costWeapon.ReduceNum(costNum);

                var targetWeapon = GetWeapon(costWeapon.WeaponCfg.Compose);
                targetWeapon.AddNum(combineNum);
            }
            else if (combineTyp == 2)  // 一键合成
            {
                SetMgrData(data.Data);
            }
            DataCenter.RoleData.SendSyncCampDigest();
        }

        private void HandleRspWeaponGaCha(IMessage message)
        {
            var data = message as RspWeaponGaCha;
            if (data.Status != 0) return;

            SummonNewWeapon.Clear();

            DailyFreeAdGaChaTimes = data.DailyFreeAdGaChaTimes;
            DailyFreeGaChaTimes = data.DailyFreeGaChaTimes;
            TotalGaChaTimes = data.TotalGaChaTimes;

            var gachaCfg = ConfigCenter.SummonGachaCfgColl.GetDataById((int)SummonType.Weapon);
            int gachaType = data.GaChaTyp;
            int times = data.GaChaTimes;
            if (gachaType == (int)SummonUseType.Free)
            {
                dailyFreeRemainCd = WeaponSummonDailyFreeCd;
            }
            else if (gachaType == (int)SummonUseType.Item)
            {
                DataCenter.BagData.ReduceItem(gachaCfg.ItemCost, times);
            }
            else if (gachaType == (int)SummonUseType.Diamond)
            {
                DataCenter.BagData.ReduceItem(ItemConst.DiamondId, gachaCfg.ItemCost1 * times);
            }

            DataUtils.AddReward(data.Rewards);

            DataEvent.ActivityTaskContainer.TriggerEvent(ActivityEventType.DoTask, ActivityTaskType.SummonWeaponTimesTask, times);
            DataEvent.DailyTaskContainer.TriggerEvent(DailyTaskEventType.DoTask, DailyTaskType.SummonWeaponTimesTask, times);
            // DataEvent.MainTaskContainer.TriggerEvent(MainTaskEventType.DoTask, MainTaskType.SummonWeaponTimesTask, times);
            CheckSummonRedPoint();
        }

        private void HandleRspWeaponGaChaLvReward(IMessage message)
        {
            var data = message as RspWeaponGaChaLvReward;
            if (data.Status != 0) return;
            GaChaLvRewarded.AddRange(data.Lv);
            DataUtils.AddReward(data.Rewards);
        }

    }
}