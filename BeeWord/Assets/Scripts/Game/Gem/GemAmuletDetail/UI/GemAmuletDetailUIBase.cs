//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GemAmuletDetailUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/content/e_title_txt
		public TextMeshProUGUI e_attrTitleTxt; //root/content/attr_node/title_node/e_attr_title_txt
		public RectTransform e_attrLayoutRtf; //root/content/attr_node/e_attr_layout_rtf
		public TextMeshProUGUI e_skillTitleTxt; //root/content/skill_node/title_node/e_skill_title_txt
		public ScrollRect e_skillUscroll; //root/content/skill_node/e_skill_uscroll
		public TextMeshProUGUI e_curSkillDescTxt; //root/content/skill_node/e_skill_uscroll/viewport/content/e_cur_skill_desc_txt
		public TextMeshProUGUI e_nextSkillDescTxt; //root/content/skill_node/e_skill_uscroll/viewport/content/e_next_skill_desc_txt
		public TextMeshProUGUI e_skillTipsTxt; //root/content/skill_node/e_skill_uscroll/viewport/content/e_skill_tips_txt
		public GameObject e_upgradeBtnGo; //root/content/btns_node/e_upgrade_btn_go
		public UIClickEvent e_upgradeBtn; //root/content/btns_node/e_upgrade_btn_go/e_upgrade_btn
		public TextMeshProUGUI e_upgradeBtnTxt; //root/content/btns_node/e_upgrade_btn_go/e_upgrade_btn/e_upgrade_btn_txt
		public UIClickEvent e_wearBtn; //root/content/btns_node/e_wear_btn
		public TextMeshProUGUI e_fullTipsTxt; //root/content/btns_node/e_wear_btn/e_full_tips_txt
		public TextMeshProUGUI e_wearBtnTxt; //root/content/btns_node/e_wear_btn/e_wear_btn_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_upgradeBtn.AddClickListener(OnUpgradeBtn);
			e_wearBtn.AddClickListener(OnWearBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnUpgradeBtn()
		{
		}
		protected virtual void OnWearBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
