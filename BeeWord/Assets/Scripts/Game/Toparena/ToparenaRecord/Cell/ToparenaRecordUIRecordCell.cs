using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto;
using Slot.Data;
using Slot.Config;
using System;

namespace Slot.Game
{
	public class ToparenaRecordUIRecordCell : ToparenaRecordUIRecordCellBase
	{

		public UIClickEvent btn;
		public Image bgImg;
		private BtLogSingleArena info;
		private PlayerBtLog otherPlayerBtLog;
		private int otherRoleId;
		private bool isRobot;

		public void InitClickListener()
		{
			btn.AddClickListener(OnClickHead);
		}

		private void OnClickHead()
		{
            ToparenaController.Instance.SendTopArenaOtherDigest(otherRoleId, false);
        }

		public void RefreshData(BtLogSingleArena log)
		{
			this.info = log;
			var isAtk = false;
			var isWin = false;
			otherPlayerBtLog = null;

			if (info.AtkRoleId == DataCenter.RoleData.CurRole.Id)
			{
				isAtk = true;
				isWin = info.IsWin;
				otherPlayerBtLog = info.DefPlayerInfo;
				otherRoleId = info.DefRoleId;
				isRobot = info.DefIsBot;
			}
			else
			{
				isAtk = false;
				isWin = !info.IsWin;
				otherPlayerBtLog = info.AtkPlayerInfo;
				otherRoleId = info.AtkRoleId;
				isRobot = false;
			}

			if (isWin)
			{
				e_addScoreTxt.color = new Color(0.89f, 0.88f, 0.27f);
				baseUI.SetImageSprite(bgImg, GameConst.ImageArenaPath, "arena_plate5");

			}
			else
			{
				e_addScoreTxt.color = new Color(0.67f, 0.33f, 0.88f);
				baseUI.SetImageSprite(bgImg, GameConst.ImageArenaPath, "arena_plate4");
			}

			if (isAtk)
			{
				e_atkGo.SetActive(true);
				e_defGo.SetActive(false);
				e_addScoreTxt.text = (info.AtkScoreCa >= 0 ? "+" : "") + info.AtkScoreCa.ToString();
				// e_atkTipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaText34);
			}
			else
			{
				e_atkGo.SetActive(false);
				e_defGo.SetActive(true);
				e_addScoreTxt.text = (info.DefScoreCa >= 0 ? "+" : "") + info.DefScoreCa.ToString();
				// e_atkTipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaText35);
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(e_atkGo.transform.parent.GetComponent<RectTransform>());
			RefreshPlayerInfo();
			ShowTime();
		}



		private void RefreshPlayerInfo()
		{
			//baseUI.SetCircleImageSprite(e_headCimg, GameConst.IconItemPath, ConfigCenter.HeadIconCfgColl.GetDataById(otherPlayerBtLog.Avatar).HeadIcon);
			//e_nameTxt.text = otherPlayerBtLog.Name;
			//e_levelTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13), otherPlayerBtLog.LeaderLv);
			//e_scoreTxt.text = otherPlayerBtLog.Score.ToString();
			//e_powerTxt.text = GameUtils.Num2Str(otherPlayerBtLog.Power);
			//e_serverTxt.text = $"S{otherPlayerBtLog.Sid}";
        }

        private void ShowTime()
        {
            var ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
            long seconds = Convert.ToInt64(ts.TotalSeconds) - info.LogAt;
            e_timeTxt.text = GameUtils.FormatTimeNow(seconds);
        }
		
	}
}
