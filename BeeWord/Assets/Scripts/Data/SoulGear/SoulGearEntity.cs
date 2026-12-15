using System.Collections;
using System.Collections.Generic;
using Google.Protobuf.Collections;
using Qd.Proto;
using Slot.Config;
using SP.Framework;
using UnityEngine;
namespace Slot.Data
{

    public class SoulGearEquipEntity
    {
        //这部分只有装备了才有
        public int StrengLv { get; private set; }
        public long EquipPId { get; private set; }
        public int Type { get; private set; }
        public void SetData(Qd.Proto.DinoSoulSlot dinoSoul,int type)
        {
            StrengLv = dinoSoul.Lv;
            EquipPId = dinoSoul.PkId;
            Type = type;
        }

        public void SetStrengLv(int lv)
        {
            StrengLv = lv;
        }

        public SoulGearEquipEntity(int type) 
        {
            this.Type = type;
        }

        public SoulGearEquipEntity(int type,long pid,int lv)
        {
            this.Type = type;
            this.EquipPId = pid;
            this.StrengLv= lv;
        }

        public void SetEquipPId(long pId)
        {
            EquipPId = pId;
        }

        public bool IsMaxLv()
        {
            return StrengLv >= ConfigCenter.DinoSoulEnhancementCfgColl.DataItems[0].Reinforce.Count;
        }

        //获取需要强化的数量
        public int GetStrengItemNum()
        {
            if (IsMaxLv())
                return 0;
            var dinoSoulEnhan = ConfigCenter.DinoSoulEnhancementCfgColl.GetDataById(Type);
            int limitCount = dinoSoulEnhan.Reinforce[StrengLv];
            if (StrengLv > 0)
                limitCount = limitCount - dinoSoulEnhan.Reinforce[StrengLv - 1];
            int upCount = limitCount;
            return upCount;
        }

        public int GetLimitLv()
        {
            var dinoSoulEnhan = ConfigCenter.DinoSoulEnhancementCfgColl.GetDataById(Type);
            foreach(int limitLv in dinoSoulEnhan.Limit)
            {
                if(limitLv > StrengLv)
                    return limitLv;
            }
            return 0;
        }
    }

    public class SoulGearEntity
    {
        public SoulGearType Type;
        public long PId { get; private set; }    //唯一id
        public int Lv { get; private set; }
        //public int Id { get; private set; }
        public DinoSoulCfg Cfg { get; private set; }
        public IList<AttrKV> ExtraAttr { get; private set; }
        public bool IsLock { get; private set; }
        public bool IsDrawBook{ get; private set; }
        public long Time { get; private set; }      //排序用
        public int MainAttrId { get; private set; } //主要属性
        public long AddPower { get; private set; }
        public long RefineNum { get; private set; }//洗练次数
        public MapField<int, global::Qd.Proto.AttrKV> RefineLog;//记录洗练的日志

        public AttrKV RefineAttrs { get; private set; } // 洗练后的结果
        public int AttrIndex { get; private set; } // attrExt index


        public SoulGearEntity(Qd.Proto.dinoSoulOne dinoSoul, long time)
        {
            this.Time = time;
            SetData(dinoSoul);
        }

        public void SetData(dinoSoulOne dinoSoul)
        {
            this.PId = dinoSoul.PkId;
            this.Cfg = ConfigCenter.DinoSoulCfgColl.GetDataById(dinoSoul.CfgId);
            this.ExtraAttr = dinoSoul.AttrExt;
            this.IsLock = dinoSoul.IsLock;
            this.Lv = dinoSoul.Lv;
            this.MainAttrId = Cfg.BaseAtt;
            this.RefineNum = dinoSoul.RefineNum;
            this.RefineLog = dinoSoul.RefineLog;

            // 需要把未保存的洗练属性放进去
            foreach (var refine in RefineLog)
            {
                int selectIndex = refine.Key;
                var attr = refine.Value;
                if (attr != null && attr.Key > 0)
                {
                    RefineAttrs = attr;
                    SetAttrIndex(selectIndex);
                    break;
                }
            }
        }

        //获取主要属性
        public int GetMainAttrVal()
        {
            SoulGearEquipEntity gearEquipEntity = DataCenter.SoulGearData.GetSoulPart((SoulGearType)Cfg.Type);
            int strengLv = gearEquipEntity == null ? 0 : gearEquipEntity.StrengLv;
            int val = this.Cfg.BaseAttValue[Lv - 1];
            if (strengLv == 0)
                return val;
            var soulEnhancement = ConfigCenter.DinoSoulEnhancementCfgColl.GetDataById(Cfg.Type);
            int result = (int)(val * (soulEnhancement.EnhanceAttri[strengLv - 1] / 1000f)) + val;
            return result;
        }

        //判断当前部件是否能升级
        public bool IsPartUPLv()
        {
            if(DataCenter.SoulGearData.IsPartLimitLv(Cfg.Type, out int lv))
            {
                return false;
            }
            long num = DataCenter.BagData.GetItemNum(ItemConst.SoulGearUP);
            if(DataCenter.SoulGearData.ComSoulGears.TryGetValue((SoulGearType)Cfg.Type, out SoulGearEquipEntity equipEntity))
            {
                if (equipEntity.IsMaxLv())
                    return false;
                int needCount = equipEntity.GetStrengItemNum();
                return (num >= needCount);
            } 
            return false;
        }

        public void SetLock(bool isLock)
        {
            this.IsLock = isLock;
        }

        public void SetPower(long power)
        {
            this.AddPower = power;
        }

        public Dictionary<int,int>GetAttri()
        {
            Dictionary<int, int> attri = new Dictionary<int, int>();
            attri.Add(MainAttrId, GetMainAttrVal());
            //附加属性
            foreach (AttrKV attrKV in ExtraAttr)
            {
                if (!attri.ContainsKey(attrKV.Key))
                    attri.Add(attrKV.Key, attrKV.Value);
                else
                    attri[attrKV.Key] = attri[attrKV.Key] + attrKV.Value;
            }
            return attri;
        }

        // 洗练之后是否还没保存
        public bool CanRefineSave()
        {
            if (RefineLog == null) return false;

            bool canSave = false;
            foreach (var refine in RefineLog)
            {
                int selectIndex = refine.Key;
                var attr = refine.Value;
                if (attr != null && attr.Key > 0)
                {
                    SetAttrIndex(selectIndex);
                    canSave = true;
                    break;
                }
            }

            return canSave;
        }

        // 获取已经洗练过的词条数量
        public int GetWashNum()
        {
            return RefineLog.Count;
        }

        // 洗练消耗数量
        public int GetRefineCost()
        {
            // var costs = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.DinoSoulRefineCost).ValueList;
            // int costsCount = costs.Count;
            // if (costsCount <= RefineNum)
            // {
            //     return costs[costsCount - 1];
            // }
            // else
            // {
            //     int idx = (int)RefineNum;
            //     return costs[idx];
            // }
            return 1;
        }

        // 是否洗练
        public bool IsWash(int attrIndex)
        {
            bool b = RefineLog.TryGetValue(attrIndex, out var refine);
            if (!b) return false;
            return refine.Key == 0;
        }

        public void SetRefineAttrs(int idx, AttrKV attrs)
        {
            RefineLog[idx] = attrs;
            RefineAttrs = attrs;
        }

        public void SetAttrIndex(int idx)
        {
            AttrIndex = idx; // attrExt index
        }

    }
}