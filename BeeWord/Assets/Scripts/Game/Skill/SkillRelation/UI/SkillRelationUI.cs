using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using System.Collections.Generic;

namespace Slot.Game
{
	public class SkillRelationUI : SkillRelationUIBase
	{
		private SkillFactionType curFactionType = SkillFactionType.Greed;
		public List<GameObject> selectObjs;

		public override void Refresh()
		{
			RefreshLan();
			RefreshContent();
			SetImageSprite(e_type1Btn.GetComponent<Image>(), GameConst.ImageSkillPath, "skill_type_1");
			SetImageSprite(e_type2Btn.GetComponent<Image>(), GameConst.ImageSkillPath, "skill_type_2");
			SetImageSprite(e_type3Btn.GetComponent<Image>(), GameConst.ImageSkillPath, "skill_type_3");
			SetImageSprite(e_type4Btn.GetComponent<Image>(), GameConst.ImageSkillPath, "skill_type_4");
			SetImageSprite(e_type5Btn.GetComponent<Image>(), GameConst.ImageSkillPath, "skill_type_5");
		}

		private void RefreshLan()
		{
			e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText2);
			e_tipTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText6);
		}

		private void RefreshContent()
		{
			for (int i = 0; i < selectObjs.Count; i++)
			{
				selectObjs[i].SetActive((int)curFactionType - 1 == i);
			}
			SetImageSprite(e_typeIconImg, GameConst.ImageSkillPath,  string.Format("skill_type_{0}", (int)curFactionType));
			SkillBookEntity entity = DataCenter.SkillData.GetBookEntity((int)curFactionType);
			SkillCfg cfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(entity.skillContractCfg.Skill[0], entity.GetBookLv());
			SkillLanguageCfg skillLanguageCfg1 = ConfigCenter.SkillLanguageCfgColl.GetDataById(cfg.Id);
			cfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(entity.skillContractCfg.Skill[1], entity.GetBookLv());
			SkillLanguageCfg skillLanguageCfg2 = ConfigCenter.SkillLanguageCfgColl.GetDataById(cfg.Id);
			cfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(entity.skillContractCfg.Skill[2], entity.GetBookLv());
			SkillLanguageCfg skillLanguageCfg3 = ConfigCenter.SkillLanguageCfgColl.GetDataById(cfg.Id);
			e_typeNameTxt.text = GameUtils.GetSkillFactionName(curFactionType);
			e_content1Txt.text = skillLanguageCfg1.SkillDescription;
			e_content2Txt.text = skillLanguageCfg2.SkillDescription;
			e_content1Txt1.text = skillLanguageCfg3.SkillDescription;
			var pos = e_arrowRtf.localPosition;
			float posx = -184 + ((int)curFactionType - 1) * 92;
			e_arrowRtf.localPosition = new Vector3(posx, pos.y, pos.z);
		}

		protected override void OnType1Btn()
		{
			curFactionType = SkillFactionType.Greed;
			RefreshContent();
		}
		protected override void OnType2Btn()
		{
			curFactionType = SkillFactionType.Rage;
			RefreshContent();
		}
		protected override void OnType3Btn()
		{
			curFactionType = SkillFactionType.Arrogance;
			RefreshContent();
		}
		protected override void OnType4Btn()
		{
			curFactionType = SkillFactionType.Jealousy;
			RefreshContent();
		}
		protected override void OnType5Btn()
		{
			curFactionType = SkillFactionType.BingeEating;
			RefreshContent();
		}

		protected override void OnCloseBtn()
		{
			CloseUI();
		}

	}
}
