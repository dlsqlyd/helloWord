//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GemMainObjBase : UIObject
	{
		public GameObject e_safeGo; //root/bg/e_safe_go
		public TextMeshProUGUI e_titleTxt; //root/bg/e_safe_go/e_title_txt
		public TextMeshProUGUI e_attriTitleTxt; //root/bg/e_safe_go/attri_node/e_attri_title_txt
		public UIClickEvent e_attriBtn; //root/bg/e_safe_go/attri_node/e_attri_btn
		public TextMeshProUGUI e_moreAttrTxt; //root/bg/e_safe_go/attri_node/Image/e_more_attr_txt
		public UIClickEvent e_helpBtn; //root/bg/e_safe_go/e_help_btn
		public GameObject e_equipingGo; //root/bg/tab_node/e_equiping_go
		public TextMeshProUGUI e_equipingTxt; //root/bg/tab_node/e_equiping_go/e_equiping_txt
		public REScrollRectBase e_gemScroll; //root/bg/e_gem_scroll
		public GameObject e_emptyGo; //root/bg/e_empty_go
		public TextMeshProUGUI e_emptyTxt; //root/bg/e_empty_go/e_empty_txt
		public TextMeshProUGUI e_tipsTxt; //root/bg/e_tips_txt
		public GameObject e_attriDetailGo; //root/bg/e_attri_detail_go
		public UIClickEvent e_attrDetailBtn; //root/bg/e_attri_detail_go/e_attr_detail_btn
		public TextMeshProUGUI e_detailTitleTxt; //root/bg/e_attri_detail_go/e_detail_title_txt
		public TextMeshProUGUI e_detailEmptyTxt; //root/bg/e_attri_detail_go/attri_node/e_detail_empty_txt
		public override void Init()
		{
			e_attriBtn.AddClickListener(OnAttriBtn);
			e_helpBtn.AddClickListener(OnHelpBtn);
			e_attrDetailBtn.AddClickListener(OnAttrDetailBtn);
			e_gemScroll.SetOnInstantiateCellAction(OnGemScrollInit);
			e_gemScroll.SetRefreshAction(OnGemScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnAttriBtn()
		{
		}
		protected virtual void OnHelpBtn()
		{
		}
		protected virtual void OnAttrDetailBtn()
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
