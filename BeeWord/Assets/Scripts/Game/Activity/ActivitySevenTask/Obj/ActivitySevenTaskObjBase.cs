//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivitySevenTaskObjBase : UIObject
	{
		public Image e_fillImg; //root/bg2/progress/Background/e_fill_img
		public TextMeshProUGUI e_curScoreTxt; //root/bg2/progress/icon/e_curScore_txt
		public Image e_showRewardsImg; //root/bg2/e_show_rewards_img
		public UIClickEvent e_showRewardsCloseBtn; //root/bg2/e_show_rewards_img/e_show_rewards_close_btn
		public REScrollRectBase e_taskScroll; //root/bg2/e_task_scroll
		public RectTransform e_tabsLayoutRtf; //root/e_tabs_layout_rtf
		public UIClickEvent e_normalBtn; //root/e_tabs_layout_rtf/e_normal_btn
		public GameObject e_normalRedPointGo; //root/e_tabs_layout_rtf/e_normal_btn/normal/e_normal_red_point_go
		public TextMeshProUGUI e_normalTxt; //root/e_tabs_layout_rtf/e_normal_btn/e_normal_txt
		public UIClickEvent e_braveBtn; //root/e_tabs_layout_rtf/e_brave_btn
		public GameObject e_braveRedPointGo; //root/e_tabs_layout_rtf/e_brave_btn/normal/e_brave_red_point_go
		public TextMeshProUGUI e_braveTxt; //root/e_tabs_layout_rtf/e_brave_btn/e_brave_txt
		public GameObject e_safeGo; //root/centerBg/e_safe_go
		public UIClickEvent e_tipBtn; //root/centerBg/e_safe_go/e_tip_btn
		public RectTransform e_timeNodeRtf; //root/centerBg/e_safe_go/e_timeNode_rtf
		public TextMeshProUGUI e_timeTxt; //root/centerBg/e_safe_go/e_timeNode_rtf/e_time_txt
		public override void Init()
		{
			e_showRewardsCloseBtn.AddClickListener(OnShowRewardsCloseBtn);
			e_normalBtn.AddClickListener(OnNormalBtn);
			e_braveBtn.AddClickListener(OnBraveBtn);
			e_tipBtn.AddClickListener(OnTipBtn);
			e_taskScroll.SetOnInstantiateCellAction(OnTaskScrollInit);
			e_taskScroll.SetRefreshAction(OnTaskScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnShowRewardsCloseBtn()
		{
		}
		protected virtual void OnNormalBtn()
		{
		}
		protected virtual void OnBraveBtn()
		{
		}
		protected virtual void OnTipBtn()
		{
		}
		protected virtual void OnTaskScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnTaskScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
}
