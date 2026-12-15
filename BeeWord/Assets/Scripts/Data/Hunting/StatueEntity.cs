using System.Collections;
using System.Collections.Generic;
using Qd.Proto;
using Slot.Config;
using UnityEngine;
namespace Slot.Data
{
    public class StatueEntity
    {
        public HuntStatueCfg Cfg { get; private set; }
        public int Lv { get; private set; }
        public int AllExp { get; private set; }
        public int Exp { get; private set; }
        public IList<int> RewardLv = new List<int>();
        public HuntStatueUnlockType UnlockType { get; private set; } = HuntStatueUnlockType.None;
        public int UnlockVal { get; private set; }
        public StatueEntity(HuntStatueCfg cfg)
        {
            Cfg = cfg;
            if (Cfg.UnlockCondi != null)
                UnlockType = (HuntStatueUnlockType)Cfg.UnlockCondi[0];
        }

        public void SetData(StatuePer statuePer)
        {
            Cfg = ConfigCenter.HuntStatueCfgColl.GetDataById(statuePer.Id);
            Lv = statuePer.Lv;
            AllExp = statuePer.Exp;
            if(Lv > 0)
                Exp = statuePer.Exp - Cfg.StatueExpConsume[Lv-1];
            else
                Exp = statuePer.Exp - Cfg.StatueExpConsume[Lv];
            RewardLv = statuePer.RewardLv;
            if (Cfg.UnlockCondi != null)
                UnlockType = (HuntStatueUnlockType)Cfg.UnlockCondi[0];
        }

        public void SetLv(int lv)
        {
            this.Lv = lv;
        }

        public bool IsCanLvReward()
        {
            if(RewardLv.Count == 0)
            {
                if(Lv > 1)
                    return true;
                return false;
            }
            int lv = RewardLv[RewardLv.Count - 1];
            if(Lv > lv)
                return true;
            return false;
        }

        public bool IsCanUnlock()
        {
            if(UnlockType ==  HuntStatueUnlockType.None)
                return false;
            int needVal = Cfg.UnlockCondi[1]; 
            switch (UnlockType)
            {
                case HuntStatueUnlockType.Lv:
                    return DataCenter.RoleData.RoleLv >= needVal;
                case HuntStatueUnlockType.ArenaFight:
                    return UnlockVal >= needVal;
                case HuntStatueUnlockType.TowerFight:
                    return UnlockVal >= needVal;
                case HuntStatueUnlockType.Hunting:
                    return UnlockVal >= needVal;
                case HuntStatueUnlockType.StatueLv:
                    return UnlockVal >= needVal;
                case HuntStatueUnlockType.StatueItem:
                    {
                        int num = Cfg.UnlockCondi[1];
                        int id = Cfg.UnlockCondi[2];
                        long allNum = DataCenter.BagData.GetItemNum(id);
                        return allNum >= num;
                    } 
            }
            return false;
        }

        public bool IsUnlock()
        {
            return Lv > 0;
        }

        public bool IsMaxLv()
        {
            return Lv >= Cfg.StatueExpConsume.Count;
        }

        public Dictionary<int, int> GetAppedAttr()
        {
            int attriVal = GetStatueEffect(Cfg.StatueAttachmentLv, Cfg.StatueAddAttri, Lv);
            Dictionary<int, int> attri = new Dictionary<int, int>();
            attri.Add(Cfg.StatueAddAttriId, attriVal);
            return attri;
        }

        public int GetEffect(List<int> lvs, List<int> effect)
        {
            return GetStatueEffect(lvs, effect,Lv);
        }

        //获取雕像附加属性
        private int GetStatueEffect(List<int> lvs, List<int> effect, int slv)
        {
            int val = 0;
            for (int i = 0; i < lvs.Count; i++)
            {
                int lv = lvs[i];
                if (lv > slv)
                    break;
                val = effect[i];
            }
            return val;
        }

        //获取属性
        public Dictionary<int,int> GetBaseAttr()
        {
            if(Lv == 0)
                return null;
            Dictionary<int, int> attr = new Dictionary<int, int>();
            //for(int i = 0; i < Lv; i++)
            {
                var attriDatas = Cfg.StatueBaseAttri[Lv - 1];
                foreach(var attrval in attriDatas)
                {
                    if (!attr.TryGetValue(attrval.Id, out int val))
                        attr.Add(attrval.Id, attrval.Count);
                    else
                        attr[attrval.Id] = val + attrval.Count;
                } 
            }
            return attr;
        }

        public Dictionary<int, int> GetShowBaseAttr()
        {
            int tempLv = Lv;
            if (tempLv == 0)
                tempLv = 1;
            Dictionary<int, int> attr = new Dictionary<int, int>();
            //for (int i = 0; i < tempLv; i++)
            {
                var attriDatas = Cfg.StatueBaseAttri[tempLv - 1];
                foreach (var attrval in attriDatas)
                {
                    if (!attr.TryGetValue(attrval.Id, out int val))
                        attr.Add(attrval.Id, attrval.Count);
                    else
                        attr[attrval.Id] = val + attrval.Count;
                }
            }
            return attr;
        }

        public void AddUnlockVal(int val)
        {
            bool isUnlock = true;//DataUtils.CheckModuleIsOpen((int)FunctionType.Hunting);
            if (!isUnlock)
                return;
            UnlockVal += val; 
        }

        public void SetUnlockVal(int val)
        {
            bool isUnlock = true;//DataUtils.CheckModuleIsOpen((int)FunctionType.Hunting);
            if (!isUnlock)
                return;
            UnlockVal = val;
        }

        public void SetRewardLv(IList<int> lvs)
        {
            for(int i = 0;i< lvs.Count;i++)
            {
                int lv = lvs[i];
                if (RewardLv.Contains(lv))
                    continue;
                RewardLv.Add(lv);
            }
        }
    }
}