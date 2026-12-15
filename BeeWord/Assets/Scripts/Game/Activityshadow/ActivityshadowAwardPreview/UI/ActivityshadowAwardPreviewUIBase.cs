//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityshadowAwardPreviewUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/e_title_txt
		public REScrollRectBase e_eventScroll; //root/e_event_scroll
		public BaseCell e_boxCell; //root/e_event_scroll/viewport/content/e_box_cell
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_eventScroll.SetOnInstantiateCellAction(OnEventScrollInit);
			e_eventScroll.SetRefreshAction(OnEventScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnEventScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnEventScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class ActivityshadowAwardPreviewUIBoxCellBase : BaseCell
	{
		public TextMeshProUGUI e_titleTxt; //root/activityshadow_award_preview_ui/e_event_scroll/viewport/content/e_box_cell/bg (1)/e_title_txt
		public TextMeshProUGUI e_desTxt; //root/activityshadow_award_preview_ui/e_event_scroll/viewport/content/e_box_cell/e_des_txt
		public GameObject e_monsterTotalGo; //root/activityshadow_award_preview_ui/e_event_scroll/viewport/content/e_box_cell/e_monster_total_go
		public GameObject shadowBg; //
		public GameObject e_monsterGo; //root/activityshadow_award_preview_ui/e_event_scroll/viewport/content/e_box_cell/e_monster_total_go/e_monster_go
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
