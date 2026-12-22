#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GuildPVPRewardUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public UIState e_selectState; //root/e_select_state
		public UIClickEvent e_guildBtn; //root/e_select_state/e_guild_btn
		public UIClickEvent e_singleBtn; //root/e_select_state/e_single_btn
		public TextMeshProUGUI e_titleTxt; //root/e_title_txt
		public TextMeshProUGUI e_tipTxt; //root/e_tip_txt
		public REScrollRectBase e_guildScroll; //root/guild_panel/e_guild_scroll
		public TextMeshProUGUI e_guildLineTxt; //root/guild_panel/e_guild_line_txt
		public TextMeshProUGUI e_noRankTxt; //root/guild_panel/self_cell/e_no_rank_txt
		public Image e_rankNumImg; //root/guild_panel/self_cell/e_rank_num_img
		public Image e_rankNumBgImg; //root/guild_panel/self_cell/e_rank_num_bg_img
		public TextMeshProUGUI e_rankNumTxt; //root/guild_panel/self_cell/e_rank_num_bg_img/e_rank_num_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_guildBtn.AddClickListener(OnGuildBtn);
			e_singleBtn.AddClickListener(OnSingleBtn);
			e_guildScroll.SetOnInstantiateCellAction(OnGuildScrollInit);
			e_guildScroll.SetRefreshAction(OnGuildScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnGuildBtn()
		{
		}
		protected virtual void OnSingleBtn()
		{
		}
		protected virtual void OnGuildScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnGuildScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
