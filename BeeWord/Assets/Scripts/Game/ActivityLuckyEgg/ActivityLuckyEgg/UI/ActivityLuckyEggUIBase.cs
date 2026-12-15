//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityLuckyEggUIBase : BaseUI
	{
		public TextMeshProUGUI e_descTxt; //root/content/e_desc_txt
		public TextMeshProUGUI e_rewardTitleTxt; //root/content/reward_node/e_reward_title_txt
		public TextMeshProUGUI e_rewardTipsTxt; //root/content/reward_node/e_reward_tips_txt
		public TextMeshProUGUI e_eggTipsTxt; //root/content/eggs_node/e_egg_tips_txt
		public GameObject e_safeGo; //root/e_safe_go
		public TextMeshProUGUI e_titleTxt; //root/e_safe_go/e_title_txt
		public UIClickEvent e_helpBtn; //root/e_safe_go/e_help_btn
		public RectTransform e_timeNodeRtf; //root/e_safe_go/e_time_node_rtf
		public TextMeshProUGUI e_timeTxt; //root/e_safe_go/e_time_node_rtf/e_time_txt
		public UIClickEvent e_backBtn; //root/bg_bottom_1/e_back_btn
		public override void Init()
		{
			e_helpBtn.AddClickListener(OnHelpBtn);
			e_backBtn.AddClickListener(OnBackBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnHelpBtn()
		{
		}
		protected virtual void OnBackBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
