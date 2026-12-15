using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto;
using System.Collections.Generic;
using Slot.Config;
using System;
using Slot.Data;

namespace Slot.Game
{
	public class BattleRelationUICell : BattleRelationUICellBase
	{
		private List<SkillEntity> skillList;
		private int curIndex;
		private SkillEntity curSkillInfo;
		public SkillMainUISkill2Obj Skill2Obj;

		public override void Init()
		{
			base.Init();
			Skill2Obj.Init();
			Skill2Obj.SetBaseUI(baseUI);
		}


		public override void Refresh()
		{
		}
		
		public void RefreshContent(int index, SkillEntity skillInfo, List<SkillEntity> list)
		{
			curIndex = index;
			curSkillInfo = skillInfo;
			skillList = list;
			Skill2Obj.RefreshContent(curSkillInfo.skillGrowCfg, true, true, (int id) =>
			{
				BattleUIController.Instance.OpenBattleSkillInfoUI(curSkillInfo, skillList, curIndex, null, true);
			});
		}
	}
}
