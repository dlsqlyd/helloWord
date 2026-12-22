#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GuildDonationUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_progressTitleTxt; //root/content/e_progress_title_txt
		public TextMeshProUGUI e_rewardTitleTxt; //root/content/e_reward_title_txt
		public REScrollRectBase e_scroll; //root/content/e_scroll
		public BaseCell e_cell; //root/content/e_scroll/viewport/content/e_cell
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_scroll.SetOnInstantiateCellAction(OnScrollInit);
			e_scroll.SetRefreshAction(OnScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class GuildDonationUICellBase : BaseCell
	{
		public GameObject e_normalBgGo; //root/guild_donation_ui/content/e_scroll/viewport/content/e_cell/e_normal_bg_go
		public GameObject e_gotBgGo; //root/guild_donation_ui/content/e_scroll/viewport/content/e_cell/e_got_bg_go
		public TextMeshProUGUI e_valueTxt; //root/guild_donation_ui/content/e_scroll/viewport/content/e_cell/value_bg/e_value_txt
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}

#endif  // [disabled]
