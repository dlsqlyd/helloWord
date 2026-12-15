//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class WorldBossRankUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_btn1Txt; //root/content/page_btns/btnItem_1_btn/e_btn_1_txt
		public TextMeshProUGUI e_selectedBtn1Txt; //root/content/page_btns/btnItem_1_btn/selected/e_selectedBtn_1_txt
		public TextMeshProUGUI e_btn2Txt; //root/content/page_btns/btnItem_2_btn/e_btn_2_txt
		public TextMeshProUGUI e_selectedBtn2Txt; //root/content/page_btns/btnItem_2_btn/selected/e_selectedBtn_2_txt
		public RectTransform e_toggle1Rtf; //root/content/e_toggle1_rtf
		public TextMeshProUGUI e_toggle1TitleTxt; //root/content/e_toggle1_rtf/e_toggle1_title_txt
		public TextMeshProUGUI e_toogle1TipsTxt; //root/content/e_toggle1_rtf/e_toogle1_tips_txt
		public REScrollRectBase e_scroll; //root/content/e_toggle1_rtf/e_scroll
		public BaseCell e_toggle1Cell; //root/content/e_toggle1_rtf/e_scroll/viewport/content/e_toggle1_cell
		public RectTransform e_toggle2Rtf; //root/content/e_toggle2_rtf
		public TextMeshProUGUI e_toggle2TitleTxt; //root/content/e_toggle2_rtf/e_toggle2_title_txt
		public TextMeshProUGUI e_toggle2TipsTxt; //root/content/e_toggle2_rtf/e_toggle2_tips_txt
		public REScrollRectBase e_scroll1; //root/content/e_toggle2_rtf/e_scroll
		public BaseCell e_toggle2Cell; //root/content/e_toggle2_rtf/e_scroll/viewport/content/e_toggle2_cell
		public TextMeshProUGUI e_myRankTxt; //root/content/e_my_rank_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_scroll.SetOnInstantiateCellAction(OnScrollInit);
			e_scroll.SetRefreshAction(OnScrollRefresh);
			e_scroll1.SetOnInstantiateCellAction(OnScroll1Init);
			e_scroll1.SetRefreshAction(OnScroll1Refresh);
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
		protected virtual void OnScroll1Init(BaseCell baseCell)
		{
		}
		protected virtual void OnScroll1Refresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class WorldBossRankUIToggle1CellBase : BaseCell
	{
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
	public class WorldBossRankUIToggle2CellBase : BaseCell
	{
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
