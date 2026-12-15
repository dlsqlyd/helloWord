//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GeniusUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_curGeniusTxt; //root/bg/top_panel/genius_bg/e_cur_genius_txt
		public TextMeshProUGUI e_tipsTxt; //root/bg/top_panel/e_tips_txt
		public TextMeshProUGUI e_titleTxt; //root/bg/e_title_txt
		public REScrollRectBase e_geniusScroll; //root/bg/e_genius_scroll
		public BaseCell e_geniusCell; //root/bg/e_genius_scroll/Viewport/Content/e_genius_cell
		public UIClickEvent e_saveBtn; //root/bg/btn_content/e_save_btn
		public TextMeshProUGUI e_saveTxt; //root/bg/btn_content/e_save_btn/e_save_txt
		public UIClickEvent e_refreshBtn; //root/bg/btn_content/e_refresh_btn
		public TextMeshProUGUI e_refreshBtnTxt; //root/bg/btn_content/e_refresh_btn/e_refresh_btn_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_saveBtn.AddClickListener(OnSaveBtn);
			e_refreshBtn.AddClickListener(OnRefreshBtn);
			e_geniusScroll.SetOnInstantiateCellAction(OnGeniusScrollInit);
			e_geniusScroll.SetRefreshAction(OnGeniusScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnSaveBtn()
		{
		}
		protected virtual void OnRefreshBtn()
		{
		}
		protected virtual void OnGeniusScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnGeniusScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class GeniusUIGeniusCellBase : BaseCell
	{
		public Image e_normalBgImg; //root/genius_ui/bg/e_genius_scroll/Viewport/Content/e_genius_cell/e_normal_bg_img
		public Image e_attrIconImg; //root/genius_ui/bg/e_genius_scroll/Viewport/Content/e_genius_cell/e_attr_icon_img
		public TextMeshProUGUI e_attrNameTxt; //root/genius_ui/bg/e_genius_scroll/Viewport/Content/e_genius_cell/e_attr_name_txt
		public TextMeshProUGUI e_numTxt; //root/genius_ui/bg/e_genius_scroll/Viewport/Content/e_genius_cell/e_num_txt
		public UIClickEvent e_delBtn; //root/genius_ui/bg/e_genius_scroll/Viewport/Content/e_genius_cell/e_del_btn
		public UIClickEvent e_addBtn; //root/genius_ui/bg/e_genius_scroll/Viewport/Content/e_genius_cell/e_add_btn
		public virtual void Init()
		{
			e_delBtn.AddClickListener(OnDelBtn);
			e_addBtn.AddClickListener(OnAddBtn);
		}
		protected virtual void OnDelBtn()
		{
		}
		protected virtual void OnAddBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
