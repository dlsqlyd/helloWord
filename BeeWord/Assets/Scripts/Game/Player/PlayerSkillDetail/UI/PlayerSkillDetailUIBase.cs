#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class PlayerSkillDetailUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/bg/content/e_title_txt
		public Image e_skillIconImg; //root/bg/content/skill_node/skill_icon_bg/e_skill_icon_img
		public TextMeshProUGUI e_skillNameTxt; //root/bg/content/skill_node/e_skill_name_txt
		public Image e_skillTag1Img; //root/bg/content/skill_node/GameObject/e_skill_tag_1_img
		public TextMeshProUGUI e_skillTag1Txt; //root/bg/content/skill_node/GameObject/e_skill_tag_1_img/e_skill_tag_1_txt
		public Image e_skillTag2Img; //root/bg/content/skill_node/GameObject/e_skill_tag_2_img
		public TextMeshProUGUI e_skillTag2Txt; //root/bg/content/skill_node/GameObject/e_skill_tag_2_img/e_skill_tag_2_txt
		public TextMeshProUGUI e_skillCoolingTxt; //root/bg/content/skill_node/e_skill_cooling_txt
		public TextMeshProUGUI e_skillEnergyRecoveryTxt; //root/bg/content/skill_node/e_skill_energy_recovery_txt
		public TextMeshProUGUI e_skillDescTxt; //root/bg/content/skill_node/skill_desc_node/e_skill_desc_txt
		public UIClickEvent e_skillDescBtn; //root/bg/content/skill_node/skill_desc_node/e_skill_desc_btn
		public RectTransform e_smashBgRtf; //root/bg/content/smash_node/e_smash_bg_rtf
		public TextMeshProUGUI e_smashTitleTxt; //root/bg/content/smash_node/title_node/e_smash_title_txt
		public GameObject e_noneSmashGo; //root/bg/content/smash_node/e_none_smash_go
		public TextMeshProUGUI e_noneSmashTxt; //root/bg/content/smash_node/e_none_smash_go/e_none_smash_txt
		public GameObject e_haveSmashGo; //root/bg/content/smash_node/e_have_smash_go
		public ScrollRect e_smashPropertyUscroll; //root/bg/content/smash_node/e_have_smash_go/e_smash_property_uscroll
		public GameObject e_goldUpgraGo; //root/bg/content/smash_node/e_have_smash_go/e_gold_upgra_go
		public TextMeshProUGUI e_nowAttrTxt; //root/bg/content/smash_node/e_have_smash_go/e_gold_upgra_go/e_now_attr_txt
		public TextMeshProUGUI e_nextAttrTxt; //root/bg/content/smash_node/e_have_smash_go/e_gold_upgra_go/e_next_attr_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_skillDescBtn.AddClickListener(OnSkillDescBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnSkillDescBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
