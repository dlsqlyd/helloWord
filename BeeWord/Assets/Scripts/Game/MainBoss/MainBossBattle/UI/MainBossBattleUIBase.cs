//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class MainBossBattleUIBase : BaseUI
	{
		public GameObject e_safeGo; //root/e_safe_go
		public TextMeshProUGUI e_bossNameTxt; //root/e_safe_go/boss_info/e_boss_name_txt
		public UIObject e_buffsObj; //root/e_safe_go/boss_info/e_buffs_obj
		public GameObject e_invasionGo; //root/e_safe_go/boss_info/e_invasion_go
		public TextMeshProUGUI e_invasionBoxFloorTxt; //root/e_safe_go/boss_info/e_invasion_go/e_invasion_box_floor_txt
		public UIClickEvent e_tipsBtn; //root/e_safe_go/boss_info/e_tips_btn
		public TextMeshProUGUI e_tipsBtnTxt; //root/e_safe_go/boss_info/e_tips_btn/e_tips_btn_txt
		public TextMeshProUGUI e_battleTimeTxt; //root/e_safe_go/battle_time/e_battle_time_txt
		public UIClickEvent e_chatBtn; //root/bottom_node/e_chat_btn
		public UIClickEvent e_autoBtn; //root/bottom_node/e_auto_btn
		public GameObject e_autoLockGo; //root/bottom_node/e_auto_btn/e_autoLock_go
		public TextMeshProUGUI e_autoBtnTxt; //root/bottom_node/e_auto_btn/e_auto_btn_txt
		public UIClickEvent e_speedBtn; //root/bottom_node/e_speed_btn
		public GameObject e_speed1BtnGo; //root/bottom_node/e_speed_btn/e_speed1_btn_go
		public GameObject e_speed2BtnGo; //root/bottom_node/e_speed_btn/e_speed2_btn_go
		public GameObject e_speed3BtnGo; //root/bottom_node/e_speed_btn/e_speed3_btn_go
		public TextMeshProUGUI e_skillsTitleTxt; //root/bottom_node/e_skills_title_txt
		public UIClickEvent e_backBtn; //root/e_back_btn
		public override void Init()
		{
			e_tipsBtn.AddClickListener(OnTipsBtn);
			e_chatBtn.AddClickListener(OnChatBtn);
			e_autoBtn.AddClickListener(OnAutoBtn);
			e_speedBtn.AddClickListener(OnSpeedBtn);
			e_backBtn.AddClickListener(OnBackBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnTipsBtn()
		{
		}
		protected virtual void OnChatBtn()
		{
		}
		protected virtual void OnAutoBtn()
		{
		}
		protected virtual void OnSpeedBtn()
		{
		}
		protected virtual void OnBackBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class MainBossBattleUIBuffsObjBase : UIObject
	{
		public override void Init()
		{
		}
		public override void Refresh()
		{
		}

	}
}
