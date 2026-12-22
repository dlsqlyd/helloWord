#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class PlayerInfoUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_uiTitleTxt; //root/content/e_ui_title_txt
		public GameObject e_petOneGo; //root/content/spine_node/e_pet_one_go
		public TextMeshProUGUI e_pet1LevelTxt; //root/content/spine_node/e_pet_one_go/e_pet_1_level_txt
		public RectTransform e_petOneSpineRtf; //root/content/spine_node/e_pet_one_go/e_pet_one_spine_rtf
		public UIClickEvent e_petOneClickBtn; //root/content/spine_node/e_pet_one_go/e_pet_one_click_btn
		public GameObject e_petTwoGo; //root/content/spine_node/e_pet_two_go
		public TextMeshProUGUI e_pet2LevelTxt; //root/content/spine_node/e_pet_two_go/e_pet_2_level_txt
		public RectTransform e_petTwoSpineRtf; //root/content/spine_node/e_pet_two_go/e_pet_two_spine_rtf
		public UIClickEvent e_petTwoClickBtn; //root/content/spine_node/e_pet_two_go/e_pet_two_click_btn
		public TextMeshProUGUI e_serverTxt; //root/content/server_node/e_server_txt
		public TextMeshProUGUI e_roleIdTxt; //root/content/role_id_node/e_role_id_txt
		public UIClickEvent e_copyIdBtn; //root/content/role_id_node/e_copy_id_btn
		public TextMeshProUGUI e_playerTitleTxt; //root/content/e_player_title_txt
		public TextMeshProUGUI e_playerNameTxt; //root/content/e_player_name_txt
		public RectTransform e_fightNodeRtf; //root/content/e_fight_node_rtf
		public TextMeshProUGUI e_fightTxt; //root/content/e_fight_node_rtf/e_fight_txt
		public UIClickEvent e_attrBtn; //root/content/e_fight_node_rtf/e_attr_btn
		public RectTransform e_baseAttrNodeRtf; //root/content/e_base_attr_node_rtf
		public TextMeshProUGUI e_playerLevelTitleTxt; //root/content/e_base_attr_node_rtf/level_attr_item/e_player_level_title_txt
		public TextMeshProUGUI e_playerLevelTxt; //root/content/e_base_attr_node_rtf/level_attr_item/e_player_level_txt
		public TextMeshProUGUI e_hpTitleTxt; //root/content/e_base_attr_node_rtf/hp_attr_item/e_hp_title_txt
		public TextMeshProUGUI e_hpValueTxt; //root/content/e_base_attr_node_rtf/hp_attr_item/e_hp_value_txt
		public TextMeshProUGUI e_atkTitleTxt; //root/content/e_base_attr_node_rtf/atk_attr_item/e_atk_title_txt
		public TextMeshProUGUI e_atkValueTxt; //root/content/e_base_attr_node_rtf/atk_attr_item/e_atk_value_txt
		public TextMeshProUGUI e_defTitleTxt; //root/content/e_base_attr_node_rtf/def_attr_item/e_def_title_txt
		public TextMeshProUGUI e_defValueTxt; //root/content/e_base_attr_node_rtf/def_attr_item/e_def_value_txt
		public RectTransform e_equipNodeRtf; //root/content/e_equip_node_rtf
		public RectTransform e_skillNodeRtf; //root/content/e_skill_node_rtf
		public TextMeshProUGUI e_skillTitleTxt; //root/content/e_skill_node_rtf/title_node/e_skill_title_txt
		public RectTransform e_bottomLayoutRtf; //root/content/e_bottom_layout_rtf
		public UIClickEvent e_shieldBtn; //root/content/e_bottom_layout_rtf/e_shield_btn
		public TextMeshProUGUI e_shieldBtnTxt; //root/content/e_bottom_layout_rtf/e_shield_btn/e_shield_btn_txt
		public UIClickEvent e_chatBtn; //root/content/e_bottom_layout_rtf/e_chat_btn
		public TextMeshProUGUI e_chatBtnTxt; //root/content/e_bottom_layout_rtf/e_chat_btn/e_chat_btn_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_petOneClickBtn.AddClickListener(OnPetOneClickBtn);
			e_petTwoClickBtn.AddClickListener(OnPetTwoClickBtn);
			e_copyIdBtn.AddClickListener(OnCopyIdBtn);
			e_attrBtn.AddClickListener(OnAttrBtn);
			e_shieldBtn.AddClickListener(OnShieldBtn);
			e_chatBtn.AddClickListener(OnChatBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnPetOneClickBtn()
		{
		}
		protected virtual void OnPetTwoClickBtn()
		{
		}
		protected virtual void OnCopyIdBtn()
		{
		}
		protected virtual void OnAttrBtn()
		{
		}
		protected virtual void OnShieldBtn()
		{
		}
		protected virtual void OnChatBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
