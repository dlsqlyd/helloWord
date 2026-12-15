//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class SkillSummonResultUIBase : BaseUI
	{
		public TextMeshProUGUI e_titleTxt; //root/middle/titlebg/e_title_txt
		public REScrollRectBase e_Scroll;		
		public TextMeshProUGUI e_summonFreeCountTxt; //root/bottom/e_summon_free_count_txt
		public UIClickEvent e_oneSummonBtn; //root/bottom/e_one_summon_btn
		public TextMeshProUGUI e_oneSummonBtnTxt; //root/bottom/e_one_summon_btn/e_one_summon_btn_txt
		public UIClickEvent e_tenSummonBtn; //root/bottom/e_ten_summon_btn
		public TextMeshProUGUI e_tenSummonBtnTxt; //root/bottom/e_ten_summon_btn/e_ten_summon_btn_txt
		public UIClickEvent e_closeBtn;
		public TextMeshProUGUI e_oneSummonBtnFreeTxt;
		public CommonConsume2Obj e_oneConsume;
		public CommonConsume2Obj e_tenConsume;
		public CommonResObj e_topConsume1;
		public CommonResObj e_topConsume2;
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_oneSummonBtn.AddClickListener(OnOneSummonBtn);
			e_tenSummonBtn.AddClickListener(OnTenSummonBtn);
		}
		protected virtual void OnOneSummonBtn()
		{
		}
		protected virtual void OnTenSummonBtn()
		{
		}
		public override void Refresh()
		{
		}
		protected virtual void OnCloseBtn()
		{
		}

	}
	public class SkillSummonResultUICellObjBase : BaseCell
	{
		public Image e_qualityBgImg; //root/skill_summon_result_ui/middle/content/e_cell_obj/e_quality_bg_img
		public Image e_typeBgImg; //root/skill_summon_result_ui/middle/content/e_cell_obj/e_type_bg_img
		public Image e_IconImg; 
		public Image e_headBgImg; //root/skill_summon_result_ui/middle/content/e_cell_obj/e_head_bg_img
		public TextMeshProUGUI e_numTxt; //root/skill_summon_result_ui/middle/content/e_cell_obj/e_num_txt
		public UIClickEvent e_skillClickBtn; //root/skill_summon_result_ui/middle/content/e_cell_obj/e_skill_click_btn
		public void Init()
		{
			e_skillClickBtn.AddClickListener(OnSkillClickBtn);
		}
		protected virtual void OnSkillClickBtn()
		{
		}
		public  void Refresh()
		{
		}

	}
}
