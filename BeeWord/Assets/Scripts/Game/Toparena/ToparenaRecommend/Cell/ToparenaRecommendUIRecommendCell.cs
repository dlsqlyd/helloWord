using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
	public class ToparenaRecommendUIRecommendCell : ToparenaRecommendUIRecommendCellBase
	{
        private int roleId;
        private bool isRobot;
        public override void Init()
        {
            base.Init();
            var btn = e_headCimg.GetComponent<UIClickEvent>();
            btn.AddClickListener(OnClickHead);
        }

        public void Refresh(RecommendRankPer data)
        {
            var roleDigest = data.RoleDigest;
            // e_challengeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText3);
// 
            roleId = roleDigest.RoleId;
            isRobot = data.IsRobot;
            e_nameTxt.text = roleDigest.Name;
            e_levelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, roleDigest.LeaderLv);
            e_serverTxt.text = $"S{roleDigest.Sid}";
            e_scoreTxt.text = GameUtils.Num2Str(data.Score);
            e_powerTxt.text = GameUtils.Num2Str(roleDigest.Power);

            HeadIconCfg cfg = ConfigCenter.HeadIconCfgColl.GetDataById(roleDigest.Avatar);
            baseUI.SetCircleImageSprite(e_headCimg, GameConst.IconItemPath, cfg?.HeadIcon);
        }

        private void OnClickHead() 
        {
            // 查看玩家信息
            ToparenaController.Instance.SendDefRoleCampTopArena(roleId);
        }

        protected override void OnChallengeBtn()
        {
            if (DataCenter.ToparenaData.CurState == TopArenaState.TastrialsWait)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTopAreanText10)); // 结算中无法进行挑战
                return;
            }

            int remainTime = DataCenter.ToparenaData.GetRemainFreeTime();
            if (remainTime == 0)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.TopArena_Tips_12));
                return;
            }

            ToparenaController.Instance.SendFightOneTopArena(roleId);
        }

    }
}
