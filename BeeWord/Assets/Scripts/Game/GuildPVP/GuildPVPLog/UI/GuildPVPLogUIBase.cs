#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GuildPVPLogUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/e_title_txt
		public TextMeshProUGUI e_kingTxt; //root/e_king_txt
		public GameObject e_infoGo; //root/topbg/e_info_go
		public TextMeshProUGUI e_nameTxt; //root/topbg/e_info_go/e_name_txt
		public TextMeshProUGUI e_guildTitleTxt; //root/topbg/e_info_go/guild/bg/e_guild_title_txt
		public TextMeshProUGUI e_guildTxt; //root/topbg/e_info_go/guild/bg/e_guild_txt
		public TextMeshProUGUI e_streakTitleTxt; //root/topbg/e_info_go/streak/bg/e_streak_title_txt
		public TextMeshProUGUI e_streakTxt; //root/topbg/e_info_go/streak/bg/e_streak_txt
		public TextMeshProUGUI e_recordTitleTxt; //root/topbg/e_info_go/record/bg/e_record_title_txt
		public TextMeshProUGUI e_recordTxt; //root/topbg/e_info_go/record/bg/e_record_txt
		public TextMeshProUGUI e_timeTitleTxt; //root/topbg/e_info_go/time/e_time_title_txt
		public TextMeshProUGUI e_timeTxt; //root/topbg/e_info_go/time/e_time_txt
		public CircleImage e_headCimg; //root/topbg/e_info_go/head/e_head_cimg
		public GameObject e_noneHeadGo; //root/topbg/e_info_go/head/e_none_head_go
		public TextMeshProUGUI e_lvTxt; //root/topbg/e_info_go/head/e_lv_txt
		public TextMeshProUGUI e_noInfoTxt; //root/topbg/e_no_info_txt
		public TextMeshProUGUI e_logTitleTxt; //root/messageTitle/e_log_title_txt
		public TextMeshProUGUI e_noLogTxt; //root/e_no_log_txt
		public REScrollRectBase e_listScroll; //root/e_list_scroll
		public BaseCell e_logCell; //root/e_list_scroll/Viewport/Content/e_log_cell
		public TextMeshProUGUI e_tipsTxt; //root/e_tips_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_listScroll.SetOnInstantiateCellAction(OnListScrollInit);
			e_listScroll.SetRefreshAction(OnListScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnListScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnListScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class GuildPVPLogUILogCellBase : BaseCell
	{
		public TextMeshProUGUI e_timeTxt; //root/guildPVP_log_ui/e_list_scroll/Viewport/Content/e_log_cell/e_time_txt
		public TextMeshProUGUI e_desTxt; //root/guildPVP_log_ui/e_list_scroll/Viewport/Content/e_log_cell/e_des_txt
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}

#endif  // [disabled]
