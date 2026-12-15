//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class FossialItemObjBase : UIObject
	{
		public GameObject e_noneGo; //root/e_none_go
		public GameObject e_haveGo; //root/e_have_go
		public Image e_qualityImg; //root/e_quality_img
		public Image e_iconImg; //root/e_icon_img
		public GameObject e_greyIconGo; //root/e_grey_icon_go
		public TextMeshProUGUI e_levelTxt; //root/e_level_txt
		public TextMeshProUGUI e_combineTxt; //root/e_combine_txt
		public TextMeshProUGUI e_nameTxt; //root/e_name_txt
		public GameObject e_shadowGo; //root/e_shadow_go
		public Image e_sliderImg; //root/e_shadow_go/slider_bg/e_slider_img
		public TextMeshProUGUI e_sliderTxt; //root/e_shadow_go/slider_bg/e_slider_txt
		public GameObject e_greyGo; //root/e_grey_go
		public GameObject e_redPointGo; //root/e_red_point_go
		public UIClickEvent e_clickBtn; //root/e_click_btn
		public override void Init()
		{
			e_clickBtn.AddClickListener(OnClickBtn);
		}
		protected virtual void OnClickBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
