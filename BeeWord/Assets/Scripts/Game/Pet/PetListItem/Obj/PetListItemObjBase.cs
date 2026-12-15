//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class PetListItemObjBase : UIObject
	{
		public Image e_qualityBgImg; //root/e_qualityBg_img
		public RectTransform e_spineNodeRtf; //root/mask/e_spineNode_rtf
		public GameObject e_maskGo; //root/e_mask_go
		public UIClickEvent e_petBtn; //root/e_pet_btn
		public TextMeshProUGUI e_petLvTxt; //root/e_petLv_txt
		public TextMeshProUGUI e_canUnlockTxt; //root/e_canUnlock_txt
		public TextMeshProUGUI e_petNameTxt; //root/e_petName_txt
		public GameObject e_redPointGo; //root/e_redPoint_go
		public GameObject e_fragSliderGo; //root/e_frag_slider_go
		public RESlider e_fragSlider; //root/e_frag_slider_go/e_frag_slider
		public TextMeshProUGUI e_fragNumTxt; //root/e_frag_slider_go/e_fragNum_txt
		public GameObject e_starGo; //root/e_star_go
		public Image e_fughtImg; //root/e_fught_img
		public GameObject e_possBgGo; //root/e_poss_bg_go
		public TextMeshProUGUI e_possessTxt; //root/e_poss_bg_go/e_possess_txt
		public override void Init()
		{
			e_petBtn.AddClickListener(OnPetBtn);
		}
		protected virtual void OnPetBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
