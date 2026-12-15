using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto;
using System;

namespace Slot.Game
{
    public class TowerRankUICell : TowerRankUICellBase
    {
        public WorldBossRankListRewardObj RankObj;

        public override void Init()
        {
            base.Init();
            RankObj.SetBaseUI(baseUI);
            RankObj.Init();
        }

        public void Refresh(NormalRankInfo rankData)
        {
            RankObj.RefreshTowerRank(rankData);
        }
    }
}
