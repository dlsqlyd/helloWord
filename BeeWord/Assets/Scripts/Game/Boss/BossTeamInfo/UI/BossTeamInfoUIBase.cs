//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class BossTeamInfoUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public Image e_bgImg; //root/bg/e_bg_img
		public GameObject e_monsterGo; //root/e_monster_go
		public TextMeshProUGUI e_monsterLvTxt; //root/monsterinfo_go/e_monster_lv_txt
		public UIClickEvent e_monsterInfoBtn; //root/monsterinfo_go/e_monster_info_btn
		public UIClickEvent e_monsterBtn; //root/e_monster_btn
		public TextMeshProUGUI e_titleTxt; //root/e_title_txt
		public UIClickEvent e_shareBtn; //root/e_share_btn
		public TextMeshProUGUI e_modeTitleTxt; //root/tips/team_mode/e_mode_title_txt
		public TextMeshProUGUI e_modeTxt; //root/tips/team_mode/e_mode_txt
		public GameObject e_tagGo; //root/tips/team_mode/e_tag_go
		public GameObject e_passwordGo; //root/tips/e_password_go
		public TextMeshProUGUI e_passwordTitleTxt; //root/tips/e_password_go/e_password_title_txt
		public TextMeshProUGUI e_passwordTxt; //root/tips/e_password_go/e_password_txt
		public UIClickEvent e_copyBtn; //root/tips/e_password_go/e_copy_btn
		public UIClickEvent e_leaveBtn; //root/tips/leave_btn/e_leave_btn
		public TextMeshProUGUI e_leaveTxt; //root/tips/leave_btn/e_leave_btn/e_leave_txt
		public UIClickEvent e_challengeBtn; //root/tips/challenge_btn/e_challenge_btn
		public TextMeshProUGUI e_challengeTxt; //root/tips/challenge_btn/e_challenge_btn/e_challenge_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_monsterInfoBtn.AddClickListener(OnMonsterInfoBtn);
			e_monsterBtn.AddClickListener(OnMonsterBtn);
			e_shareBtn.AddClickListener(OnShareBtn);
			e_copyBtn.AddClickListener(OnCopyBtn);
			e_leaveBtn.AddClickListener(OnLeaveBtn);
			e_challengeBtn.AddClickListener(OnChallengeBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnMonsterInfoBtn()
		{
		}
		protected virtual void OnMonsterBtn()
		{
		}
		protected virtual void OnShareBtn()
		{
		}
		protected virtual void OnCopyBtn()
		{
		}
		protected virtual void OnLeaveBtn()
		{
		}
		protected virtual void OnChallengeBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
