//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class SoulGearObjBase : UIObject
	{
		public RectTransform e_suitsTopRtf; //root/top_content/cells/suits_go/e_suits_top_rtf
		public RectTransform e_suitsButtomRtf; //root/top_content/cells/suits_go/e_suits_buttom_rtf
		public UIClickEvent e_attrBtn; //root/top_content/e_attr_btn
		public TextMeshProUGUI e_attrTxt; //root/top_content/e_attr_btn/e_attr_txt
		public UIClickEvent e_oneStrengBtn; //root/top_content/e_one_streng_btn
		public TextMeshProUGUI e_oneStrengTxt; //root/top_content/e_one_streng_btn/e_one_streng_txt
		public UIClickEvent e_guideBtn; //root/content/buttom_content/bg/btns_go/e_guide_btn
		public TextMeshProUGUI e_guideTxt; //root/content/buttom_content/bg/btns_go/e_guide_btn/e_guide_txt
		public UIClickEvent e_resolveBtn; //root/content/buttom_content/bg/btns_go/e_resolve_btn
		public TextMeshProUGUI e_resolveTxt; //root/content/buttom_content/bg/btns_go/e_resolve_btn/e_resolve_txt
		public TextMeshProUGUI e_bagNumTxt; //root/content/buttom_content/bg/btns_go/bag_bg/e_bag_num_txt
		public UIClickEvent e_bagNumBtn; //root/content/buttom_content/bg/btns_go/bag_bg/e_bag_num_btn
		public REScrollRectBase e_soulScroll; //root/content/buttom_content/bg/e_soul_scroll
		public RectTransform e_hideRtf; //root/e_hide_rtf
		public override void Init()
		{
			e_attrBtn.AddClickListener(OnAttrBtn);
			e_oneStrengBtn.AddClickListener(OnOneStrengBtn);
			e_guideBtn.AddClickListener(OnGuideBtn);
			e_resolveBtn.AddClickListener(OnResolveBtn);
			e_bagNumBtn.AddClickListener(OnBagNumBtn);
			e_soulScroll.SetOnInstantiateCellAction(OnSoulScrollInit);
			e_soulScroll.SetRefreshAction(OnSoulScrollRefresh);
		}
		protected virtual void OnAttrBtn()
		{
		}
		protected virtual void OnOneStrengBtn()
		{
		}
		protected virtual void OnGuideBtn()
		{
		}
		protected virtual void OnResolveBtn()
		{
		}
		protected virtual void OnBagNumBtn()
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
