//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class PetSkillDescUIBase : BaseTipsUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public RectTransform e_contentRtf; //root/e_content_rtf
		public GameObject e_skillGo; //root/e_content_rtf/e_skill_go
		public TextMeshProUGUI e_skillLvTxt; //root/e_content_rtf/e_skill_go/name_obj/e_skill_lv_txt
		public TextMeshProUGUI e_skillLvCdTxt; //root/e_content_rtf/e_skill_go/name_obj/e_skill_lv_cd_txt
		public TextMeshProUGUI e_skillLvDescTxt; //root/e_content_rtf/e_skill_go/e_skill_lv_desc_txt
		public TextMeshProUGUI e_skillUnlockTxt; //root/e_content_rtf/e_skill_go/e_skill_unlock_txt
		public GameObject e_lineGo; //root/e_content_rtf/e_line_go
		public GameObject e_skill2Go; //root/e_content_rtf/e_skill2_go
		public TextMeshProUGUI e_skillNextLvTxt; //root/e_content_rtf/e_skill2_go/name_obj/e_skill_next_lv_txt
		public TextMeshProUGUI e_skillNextLvCdTxt; //root/e_content_rtf/e_skill2_go/name_obj/e_skill_next_lv_cd_txt
		public TextMeshProUGUI e_skillNextLvDescTxt; //root/e_content_rtf/e_skill2_go/e_skill_next_lv_desc_txt
		public TextMeshProUGUI e_skillNextUnlockTxt; //root/e_content_rtf/e_skill2_go/e_skill_next_unlock_txt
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
