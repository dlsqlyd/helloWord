#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GuildBossRankUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_btn1Txt; //root/content/page_btns/btnItem_1/btnItem_1_btn/e_btn_1_txt
		public TextMeshProUGUI e_selectedBtn1Txt; //root/content/page_btns/btnItem_1/btnItem_1_btn/selected/e_selectedBtn_1_txt
		public TextMeshProUGUI e_btn2Txt; //root/content/page_btns/btnItem_2/btnItem_2_btn/e_btn_2_txt
		public TextMeshProUGUI e_selectedBtn2Txt; //root/content/page_btns/btnItem_2/btnItem_2_btn/selected/e_selectedBtn_2_txt
		public TextMeshProUGUI e_btn3Txt; //root/content/page_btns/btnItem_3/btnItem_3_btn/e_btn_3_txt
		public TextMeshProUGUI e_selectedBtn3Txt; //root/content/page_btns/btnItem_3/btnItem_3_btn/selected/e_selectedBtn_3_txt
		public RectTransform e_toggle1Rtf; //root/content/e_toggle1_rtf
		public TextMeshProUGUI e_toggle1TitleTxt; //root/content/e_toggle1_rtf/e_toggle1_title_txt
		public TextMeshProUGUI e_toggle1TipsTxt; //root/content/e_toggle1_rtf/e_toggle1_tips_txt
		public REScrollRectBase e_scroll; //root/content/e_toggle1_rtf/e_scroll
		public BaseCell e_toggle1Cell; //root/content/e_toggle1_rtf/e_scroll/viewport/content/e_toggle1_cell
		public TextMeshProUGUI e_toggle1MyRankTxt; //root/content/e_toggle1_rtf/self_node_go/e_toggle1_my_rank_txt
		public RectTransform e_toggle2Rtf; //root/content/e_toggle2_rtf
		public TextMeshProUGUI e_toggle2TitleTxt; //root/content/e_toggle2_rtf/e_toggle2_title_txt
		public TextMeshProUGUI e_toogle2TipsTxt; //root/content/e_toggle2_rtf/e_toogle2_tips_txt
		public REScrollRectBase e_scroll1; //root/content/e_toggle2_rtf/e_scroll
		public BaseCell e_toggle2Cell; //root/content/e_toggle2_rtf/e_scroll/viewport/content/e_toggle2_cell
		public TextMeshProUGUI e_toggle2MyRankTxt; //root/content/e_toggle2_rtf/self_node_go/e_toggle2_my_rank_txt
		public RectTransform e_toggle3Rtf; //root/content/e_toggle3_rtf
		public TextMeshProUGUI e_toggle3TitleTxt; //root/content/e_toggle3_rtf/e_toggle3_title_txt
		public TextMeshProUGUI e_toggle3TipsTxt; //root/content/e_toggle3_rtf/e_toggle3_tips_txt
		public REScrollRectBase e_scroll2; //root/content/e_toggle3_rtf/e_scroll
		public BaseCell e_toggle3Cell; //root/content/e_toggle3_rtf/e_scroll/viewport/content/e_toggle3_cell
		public TextMeshProUGUI e_toggle3MyRankTxt; //root/content/e_toggle3_rtf/self_node_go/e_toggle3_my_rank_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_scroll.SetOnInstantiateCellAction(OnScrollInit);
			e_scroll.SetRefreshAction(OnScrollRefresh);
			e_scroll1.SetOnInstantiateCellAction(OnScroll1Init);
			e_scroll1.SetRefreshAction(OnScroll1Refresh);
			e_scroll2.SetOnInstantiateCellAction(OnScroll2Init);
			e_scroll2.SetRefreshAction(OnScroll2Refresh);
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
		protected virtual void OnScroll2Init(BaseCell baseCell)
		{
		}
		protected virtual void OnScroll2Refresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class GuildBossRankUIToggle1CellBase : BaseCell
	{
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
	public class GuildBossRankUIToggle2CellBase : BaseCell
	{
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
	public class GuildBossRankUIToggle3CellBase : BaseCell
	{
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}

#endif  // [disabled]
