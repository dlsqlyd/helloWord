//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GlyphsSummonUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/bg/e_title_txt
		public TextMeshProUGUI e_descTxt; //root/bg/e_desc_txt
		public UIClickEvent e_tipsBtn; //root/bg/e_tips_btn
		public UIClickEvent e_summon1Btn; //root/bg/summon1_btn/e_summon1_btn
		public TextMeshProUGUI e_summon1Txt; //root/bg/summon1_btn/e_summon1_btn/e_summon1_txt
		public UIClickEvent e_summon10Btn; //root/bg/summon10_btn/e_summon10_btn
		public TextMeshProUGUI e_summon10Txt; //root/bg/summon10_btn/e_summon10_btn/e_summon10_txt
		public UIClickEvent e_adBtn; //root/bg/ad_bg/e_ad_btn
		public TextMeshProUGUI e_adNumTxt; //root/bg/ad_bg/e_ad_num_txt
		public TextMeshProUGUI e_resultSummonTxt; //root/bg/e_result_summon_txt
		public UIClickEvent e_svipGoBtn; //root/bg/e_svip_go_btn
		public TextMeshProUGUI e_svipGoTxt; //root/bg/e_svip_go_btn/e_svip_go_txt
		public GameObject common_res1Cell; //root/bg/common_res1_cell
		public TextMeshProUGUI e_freeNumTxt; //root/bg/e_free_num_txt
        public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_tipsBtn.AddClickListener(OnTipsBtn);
			e_summon1Btn.AddClickListener(OnSummon1Btn);
			e_summon10Btn.AddClickListener(OnSummon10Btn);
			e_adBtn.AddClickListener(OnAdBtn);
			e_svipGoBtn.AddClickListener(OnSvipGoBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnTipsBtn()
		{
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
		protected virtual void OnSvipGoBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
