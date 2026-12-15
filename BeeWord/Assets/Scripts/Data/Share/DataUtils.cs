using Qd.Proto;
using Slot.Config;
using System.Collections.Generic;
using UnityEngine;
using System; 
using SP.Base; 

namespace Slot.Data
{
    public static class DataUtils
    {
        /// <summary>
        /// 数据层添加奖励通用接口
        /// </summary>
        /// <param name="reward"></param>
        public static void AddReward(Rewards reward)
        {
            if (IsNull(reward))
            {
                return;
            }
            bool isHaveExp = false;
            bool equipBagDataChanged = false;
            foreach (var item in reward.Items)
            {
                int itemId = item.Key;
                if(itemId == ItemConst.PlayerAdvanceExp)
                {
                    isHaveExp = true;
                    DataEvent.ItemContainer.TriggerEvent<int>(ItemEventType.AddExp, (int)item.Value);
                }
                if (ConfigCenter.ItemCfgColl == null)
                    continue;
                //贝壳不入背包
                ItemCfg itemCfg = ConfigCenter.ItemCfgColl.GetDataById(itemId);
                if(itemCfg.ShowType == 8)
                {
                    DataCenter.SeashellData.AddSeashell(itemId);
                    continue;
                } 
                DataCenter.BagData.AddItem(itemId, item.Value);

            } 
            if (reward.Avater != null && reward.Avater.Count > 0)
            {
                foreach (var avaterInfo in reward.Avater.Values)
                {
                    DataCenter.AvatarData.AddAvatar(avaterInfo.CfgId, avaterInfo.Cd, true);
                }
            }

            foreach (var hero in reward.Hero)
            {
                DataCenter.EquipData.AddEquipHero(hero);
                equipBagDataChanged = true;
            }

            if (reward.Equips.Count > 0)
            {
                foreach (var equip in reward.Equips)
                {
                    long pkId = equip.Key;
                    DataCenter.EquipData.AddEquip(pkId, equip.Value);
                }

                DataEvent.EquipContainer.TriggerEvent(EquipEventType.AddEquip);
                equipBagDataChanged = true;
            }

            //foreach (var equip in reward.Dress)
            //{
            //    DataCenter.FashionData.AddFashion(equip.Value);
            //}

            //if (reward.Gems != null && reward.Gems.Count > 0)
            //{
            //    foreach (var gemItem in reward.Gems)
            //    {
            //        DataCenter.GemData.AddEntity(gemItem.Key, (int)gemItem.Value);
            //    }
            //}
            //if(reward.DinoSoul != null && reward.DinoSoul.Count > 0)
            //{
            //    foreach(long time in reward.DinoSoul.Keys)
            //    {
            //        var dinoSoul = reward.DinoSoul[time];
            //        DataCenter.SoulGearData.AddSoulGear(dinoSoul, time);
            //    } 
            //}
            if(reward.Skill != null && reward.Skill.Count > 0)
            {
                foreach(var skill in reward.Skill)
                {
                    DataCenter.SkillData.AddSkill(skill.Key, skill.Value);
                } 
            }
            //称号
            if(reward.Title != null && reward.Title.Count > 0)
            {
                foreach(int key in reward.Title.Keys)
                {
                    Title title = reward.Title[key];
                    DataCenter.TitleData.AddTitle(title);
                }
            }

            // 武器
            if (reward.Weapon != null)
            {
                foreach (var weapon in reward.Weapon)
                {
                    DataCenter.WeaponData.AddWeapon(weapon.Key, weapon.Value);
                }
            }

            //如果有经验道具计算当前是否足够升级
            if (isHaveExp)
            {
                DataEvent.MainContainer.TriggerEvent(MainDataType.RefreshExp);
            }

            // 装备背包有数据变化
            if (equipBagDataChanged)
            {
                DataEvent.EquipContainer.TriggerEvent(EquipEventType.EquipBagDataChanged);
            }
        }

        public static bool IsNull(System.Object obj)
        {
            return ReferenceEquals(null, obj);
        }

        /// <summary>
        /// 构造奖励
        /// </summary> 
        public static List<RewardData> ServerRewardsConvertReward(Rewards rewards)
        { 
            List<RewardData> list = new List<RewardData>();
            if(rewards == null)
                return list;
            if (!IsNull(rewards.Items))
            {
                var items = rewards.Items;
                foreach (var item in items)
                {
                    var rewardData = new RewardData();
                    rewardData.Id = item.Key;
                    rewardData.Count = item.Value;
                    rewardData.Type = RewardType.Item;
                    list.Add(rewardData);
                }
            }
            if (!IsNull(rewards.Equips))
            {
                var equips = rewards.Equips;
                foreach(var eq in equips)
                {
                    RELog.Log($"掉落装备uid={eq.Key},cfgId={eq.Value.CfgId}");
  
                    var rewardData = new RewardData();
                    rewardData.Id = eq.Value.CfgId;
                    rewardData.Count = 1;
                    rewardData.Type = RewardType.Equip;
                    rewardData.EquipPkId = eq.Key;
                    rewardData.Lv = eq.Value.Lv;
                    rewardData.Quality = GetHeroEquipColor(ConfigCenter.EquipCfgColl.GetDataById(eq.Value.CfgId));
                    list.Add(rewardData);
                }
            }
            if (!IsNull(rewards.Skill))
            {
                var skills = rewards.Skill;
                foreach (var sk in skills)
                {
                    var rewardData = new RewardData();
                    rewardData.Id = sk.Value.Id;
                    rewardData.Lv = sk.Value.Lv;
                    rewardData.Count = sk.Value.Num;
                    rewardData.Type = RewardType.Skill;
                    list.Add(rewardData);
                }
            }
            if (!IsNull(rewards.Weapon))
            {
                var weapons = rewards.Weapon;
                foreach (var weapon in weapons)
                {
                    var rewardData = new RewardData();
                    rewardData.Id = weapon.Value.Id;
                    rewardData.Lv = weapon.Value.Lv;
                    rewardData.Count = weapon.Value.Num;
                    rewardData.Type = RewardType.Weapon;
                    list.Add(rewardData);
                }
            }
            //if (!IsNull(rewards.Glyphs))
            //{
            //    var glyphs = rewards.Glyphs;
            //    foreach(var gem in glyphs)
            //    {
            //        var rewardData = new RewardData();
            //        rewardData.Id = gem.Key;
            //        rewardData.Count = gem.Value;
            //        rewardData.Type = RewardType.Glyphs;
            //        list.Add(rewardData);
            //    }
            //}
            //if(!IsNull(rewards.DinoSoul))
            //{
            //    var dinoSoul = rewards.DinoSoul;
            //    foreach (var soul in dinoSoul)
            //    { 
            //        dinoSoulOne soulOne = soul.Value;
            //        var rewardData = new RewardData();
            //        rewardData.Id = soulOne.CfgId;
            //        rewardData.Count = 1;
            //        rewardData.Type = RewardType.DinoSoul;
            //        list.Add(rewardData);
            //    }
            //}
            if (!IsNull(rewards.Title))
            {
                var titles = rewards.Title;
                foreach (int key in titles.Keys)
                {
                    Title title = titles[key];
                    var rewardData = new RewardData();
                    rewardData.Id = title.CfgId;
                    rewardData.Count = 1;
                    rewardData.Type = RewardType.Title;
                    list.Add(rewardData);
                }
            }
            return list;
        }

        /// <summary>
        /// 获取装备奖励底框颜色，缺少配置时返回 0
        /// </summary>
        public static int GetHeroEquipColor(EquipCfg cfg)
        {
            return cfg == null ? 0 : cfg.Qlt / 10;
        }

        public static List<RewardData> ConvertRewardData(List<Reward> rewards)
        {
            var list = new List<RewardData>();
            rewards.ForEach(reward =>
            {
                var data = new RewardData()
                {
                    Id = reward.Id,
                    Type = (RewardType)reward.Type,
                    Count = reward.Count
                };
                list.Add(data);
            });
            return list;
        }

        public static RewardData ConvertRewardData(Reward reward)
        {
            return new RewardData()
            {
                Id = reward.Id,
                Type = (RewardType)reward.Type,
                Count = reward.Count
            };
        }

        private static string GetLocalDataPrivateKey(string key)
        {
            string keyStr = $"{key}_{DataCenter.RoleData.CurRole.Id}" ;
            return keyStr;
        }

        /// <summary>
        /// 本地个人int数据存储，后续如果IO频繁 需要做本地缓存
        /// </summary>
        /// <param name="key1"></param>
        /// <param name="defaultNum"></param>
        /// <returns></returns>
        public static int GetLocalPrivateIntData(string key1, int defaultNum = 0)
        {
            return DHUnityUtil.PlayerPrefs.GetInt(DataUtils.GetLocalDataPrivateKey(key1), defaultNum);
        }

        /// <summary>
        /// 本地个人int数据存储， 后续如果IO频繁 需要做本地缓存
        /// </summary>
        /// <param name="key1"></param>
        /// <param name="num"></param>
        public static void SetLocalPrivateIntData(string key1, int num)
        {
            DHUnityUtil.PlayerPrefs.SetInt(DataUtils.GetLocalDataPrivateKey(key1), num);
        }

        // 本地公共int数据存储，
        public static int GetLocalPublicIntData(string key, int defaultNum)
        {
            return DHUnityUtil.PlayerPrefs.GetInt(key, defaultNum);
        }

        // 本地公共int数据存储， 
        public static void SetLocalPublicIntData(string key, int num)
        {
            DHUnityUtil.PlayerPrefs.SetInt(key, num);
        }

        /// 本地个人string数据存储，
        public static string GetLocalPrivateStrData(string key1, string defaultStr)
        {
            return DHUnityUtil.PlayerPrefs.GetString(DataUtils.GetLocalDataPrivateKey(key1), defaultStr);
        }

        /// 本地个人string数据存储， 
        public static void SetLocalPrivateStrData(string key1, string str)
        {
            DHUnityUtil.PlayerPrefs.SetString(DataUtils.GetLocalDataPrivateKey(key1), str);
        }

        // 本地公共string数据存储， 
        public static string GetLocalPublicStrData(string key, string defaultstr)
        {
            return DHUnityUtil.PlayerPrefs.GetString(key, defaultstr);
        }

        // 本地公共string数据存储
        public static void SetLocalPublicStrData(string key, string str)
        {
            DHUnityUtil.PlayerPrefs.SetString(key, str);
        }
        public static long GetClientUTCTime()
        {
            var ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
            return Convert.ToInt64(ts.TotalSeconds);
        }
        
        public static bool CheckModuleIsOpen(int id)
        {
            var cfg = ConfigCenter.FunctionOpenCfgColl.GetDataById(id);
            // if (cfg.Level > 0)
            // {
            //     return DataCenter.RoleData.RoleLv >= cfg.Level;
            // }

            // if (cfg.Stage > 0)
            // {
            //     return DataCenter.AdventureData.PassLevel >= cfg.Stage;
            // }

            // if (cfg.ForgeLevel > 0)
            // {
            //     return DataCenter.RoleData.SlotLv >= cfg.ForgeLevel;
            // }

            return true;
        }
    } 
}
