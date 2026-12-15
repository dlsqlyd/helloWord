//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class TitleScrollItemObjBase : UIObject
	{
		public GameObject e_detailNodeGo; //root/e_detail_node_go
		public RectTransform e_attrsLayoutRtf; //root/e_detail_node_go/e_attrs_layout_rtf
		public TextMeshProUGUI e_noAttrTipsTxt; //root/e_detail_node_go/e_no_attr_tips_txt
		public UIClickEvent e_detailInfoBtn; //root/e_detail_node_go/e_detail_info_btn
		public UIClickEvent e_wearBtn; //root/e_detail_node_go/e_wear_btn
		public TextMeshProUGUI e_wearBtnTxt; //root/e_detail_node_go/e_wear_btn/e_wear_btn_txt
		public TextMeshProUGUI e_wearedTxt; //root/e_detail_node_go/e_weared_txt
		public TextMeshProUGUI e_lockTipsTxt; //root/e_detail_node_go/e_lock_tips_txt
		public GameObject e_simpleNodeGo; //root/e_simple_node_go
		public UIClickEvent e_simpleInfoBtn; //root/e_simple_node_go/e_simple_info_btn
		public GameObject e_topInfoGo; //root/e_top_info_go
		public TextMeshProUGUI e_baseInfoTitleNameTxt; //root/e_top_info_go/e_base_info_title_name_txt
		public TextMeshProUGUI e_baseInfoTitleTimeTxt; //root/e_top_info_go/e_base_info_title_time_txt
		public GameObject e_baseInfoLockGo; //root/e_top_info_go/e_base_info_lock_go
		public TextMeshProUGUI e_baseInfoLockTxt; //root/e_top_info_go/e_base_info_lock_go/e_base_info_lock_txt
		public override void Init()
		{
			e_detailInfoBtn.AddClickListener(OnDetailInfoBtn);
			e_wearBtn.AddClickListener(OnWearBtn);
			e_simpleInfoBtn.AddClickListener(OnSimpleInfoBtn);
		}
		protected virtual void OnDetailInfoBtn()
		{
		}
		protected virtual void OnWearBtn()
		{
		}
		protected virtual void OnSimpleInfoBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
