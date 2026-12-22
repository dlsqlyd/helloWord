#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class SettingAvatarUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/bg/e_title_txt
		public REScrollRectBase e_avatarScroll; //root/e_avatar_scroll
		public BaseCell e_avatarCell; //root/e_avatar_scroll/Viewport/Content/e_avatar_cell
		public TextMeshProUGUI e_tipsTxt; //root/e_tips_txt
		public UIClickEvent e_confirmBtn; //root/e_confirm_btn
		public TextMeshProUGUI e_confirmTxt; //root/e_confirm_btn/e_confirm_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_confirmBtn.AddClickListener(OnConfirmBtn);
			e_avatarScroll.SetOnInstantiateCellAction(OnAvatarScrollInit);
			e_avatarScroll.SetRefreshAction(OnAvatarScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnConfirmBtn()
		{
		}
		protected virtual void OnAvatarScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnAvatarScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class SettingAvatarUIAvatarCellBase : BaseCell
	{
		public UIClickEvent e_selectBtn; //root/setting_avatar_ui/e_avatar_scroll/Viewport/Content/e_avatar_cell/e_select_btn
		public GameObject e_lockGo; //root/setting_avatar_ui/e_avatar_scroll/Viewport/Content/e_avatar_cell/e_lock_go
		public GameObject e_selectedGo; //root/setting_avatar_ui/e_avatar_scroll/Viewport/Content/e_avatar_cell/e_selected_go
		public virtual void Init()
		{
			e_selectBtn.AddClickListener(OnSelectBtn);
		}
		protected virtual void OnSelectBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}

#endif  // [disabled]
