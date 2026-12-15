using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
    public class ActivityshadowAssistUIAssistCell : ActivityshadowAssistUIAssistCellBase
    {
        private int roleId;
        public CircleImage circleHeadIcon;

        protected override void OnHeadBtn()
        {
            GameUtils.OpenPlayerSimpleInfo(roleId);
        }

        public void Refresh(AssistEntity assistEntity)
        {
            roleId = assistEntity.RoleId;
            GameUtils.SetPlayerInfo(baseUI, assistEntity.RoleInfo, circleHeadIcon, e_nameTxt, e_levelTxt);
            GameUtils.SetTitle(baseUI, assistEntity.Title, e_titleTxt);
            // e_dmgTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildBossText4);
            e_dmgValueTxt.text = assistEntity.Dmg.ToString();
        }
    }
}