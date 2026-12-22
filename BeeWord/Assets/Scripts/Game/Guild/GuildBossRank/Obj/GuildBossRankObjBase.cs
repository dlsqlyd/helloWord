#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本

using Qd.Proto;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GuildBossRankObjBase : UIObject
	{
		public GameObject e_rankGo; //root/e_rank_go
		public TextMeshProUGUI e_rankTxt; //root/e_rank_go/e_rank_txt
		public Image e_flagImg; //root/e_flag_img
		public Image e_patternImg; //root/e_flag_img/e_pattern_img
		public TextMeshProUGUI e_guildNameTxt; //root/e_flag_img/e_guild_name_txt
		public Image e_skillImg; //root/rewardScrollView/Viewport/Content/reward_cell/reward/click/skill_img_bg/e_skill_img
		public TextMeshProUGUI e_bossGradeTxt; //root/e_boss_grade_txt
		public TextMeshProUGUI e_bossGradeNumTxt; //root/e_boss_grade_txt/e_boss_grade_num_txt
		public TextMeshProUGUI e_dmgTxt; //root/e_dmg_txt
		public TextMeshProUGUI e_dmgNumTxt; //root/e_dmg_txt/e_dmg_num_txt
		public override void Init()
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
