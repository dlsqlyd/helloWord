using System.Collections.Generic;
using System.Linq;
using Slot.Config;
using Slot.Game;
namespace Slot.Data
{
    public class SkillBookEntity
    {
        public int BookId {get; private set;}   //
        private int BookLv ;       //现在使用的Lv （没有激活是0， 激活就是1）
        public SkillContractCfg skillContractCfg {get;private set;}
        private Dictionary<int,GlyphsEntity> GlyphsEntitys{get;set;}   //图腾 图特技能group + 图腾
     
        public SkillBookEntity(int id, int lv)
        {
            this.BookId = id;
            this.BookLv = lv;
            skillContractCfg = ConfigCenter.SkillContractCfgColl.GetDataById(id);
        }

        public void SetBookLv(int lv)
        {
            BookLv = lv;
        }
        
        public int GetBookLv()
        {
	        if (BookLv <= 0)
		        return 1;
	        return BookLv;
        }

        public int GetRealBokkLevel()
        {
            return BookLv;
        }

        public bool IsUnLock()
        {
	        return BookLv > 0;
        }
        
        public bool IsMaxLv()
        {
            return BookLv >= skillContractCfg.Schedule.Count;
        }

        public string GetBookName()
        {
            if (BookId == (int)SkillFactionType.Greed)
				return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText7);
			else if (BookId == (int)SkillFactionType.Rage)
				return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText8);
			else if (BookId == (int)SkillFactionType.Arrogance)
				return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText9);
			else if (BookId == (int)SkillFactionType.Jealousy)
				return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText10);
			else if (BookId == (int)SkillFactionType.BingeEating)
				return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText11);
            return "";
        }


        public string GetBookNameColor()
        {
            if (BookId == (int)SkillFactionType.Greed)
				return "#f7e7b7";
			else if (BookId == (int)SkillFactionType.Rage)
				return "#f8b499";
			else if (BookId == (int)SkillFactionType.Arrogance)
				return "#edaef6";
			else if (BookId == (int)SkillFactionType.Jealousy)
				return "#b8edd1";
			else if (BookId == (int)SkillFactionType.BingeEating)
				return "#cb9e7a";
            return "#f7e7b7";
        }


    }
}