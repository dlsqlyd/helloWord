//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class SkillSummonInfoUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/bg/e_title_txt
		public TextMeshProUGUI e_desTxt; //root/bg/e_des_txt
		public TextMeshProUGUI e_curProbabilityTxt; //root/bg/e_cur_probability_txt
		public TextMeshProUGUI e_curProbabilityNumTxt; //root/bg/cur_probability_img/e_cur_probability_num_txt
		public Image e_preLineImg; //root/bg/e_pre_line_img
		public TextMeshProUGUI e_preProbabilityTxt; //root/bg/e_pre_probability_txt
		public Image e_preProbabilityImg; //root/bg/e_pre_probability_img
		public TextMeshProUGUI e_preProbabilityNumTxt; //root/bg/e_pre_probability_img/e_pre_probability_num_txt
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
