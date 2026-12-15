//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class SoulGearGuideUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public REScrollRectBase e_soulScroll; //root/bg/e_soul_scroll
		public TextMeshProUGUI e_titleTxt; //root/bg/e_title_txt
		public UIClickEvent e_tab1Btn; //root/bg/tab_go/e_tab1_btn
		public TextMeshProUGUI e_tab1Txt; //root/bg/tab_go/e_tab1_btn/e_tab1_txt
		public GameObject e_tab1RedGo; //root/bg/tab_go/e_tab1_btn/e_tab1_red_go
		public UIClickEvent e_tab2Btn; //root/bg/tab_go/e_tab2_btn
		public TextMeshProUGUI e_tab2Txt; //root/bg/tab_go/e_tab2_btn/e_tab2_txt
		public GameObject e_tab2RedGo; //root/bg/tab_go/e_tab2_btn/e_tab2_red_go
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_tab1Btn.AddClickListener(OnTab1Btn);
			e_tab2Btn.AddClickListener(OnTab2Btn);
			e_soulScroll.SetOnInstantiateCellAction(OnSoulScrollInit);
			e_soulScroll.SetRefreshAction(OnSoulScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnTab1Btn()
		{
		}
		protected virtual void OnTab2Btn()
		{
		}
		protected virtual void OnSoulScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnSoulScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
}
