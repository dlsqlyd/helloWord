using System.Collections.Generic;
using Slot.Config;
using Qd.Proto;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
    public class ActivityshadowRecordUIRecordPersonalObj : ActivityshadowRecordUIRecordPersonalObjBase
    {
        private List<PVPBattleLog> battleLogs;

        public void RefreshContent(List<PVPBattleLog> battleLogs)
        {
            this.battleLogs = battleLogs;
            // e_noRecordTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS101);
            int logCount = battleLogs.Count;
            e_noRecordeGo.SetActive(logCount == 0);
            e_recordPersonalScroll.gameObject.SetActive(logCount > 0);
            if (logCount > 0) e_recordPersonalScroll.RefillCells(battleLogs.Count);
        }

        protected override void OnRecordPersonalScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as ActivityshadowRecordUIRecordPersonalCell;
            cell.Init();
            cell.SetParentUI(baseUI);
        }

        protected override void OnRecordPersonalScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as ActivityshadowRecordUIRecordPersonalCell;
            if (idx >= battleLogs.Count)
            {
                cell.gameObject.SetActive(false);
                return;
            }

            cell.gameObject.SetActive(true);
            cell.Refresh(battleLogs[idx]);
        }
    }
}