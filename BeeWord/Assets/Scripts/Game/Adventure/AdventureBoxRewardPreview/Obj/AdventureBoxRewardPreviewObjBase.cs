//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class AdventureBoxRewardPreviewObjBase : UIObject
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public RectTransform e_rightRtf; //root/e_right_rtf
		public RectTransform e_rightTipsRtf; //root/e_right_rtf/e_rightTips_rtf
		public REScrollRectBase e_rightScroll; //root/e_right_rtf/e_right_scroll
		public RectTransform e_leftRtf; //root/e_left_rtf
		public RectTransform e_leftTipsRtf; //root/e_left_rtf/e_leftTips_rtf
		public REScrollRectBase e_leftScroll; //root/e_left_rtf/e_left_scroll
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_rightScroll.SetOnInstantiateCellAction(OnRightScrollInit);
			e_rightScroll.SetRefreshAction(OnRightScrollRefresh);
			e_leftScroll.SetOnInstantiateCellAction(OnLeftScrollInit);
			e_leftScroll.SetRefreshAction(OnLeftScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnRightScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnRightScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		protected virtual void OnLeftScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnLeftScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
}
