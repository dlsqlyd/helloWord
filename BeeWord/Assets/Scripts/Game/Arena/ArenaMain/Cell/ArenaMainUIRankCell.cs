using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto;

namespace Slot.Game
{
	public class ArenaMainUIRankCell : ArenaMainUIRankCellBase
	{
        public CommonRankObj RankObj;
        public override void Init()
        {
            base.Init();
            RankObj.SetBaseUI(baseUI);
            RankObj.Init();
        }

        public void Refresh(NormalRankInfo rankInfo)
        {
            RankObj.Refresh(rankInfo);
        }
    }
}
