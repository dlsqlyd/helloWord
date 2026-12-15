//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityshadowAssistUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/e_title_txt
		public REScrollRectBase e_assistScroll; //root/e_assist_scroll
		public BaseCell e_assistCell; //root/e_assist_scroll/viewport/content/e_assist_cell
		public TextMeshProUGUI e_emptyTxt; //root/e_empty_txt
		public GameObject e_noAssistGo; //root/activityshadow_record_ui/e_assist_obj/e_no_assist_go
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_assistScroll.SetOnInstantiateCellAction(OnAssistScrollInit);
			e_assistScroll.SetRefreshAction(OnAssistScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnAssistScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnAssistScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class ActivityshadowAssistUIAssistCellBase : BaseCell
	{
		public UIClickEvent e_headBtn; //root/activityshadow_assist_ui/e_assist_scroll/viewport/content/e_assist_cell/head_bg_img/e_head_btn
		public TextMeshProUGUI e_levelTxt; //root/activityshadow_assist_ui/e_assist_scroll/viewport/content/e_assist_cell/e_level_txt
		public TextMeshProUGUI e_nameTxt; //root/activityshadow_assist_ui/e_assist_scroll/viewport/content/e_assist_cell/e_name_txt
		public TextMeshProUGUI e_titleTxt; //root/activityshadow_assist_ui/e_assist_scroll/viewport/content/e_assist_cell/e_title_txt
		public TextMeshProUGUI e_dmgTxt; //root/activityshadow_assist_ui/e_assist_scroll/viewport/content/e_assist_cell/e_dmg_txt
		public TextMeshProUGUI e_dmgValueTxt; //root/activityshadow_assist_ui/e_assist_scroll/viewport/content/e_assist_cell/e_dmg_value_txt
		public virtual void Init()
		{
			e_headBtn.AddClickListener(OnHeadBtn);
		}
		protected virtual void OnHeadBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
