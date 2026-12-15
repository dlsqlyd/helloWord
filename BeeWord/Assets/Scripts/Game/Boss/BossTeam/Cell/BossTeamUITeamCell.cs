using Qd.Proto;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class BossTeamUITeamCell : BossTeamUITeamCellBase
	{
		public GameObject[] teamMates;
		public AvatarObj[] heads;
		public TextMeshProUGUI[] lvTxtL;
		private int cost;
		private bool isAssist;
		// private WorldBossTeamInfo teamInfo;
		// public void Refresh(WorldBossTeamInfo _teamInfo, bool _isAssist, int _cost)
		// {
		// 	teamInfo = _teamInfo;
		// 	isAssist = _isAssist;
		// 	cost = _cost;
		// 	for (int i = 0; i < teamMates.Length; i++)
		// 	{
		// 		bool hasTeamMate = i < teamInfo.RoleIds.Count;
		// 		teamMates[i].transform.GetChild(0).gameObject.SetActive(hasTeamMate);
		// 		if (hasTeamMate)
		// 		{
		// 			var info = teamInfo.RoleInfo[i];
		// 			heads[i].SetBaseUI(baseUI);
        //             heads[i].avatarBtn.AddClickListener((System.Action)(() =>
		// 			{
        //                 RoleInfoController.Instance.OpenPlayerInfoUI(info.RoleId);
		// 			}));
		// 			heads[i].Refresh(info.Avatar);
		// 			lvTxtL[i].text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13),
		// 				info.LeaderLv);
		// 		}
		// 	}

		// 	e_btnTxt.text = isAssist ? ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRuinBoss10)
		// 		: ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRuinBoss9);
		// 	e_cellItemGo.SetActive(!isAssist);
		// 	var itemCfg = ConfigCenter.ItemCfgColl.GetDataById(ItemConst.BossChallengeItem);
		// 	baseUI.SetImageSprite(e_itemImg, GameConst.IconItemPath, itemCfg.Icon);
		// 	e_itemTxt.text = GameUtils.FormatItemConsumeWithoutCur2(ItemConst.BossChallengeItem, cost);
		// }

		protected override void OnJoinBtn()
		{
			
		}
	}
}
