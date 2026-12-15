using Qd.Proto;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class WorldBossRankUIToggle2Cell : WorldBossRankUIToggle2CellBase
	{
		public WorldBossRankListRewardObj obj;
		public override void Init()
		{
			base.Init();
			obj.SetBaseUI(baseUI);
			obj.Init();
		}

		public void Refresh(int index, NormalRankInfo rankInfo)
		{
			obj.Refresh(2, index, rankInfo);
		}
	}
}
