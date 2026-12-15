using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class TeamBattleDetailUITeamCell : TeamBattleDetailUITeamCellBase
	{
		public AvatarObj headObj;

		public override void Refresh()
		{
			
		}

		void SetProgress(long allDmg, long allDef, long allHeal)
		{
			allDmg = allDmg == 0 ? 1 : allDmg;
			allDef = allDef == 0 ? 1 : allDef;
			allHeal = allHeal == 0 ? 1 : allHeal;
		
		}
	}
}
