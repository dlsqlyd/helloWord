#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GuildBossBattleSettlementUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/titlebg/e_title_txt
		public TextMeshProUGUI e_thisTimeDmgTxt; //root/e_this_time_dmg_txt
		public TextMeshProUGUI e_thisTimeDmgNumTxt; //root/e_this_time_dmg_num_txt
		public TextMeshProUGUI e_newRecordDmgTxt; //root/e_this_time_dmg_num_txt/e_new_record_dmg_txt
		public TextMeshProUGUI e_rewardTitleTxt; //root/line_img/e_reward_title_txt
		public TextMeshProUGUI e_tipsTxt; //root/e_tips_txt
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
