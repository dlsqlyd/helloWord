#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GuildBossDailyRewardUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/content/e_title_txt
		public TextMeshProUGUI e_levelTitleTxt; //root/content/e_level_title_txt
		public TextMeshProUGUI e_rewardTitleTxt; //root/content/e_reward_title_txt
		public REScrollRectBase e_scroll; //root/content/e_scroll
		public BaseCell e_cell; //root/content/e_scroll/viewport/content/e_cell
		public TextMeshProUGUI e_tipsTxt; //root/content/e_tips_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_scroll.SetOnInstantiateCellAction(OnScrollInit);
			e_scroll.SetRefreshAction(OnScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class GuildBossDailyRewardUICellBase : BaseCell
	{
		public TextMeshProUGUI e_levelTxt; //root/guild_boss_daily_reward_ui/content/e_scroll/viewport/content/e_cell/level_bg/e_level_txt
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}

#endif  // [disabled]
