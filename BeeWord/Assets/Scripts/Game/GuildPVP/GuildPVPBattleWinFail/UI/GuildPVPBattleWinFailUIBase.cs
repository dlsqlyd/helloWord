#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GuildPVPBattleWinFailUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/bg/e_close_btn
		public GameObject e_winGo; //root/bg/title_img1/e_win_go
		public Image e_winTitleImg; //root/bg/title_img1/e_win_go/e_win_title_img
		public GameObject e_failGo; //root/bg/title_img1/e_fail_go
		public Image e_failTitleImg; //root/bg/title_img1/e_fail_go/e_fail_title_img
		public GameObject e_damageGo; //root/bg/e_damage_go
		public TextMeshProUGUI e_tipsTxt; //root/bg/e_damage_go/e_tips_txt
		public RectTransform e_damageLayoutRtf; //root/bg/e_damage_go/e_damage_layout_rtf
		public GameObject e_scoreIconGo; //root/bg/e_damage_go/e_damage_layout_rtf/e_score_icon_go
		public TextMeshProUGUI e_scoreValueTxt; //root/bg/e_damage_go/e_damage_layout_rtf/e_score_value_txt
		public TextMeshProUGUI e_rewardTitleTxt; //root/bg/rewards_node/e_reward_title_txt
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

#endif  // [disabled]
