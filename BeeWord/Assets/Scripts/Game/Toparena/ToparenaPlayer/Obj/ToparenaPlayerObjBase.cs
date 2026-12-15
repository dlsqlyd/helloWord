//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ToparenaPlayerObjBase : UIObject
	{
		public Image e_lightImg; //root/rank_img_node/e_light_img
		public GameObject e_rankBgGo; //root/rank_img_node/e_rank_bg_go
		public GameObject e_rank1Go; //root/rank_num_bg/e_rank_1_go
		public GameObject e_rank2Go; //root/rank_num_bg/e_rank_2_go
		public GameObject e_rank3Go; //root/rank_num_bg/e_rank_3_go
		public GameObject e_rank4Go; //root/rank_num_bg/e_rank_4_go
		public TextMeshProUGUI e_rankTxt; //root/rank_num_bg/e_rank_txt
		public TextMeshProUGUI e_nameTxt; //root/e_name_txt
		public TextMeshProUGUI e_titleTxt; //root/e_title_txt
		public TextMeshProUGUI e_guildTxt; //root/e_guild_txt
		public TextMeshProUGUI e_powerTxt; //root/power_icon/e_power_txt
		public TextMeshProUGUI e_levelTxt; //root/e_level_txt
		public TextMeshProUGUI e_serverTxt; //root/detail_node/e_server_txt
		public TextMeshProUGUI e_scoreTxt; //root/detail_node/GameObject/e_score_txt
		public UIClickEvent e_clickBtn; //root/e_click_btn
		public UIClickEvent e_challengeBtn; //root/challenge_btn/e_challenge_btn
		public TextMeshProUGUI e_challengeBtnTxt; //root/challenge_btn/e_challenge_btn/e_challenge_btn_txt
		public override void Init()
		{
			e_clickBtn.AddClickListener(OnClickBtn);
			e_challengeBtn.AddClickListener(OnChallengeBtn);
		}
		protected virtual void OnClickBtn()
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
