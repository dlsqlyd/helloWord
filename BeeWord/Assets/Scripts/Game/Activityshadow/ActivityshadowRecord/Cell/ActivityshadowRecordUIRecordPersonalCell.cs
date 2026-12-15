using Slot.Config;
using Slot.Data;
using Qd.Proto;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
    public class ActivityshadowRecordUIRecordPersonalCell : ActivityshadowRecordUIRecordPersonalCellBase
    {
        public GameObject atkIconMark;
        public GameObject defIconMark;

        public CircleImage circleHeadIcon;
        private int otherRoleId;

        public override void Init()
        {
            base.Init();
        }

        public void Refresh(PVPBattleLog log)
        {
            // e_victoryTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaText5);
            // e_defeatTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaText6);

            var atkDigest = log.AtkDigest;
            var defDigest = log.DefDigest;

            bool bSelfIsAtk = atkDigest.RoleId == DataCenter.RoleData.CurRole.Id; // 自己是否为进攻方
            bool bSelfWin = bSelfIsAtk ? log.IsWin : !log.IsWin;
            var otherRoleDigest = bSelfIsAtk ? defDigest : atkDigest;
            otherRoleId = otherRoleDigest.RoleId;

            atkIconMark.SetActive(bSelfIsAtk);
            defIconMark.SetActive(!bSelfIsAtk);

            e_victoryGo.SetActive(bSelfWin);
            e_defeatGo.SetActive(!bSelfWin);

            // if (bSelfWin)
            // {
            //     e_descTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips23, otherRoleDigest.Name);
            // }
            // else
            // {
            //     e_descTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips22, otherRoleDigest.Name);
            // }

            RefreshPlayerInfo(otherRoleDigest);
        }

        protected override void OnHeadBtn()
        {
            GameUtils.OpenPlayerSimpleInfo(otherRoleId);
        }

        private void RefreshPlayerInfo(Qd.Proto.RoleDigest otherRoleDigest)
        {
            var avatarCfg = ConfigCenter.HeadIconCfgColl.GetDataById(otherRoleDigest.Avatar);
            if (avatarCfg == null) avatarCfg = ConfigCenter.HeadIconCfgColl.GetDataById(1);

            baseUI.SetCircleImageSprite(circleHeadIcon, GameConst.IconItemPath, avatarCfg.HeadIcon);
            e_lvTxt.text = otherRoleDigest.LeaderLv.ToString();
        }
    }
}