using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto;
using Slot.Data;
using Slot.Config;

namespace Slot.Game
{
	public class ArenaRightRoleInfoObj : ArenaRightRoleInfoObjBase
	{
        public CommonHeadRObj HeadObj;
        public override void Init()
        {
            base.Init();
            HeadObj.SetBaseUI(baseUI);
            HeadObj.Init();
        }

        public void Refresh(PlayerInfoEntity playerInfoEntity)
        {
            e_levelTxt.text = playerInfoEntity.campDigestDetail.Leader.LeaderLv.ToString();
            e_powerTxt.text = GameUtils.Num2Str( playerInfoEntity.campDigestDetail.SoloForm?.Power ?? 0);
            HeadObj.Refresh(1, playerInfoEntity.roleId, true);

            if (playerInfoEntity.IsRobot)
            {
                e_playerNameTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaRobotName);
            }
            else
            {
                e_playerNameTxt.text = playerInfoEntity.roleInfo.Name;
            }

        }
    }
}
