//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class PetFightUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/bg/e_title_txt
		public Image e_fightTypeImg; //root/bg/content_bg/e_fight_type_img
		public TextMeshProUGUI e_fightNumTxt; //root/bg/content_bg/fight_img/e_fight_num_txt
		public GameObject e_appedLvGo; //root/bg/content_bg/e_apped_lv_go
		public TextMeshProUGUI e_appendLvTxt; //root/bg/content_bg/e_apped_lv_go/e_append_lv_txt
		public Image e_attrImg; //root/bg/content_bg/pet_bg/name_bg/e_attr_img
		public TextMeshProUGUI e_nameTxt; //root/bg/content_bg/pet_bg/name_bg/e_name_txt
		public TextMeshProUGUI e_lvTxt; //root/bg/content_bg/pet_bg/e_lv_txt
		public GameObject e_starGo; //root/bg/content_bg/pet_bg/e_lv_txt/e_star_go
		public GameObject e_petNodeGo; //root/bg/content_bg/pet_bg/e_pet_node_go
		public TextMeshProUGUI e_descTxt; //root/bg/desc_bg/e_desc_txt
		public TextMeshProUGUI e_attendSkillTxt; //root/bg/skill_bg/e_attend_skill_txt
		public TextMeshProUGUI e_skillAttrTxt; //root/bg/skill_bg/e_skill_attr_txt
		public TextMeshProUGUI e_attendTxt; //root/bg/attend_bg/e_attend_txt
		public RectTransform e_petRootRtf; //root/bg/Scroll View/Viewport/e_petRoot_rtf
		public UIClickEvent e_fightBtn; //root/bg/e_fight_btn
		public TextMeshProUGUI e_fightTxt; //root/bg/e_fight_btn/e_fight_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_fightBtn.AddClickListener(OnFightBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnFightBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
