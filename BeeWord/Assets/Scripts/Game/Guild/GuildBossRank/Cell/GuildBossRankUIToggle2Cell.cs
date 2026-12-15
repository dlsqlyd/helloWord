using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GuildBossRankUIToggle2Cell : GuildBossRankUIToggle2CellBase
	{
		public GuildBossRankObj Obj;
		public override void Init()
		{
			base.Init();
			Obj.SetBaseUI(baseUI);
			Obj.Init();
		}

		public void Refresh(int index)
		{
			Obj.Refresh(GuildBossRankUI.TabType.GuildRank, index);
		}
	}
}
