using Slot.Config;

namespace Slot.Data
{
    public class GlyphsEntity
    {   
        public bool IsActivate{get;private set;}    //是否激活
        public bool IsHave{get;private set;}         //是否拥有
        public long Count{get;private set;}         //数量
        public bool IsEquip{get;private set;}       //是否装备
        public int ExtraQlt{get;private set;}       //金色品质
        public bool IsMaxQlt{get;private set;}         //最大品质
        public bool IsBreak{get;private set;}           //需要突破
        public GlyphsCfg Cfg;                       //当前配置
        public int BreakId;                  //升阶的配置
        public int Lv{get;private set;}  //等级
        private int maxQlt = 6;             //最大品质
        public GlyphsEntity(GlyphsCfg glyphs)
        {
            Refresh(glyphs);
        }
        public void SetCount(long val)
        {
            Count = val;
            IsHave = Count >= 0;
        }

        public void Refresh(GlyphsCfg glyphs)
        {
            Cfg = glyphs;
            IsEquip = false;
            IsMaxQlt = Cfg.Qlt == maxQlt;
            BreakId = 0;
            IsBreak = false;
        }

        public void SetActive(bool isActivate)
        {
            this.IsActivate = isActivate;
        }

        //金色跃升等级
        public void SetExtraQlt(int eq)
        {
            this.ExtraQlt = eq;
        }

        //最大金色跃升
        public bool IsMaxSpecial()
        {
            return ExtraQlt >= Cfg.SpecialAttributeum.Count;
        }

        public void SetEquip(bool equip)
        {
            this.IsEquip = equip;
        }

        public void SetBreak(bool val)
        {
            bool isMaxSpecial = IsMaxSpecial();
            this.IsBreak = val && !isMaxSpecial;
        }

        public void SetBreakId(int id)
        {
            this.BreakId = id;
        }
        
        public void SetLv(int lv)
        {
            this.Lv = lv;
        }

        public bool IsMaxLv()
        {
            bool isMaxLv = Lv >= Cfg.LimitLv;
            return isMaxLv;
        }

        //最终等级上限
        public bool IsMastMaxLv()
        {
            bool isMaxLv = Lv >= Cfg.LimitLv;
            return isMaxLv && Cfg.Qlt == 6;
        }
    }
}