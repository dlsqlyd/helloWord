//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GemSummonSelectPopUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_gemNameTxt; //root/bg/e_gemName_txt
		public Image e_qualityImg; //root/bg/gem_item_obj/content/e_quality_img
		public Image e_iconImg; //root/bg/gem_item_obj/content/e_icon_img
		public Image e_typeIconImg; //root/bg/gem_item_obj/content/gem/e_type_icon_img
		public UIClickEvent e_clickBtn; //root/bg/gem_item_obj/e_click_btn
		public TextMeshProUGUI e_titleTxt; //root/bg/titleBg/e_title_txt
		public REScrollRectBase e_gemScroll; //root/bg/e_gem_scroll
		public TextMeshProUGUI e_descTxt; //root/bg/e_desc_txt
		public UIClickEvent e_equipBtn; //root/bg/equip_btn/e_equip_btn
		public TextMeshProUGUI e_equipBtnTxt; //root/bg/equip_btn/e_equip_btn/e_equip_btn_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_clickBtn.AddClickListener(OnClickBtn);
			e_equipBtn.AddClickListener(OnEquipBtn);
			e_gemScroll.SetOnInstantiateCellAction(OnGemScrollInit);
			e_gemScroll.SetRefreshAction(OnGemScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnClickBtn()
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
