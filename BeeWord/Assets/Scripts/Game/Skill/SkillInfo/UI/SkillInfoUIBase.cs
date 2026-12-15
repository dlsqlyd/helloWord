//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class SkillInfoUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public Image e_qualityInfobgImg; //root/bg/skill_panel/e_quality_infobg_img
		public Image e_qualityBgImg; //root/bg/skill_panel/e_quality_bg_img
		public Image e_iconImg; //root/bg/skill_panel/e_quality_bg_img/e_icon_img
		public Image e_typeBgImg; //root/bg/skill_panel/e_quality_bg_img/e_type_bg_img
		public Image e_headImg; //root/bg/skill_panel/e_quality_bg_img/e_head_img
		public TextMeshProUGUI e_levelTxt; //root/bg/skill_panel/e_level_txt
		public TextMeshProUGUI e_nameTxt; //root/bg/skill_panel/e_name_txt
		public TextMeshProUGUI e_roleAttrTitleTxt; //root/bg/atr/e_role_attr_title_txt
		public Image e_attrIconImg; //root/bg/attr/attr_cell/e_attr_icon_img
		public TextMeshProUGUI e_roleAttrNameTxt; //root/bg/attr/attr_cell/e_role_attr_name_txt
		public TextMeshProUGUI e_roleAttrValueTxt; //root/bg/attr/attr_cell/e_role_attr_value_txt
		public Image e_attr2IconImg; //root/bg/attr/attr_cell (1)/e_attr2_icon_img
		public TextMeshProUGUI e_roleAttr2NameTxt; //root/bg/attr/attr_cell (1)/e_role_attr2_name_txt
		public TextMeshProUGUI e_roleAttr2ValueTxt; //root/bg/attr/attr_cell (1)/e_role_attr2_value_txt
		public TextMeshProUGUI e_skillEffTitleTxt; //root/bg/skill/e_skill_eff_title_txt
		public REScrollRectBase e_scroll; //root/bg/e_scroll
		public BaseCell e_cell; //root/bg/e_scroll/viewport/content/e_cell
		public UIClickEvent e_leftBtn; //root/bg/e_left_btn
		public UIClickEvent e_rightBtn; //root/bg/e_right_btn
		public GameObject e_bottomGo; //root/bg/e_bottom_go
		public GameObject e_progressBgGo; //root/bg/e_bottom_go/e_progressBg_go
		public Image e_progressValueImg; //root/bg/e_bottom_go/e_progressBg_go/e_progress_value_img
		public TextMeshProUGUI e_progressValueTxt; //root/bg/e_bottom_go/e_progressBg_go/e_progress_value_txt
		public UIClickEvent e_upgradeBtn; //root/bg/e_bottom_go/e_upgrade_btn
		public TextMeshProUGUI e_upgradeBtnTxt; //root/bg/e_bottom_go/e_upgrade_btn/e_upgrade_btn_txt
		public TextMeshProUGUI e_fullUpgradeTxt; //root/bg/e_bottom_go/e_full_upgrade_txt
		public UIClickEvent e_serachBtn; //root/bg/e_bottom_go/e_serach_btn
		public TextMeshProUGUI e_lockTxt; //root/bg/e_bottom_go/e_lock_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_leftBtn.AddClickListener(OnLeftBtn);
			e_rightBtn.AddClickListener(OnRightBtn);
			e_upgradeBtn.AddClickListener(OnUpgradeBtn);
			e_serachBtn.AddClickListener(OnSerachBtn);
			e_scroll.SetOnInstantiateCellAction(OnScrollInit);
			e_scroll.SetRefreshAction(OnScrollRefresh);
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
		protected virtual void OnUpgradeBtn()
		{
		}
		protected virtual void OnSerachBtn()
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
	public class SkillInfoUICellBase : BaseCell
	{
		public GameObject e_lockBgGo; //root/skill_info_ui/bg/e_scroll/viewport/content/e_cell/e_lock_bg_go
		public GameObject e_unlockBgGo; //root/skill_info_ui/bg/e_scroll/viewport/content/e_cell/e_unlock_bg_go
		public GameObject e_lockMarkGo; //root/skill_info_ui/bg/e_scroll/viewport/content/e_cell/mark_node/e_lock_mark_go
		public TextMeshProUGUI e_levelTxt; //root/skill_info_ui/bg/e_scroll/viewport/content/e_cell/mark_node/e_lock_mark_go/e_level_txt
		public GameObject e_unlockMarkGo; //root/skill_info_ui/bg/e_scroll/viewport/content/e_cell/mark_node/e_unlock_mark_go
		public TextMeshProUGUI e_unlockTxt; //root/skill_info_ui/bg/e_scroll/viewport/content/e_cell/mark_node/e_unlock_mark_go/e_unlock_txt
		public TextMeshProUGUI e_descTxt; //root/skill_info_ui/bg/e_scroll/viewport/content/e_cell/e_desc_txt
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
