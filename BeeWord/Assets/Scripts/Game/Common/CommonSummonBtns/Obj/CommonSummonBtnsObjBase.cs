#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class CommonSummonBtnsObjBase : UIObject
	{
		public UIClickEvent e_adsBtn; //root/e_ads_btn
		public TextMeshProUGUI e_adsCountTxt; //root/e_ads_btn/e_ads_count_txt
		public GameObject e_adsBtnRedPointGo; //root/e_ads_btn/e_ads_btn_red_point_go
		public TextMeshProUGUI e_freeRemainTimeTxt; //root/e_free_remain_time_txt
		public UIClickEvent e_summonOneBtn; //root/summon_one_btn/e_summon_one_btn
		public TextMeshProUGUI e_summonOneBtnTxt; //root/summon_one_btn/e_summon_one_btn/e_summon_one_btn_txt
		public TextMeshProUGUI e_summonOneFreeTxt; //root/summon_one_btn/e_summon_one_btn/e_summon_one_free_txt
		public GameObject e_oneBtnRedPointGo; //root/summon_one_btn/e_one_btn_red_point_go
		public UIClickEvent e_summonTenBtn; //root/summon_ten_btn/e_summon_ten_btn
		public TextMeshProUGUI e_summonTenBtnTxt; //root/summon_ten_btn/e_summon_ten_btn/e_summon_ten_btn_txt
		public GameObject e_tenBtnRedPointGo; //root/summon_ten_btn/e_ten_btn_red_point_go
		public RectTransform e_fiftyRtf; //root/summon_ten_btn/e_fifty_rtf
		public UIClickEvent e_fifitySelectBtn; //root/summon_ten_btn/e_fifty_rtf/e_fifity_select_btn
		public GameObject e_fifitySelectMarkGo; //root/summon_ten_btn/e_fifty_rtf/e_fifity_select_btn/e_fifity_select_mark_go
		public TextMeshProUGUI e_fiftyTipsTxt; //root/summon_ten_btn/e_fifty_rtf/e_fifty_tips_txt
		public override void Init()
		{
			e_adsBtn.AddClickListener(OnAdsBtn);
			e_summonOneBtn.AddClickListener(OnSummonOneBtn);
			e_summonTenBtn.AddClickListener(OnSummonTenBtn);
			e_fifitySelectBtn.AddClickListener(OnFifitySelectBtn);
		}
		protected virtual void OnAdsBtn()
		{
		}
		protected virtual void OnSummonOneBtn()
		{
		}
		protected virtual void OnSummonTenBtn()
		{
		}
		protected virtual void OnFifitySelectBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
