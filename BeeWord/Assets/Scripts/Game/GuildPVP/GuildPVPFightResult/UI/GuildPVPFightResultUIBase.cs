#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GuildPVPFightResultUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/e_title_txt
		public RectTransform e_pet1NodeRtf; //root/e_pet_1_node_rtf
		public RectTransform e_pet2NodeRtf; //root/e_pet_2_node_rtf
		public GameObject e_streakGo; //root/e_streak_go
		public TextMeshProUGUI e_streakTxt; //root/e_streak_go/e_streak_txt
		public TextMeshProUGUI e_tips1Txt; //root/e_tips1_txt
		public TextMeshProUGUI e_tips2Txt; //root/e_tips2_txt
		public TextMeshProUGUI e_myScoreTitleTxt; //root/myScore/bg/e_my_score_title_txt
		public TextMeshProUGUI e_myScoreTxt; //root/myScore/bg/layout/e_my_score_txt
		public TextMeshProUGUI e_guildScoreTitleTxt; //root/guidScore/bg/e_guild_score_title_txt
		public TextMeshProUGUI e_guildScoreTxt; //root/guidScore/bg/layout/e_guild_score_txt
		public UIClickEvent e_confirmBtn; //root/confirm_btn/e_confirm_btn
		public TextMeshProUGUI e_confirmTxt; //root/confirm_btn/e_confirm_btn/e_confirm_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_confirmBtn.AddClickListener(OnConfirmBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnConfirmBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
