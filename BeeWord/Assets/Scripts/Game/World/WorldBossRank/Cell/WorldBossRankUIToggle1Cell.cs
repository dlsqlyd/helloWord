using Qd.Proto;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class WorldBossRankUIToggle1Cell : WorldBossRankUIToggle1CellBase
	{
		public WorldBossRankListRewardObj obj;
		public override void Init()
		{
			base.Init();
			obj.SetBaseUI(baseUI);
			obj.Init();
		}

		public void Refresh(int index, NormalRankInfo rankInfo=null)
		{
			obj.Refresh(1, index,rankInfo);
		}
	}
}
