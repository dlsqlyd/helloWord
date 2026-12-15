//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class SoulGearSuitPopObjBase : UIObject
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_suitNameTxt; //root/bg/top1/e_suit_name_txt
		public Image e_suitIconImg; //root/bg/top1/e_suit_name_txt/e_suit_icon_img
		public TextMeshProUGUI e_suitNumTxt; //root/bg/top1/e_suit_num_txt
		public TextMeshProUGUI e_suitCoop1Txt; //root/bg/top2/e_suit_coop1_txt
		public Image e_suitCoop1Img; //root/bg/top2/e_suit_coop1_txt/e_suit_coop1_img
		public TextMeshProUGUI e_suitCoop2Txt; //root/bg/top2/e_suit_coop2_txt
		public Image e_suitCoop2Img; //root/bg/top2/e_suit_coop2_txt/e_suit_coop2_img
		public TextMeshProUGUI e_suitCoop3Txt; //root/bg/top2/e_suit_coop3_txt
		public Image e_suitCoop3Img; //root/bg/top2/e_suit_coop3_txt/e_suit_coop3_img
		public TextMeshProUGUI e_suitCoop4Txt; //root/bg/top2/e_suit_coop4_txt
		public Image e_suitCoop4Img; //root/bg/top2/e_suit_coop4_txt/e_suit_coop4_img
		public TextMeshProUGUI e_suitCoop5Txt; //root/bg/top2/e_suit_coop5_txt
		public Image e_suitCoop5Img; //root/bg/top2/e_suit_coop5_txt/e_suit_coop5_img
		public TextMeshProUGUI e_suitCoop6Txt; //root/bg/top2/e_suit_coop6_txt
		public Image e_suitCoop6Img; //root/bg/top2/e_suit_coop6_txt/e_suit_coop6_img
		public TextMeshProUGUI e_suitCoop2DescTxt; //root/bg/e_suit_coop2_desc_txt
		public TextMeshProUGUI e_suitCoop4DescTxt; //root/bg/e_suit_coop4_desc_txt
		public TextMeshProUGUI e_suitCoop6DescTxt; //root/bg/e_suit_coop6_desc_txt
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
