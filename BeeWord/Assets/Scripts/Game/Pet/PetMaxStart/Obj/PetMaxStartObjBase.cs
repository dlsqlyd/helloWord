//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class PetMaxStartObjBase : UIObject
	{
		public TextMeshProUGUI e_appedTxt; //root/attr_bg/e_apped_txt
		public TextMeshProUGUI e_atk1Txt; //root/attr_bg/e_atk1_txt
		public TextMeshProUGUI e_def1Txt; //root/attr_bg/e_def1_txt
		public TextMeshProUGUI e_hp1Txt; //root/attr_bg/e_hp1_txt
		public TextMeshProUGUI e_addTxt; //root/attr_bg/e_add_txt
		public TextMeshProUGUI e_atk2Txt; //root/attr_bg/e_atk2_txt
		public TextMeshProUGUI e_def2Txt; //root/attr_bg/e_def2_txt
		public TextMeshProUGUI e_hp2Txt; //root/attr_bg/e_hp2_txt
		public GameObject e_starGo; //root/star_bg/e_star_go
		public TextMeshProUGUI e_naturaAttrTxt; //root/all_attr_bg/e_natura_attr_txt
		public UIClickEvent e_allAttrBtn; //root/all_attr_bg/e_all_attr_btn
		public TextMeshProUGUI e_attendTxt; //root/desc_bg/e_attend_txt
		public TextMeshProUGUI e_maxTxt; //root/e_max_txt
		public override void Init()
		{
			e_allAttrBtn.AddClickListener(OnAllAttrBtn);
		}
		protected virtual void OnAllAttrBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
