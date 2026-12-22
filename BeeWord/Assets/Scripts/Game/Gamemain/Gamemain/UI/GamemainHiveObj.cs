//自动生成Base脚本

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	//大六边形
	public class GamemainHiveObj : UIObject
	{
        public Hive data;
        internal Image CenterLetter { get; set; }
        private HiveGridGraphic grid;
        public Hive HiveData
        {
            get => data;
            set
            {
                if (data != null) data.CoveredChanged -= ApplyCovered;
                data = value;
                if (data != null && isActiveAndEnabled) data.CoveredChanged += ApplyCovered;
                ApplyCovered(data?.state == HiveState.Covered);
            }
        }

        private void OnEnable()
        {
            if (data == null) return;
            data.CoveredChanged -= ApplyCovered;
            data.CoveredChanged += ApplyCovered;
            Refresh();
        }

        private void OnDisable()
        {
            if (data != null) data.CoveredChanged -= ApplyCovered;
        }

        public override void Refresh()
        {
            if (data != null) ApplyCovered(data.state == HiveState.Covered);
        }

        private void ApplyCovered(bool covered)
        {
            if (!grid) grid = GetComponentInChildren<HiveGridGraphic>(true);
            if (grid) grid.SetCovered(covered);
            if (CenterLetter) CenterLetter.enabled = !covered;
        }
    }
}
