using Slot.Config;
using Qd.Proto;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
    public class ActivityshadowRecordUIRecordTotalCell : ActivityshadowRecordUIRecordTotalCellBase
    {
        private PVPBattleLog log;
        private Qd.Proto.RoleDigest winRole;
        private Qd.Proto.RoleDigest failRole;

        protected override void OnLeftHeadBtn()
        {

            RoleInfoController.Instance.OpenPlayerInfoUI(winRole.RoleId);
        }

        protected override void OnRightHeadBtn()
        {
            RoleInfoController.Instance.OpenPlayerInfoUI(failRole.RoleId);
        }

        public void Refresh(PVPBattleLog log)
        {
            this.log = log;
            // e_victoryTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaText5);
            // e_defeatTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaText6);
            // e_descTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips58);
            winRole = log.IsWin ? log.AtkDigest : log.DefDigest;
            failRole = log.IsWin ? log.DefDigest : log.AtkDigest;
            RefreshLeft();
            RefreshRight();
        }

        private void RefreshLeft()
        {
            GameUtils.SetPlayerInfo(baseUI, winRole, circleImageLeft, e_leftNameTxt, e_leftLvTxt);
        }

        private void RefreshRight()
        {
            GameUtils.SetPlayerInfo(baseUI, failRole, circleImageRight, e_rightNameTxt, e_rightLvTxt);
        }
    }
}