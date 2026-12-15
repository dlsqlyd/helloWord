using System.Collections;
using System.Collections.Generic;
using Qd.Proto;
using UnityEngine;
using Google.Protobuf.Collections;
using Slot.Config;
using System.Linq;

namespace Slot.Data
{
    public class RoleWeaponEntity
    { 
        public int RoleId { get; private set; }
        public int CurWeapon { get; private set; }
        public int DefaultShowWeapon { get; private set; } // 默认展示的武器
        public List<WeaponEntity> Weapons { get; private set; }

        public RoleWeaponEntity(int roleId, int defaultShowWeapon)
        {
            RoleId = roleId;
            CurWeapon = 0;
            Weapons = new List<WeaponEntity>();
            DefaultShowWeapon = defaultShowWeapon;
        }

        public void AddWeapon(WeaponEntity weapon)
        {
            Weapons.Add(weapon);
        }

        public void SetData(WeaponInfo weaponInfo)
        {
            SetWearWeapon(weaponInfo.CurWeapon);
            var weaponDatas = weaponInfo.Weapons;
            for (int i = 0; i < Weapons.Count; i++)
            {
                var weapon = Weapons[i];
                int weaponId = weapon.Id;
                if (weaponDatas.ContainsKey(weaponId))
                {
                    weapon.SetData(weaponDatas[weaponId]);
                }
                else
                {
                    weapon.ResetData();
                }
            }
        }

        public void SetWearWeapon(int weaponId)
        {
            CurWeapon = weaponId;
        }

        public int GetTotalLevel()
        {
            int totalLevel = 0;
            for (int i = 0; i < Weapons.Count; i++)
            {
                var weapon = Weapons[i];
                if (weapon.IsUnLock)
                {
                    totalLevel += weapon.Level;
                }
            }
            return totalLevel;
        }

        public int GetHighLevel()
        {
            int highLevel = 0;
            for (int i = 0; i < Weapons.Count; i++)
            {
                var weapon = Weapons[i];
                if (weapon.IsUnLock)
                {
                    int level = weapon.Level;
                    if (level > highLevel) highLevel = level;
                }
            }
            return highLevel;
        }

    }

    public class WeaponEntity
    {
        public int Id { get; private set; }
        public WeaponCfg WeaponCfg { get; private set; }
        public int Quality { get; private set; } // 品质
        public int Stage { get; private set; } // 品阶
        public int Level { get; private set; } // 等级
        public int RoleId { get; private set; } // 所属角色Id
        public int SlotId { get; private set; } // 槽位id
        public int MaxLevel { get; private set; } // 当前专武最大等级
        public int Num { get; private set; } // 拥有数量
        public bool IsUnLock { get; private set; } // 只要获得过就算解锁
        public bool IsMaxLevel => Level >= MaxLevel;

        private Dictionary<int, long> baseAttrs; // 基础属性

        public WeaponEntity(int cfgId)
        {
            Id = cfgId;
            WeaponCfg = ConfigCenter.WeaponCfgColl.GetDataById(Id);
            Quality = WeaponCfg.Quality;
            Stage = WeaponCfg.Tire;
            SlotId = WeaponCfg.WeaponSlot;
            RoleId = WeaponCfg.Hero;
            MaxLevel = WeaponCfg.MaxLv;
            ResetData();
        }

        public void ResetData()
        {
            Num = 0;
            Level = 0;
            IsUnLock = false;
        }

        public void SetData(WeaponPer data)
        {
            Num = data.Num;
            Level = data.Lv;
            IsUnLock = true;
        }

        public void SetLevel(int level)
        {
            Level = level;
        }

        public void SetUnLock(bool unLock)
        {
            IsUnLock = unLock;
        }

        public void AddNum(int num)
        {
            Num += num;
        }

        public void ReduceNum(int num) 
        {
            Num -= num;
            if (Num < 0) Num = 0;
        }

        public bool IsCanCombine()
        {
            return IsUnLock && WeaponCfg.Compose > 0 && Num >= WeaponCfg.ComposeNum;
        }

        // 获取词条
        public List<int> GetWords(int level = 0)
        {
            var words = WeaponCfg.WeaponEffect;
            if (words == null || words.Count == 0) return null;

            //if (level == 0) level = Level;
            //int idx = level - 1;
            //if (idx < 0) idx = 0;

            List<int> tmp = new List<int>();
            for (int i = 0; i < words.Count; i++)
            {
                var word = words[i];
                tmp.Add(word);
            }

            return tmp;
        }

        public List<int> GetWordsDescIds()
        {
            var words = WeaponCfg.EffectDescription;
            return words;
        }

        // 升级消耗
        public int GetUpgradeCost(int level = 0)
        {
            int idx = 0;
            if (level <= 0) idx = Level;
            if (idx >= MaxLevel) idx = MaxLevel - 1;

            var costs = WeaponCfg.UpgradeCostAll;
            return costs[idx];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="level"></param>
        /// <param name="isShowFirstAttr">是否显示初级数据</param>
        /// <returns></returns>
        public List<Attribute> GetBaseAttrs(int level = 0, bool isShowFirstAttr = false)
        {
            int idx = 0;
            if (!isShowFirstAttr)
            {
                if (level <= 0) idx = Level;
                else idx = level;
            }

            if (idx >= MaxLevel) idx = MaxLevel - 1;

            List<Attribute> tmp = new List<Attribute>();
            var attrs = WeaponCfg.WeaponAttribute;
            for (int i = 0; i < attrs.Count; i++)
            {
                var attr = attrs[i][idx];
                tmp.Add(attr);
            }

            return tmp;
        }
    }
}
