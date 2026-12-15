//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class AdventureLevelDetailUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/content/upper_section/title/e_title_txt
		public RectTransform e_previewMonster3Rtf; //root/content/upper_section/monster_pos/e_preview_monster3_rtf
		public RectTransform e_previewMonster2Rtf; //root/content/upper_section/monster_pos/e_preview_monster2_rtf
		public RectTransform e_previewMonster1Rtf; //root/content/upper_section/monster_pos/e_preview_monster1_rtf
		public RectTransform e_powerRtf; //root/content/upper_section/e_power_rtf
		public TextMeshProUGUI e_powerTxt; //root/content/upper_section/e_power_rtf/e_power_txt
		public GameObject e_middleSectionGo; //root/content/e_middle_section_go
		public TextMeshProUGUI e_skillSectionTxt; //root/content/e_middle_section_go/skill_title_bg/e_skill_section_txt
		public TextMeshProUGUI e_skillTxt; //root/content/e_middle_section_go/bg/e_skill_txt
		public REScrollRectBase e_dropScroll; //root/content/lower_section/e_drop_scroll
		public TextMeshProUGUI e_rewardTitleTxt; //root/content/lower_section/e_reward_title_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_dropScroll.SetOnInstantiateCellAction(OnDropScrollInit);
			e_dropScroll.SetRefreshAction(OnDropScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnDropScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnDropScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
}
