//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class FossilMainUIBase : BaseUI
	{
		public UIObject e_museumObj; //root/content/e_museum_obj
		public UIObject e_summonObj; //root/content/e_summon_obj
		public UIObject e_bookObj; //root/content/e_book_obj
		public GameObject e_bottomGo; //root/e_bottom_go
		public UIClickEvent e_backBtn; //root/e_bottom_go/btn_back_node/e_back_btn
		public override void Init()
		{
			e_backBtn.AddClickListener(OnBackBtn);
		}
		protected virtual void OnBackBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class FossilMainUIMuseumObjBase : UIObject
	{
		public GameObject e_haveGo; //root/fossil_main_ui/content/e_museum_obj/e_have_go
		public ScrollRect e_uscroll; //root/fossil_main_ui/content/e_museum_obj/e_have_go/e_uscroll
		public GameObject e_noneGo; //root/fossil_main_ui/content/e_museum_obj/e_none_go
		public TextMeshProUGUI e_noneTxt; //root/fossil_main_ui/content/e_museum_obj/e_none_go/none_img/e_none_txt
		public GameObject e_safeGo; //root/fossil_main_ui/content/e_museum_obj/e_safe_go
		public UIClickEvent e_helpBtn; //root/fossil_main_ui/content/e_museum_obj/e_safe_go/e_help_btn
		public TextMeshProUGUI e_titleTxt; //root/fossil_main_ui/content/e_museum_obj/e_safe_go/e_title_txt
		public UIClickEvent e_allTabBtn; //root/fossil_main_ui/content/e_museum_obj/tab_nodes/e_all_tab_btn
		public GameObject e_allTabLightGo; //root/fossil_main_ui/content/e_museum_obj/tab_nodes/e_all_tab_btn/e_all_tab_light_go
		public TextMeshProUGUI e_allTabBtnTxt; //root/fossil_main_ui/content/e_museum_obj/tab_nodes/e_all_tab_btn/e_all_tab_btn_txt
		public GameObject e_allTabBtnRedPointGo; //root/fossil_main_ui/content/e_museum_obj/tab_nodes/e_all_tab_btn/e_all_tab_btn_red_point_go
		public UIClickEvent e_upStarTabBtn; //root/fossil_main_ui/content/e_museum_obj/tab_nodes/e_upStar_tab_btn
		public GameObject e_upStarTabLightGo; //root/fossil_main_ui/content/e_museum_obj/tab_nodes/e_upStar_tab_btn/e_upStar_tab_light_go
		public TextMeshProUGUI e_upStarTabBtnTxt; //root/fossil_main_ui/content/e_museum_obj/tab_nodes/e_upStar_tab_btn/e_upStar_tab_btn_txt
		public GameObject e_upStarTabBtnRedPointGo; //root/fossil_main_ui/content/e_museum_obj/tab_nodes/e_upStar_tab_btn/e_upStar_tab_btn_red_point_go
		public UIClickEvent e_upGradeTabBtn; //root/fossil_main_ui/content/e_museum_obj/tab_nodes/e_upGrade_tab_btn
		public GameObject e_upGradeTabLightGo; //root/fossil_main_ui/content/e_museum_obj/tab_nodes/e_upGrade_tab_btn/e_upGrade_tab_light_go
		public TextMeshProUGUI e_upGradeTabBtnTxt; //root/fossil_main_ui/content/e_museum_obj/tab_nodes/e_upGrade_tab_btn/e_upGrade_tab_btn_txt
		public GameObject e_upGradeTabBtnRedPointGo; //root/fossil_main_ui/content/e_museum_obj/tab_nodes/e_upGrade_tab_btn/e_upGrade_tab_btn_red_point_go
		public override void Init()
		{
			e_helpBtn.AddClickListener(OnHelpBtn);
			e_allTabBtn.AddClickListener(OnAllTabBtn);
			e_upStarTabBtn.AddClickListener(OnUpStarTabBtn);
			e_upGradeTabBtn.AddClickListener(OnUpGradeTabBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnHelpBtn()
		{
		}
		protected virtual void OnAllTabBtn()
		{
		}
		protected virtual void OnUpStarTabBtn()
		{
		}
		protected virtual void OnUpGradeTabBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class FossilMainUISummonObjBase : UIObject
	{
		public UIClickEvent e_summon1Btn; //root/fossil_main_ui/content/e_summon_obj/summon1_btn/e_summon1_btn
		public TextMeshProUGUI e_summon1Txt; //root/fossil_main_ui/content/e_summon_obj/summon1_btn/e_summon1_btn/e_summon1_txt
		public UIClickEvent e_summon10Btn; //root/fossil_main_ui/content/e_summon_obj/summon10_btn/e_summon10_btn
		public TextMeshProUGUI e_summon10Txt; //root/fossil_main_ui/content/e_summon_obj/summon10_btn/e_summon10_btn/e_summon10_txt
		public UIClickEvent e_adBtn; //root/fossil_main_ui/content/e_summon_obj/ad_bg/e_ad_btn
		public TextMeshProUGUI e_adNumTxt; //root/fossil_main_ui/content/e_summon_obj/ad_bg/e_ad_num_txt
		public TextMeshProUGUI e_resultSummonTxt; //root/fossil_main_ui/content/e_summon_obj/e_result_summon_txt
		public GameObject e_safeGo; //root/fossil_main_ui/content/e_summon_obj/e_safe_go
		public TextMeshProUGUI e_titleTxt; //root/fossil_main_ui/content/e_summon_obj/e_safe_go/e_title_txt
		public TextMeshProUGUI e_descTxt; //root/fossil_main_ui/content/e_summon_obj/e_safe_go/e_desc_txt
		public UIClickEvent e_helpBtn; //root/fossil_main_ui/content/e_summon_obj/e_safe_go/e_help_btn
		public Image e_languageImg; //root/fossil_main_ui/content/e_summon_obj/e_safe_go/e_language_img
		public TextMeshProUGUI e_freeNumTxt; //root/fossil_main_ui/content/e_summon_obj/e_free_num_txt
        public override void Init()
		{
			e_summon1Btn.AddClickListener(OnSummon1Btn);
			e_summon10Btn.AddClickListener(OnSummon10Btn);
			e_adBtn.AddClickListener(OnAdBtn);
			e_helpBtn.AddClickListener(OnHelpBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnSummon1Btn()
		{
		}
		protected virtual void OnSummon10Btn()
		{
		}
		protected virtual void OnAdBtn()
		{
		}
		protected virtual void OnHelpBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class FossilMainUIBookObjBase : UIObject
	{
		public GameObject e_safeGo; //root/fossil_main_ui/content/e_book_obj/e_safe_go
		public UIClickEvent e_helpBtn; //root/fossil_main_ui/content/e_book_obj/e_safe_go/e_help_btn
		public TextMeshProUGUI e_titleTxt; //root/fossil_main_ui/content/e_book_obj/e_safe_go/e_title_txt
		public REScrollRectBase e_scroll; //root/fossil_main_ui/content/e_book_obj/e_scroll
		public BaseCell e_cell; //root/fossil_main_ui/content/e_book_obj/e_scroll/viewport/content/e_cell
		public override void Init()
		{
			e_helpBtn.AddClickListener(OnHelpBtn);
			e_scroll.SetOnInstantiateCellAction(OnScrollInit);
			e_scroll.SetRefreshAction(OnScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnHelpBtn()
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
	public class FossilMainUICellBase : BaseCell
	{
		public GameObject e_normalBgGo; //root/fossil_main_ui/content/e_book_obj/e_scroll/viewport/content/e_cell/e_normal_bg_go
		public GameObject e_lightBgGo; //root/fossil_main_ui/content/e_book_obj/e_scroll/viewport/content/e_cell/e_light_bg_go
		public TextMeshProUGUI e_titleTxt; //root/fossil_main_ui/content/e_book_obj/e_scroll/viewport/content/e_cell/e_title_txt
		public RectTransform e_fossilNodeRtf; //root/fossil_main_ui/content/e_book_obj/e_scroll/viewport/content/e_cell/e_fossil_node_rtf
		public TextMeshProUGUI e_condition1Txt; //root/fossil_main_ui/content/e_book_obj/e_scroll/viewport/content/e_cell/desc_layout/e_condition_1_txt
		public TextMeshProUGUI e_condition1TitleTxt; //root/fossil_main_ui/content/e_book_obj/e_scroll/viewport/content/e_cell/desc_layout/e_condition_1_txt/e_condition_1_title_txt
		public TextMeshProUGUI e_condition2Txt; //root/fossil_main_ui/content/e_book_obj/e_scroll/viewport/content/e_cell/desc_layout/e_condition_2_txt
		public TextMeshProUGUI e_condition2TitleTxt; //root/fossil_main_ui/content/e_book_obj/e_scroll/viewport/content/e_cell/desc_layout/e_condition_2_txt/e_condition_2_title_txt
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
