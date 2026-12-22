#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GuildPVPFightMainUIBase : BaseUI
	{
		public GameObject e_safeGo; //root/e_safe_go
		public UIClickEvent e_tipsBtn; //root/e_safe_go/topBg/e_tips_btn
		public TextMeshProUGUI e_titleTxt; //root/e_safe_go/topBg/e_title_txt
		public TextMeshProUGUI e_timeTitleTxt; //root/e_safe_go/topBg/time_node/bg/e_time_title_txt
		public TextMeshProUGUI e_timeTxt; //root/e_safe_go/topBg/time_node/bg/e_time_txt
		public TextMeshProUGUI e_enemyNameTitleTxt; //root/e_safe_go/topBg/layout/guildName/bg/e_enemy_name_title_txt
		public TextMeshProUGUI e_enemyNameTxt; //root/e_safe_go/topBg/layout/guildName/bg/e_enemy_name_txt
		public TextMeshProUGUI e_enemyGuildIdTitleTxt; //root/e_safe_go/topBg/layout/info/id/bg/e_enemy_guild_id_title_txt
		public TextMeshProUGUI e_enemyGuildIdTxt; //root/e_safe_go/topBg/layout/info/id/bg/e_enemy_guild_id_txt
		public TextMeshProUGUI e_enemyLvTitleTxt; //root/e_safe_go/topBg/layout/info/lv/bg/e_enemy_lv_title_txt
		public TextMeshProUGUI e_enemyLvTxt; //root/e_safe_go/topBg/layout/info/lv/bg/e_enemy_lv_txt
		public TextMeshProUGUI e_enemyDefeatTitleTxt; //root/e_safe_go/topBg/layout/info2/defeatNum/bg/e_enemy_defeat_title_txt
		public TextMeshProUGUI e_enemyDefeatTxt; //root/e_safe_go/topBg/layout/info2/defeatNum/bg/e_enemy_defeat_txt
		public TextMeshProUGUI e_enemyServerTitleTxt; //root/e_safe_go/topBg/layout/info2/server/bg/e_enemy_server_title_txt
		public TextMeshProUGUI e_enemyServerTxt; //root/e_safe_go/topBg/layout/info2/server/bg/e_enemy_server_txt
		public TextMeshProUGUI e_enemyPlayerTitleTxt; //root/e_safe_go/topBg/line/e_enemy_player_title_txt
		public TextMeshProUGUI e_enemyScoreTitleTxt; //root/e_safe_go/topBg/score/bg/e_enemy_score_title_txt
		public TextMeshProUGUI e_enemyScoreTxt; //root/e_safe_go/topBg/score/bg/layout/e_enemy_score_txt
		public UIClickEvent e_tipPanelBtn; //root/e_safe_go/topBg/e_tip_panel_btn
		public Image e_selectFlagImg; //root/e_safe_go/topBg/e_tip_panel_btn/select_bg/e_select_flag_img
		public TextMeshProUGUI e_selectTipTxt; //root/e_safe_go/topBg/e_tip_panel_btn/e_select_tip_txt
		public UIClickEvent e_closeBtn; //root/bottom/e_close_btn
		public TextMeshProUGUI e_tipsTxt; //root/bottom/e_tips_txt
		public override void Init()
		{
			e_tipsBtn.AddClickListener(OnTipsBtn);
			e_tipPanelBtn.AddClickListener(OnTipPanelBtn);
			e_closeBtn.AddClickListener(OnCloseBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnTipsBtn()
		{
		}
		protected virtual void OnTipPanelBtn()
		{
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
