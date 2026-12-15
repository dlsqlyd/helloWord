//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class RoleAttributeDetailsUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public GameObject e_arrowGo; //root/content/e_arrow_go
		public REScrollRectBase e_scroll; //root/content/e_scroll
		public BaseCell e_cell; //root/content/e_scroll/viewport/content/e_cell
		public TextMeshProUGUI e_titleTxt; //root/content/e_title_txt
		public GameObject e_rewardPanelGo; //root/content/e_reward_panel_go
		public TextMeshProUGUI e_rewardTitleTxt; //root/content/e_reward_panel_go/title_bg/e_reward_title_txt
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
	public class RoleAttributeDetailsUICellBase : BaseCell
	{
		public GameObject e_bgGo; //root/role_attribute_details_ui/content/e_scroll/viewport/content/e_cell/GameObject/e_bg_go
		public TextMeshProUGUI e_nameTxt; //root/role_attribute_details_ui/content/e_scroll/viewport/content/e_cell/GameObject/e_name_txt
		public TextMeshProUGUI e_numTxt; //root/role_attribute_details_ui/content/e_scroll/viewport/content/e_cell/GameObject/e_num_txt
		public Image e_iconImg; //root/role_attribute_details_ui/content/e_scroll/viewport/content/e_cell/GameObject/e_icon_img
		public UIClickEvent e_btn; //root/role_attribute_details_ui/content/e_scroll/viewport/content/e_cell/GameObject/e_btn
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
