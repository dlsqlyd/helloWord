//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class FossilSummonResultUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public UIClickEvent e_summon1Btn; //root/content/bottom_btns/summon1_btn/e_summon1_btn
		public TextMeshProUGUI e_summon1Txt; //root/content/bottom_btns/summon1_btn/e_summon1_btn/e_summon1_txt
		public UIClickEvent e_summon10Btn; //root/content/bottom_btns/summon10_btn/e_summon10_btn
		public TextMeshProUGUI e_summon10Txt; //root/content/bottom_btns/summon10_btn/e_summon10_btn/e_summon10_txt
		public TextMeshProUGUI e_resultSummonTxt; //root/content/bottom_btns/e_result_summon_txt
		public TextMeshProUGUI e_titleTxt; //root/content/e_title_txt
		public Image e_titleImg; //root/content/e_title_img
		public GameObject e_oneResultGo; //root/content/result_node/e_one_result_go
		public GameObject e_tenResultGo; //root/content/result_node/e_ten_result_go
        public TextMeshProUGUI e_freeNumTxt; //root/contentbg/bottom_btns/summon1_btn/e_summon1_btn/e_free_num_txt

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
