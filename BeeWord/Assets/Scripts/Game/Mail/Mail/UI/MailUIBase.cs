#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class MailUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/bg/e_title_txt
		public REScrollRectBase e_mailScroll; //root/e_mail_scroll
		public BaseCell e_mailCell; //root/e_mail_scroll/Viewport/Content/e_mail_cell
		public UIClickEvent e_deleteReadBtn; //root/e_deleteRead_btn
		public TextMeshProUGUI e_deleteReadTxt; //root/e_deleteRead_btn/e_deleteRead_txt
		public UIClickEvent e_claimAllBtn; //root/e_claimAll_btn
		public TextMeshProUGUI e_claimAllTxt; //root/e_claimAll_btn/e_claimAll_txt
		public GameObject e_noDataIconGo; //root/e_noDataIcon_go
		public TextMeshProUGUI e_noDataTipsTxt; //root/e_noDataIcon_go/e_noDataTips_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_deleteReadBtn.AddClickListener(OnDeleteReadBtn);
			e_claimAllBtn.AddClickListener(OnClaimAllBtn);
			e_mailScroll.SetOnInstantiateCellAction(OnMailScrollInit);
			e_mailScroll.SetRefreshAction(OnMailScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnDeleteReadBtn()
		{
		}
		protected virtual void OnClaimAllBtn()
		{
		}
		protected virtual void OnMailScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnMailScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class MailUIMailCellBase : BaseCell
	{
		public GameObject e_unreadIconGo; //root/mail_ui/e_mail_scroll/Viewport/Content/e_mail_cell/e_unread_icon_go
		public GameObject e_readIconGo; //root/mail_ui/e_mail_scroll/Viewport/Content/e_mail_cell/e_read_icon_go
		public TextMeshProUGUI e_titleTxt; //root/mail_ui/e_mail_scroll/Viewport/Content/e_mail_cell/e_title_txt
		public TextMeshProUGUI e_timeTxt; //root/mail_ui/e_mail_scroll/Viewport/Content/e_mail_cell/e_time_txt
		public GameObject e_boxGo; //root/mail_ui/e_mail_scroll/Viewport/Content/e_mail_cell/e_box_go
		public GameObject e_maskGo; //root/mail_ui/e_mail_scroll/Viewport/Content/e_mail_cell/e_mask_go
		public UIClickEvent e_contentBtn; //root/mail_ui/e_mail_scroll/Viewport/Content/e_mail_cell/e_content_btn
		public virtual void Init()
		{
			e_contentBtn.AddClickListener(OnContentBtn);
		}
		protected virtual void OnContentBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}

#endif  // [disabled]
