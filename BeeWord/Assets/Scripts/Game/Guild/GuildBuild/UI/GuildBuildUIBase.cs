#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GuildBuildUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/top_bg/e_title_txt
		public TextMeshProUGUI e_rewardTxt; //root/reward/e_reward_txt
		public GameObject e_rewardGo; //root/reward/e_reward_go
		public UIClickEvent e_buildBtn; //root/e_build_btn
		public TextMeshProUGUI e_costTxt; //root/e_build_btn/e_cost_txt
		public TextMeshProUGUI e_buildTxt; //root/e_build_btn/e_build_txt
		public UIClickEvent e_freeBuildBtn; //root/e_free_build_btn
		public TextMeshProUGUI e_freeBuildTxt; //root/e_free_build_btn/e_free_build_txt
		public TextMeshProUGUI e_tipTxt; //root/e_tip_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_buildBtn.AddClickListener(OnBuildBtn);
			e_freeBuildBtn.AddClickListener(OnFreeBuildBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnBuildBtn()
		{
		}
		protected virtual void OnFreeBuildBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
