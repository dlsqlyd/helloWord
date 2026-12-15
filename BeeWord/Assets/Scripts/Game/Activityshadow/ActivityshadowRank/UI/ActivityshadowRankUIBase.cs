//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityshadowRankUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public Image e_bgImg; //root/content/e_bg_img
		public TextMeshProUGUI e_titleTxt; //root/content/e_title_txt
		public REScrollRectBase e_rankScroll; //root/content/e_rank_scroll
		public TextMeshProUGUI e_selfRankTitleTxt; //root/content/self_cell/e_self_rank_title_txt
		public TextMeshProUGUI e_rankTipsTxt; //root/content/e_rank_tips_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_rankScroll.SetOnInstantiateCellAction(OnRankScrollInit);
			e_rankScroll.SetRefreshAction(OnRankScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnRankScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnRankScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
}
