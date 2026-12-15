//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class WeaponKissRateUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/content/e_title_txt
		public TextMeshProUGUI e_levelTxt; //root/content/level_node/e_level_txt
		public UIClickEvent e_leftBtn; //root/content/level_node/e_left_btn
		public UIClickEvent e_rightBtn; //root/content/level_node/e_right_btn
		public REScrollRectBase e_scroll; //root/content/e_scroll
		public BaseCell e_cell; //root/content/e_scroll/viewport/content/e_cell
		public TextMeshProUGUI e_tipsTxt; //root/content/e_tips_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_leftBtn.AddClickListener(OnLeftBtn);
			e_rightBtn.AddClickListener(OnRightBtn);
			e_scroll.SetOnInstantiateCellAction(OnScrollInit);
			e_scroll.SetRefreshAction(OnScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnLeftBtn()
		{
		}
		protected virtual void OnRightBtn()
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
	public class WeaponKissRateUICellBase : BaseCell
	{
		public GameObject e_lineGo; //root/weapon_kiss_rate_ui/content/e_scroll/viewport/content/e_cell/e_line_go
		public Image e_qualityImg; //root/weapon_kiss_rate_ui/content/e_scroll/viewport/content/e_cell/e_quality_img
		public Image e_weaponImg; //root/weapon_kiss_rate_ui/content/e_scroll/viewport/content/e_cell/e_weapon_img
		public UIClickEvent e_iconBtn; //root/weapon_kiss_rate_ui/content/e_scroll/viewport/content/e_cell/e_weapon_img/e_icon_btn
		public TextMeshProUGUI e_nameTxt; //root/weapon_kiss_rate_ui/content/e_scroll/viewport/content/e_cell/e_name_txt
		public TextMeshProUGUI e_rateTxt; //root/weapon_kiss_rate_ui/content/e_scroll/viewport/content/e_cell/e_rate_txt
		public virtual void Init()
		{
			e_iconBtn.AddClickListener(OnIconBtn);
		}
		protected virtual void OnIconBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
