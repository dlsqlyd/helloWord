using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Qd.Proto;
using Slot.Config;

namespace Slot.Data
{
    public class MountEntity
    {
        public int ExtendAttrId = 281;
        public int Id { get; set; } = 1;             //
        public int Lv { get; private set; } = 1;         //等级
        public int StarLv { get; private set; }     //星级
        public MountsCfg Cfg { get; private set; }
        public MountEntity(Qd.Proto.MountSlot mountSlot)
        { 
            Lv = mountSlot.Lv;
            StarLv = mountSlot.Stage;
            SetData(mountSlot.CfgId);
        }

        public MountEntity(int id,int lv ,int star)
        {
            Lv = lv;
            StarLv = star;
            SetData(id);
        }

        public int GetNextLv()
        {
            return Lv + 1;
        }

        public bool IsMaxLv()
        {
            int count = ConfigCenter.MountsLevelCfgColl.DataItems.Count;
            MountsLevelCfg levelCfg = ConfigCenter.MountsLevelCfgColl.DataItems[count - 1];
            return Lv >= levelCfg.Id;
        }

        public int GetNextStar()
        {
            return StarLv + 1;
        }

        //需要升阶
        public bool IsUPStar(out int nextStar)
        {
            nextStar = 0;
            if (IsMaxStar())
                return false;
            MountsGradeCfg gradeCfg = ConfigCenter.MountsGradeCfgColl.GetDataById(StarLv + 1);
            bool isUPStar = Lv % gradeCfg.Lv == 0;
            nextStar = gradeCfg.Id;
            //需要升阶
            if (isUPStar && StarLv < nextStar)
            {
                return true;
            }
            return false;
        }

        public bool IsMaxStar()
        {
            int count = ConfigCenter.MountsGradeCfgColl.DataItems.Count;
            MountsGradeCfg starCfg = ConfigCenter.MountsGradeCfgColl.DataItems[count - 1];
            return StarLv >= starCfg.Id;
        }

        public string GetLVName(int addStar = 0,int addLv = 0,bool isMaxLv = false)
        {
            MountsGradeCfg gradeCfg = ConfigCenter.MountsGradeCfgColl.GetDataById(StarLv);
            int receLv = 0;
            if (gradeCfg != null)
                receLv = gradeCfg.Lv;
            bool isUpStar = IsUPStar(out int nextSrar);
            if (isUpStar)
            {
                nextSrar -= 1;
                return ConfigCenter.GetGlobalString("ConfMountsText1", nextSrar + addStar, isMaxLv ? Lv - receLv + addLv:0 + addLv);
            }
            return ConfigCenter.GetGlobalString("ConfMountsText1", StarLv + addStar, Lv - receLv + addLv);
        }

        //下次升阶需要多少等级
        public int NextUPStarNeedLv()
        {
            MountsGradeCfg gradeCfg = ConfigCenter.MountsGradeCfgColl.GetDataById(StarLv+1);
            int receLv = 0;
            if (gradeCfg != null)
                receLv = gradeCfg.Lv;
            return receLv - Lv;
        }

        //初次解锁属性
        public List<Config.Attribute> GetExtendAttr()
        {
            return Cfg.AddAttri;
        }

        //升阶属性
        public List<Config.Attribute> GetStarAttr(int addStar = 0)
        {
            if(StarLv + addStar == 0)
            {
                MountsGradeCfg gradeCfg = ConfigCenter.MountsGradeCfgColl.GetDataById(1);
                List<Config.Attribute> attributes = new List<Config.Attribute>();
                foreach (Config.Attribute attr in gradeCfg.ExtrAttriResis)
                {
                    attributes.Add(new Config.Attribute(attr.Id,0));
                } 
                return attributes;
            }
            if (StarLv + addStar > 0)
            {
                MountsGradeCfg gradeCfg = ConfigCenter.MountsGradeCfgColl.GetDataById(StarLv + addStar);
                return gradeCfg.ExtrAttriResis;
            }
            return null;
        }

        //获取所有属性加成
        public Dictionary<int, int> GetAddAttr(int addStar = 0, int addLv = 0)
        {
            Dictionary<int, int> attrData = new Dictionary<int, int>();
            MountsLevelCfg levelCfg = ConfigCenter.MountsLevelCfgColl.GetDataById(Lv + addLv);
            foreach(var attr in levelCfg.StrengthAttri)
            {
                attrData.Add(attr.Id, attr.Count);
            }
            if (StarLv + addStar > 0)
            {
                MountsGradeCfg gradeCfg = ConfigCenter.MountsGradeCfgColl.GetDataById(StarLv + addStar);
                foreach(var attr in gradeCfg.AddAttriBase)
                {
                    if (attrData.ContainsKey(attr.Id))
                        attrData[attr.Id] = attrData[attr.Id] + attr.Count;
                    else
                        attrData.Add(attr.Id, attr.Count);
                }
                foreach (var attr in gradeCfg.ExtrAttriResis)
                {
                    if (attrData.ContainsKey(attr.Id))
                        attrData[attr.Id] = attrData[attr.Id] + attr.Count;
                    else
                        attrData.Add(attr.Id, attr.Count);
                }
            }
            if(Cfg.AddAttri != null && Cfg.AddAttri.Count > 0)
            {
                foreach(var attr in Cfg.AddAttri)
                {
                    if (attrData.ContainsKey(attr.Id))
                        attrData[attr.Id] = attrData[attr.Id] + attr.Count;
                    else
                        attrData.Add(attr.Id, attr.Count);
                }
            }
            //所有解锁的也会增加减伤
            if(DataCenter.MountData.MountPers != null && DataCenter.MountData.MountPers.Count > 0)
            {
                var mounts = DataCenter.MountData.MountPers;
                foreach (int mountId in mounts.Keys)
                {
                    if (mountId == Cfg.Id)
                        continue;
                    MountsCfg mountsCfg = ConfigCenter.MountsCfgColl.GetDataById(mountId);
                    if (mountsCfg.AddAttri != null && mountsCfg.AddAttri.Count > 0)
                    {
                        foreach (var attr in mountsCfg.AddAttri)
                        {
                            if (attrData.ContainsKey(attr.Id))
                                attrData[attr.Id] = attrData[attr.Id] + attr.Count;
                            else
                                attrData.Add(attr.Id, attr.Count);
                        }
                    }
                }
            }
            return attrData;
        }

        public void SetLv(int lv)
        {
            this.Lv = lv;
        }

        public void SetStar(int star)
        {
            this.StarLv = star;
        }

        public void SetData(int id)
        {
            this.Id = id;
            Cfg = ConfigCenter.MountsCfgColl.GetDataById(id);
        }

        public bool IsCanLv()
        { 
            if(IsMaxLv() || IsUPStar(out int nextStar))
                return false;
            MountsLevelCfg levelCfg = ConfigCenter.MountsLevelCfgColl.GetDataById(GetNextLv());
            long num = DataCenter.BagData.GetItemNum(levelCfg.StrengthCost[0].Id);
            if(levelCfg.StrengthCost[0].Count > num)
                return false;
            return true;
        }

        public bool IsCanStarLv()
        {
            if (IsMaxStar())
                return false;
            //不能升阶就返回
            if (!IsUPStar(out int nextStar))
                return false;
            MountsGradeCfg starCfg = ConfigCenter.MountsGradeCfgColl.GetDataById(GetNextStar());
            long num = DataCenter.BagData.GetItemNum(starCfg.Cost[0].Id);
            if (starCfg.Cost[0].Count > num)
                return false;
            return true;
        }
    }
}
