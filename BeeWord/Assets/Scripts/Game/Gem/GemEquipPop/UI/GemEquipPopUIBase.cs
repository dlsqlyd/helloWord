//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GemEquipPopUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/bg/titleBg/e_title_txt
		public TextMeshProUGUI e_descTxt; //root/bg/e_desc_txt
		public REScrollRectBase e_gemScroll; //root/bg/e_gem_scroll
		public UIClickEvent e_equipBtn; //root/bg/e_equip_btn
		public TextMeshProUGUI e_equipBtnTxt; //root/bg/e_equip_btn/e_equip_btn_txt
		public TextMeshProUGUI e_tipsTxt; //root/bg/e_tips_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_equipBtn.AddClickListener(OnEquipBtn);
			e_gemScroll.SetOnInstantiateCellAction(OnGemScrollInit);
			e_gemScroll.SetRefreshAction(OnGemScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnEquipBtn()
		{
		}
		protected virtual void OnGemScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnGemScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
}
