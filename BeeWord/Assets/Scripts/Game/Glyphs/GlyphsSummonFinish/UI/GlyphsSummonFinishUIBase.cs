//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GlyphsSummonFinishUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public Image e_titleImg; //root/content/bg/e_title_img
		public TextMeshProUGUI e_titleTxt; //root/content/bg/e_title_txt
		public UIClickEvent e_summon1Btn; //root/content/bg/btn_content/summon1_btn/e_summon1_btn
		public TextMeshProUGUI e_summon1Txt; //root/content/bg/btn_content/summon1_btn/e_summon1_btn/e_summon1_txt
		public UIClickEvent e_summon10Btn; //root/content/bg/btn_content/summon10_btn/e_summon10_btn
		public TextMeshProUGUI e_summon10Txt; //root/content/bg/btn_content/summon10_btn/e_summon10_btn/e_summon10_txt
		public TextMeshProUGUI e_resultSummonTxt; //root/content/bg/btn_content/e_result_summon_txt
		public GameObject e_glyphsSummon10Go; //root/content/bg/e_glyphs_summon10_go
        public GameObject common_res1Cell; //root/content/bg/btn_content/summon1_btn/e_summon1_btn/common_res1_cell
        public TextMeshProUGUI e_freeNumTxt; //root/content/bg/btn_content/summon1_btn/e_summon1_btn/e_free_num_txt
        public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_summon1Btn.AddClickListener(OnSummon1Btn);
			e_summon10Btn.AddClickListener(OnSummon10Btn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnSummon1Btn()
		{
		}
		protected virtual void OnSummon10Btn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
