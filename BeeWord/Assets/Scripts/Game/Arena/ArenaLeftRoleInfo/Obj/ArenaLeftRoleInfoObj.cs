using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto;
using Slot.Data;

namespace Slot.Game
{
	public class ArenaLeftRoleInfoObj : ArenaLeftRoleInfoObjBase
	{
        public CommonHeadRObj HeadObj;
        public override void Init()
        {
            base.Init();
            HeadObj.SetBaseUI(baseUI);
            HeadObj.Init();
        }

        // 默认刷新自己的信息
        public override void Refresh()
        {
            e_playerNameTxt.text = DataCenter.RoleData.CurRole.Name;
            e_levelTxt.text = DataCenter.RoleData.RoleLv.ToString();
            e_powerTxt.text = GameUtils.Num2Str(DataCenter.RoleData.Power);
            HeadObj.Refresh(1, DataCenter.RoleData.CurRole.Id, false);
        }

        public void Refresh(CampDigestDetail campDetail)
        {
            //e_playerNameTxt.text =
            e_levelTxt.text = campDetail.Leader.LeaderLv.ToString();
            e_powerTxt.text = GameUtils.Num2Str(campDetail.Power);
            HeadObj.Refresh(1, campDetail.RoleId, true);
        }
    }
}
