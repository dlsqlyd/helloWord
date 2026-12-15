//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class SoulGearResolveUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/bg/e_title_txt
		public REScrollRectBase e_soulScroll; //root/bg/e_soul_scroll
		public UIClickEvent e_resolveBtn; //root/bg/e_resolve_btn
		public TextMeshProUGUI e_resolveTxt; //root/bg/e_resolve_btn/e_resolve_txt
		public TextMeshProUGUI e_tipsTxt; //root/bg/e_tips_txt
		public TextMeshProUGUI e_selectTxt; //root/bg/select_go/e_select_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_resolveBtn.AddClickListener(OnResolveBtn);
			e_soulScroll.SetOnInstantiateCellAction(OnSoulScrollInit);
			e_soulScroll.SetRefreshAction(OnSoulScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnResolveBtn()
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
