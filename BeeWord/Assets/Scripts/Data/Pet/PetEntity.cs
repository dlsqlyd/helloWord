using System;
using System.Collections.Generic;
using Qd.Proto;
using Slot.Config;

namespace Slot.Data
{
    public class PetSkillData
    {
        public int PetId{ get; set; } 
        public int GroupId { get; private set; } 
        private int level = 0;
        public int Level
        {
            get { return level > 0 ? level : 1; }
            set{ level = value; }
        }
        public bool IsUnlock => level > 0;
        private int maxLevel;
        public int MaxLevel
        {
            get { return maxLevel; }
            set { maxLevel = Math.Max(maxLevel, value); }
        }
        public bool IsMaxLevel => level >= MaxLevel;
        //升级技能所需星级
        public int UpgradeStarLv { get; set; }
        public bool BUffSkill{ get; set; } 

        public PetSkillData(int groupId)
        {
            GroupId = groupId; 
        }
    }

    public class PetEntity
    {
        public int CfgId { get; private set; }
        public PartnerCfg PartnerCfg { get; private set; } 
        public int Lv { get; private set; }
        public int LimitMaxLv { get; private set; }
        public int StarLv { get; private set; }
        public int MaxStarLv { get; private set; }
        public bool IsBattle { get; private set; } 
        public float ReviveTime { get; private set; }
        public int UnLockFragNum { get; private set; }  //解锁（升级1星）需要的碎片数量
        public int BuffLv { get; private set; }         //附灵等级
        public int MaxStar{ get; private set; }         //最大星级
        public int NowMaxStar { get; private set; }  
        public Google.Protobuf.Collections.MapField<int,TalentSlotPer> Talent { get; private set; } //天赋信息
        // public PartnerLanguageCfg LanguageCfg => ConfigCenter.PartnerLanguageCfgColl.GetDataById(CfgId);
        public int MaxLv { get; private set; }
        public PetEntity(UpPet upPet)
        {
            RefreshData(upPet);
        }
        public void RefreshData(UpPet petPer)
        {
            CfgId = petPer.Id;
            Lv = petPer.Lv; 
            BuffLv = petPer.BuffLv;
            StarLv = petPer.Star;
            IsBattle = true; 
            Talent = petPer.Talent;
            PartnerCfg = ConfigCenter.PartnerCfgColl.GetDataById(CfgId);
            InitData();
        }
        public PetEntity(PetPer petPer)
        { 
            RefreshData(petPer);
        }

        public PetEntity(PartnerCfg cfg)
        {
            PartnerCfg = cfg;
            CfgId = cfg.Id;
            Lv = 1;
            StarLv = 0;
            BuffLv = 0;
            IsBattle = false;
            InitData();
        }

        //这里构造的是最大的等级，使用的时候需要注意
        public PetEntity(int partnerId)
        {
            PartnerCfg = ConfigCenter.PartnerCfgColl.GetDataById(partnerId);
            CfgId = partnerId;
            StarLv = PartnerCfg.StarMax;
            var buffList = ConfigCenter.PartnerTranscendCfgColl.GetDataBySpriteId(partnerId);
            BuffLv = buffList == null ? 0 : buffList[buffList.Count - 1].Lv;
            InitData();
            StarLv = MaxStar;
            var raiseCfg = ConfigCenter.PartnerStarRaiseCfgColl.GetDataBySpritIdStarNum(partnerId, StarLv);
            Lv = raiseCfg.LevelLimitAdd;
        }

        private void InitData()
        {
            int starId = GetStarId();
            int nextStarId = GetStarId(1);
            var nextStarInfoObj = ConfigCenter.PartnerStarRaiseCfgColl.GetDataById(nextStarId);
            var starInfoObj = ConfigCenter.PartnerStarRaiseCfgColl.GetDataById(starId);
            if(nextStarInfoObj != null)
                UnLockFragNum = nextStarInfoObj.StarRaiseCost1;
            MaxStarLv = PartnerCfg.StarMax;
            if(starInfoObj != null)
            {
                LimitMaxLv = starInfoObj.LevelLimitAdd;
                int addStar = 0;
                //
                if(PartnerCfg.Qlt > 4)
                {
                    for (int i = 1; i <= 999; i++)
                    {
                        int id = GetPossionIdRe(i);
                        PartnerTranscendCfg transcendCfg = ConfigCenter.PartnerTranscendCfgColl.GetDataById(id);
                        if (transcendCfg == null)
                            break;
                        if (transcendCfg.AttributeType == 3)
                            addStar = transcendCfg.StarUp;
                    }
                }
                MaxStar = MaxStarLv + addStar;
            }
            if(BuffLv > 0 && PartnerCfg.Qlt > 4)
            {
                int addStar = 0;
                for(int i=1;i<=BuffLv;i++)
                {
                    int id = GetPossionIdRe(i);
                    PartnerTranscendCfg transcendCfg = ConfigCenter.PartnerTranscendCfgColl.GetDataById(id);
                    if(transcendCfg == null)
                        break;
                    if(transcendCfg.AttributeType == 3)
                        addStar = transcendCfg.StarUp;
                } 
                NowMaxStar = MaxStarLv + addStar;
            }
            if (IsUnlock())
            {
                int star = GetStarId(0, MaxStar);
                PartnerStarRaiseCfg raiseCfg = ConfigCenter.PartnerStarRaiseCfgColl.GetDataById(star);
                MaxLv = raiseCfg.LevelLimitAdd;
            }
        }

        public void RefreshData(PetPer petPer)
        {
            CfgId = petPer.Id;
            Lv = petPer.Lv; 
            BuffLv = petPer.BuffLv;
            StarLv = petPer.StarLv;
            IsBattle = petPer.IsBattle; 
            Talent = petPer.Talent;
            PartnerCfg = ConfigCenter.PartnerCfgColl.GetDataById(CfgId);
            InitData();
        }

        public void SetTalent(Google.Protobuf.Collections.MapField<int,TalentSlotPer> talent)
        {
            this.Talent = talent;
        }

        public void SetBattle(bool isBattle)
        {
            IsBattle = isBattle;
        } 

        public bool IsLimitMaxLv()
        {
            return Lv >= LimitMaxLv;
        }

        public bool IsMaxLv()
        {
            return Lv >= MaxLv;
        }

        public bool IsMaxStar()
        {
            if (StarLv == 0)
                return false;
            return StarLv >= MaxStar;
        }

        public bool IsNowMaxStar()
        {
            return StarLv >= NowMaxStar;
        }

        public bool IsMaxStarLv()
        {
            return StarLv >= MaxStarLv;
        }
        //是否能解锁
        public bool CanUnLock()
        {
            return StarLv <= 0 && GetAllNum() >= UnLockFragNum;
        }
        public bool IsUnlock()
        {
            return StarLv > 0;
        }

        public int GetPossionId(int addLv = 0)
        {
            return CfgId * 100 + BuffLv + addLv;
        }

        public int GetPossionIdRe(int addLv)
        {
            return CfgId * 100 + addLv;
        }

        public int GetStarId(int addLv = 0)
        {
            return CfgId * 100 + StarLv + addLv;
        }

        public int GetStarId(int star,int addLv = 0)
        {
            return CfgId * 100 + star + addLv;
        }

        public long GetAllNum()
        {
            //等于0会去拿一星
            int starId = GetStarId();
            if(StarLv == 0) 
                starId = GetStarId(1);
            var starInfoObj = ConfigCenter.PartnerStarRaiseCfgColl.GetDataById(starId);
            return DataCenter.BagData.GetItemNum(starInfoObj.SpritId);// starInfoObj.StarRaiseCost1;
        }

        public long GetNextSratNum()
        {
            int starId = GetStarId();
            if (StarLv == 0)
                starId = GetStarId(1);
            var starInfoObj = ConfigCenter.PartnerStarRaiseCfgColl.GetDataById(starId);
            return starInfoObj.StarRaiseCost1;
        }

        //
        public bool IsUpStarRed()
        {
            return !(IsMaxStarLv() && !IsMaxStar() && IsNowMaxStar()) && DataCenter.PetData.IsUPStar(this) && !IsMaxStar();
        }
    }

    public class PetBookEntity
    {
        public int CfgId { get; private set; }
        public PartnerBookCfg Cfg { get; private set; }
        public bool IsDraw { get; private set; }

        public PetBookEntity(PartnerBookCfg cfg)
        {
            CfgId = cfg.Id;
            this.Cfg = cfg;
        }

        public void SetIsDraw(bool isDraw)
        {
            IsDraw = isDraw;
        }

        public int GetAllPetNum()
        {
            return Cfg.BookInclude.Count;
        }

        // 当前图鉴组解锁的宠物数量
        public int GetUnLockPetNum()
        {
            int num = 0;
            var petList = Cfg.BookInclude;
            for (int i = 0; i < petList.Count; i++)
            {
                int petCfgId = petList[i];
                var petEntity = DataCenter.PetData.GetPet(petCfgId);
                if (petEntity != null && petEntity.IsUnlock())
                {
                    num++;
                }
            }
            return num;
        }

        public bool IsCanReward()
        {
            if (IsDraw) return false;
            int unLockNum = GetUnLockPetNum();
            int allNum = GetAllPetNum();
            return unLockNum >= allNum;
        }

        public bool IsAllPetUnLock()
        {
            bool isUnLock = true;
            var petList = Cfg.BookInclude;
            for (int i = 0; i < petList.Count; i++)
            {
                int petCfgId = petList[i];
                var petEntity = DataCenter.PetData.GetPet(petCfgId);
                if (petEntity != null && !petEntity.IsUnlock())
                {
                    isUnLock = false;
                    break;
                }
            }
            return isUnLock;
        }

    }

}