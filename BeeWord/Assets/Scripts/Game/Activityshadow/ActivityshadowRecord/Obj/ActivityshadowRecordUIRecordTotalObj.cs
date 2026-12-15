using System.Collections.Generic;
using Slot.Config;
using Qd.Proto;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
    public class ActivityshadowRecordUIRecordTotalObj : ActivityshadowRecordUIRecordTotalObjBase
    {
        private List<PVPBattleLog> battleLogs;

        public void RefreshContent(List<PVPBattleLog> battleLogs)
        {
            this.battleLogs = battleLogs;
            // e_noRecordTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS101);
            int logCount = battleLogs.Count;
            e_noRecordeGo.SetActive(logCount == 0);
            e_recordTotalScroll.gameObject.SetActive(logCount > 0);
            if (logCount > 0) e_recordTotalScroll.RefillCells(battleLogs.Count);
        }

        protected override void OnRecordTotalScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as ActivityshadowRecordUIRecordTotalCell;
            cell.Init();
            cell.SetParentUI(baseUI);
        }

        protected override void OnRecordTotalScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as ActivityshadowRecordUIRecordTotalCell;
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