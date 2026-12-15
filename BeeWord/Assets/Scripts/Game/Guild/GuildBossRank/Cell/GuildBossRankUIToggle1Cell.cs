using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GuildBossRankUIToggle1Cell : GuildBossRankUIToggle1CellBase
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
			Obj.Refresh(GuildBossRankUI.TabType.Reward, index);
		}
	}
}
