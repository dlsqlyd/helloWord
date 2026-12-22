#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System.Collections;
using Slot.Config;
using Qd.Proto;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;

namespace Slot.Game
{
	public class GuildPVPLogUI : GuildPVPLogUIBase
	{
		public override bool FullScreen => false;
		/*private RspGuildWarLog data;*/
		private bool haveLog;
		
		public override void Init()
		{
			base.Init();
			e_closeBtn.AddClickListener(CloseUI);
		}

		public override void Refresh()
		{
			/*data = uiParams[0] as RspGuildWarLog;
			haveLog = data.Log.Count > 0;

            ShowAll();
			base.Refresh();*/
		}

        protected override void OnListScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as GuildPVPLogUILogCell;
			cell.Init();
			cell.SetParentUI(this);
        }

        protected override void OnListScrollRefresh(int idx, BaseCell baseCell)
		{
		/*	GuildPVPLogUILogCell cell = baseCell as GuildPVPLogUILogCell;
			cell.Refresh(data.Log[idx]);*/
		}

		private void ShowAll()
		{	
		/*	ShowAllTitleTxt();
			ShowRoleInfo();
			e_listScroll.RefillCells(data.Log.Count);
			StartCoroutine(DelayFrameResetListScroll());*/
		}
		
		
		//显示所有标题文本
		private void ShowAllTitleTxt()
		{
			// e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText9);
			// e_guildTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS98);
			// e_streakTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText30);
			// e_recordTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText31);
			// e_timeTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText32);
   //          e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText38);
   //          e_logTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText33);
   //          e_noLogTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS101);
   //          e_nameTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText29);
        }
		
		//显示角色信息
		private void ShowRoleInfo()
		{
			/*e_guildTxt.text = null;
			e_streakTxt.text = null;
			e_recordTxt.text = null;
			e_timeTxt.text = null;

            e_lvTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips7);
            bool hasRole = data.RoleInfo != null;
            e_headCimg.gameObject.SetActive(hasRole);
			e_noneHeadGo.SetActive(!hasRole);
            e_noLogTxt.gameObject.SetActive(!haveLog);
			if (!hasRole)
			{
				return;
			}

			e_guildTxt.text = data.RoleInfo.RoleDigest.GuildName;
			e_streakTxt.text = data.RoleInfo.RoleDigest.Name;
			e_recordTxt.text = data.RoleInfo.Score.ToString();
            e_lvTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, data.RoleInfo.RoleDigest.LeaderLv);

            var headCfg = ConfigCenter.HeadIconCfgColl.GetDataById(data.RoleInfo.RoleDigest.Avatar);
            SetCircleImageSprite(e_headCimg, GameConst.IconItemPath, headCfg.HeadIcon);
			var headBtn = e_headCimg.GetComponent<UIClickEvent>();
			headBtn.RemoveClickListener();
			headBtn.AddClickListener(()=>
			{
				GameUtils.OpenPlayerInfo(data.RoleInfo.RoleDigest.RoleId);
			});*/
		}
		
		IEnumerator DelayFrameResetListScroll()
		{
			yield return new WaitForEndOfFrame();
			e_listScroll.GetComponent<ScrollRect>().content.anchoredPosition = Vector2.up;
		}
	}
}

#endif  // [disabled]
