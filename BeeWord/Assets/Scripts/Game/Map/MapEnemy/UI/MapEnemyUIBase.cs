//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class MapEnemyUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public Image e_bgImg; //root/LAYOUT/bg/e_bg_img
		public GameObject e_monsterGo; //root/LAYOUT/bg/e_bg_img/e_monster_go
		public UIClickEvent e_leftBtn; //root/LAYOUT/bg/e_bg_img/e_left_btn
		public UIClickEvent e_rightBtn; //root/LAYOUT/bg/e_bg_img/e_right_btn
		public TextMeshProUGUI e_nameTxt; //root/LAYOUT/bg/e_name_txt
		public RectTransform e_attrRootRtf; //root/LAYOUT/bg/Scroll View/Viewport/Content/Scroll View/Viewport/e_attr_root_rtf
		public UIClickEvent e_attrBtn; //root/LAYOUT/bg/Scroll View/Viewport/Content/Scroll View/e_attr_btn
		public TextMeshProUGUI e_notSkillTxt; //root/LAYOUT/bg/Scroll View/Viewport/Content/skill/e_not_skill_txt
		public GameObject e_passrewardGo; //root/LAYOUT/bg/Scroll View/Viewport/Content/e_passreward_go
		public TextMeshProUGUI e_passRewardTitleTxt; //root/LAYOUT/bg/Scroll View/Viewport/Content/e_passreward_go/e_pass_reward_title_txt
		public REScrollRectBase e_passRewardScroll; //root/LAYOUT/bg/Scroll View/Viewport/Content/e_passreward_go/e_pass_reward_scroll
		public TextMeshProUGUI e_rewardTitleTxt; //root/LAYOUT/bg/Scroll View/Viewport/Content/reward/e_reward_title_txt
		public REScrollRectBase e_rewardScroll; //root/LAYOUT/bg/Scroll View/Viewport/Content/reward/e_reward_scroll
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_leftBtn.AddClickListener(OnLeftBtn);
			e_rightBtn.AddClickListener(OnRightBtn);
			e_attrBtn.AddClickListener(OnAttrBtn);
			e_passRewardScroll.SetOnInstantiateCellAction(OnPassRewardScrollInit);
			e_passRewardScroll.SetRefreshAction(OnPassRewardScrollRefresh);
			e_rewardScroll.SetOnInstantiateCellAction(OnRewardScrollInit);
			e_rewardScroll.SetRefreshAction(OnRewardScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnLeftBtn()
		{
		}
		protected virtual void OnRightBtn()
		{
		}
		protected virtual void OnAttrBtn()
		{
		}
		protected virtual void OnPassRewardScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnPassRewardScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		protected virtual void OnRewardScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnRewardScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
}
