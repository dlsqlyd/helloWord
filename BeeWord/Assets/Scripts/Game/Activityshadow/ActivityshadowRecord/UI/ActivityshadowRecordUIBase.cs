//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityshadowRecordUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/e_title_txt
		public GameObject e_recordGo; //root/e_record_go
		public UIState e_recordSelectState; //root/e_record_go/e_record_select_state
		public UIClickEvent e_totalBtn; //root/e_record_go/e_record_select_state/e_total_btn
		public UIClickEvent e_personalBtn; //root/e_record_go/e_record_select_state/e_personal_btn
		public UIObject e_recordPersonalObj; //root/e_record_go/e_record_personal_obj
		public UIObject e_recordTotalObj; //root/e_record_go/e_record_total_obj
		public UIObject e_assistObj; //root/e_assist_obj
		public UIState e_selectState; //root/e_select_state
		public UIClickEvent e_assistBtn; //root/e_select_state/e_assist_btn
		public UIClickEvent e_recordBtn; //root/e_select_state/e_record_btn
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_totalBtn.AddClickListener(OnTotalBtn);
			e_personalBtn.AddClickListener(OnPersonalBtn);
			e_assistBtn.AddClickListener(OnAssistBtn);
			e_recordBtn.AddClickListener(OnRecordBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnTotalBtn()
		{
		}
		protected virtual void OnPersonalBtn()
		{
		}
		protected virtual void OnAssistBtn()
		{
		}
		protected virtual void OnRecordBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class ActivityshadowRecordUIRecordPersonalObjBase : UIObject
	{
		public GameObject e_noRecordeGo; //root/activityshadow_record_ui/e_record_go/e_record_personal_obj/e_no_recorde_go
		public TextMeshProUGUI e_noRecordTxt; //root/activityshadow_record_ui/e_record_go/e_record_personal_obj/e_no_recorde_go/nodata_panel/dialog_bg/e_no_record_txt
		public REScrollRectBase e_recordPersonalScroll; //root/activityshadow_record_ui/e_record_go/e_record_personal_obj/e_record_personal_scroll
		public BaseCell e_recordPersonalCell; //root/activityshadow_record_ui/e_record_go/e_record_personal_obj/e_record_personal_scroll/viewport/content/e_record_personal_cell
		public override void Init()
		{
			e_recordPersonalScroll.SetOnInstantiateCellAction(OnRecordPersonalScrollInit);
			e_recordPersonalScroll.SetRefreshAction(OnRecordPersonalScrollRefresh);
		}
		protected virtual void OnRecordPersonalScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnRecordPersonalScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}

	public class ActivityshadowRecordUIAssistObjBase : UIObject
	{
		public UIClickEvent e_helpBtn; //root/activityshadow_record_ui/e_assist_obj/e_help_btn
		public GameObject e_noAssistGo; //root/activityshadow_record_ui/e_assist_obj/e_no_assist_go
		public TextMeshProUGUI e_noAssistTxt; //root/activityshadow_record_ui/e_assist_obj/e_no_assist_go/nodata_panel/dialog_bg/e_no_assist_txt
		public REScrollRectBase e_assistScroll; //root/activityshadow_record_ui/e_assist_obj/e_assist_scroll
		public BaseCell e_assistCell; //root/activityshadow_record_ui/e_assist_obj/e_assist_scroll/viewport/content/e_assist_cell
		public TextMeshProUGUI e_assistNumTxt; //root/activityshadow_record_ui/e_assist_obj/e_assist_num_txt
		public override void Init()
		{
			e_helpBtn.AddClickListener(OnHelpBtn);
			e_assistScroll.SetOnInstantiateCellAction(OnAssistScrollInit);
			e_assistScroll.SetRefreshAction(OnAssistScrollRefresh);
		}
		protected virtual void OnHelpBtn()
		{
		}
		protected virtual void OnAssistScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnAssistScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class ActivityshadowRecordUIRecordPersonalCellBase : BaseCell
	{
		public GameObject e_victoryGo; //root/activityshadow_record_ui/e_record_go/e_record_personal_obj/e_record_personal_scroll/viewport/content/e_record_personal_cell/e_victory_go
		public TextMeshProUGUI e_victoryTxt; //root/activityshadow_record_ui/e_record_go/e_record_personal_obj/e_record_personal_scroll/viewport/content/e_record_personal_cell/e_victory_go/e_victory_txt
		public GameObject e_defeatGo; //root/activityshadow_record_ui/e_record_go/e_record_personal_obj/e_record_personal_scroll/viewport/content/e_record_personal_cell/e_defeat_go
		public TextMeshProUGUI e_defeatTxt; //root/activityshadow_record_ui/e_record_go/e_record_personal_obj/e_record_personal_scroll/viewport/content/e_record_personal_cell/e_defeat_go/e_defeat_txt
		public UIClickEvent e_headBtn; //root/activityshadow_record_ui/e_record_go/e_record_personal_obj/e_record_personal_scroll/viewport/content/e_record_personal_cell/head_bg_img/e_head_btn
		public TextMeshProUGUI e_descTxt; //root/activityshadow_record_ui/e_record_go/e_record_personal_obj/e_record_personal_scroll/viewport/content/e_record_personal_cell/e_desc_txt
		public TextMeshProUGUI e_lvTxt; //root/activityshadow_record_ui/e_record_go/e_record_personal_obj/e_record_personal_scroll/viewport/content/e_record_personal_cell/e_lv_txt
		public virtual void Init()
		{
			e_headBtn.AddClickListener(OnHeadBtn);
		}
		protected virtual void OnHeadBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
	public class ActivityshadowRecordUIRecordTotalCellBase : BaseCell
	{
		public TextMeshProUGUI e_victoryTxt; //root/activityshadow_record_ui/e_record_go/e_record_total_obj/e_record_total_scroll/viewport/content/e_record_total_cell/e_victory_txt
		public UIClickEvent e_leftHeadBtn; //root/activityshadow_record_ui/e_record_go/e_record_total_obj/e_record_total_scroll/viewport/content/e_record_total_cell/head_bg_img/e_left_head_btn
		public TextMeshProUGUI e_leftLvTxt; //root/activityshadow_record_ui/e_record_go/e_record_total_obj/e_record_total_scroll/viewport/content/e_record_total_cell/head_bg_img/e_left_lv_txt
		public TextMeshProUGUI e_leftNameTxt; //root/activityshadow_record_ui/e_record_go/e_record_total_obj/e_record_total_scroll/viewport/content/e_record_total_cell/e_left_name_txt
		public TextMeshProUGUI e_descTxt; //root/activityshadow_record_ui/e_record_go/e_record_total_obj/e_record_total_scroll/viewport/content/e_record_total_cell/e_desc_txt
		public UIClickEvent e_rightHeadBtn; //root/activityshadow_record_ui/e_record_go/e_record_total_obj/e_record_total_scroll/viewport/content/e_record_total_cell/head_bg_img/e_right_head_btn
		public TextMeshProUGUI e_rightLvTxt; //root/activityshadow_record_ui/e_record_go/e_record_total_obj/e_record_total_scroll/viewport/content/e_record_total_cell/head_bg_img/e_right_lv_txt
		public TextMeshProUGUI e_defeatTxt; //root/activityshadow_record_ui/e_record_go/e_record_total_obj/e_record_total_scroll/viewport/content/e_record_total_cell/e_defeat_txt
		public TextMeshProUGUI e_rightNameTxt; //root/activityshadow_record_ui/e_record_go/e_record_total_obj/e_record_total_scroll/viewport/content/e_record_total_cell/e_right_name_txt
		public CircleImage circleImageLeft;
		public CircleImage circleImageRight;
		public virtual void Init()
		{
			e_leftHeadBtn.AddClickListener(OnLeftHeadBtn);
			e_rightHeadBtn.AddClickListener(OnRightHeadBtn);
		}
		protected virtual void OnLeftHeadBtn()
		{
		}
		protected virtual void OnRightHeadBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
	public class ActivityshadowRecordUIAssistCellBase : BaseCell
	{
		public TextMeshProUGUI e_nameTxt; //root/activityshadow_record_ui/e_assist_obj/e_assist_scroll/viewport/content/e_assist_cell/e_name_txt
		public UIClickEvent e_detailBtn; //root/activityshadow_record_ui/e_assist_obj/e_assist_scroll/viewport/content/e_assist_cell/e_detail_btn
		public TextMeshProUGUI e_areaTxt; //root/activityshadow_record_ui/e_assist_obj/e_assist_scroll/viewport/content/e_assist_cell/e_area_txt
		public TextMeshProUGUI e_playerTxt; //root/activityshadow_record_ui/e_assist_obj/e_assist_scroll/viewport/content/e_assist_cell/e_player_txt
		public GameObject e_monsterGo; //root/activityshadow_record_ui/e_assist_obj/e_assist_scroll/viewport/content/e_assist_cell/e_monster_go
		public GameObject e_characterGo; //root/activityshadow_record_ui/e_assist_obj/e_assist_scroll/viewport/content/e_assist_cell/e_character_go
		public RESlider e_hpSlider; //root/activityshadow_record_ui/e_assist_obj/e_assist_scroll/viewport/content/e_assist_cell/e_hp_slider
		public TextMeshProUGUI e_hpTxt; //root/activityshadow_record_ui/e_assist_obj/e_assist_scroll/viewport/content/e_assist_cell/e_hp_txt
		public GameObject e_markGo; //root/activityshadow_record_ui/e_assist_obj/e_assist_scroll/viewport/content/e_assist_cell/e_mark_go
		public TextMeshProUGUI e_markTxt; //root/activityshadow_record_ui/e_assist_obj/e_assist_scroll/viewport/content/e_assist_cell/e_mark_go/e_mark_txt
		public TextMeshProUGUI e_timeTxt; //root/activityshadow_record_ui/e_assist_obj/e_assist_scroll/viewport/content/e_assist_cell/e_time_txt
		public UIClickEvent e_assistBtn; //root/activityshadow_record_ui/e_assist_obj/e_assist_scroll/viewport/content/e_assist_cell/e_assist_btn
		public TextMeshProUGUI e_assistTxt; //root/activityshadow_record_ui/e_assist_obj/e_assist_scroll/viewport/content/e_assist_cell/e_assist_btn/e_assist_txt
		public TextMeshProUGUI e_powerTxt;
		public Image powerImg;
		public virtual void Init()
		{
			e_detailBtn.AddClickListener(OnDetailBtn);
			e_assistBtn.AddClickListener(OnAssistBtn);
		}
		protected virtual void OnDetailBtn()
		{
		}

		protected virtual void OnAssistBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
	
	public class ActivityshadowRecordUIRecordTotalObjBase : UIObject
	{
		public GameObject e_noRecordeGo; //root/activityshadow_record_ui/e_record_go/e_record_total_obj/e_no_recorde_go
		public TextMeshProUGUI e_noRecordTxt; //root/activityshadow_record_ui/e_record_go/e_record_total_obj/e_no_recorde_go/nodata_panel/dialog_bg/e_no_record_txt
		public REScrollRectBase e_recordTotalScroll; //root/activityshadow_record_ui/e_record_go/e_record_total_obj/e_record_total_scroll
		public BaseCell e_recordTotalCell; //root/activityshadow_record_ui/e_record_go/e_record_total_obj/e_record_total_scroll/viewport/content/e_record_total_cell
		public override void Init()
		{
			e_recordTotalScroll.SetOnInstantiateCellAction(OnRecordTotalScrollInit);
			e_recordTotalScroll.SetRefreshAction(OnRecordTotalScrollRefresh);
		}
		protected virtual void OnRecordTotalScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnRecordTotalScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
}
