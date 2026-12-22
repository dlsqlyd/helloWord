#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GuildFlagUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/content/e_title_txt
		public Image e_bigFlagImg; //root/content/e_big_flag_img
		public Image e_bigPatternImg; //root/content/e_big_flag_img/e_big_pattern_img
		public TextMeshProUGUI e_flagTitleTxt; //root/content/flag_node/title_bg/e_flag_title_txt
		public REScrollRectBase e_flagScroll; //root/content/flag_node/e_flag_scroll
		public BaseCell e_flagCell; //root/content/flag_node/e_flag_scroll/viewport/content/e_flag_cell
		public TextMeshProUGUI e_patternTitleTxt; //root/content/pattern_node/title_bg/e_pattern_title_txt
		public REScrollRectBase e_patternScroll; //root/content/pattern_node/e_pattern_scroll
		public BaseCell e_patternCell; //root/content/pattern_node/e_pattern_scroll/viewport/content/e_pattern_cell
		public UIClickEvent e_confirmBtn; //root/content/e_confirm_btn
		public TextMeshProUGUI e_confirmBtnTxt; //root/content/e_confirm_btn/e_confirm_btn_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_confirmBtn.AddClickListener(OnConfirmBtn);
			e_flagScroll.SetOnInstantiateCellAction(OnFlagScrollInit);
			e_flagScroll.SetRefreshAction(OnFlagScrollRefresh);
			e_patternScroll.SetOnInstantiateCellAction(OnPatternScrollInit);
			e_patternScroll.SetRefreshAction(OnPatternScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnConfirmBtn()
		{
		}
		protected virtual void OnFlagScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnFlagScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		protected virtual void OnPatternScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnPatternScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class GuildFlagUIFlagCellBase : BaseCell
	{
		public Image e_iconImg; //root/guild_flag_ui/content/flag_node/e_flag_scroll/viewport/content/e_flag_cell/e_icon_img
		public GameObject e_chooseGo; //root/guild_flag_ui/content/flag_node/e_flag_scroll/viewport/content/e_flag_cell/e_choose_go
		public GameObject e_lockGo; //root/guild_flag_ui/content/flag_node/e_flag_scroll/viewport/content/e_flag_cell/e_lock_go
		public UIClickEvent e_btn; //root/guild_flag_ui/content/flag_node/e_flag_scroll/viewport/content/e_flag_cell/e_btn
		public virtual void Init()
		{
			e_btn.AddClickListener(OnBtn);
		}
		protected virtual void OnBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
	public class GuildFlagUIPatternCellBase : BaseCell
	{
		public Image e_iconImg; //root/guild_flag_ui/content/pattern_node/e_pattern_scroll/viewport/content/e_pattern_cell/e_icon_img
		public GameObject e_chooseGo; //root/guild_flag_ui/content/pattern_node/e_pattern_scroll/viewport/content/e_pattern_cell/e_choose_go
		public GameObject e_lockGo; //root/guild_flag_ui/content/pattern_node/e_pattern_scroll/viewport/content/e_pattern_cell/e_lock_go
		public UIClickEvent e_btn; //root/guild_flag_ui/content/pattern_node/e_pattern_scroll/viewport/content/e_pattern_cell/e_btn
		public virtual void Init()
		{
			e_btn.AddClickListener(OnBtn);
		}
		protected virtual void OnBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}

#endif  // [disabled]
