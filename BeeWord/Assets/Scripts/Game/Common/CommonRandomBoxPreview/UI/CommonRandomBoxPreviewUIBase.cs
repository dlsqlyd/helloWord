#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class CommonRandomBoxPreviewUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/content/e_title_txt
		public Image e_itemQualityImg; //root/content/cur_item_node/e_item_quality_img
		public Image e_itemIconImg; //root/content/cur_item_node/e_item_quality_img/e_item_icon_img
		public Image e_skillQualityImg; //root/content/cur_item_node/e_skill_quality_img
		public Image e_skillIconImg; //root/content/cur_item_node/e_skill_quality_img/e_skill_icon_img
		public TextMeshProUGUI e_itemNameTxt; //root/content/cur_item_node/name_bg/e_item_name_txt
		public TextMeshProUGUI e_itemDescTxt; //root/content/cur_item_node/desc_bg/e_item_desc_txt
		public TextMeshProUGUI e_tipsTxt; //root/content/bottom_node/e_tips_txt
		public REScrollRectBase e_scroll; //root/content/bottom_node/e_scroll
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_scroll.SetOnInstantiateCellAction(OnScrollInit);
			e_scroll.SetRefreshAction(OnScrollRefresh);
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
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
