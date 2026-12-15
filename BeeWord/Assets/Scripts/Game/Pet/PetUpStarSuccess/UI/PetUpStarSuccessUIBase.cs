//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class PetUpStarSuccessUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public Image e_titleImg; //root/bg_title/e_title_img
		public TextMeshProUGUI e_titleTxt; //root/e_title_txt
		public GameObject e_nodeGo; //root/e_node_go
		public TextMeshProUGUI e_nameTxt; //root/e_name_txt
		public GameObject e_startGo; //root/e_start_go
		public TextMeshProUGUI e_limitTxt; //root/attr_num_bg/e_limit_txt
		public TextMeshProUGUI e_appedTxt; //root/attr_num_bg/e_apped_txt
		public TextMeshProUGUI e_atkTxt; //root/attr_num_bg/e_atk_txt
		public TextMeshProUGUI e_defTxt; //root/attr_num_bg/e_def_txt
		public TextMeshProUGUI e_hpTxt; //root/attr_num_bg/e_hp_txt
		public TextMeshProUGUI e_attrDescTxt; //root/attr_bg/e_attr_desc_txt
		public RectTransform e_attrContentRtf; //root/attr_bg/e_attr_content_rtf
		public TextMeshProUGUI e_continueTxt; //root/e_continue_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
