#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using Slot.Config;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using System.Collections.Generic;
using SP.Base;


namespace Slot.Game
{
	public class GuildPVPFightMainUI : GuildPVPFightMainUIBase
	{
		public override bool NeedRelease => false; 
		public List<GuildPVPFightMainUIEnemyObj> enemyObjs;
		private int autoSid;
		public override void Init()
		{
			base.Init();
			//e_closeBtn.AddClickListener(() =>
			//{
			//	// string content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightTips4);
			//	// CommonTipParamData param = new CommonTipParamData(content, CommonTipsType.NormalTip, 0, 0);
			//	// TipsController.Instance.OpenCommonTipsUI(GetComponent<RectTransform>(), param, null, () =>
			//	// {
			//		CloseUI(true);
			//		if (!DataCenter.GuildData.HaveGuild)
			//		{
			//			ManagerCenter.UiMgr.CloseUI(GuildController.Instance.GuildJoinUI);
   //         			ManagerCenter.UiMgr.CloseUI(GuildController.Instance.GuildCreateUI);
			//			ManagerCenter.UiMgr.CloseUI(GuildController.Instance.GuildMainUI);
			//			GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS99));
			//		}
			//		else
			//			GuildController.Instance.OpenMainUI(GuildMainTabType.PVP);
			//	// });
			//});
		}
		
		public override void Refresh()
		{
			if (autoSid > 0)
			{
                RETime.Instance.UnSchedule(autoSid);
				autoSid = 0;
			}
			autoSid = RETime.Instance.CreateSchedule(() =>
			{
				RefreshTime();
			}, 1f, true);

			foreach(var obj in enemyObjs)
			{
				obj.gameObject.SetActive(false);
			}

			List<GuildRoleEntity> list = DataCenter.GuildPVPData.GetFightPlayers();
			if (list.Count == 1)
			{
				enemyObjs[1].Refresh(list[0], this);
				enemyObjs[1].gameObject.SetActive(true);
			}
			else if (list.Count == 2)
			{
				enemyObjs[0].Refresh(list[0], this);
				enemyObjs[0].gameObject.SetActive(true);
				enemyObjs[2].Refresh(list[1], this);
				enemyObjs[2].gameObject.SetActive(true);
			}
			else
			{
				for (int i = 0; i < list.Count; i++)
				{
					var obj = enemyObjs[i];
					obj.gameObject.SetActive(true);
					obj.Refresh(list[i], this);
				}
			}
			ShowAllTitleTxt();
			e_selectFlagImg.gameObject.SetActive(GuildPVPController.Instance.IsHaveSelect());

			// e_tipPanelBtn.gameObject.SetActive(false); // 屏蔽跳过按钮
		}

		private void RefreshTime()
        {
            e_timeTxt.text = GameUtils.FormatTime(DataCenter.GuildPVPData.GwSeasonCd);
        }

		//显示所有标题文本
		private void ShowAllTitleTxt()
		{
			var GuildEntity = DataCenter.GuildPVPData.DefGuildEntity;
			// e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText18);
			// e_enemyNameTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS8);
			// e_enemyNameTxt.text = GuildEntity.Name;
			// e_enemyGuildIdTxt.text = GuildEntity.Id.ToString();
			// e_enemyLvTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, GuildEntity.Level);
			// e_enemyDefeatTxt.text =  $"{DataCenter.GuildPVPData.GwMatchRoles.Count}/{GuildEntity.Members.Count}";
			// e_enemyServerTxt.text = string.Format("S{0}", GuildEntity.ServerId);
			// e_enemyScoreTxt.text = DataCenter.GuildPVPData.SelfScore.ToString();
   //
			// e_enemyLvTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS9);
			// e_enemyScoreTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText17);
			// e_enemyGuildIdTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS20);
			// e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText20);
			// e_timeTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS135);
			// e_selectTipTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText51);
			// e_enemyPlayerTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText36);
   //          e_enemyDefeatTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText19);
			// e_enemyServerTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText16);
        }

		public override void OnClose()
        {
            base.OnClose();
            if (autoSid > 0)
            {
                RETime.Instance.UnSchedule(autoSid);
                autoSid = 0;
            }
        }

		protected override void OnTipsBtn()
		{
            
        }

		protected override void OnTipPanelBtn()
		{
			bool isSelect = GuildPVPController.Instance.IsHaveSelect();
			if (!isSelect && DataCenter.GuildPVPData.SelfScore < GuildPVPController.Instance.SKIP_SCORE_LIMIT)
			{
				// GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightTips7));
				return;
			}
			DataUtils.SetLocalPrivateIntData("GUILD_PVP_SKIP_FIGHT", isSelect ? 0 : 1);
			e_selectFlagImg.gameObject.SetActive(GuildPVPController.Instance.IsHaveSelect());
		}
	}
}

#endif  // [disabled]
