#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class PlayerPetDetailUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/bg/e_title_txt
		public Image e_fightTypeImg; //root/bg/content_bg/e_fight_type_img
		public RectTransform e_petNodeRtf; //root/bg/content_bg/pet_bg/e_pet_node_rtf
		public Image e_attrImg; //root/bg/content_bg/pet_bg/name_bg/e_attr_img
		public TextMeshProUGUI e_nameTxt; //root/bg/content_bg/pet_bg/name_bg/e_name_txt
		public TextMeshProUGUI e_lvTxt; //root/bg/content_bg/pet_bg/e_lv_txt
		public GameObject e_starGo; //root/bg/content_bg/pet_bg/e_lv_txt/e_star_go
		public TextMeshProUGUI e_fightNumTxt; //root/bg/content_bg/fight_img/e_fight_num_txt
		public GameObject e_bufflvGo; //root/bg/content_bg/e_bufflv_go
		public TextMeshProUGUI e_appendLvTxt; //root/bg/content_bg/e_bufflv_go/e_append_lv_txt
		public TextMeshProUGUI e_descTxt; //root/bg/desc_bg/e_desc_txt
		public TextMeshProUGUI e_attendSkillTxt; //root/bg/skill_bg/e_attend_skill_txt
		public TextMeshProUGUI e_skillAttrTxt; //root/bg/skill_bg/e_skill_attr_txt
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
