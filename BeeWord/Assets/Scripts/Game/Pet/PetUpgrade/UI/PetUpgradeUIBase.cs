//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class PetUpgradeUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/bg/e_title_txt
		public Image e_contentBgImg; //root/bg/e_content_bg_img
		public Image e_fightTypeImg; //root/bg/e_content_bg_img/e_fight_type_img
		public GameObject e_appendLvGo; //root/bg/e_content_bg_img/e_append_lv_go
		public TextMeshProUGUI e_appendLvTxt; //root/bg/e_content_bg_img/e_append_lv_go/e_append_lv_txt
		public GameObject e_petNodeGo; //root/bg/e_content_bg_img/pet_bg/e_pet_node_go
		public Image e_attrImg; //root/bg/e_content_bg_img/pet_bg/name_bg/e_attr_img
		public TextMeshProUGUI e_nameTxt; //root/bg/e_content_bg_img/pet_bg/name_bg/e_name_txt
		public TextMeshProUGUI e_lvTxt; //root/bg/e_content_bg_img/pet_bg/e_lv_txt
		public GameObject e_starGo; //root/bg/e_content_bg_img/pet_bg/e_lv_txt/e_star_go
		public UIClickEvent e_resetBtn; //root/bg/e_content_bg_img/e_reset_btn
		public UIClickEvent e_checkBtn; //root/bg/e_content_bg_img/e_check_btn
		public GameObject e_tabGo; //root/bg/e_tab_go
		public UIClickEvent e_tab1Btn; //root/bg/e_tab_go/e_tab1_btn
		public GameObject e_select1Go; //root/bg/e_tab_go/e_tab1_btn/e_select1_go
		public TextMeshProUGUI e_tab1Txt; //root/bg/e_tab_go/e_tab1_btn/e_tab1_txt
		public GameObject e_red1Go; //root/bg/e_tab_go/e_tab1_btn/e_red1_go
		public UIClickEvent e_tab2Btn; //root/bg/e_tab_go/e_tab2_btn
		public GameObject e_select2Go; //root/bg/e_tab_go/e_tab2_btn/e_select2_go
		public TextMeshProUGUI e_tab2Txt; //root/bg/e_tab_go/e_tab2_btn/e_tab2_txt
		public GameObject e_red2Go; //root/bg/e_tab_go/e_tab2_btn/e_red2_go
		public UIClickEvent e_tab3Btn; //root/bg/e_tab_go/e_tab3_btn
		public GameObject e_select3Go; //root/bg/e_tab_go/e_tab3_btn/e_select3_go
		public TextMeshProUGUI e_tab3Txt; //root/bg/e_tab_go/e_tab3_btn/e_tab3_txt
		public GameObject e_red3Go; //root/bg/e_tab_go/e_tab3_btn/e_red3_go
		public UIClickEvent e_tab4Btn; //root/bg/e_tab_go/e_tab4_btn
		public GameObject e_select4Go; //root/bg/e_tab_go/e_tab4_btn/e_select4_go
		public TextMeshProUGUI e_tab4Txt; //root/bg/e_tab_go/e_tab4_btn/e_tab4_txt
		public GameObject e_red4Go; //root/bg/e_tab_go/e_tab4_btn/e_red4_go
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_resetBtn.AddClickListener(OnResetBtn);
			e_checkBtn.AddClickListener(OnCheckBtn);
			e_tab1Btn.AddClickListener(OnTab1Btn);
			e_tab2Btn.AddClickListener(OnTab2Btn);
			e_tab3Btn.AddClickListener(OnTab3Btn);
			e_tab4Btn.AddClickListener(OnTab4Btn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnResetBtn()
		{
		}
		protected virtual void OnCheckBtn()
		{
		}
		protected virtual void OnTab1Btn()
		{
		}
		protected virtual void OnTab2Btn()
		{
		}
		protected virtual void OnTab3Btn()
		{
		}
		protected virtual void OnTab4Btn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
