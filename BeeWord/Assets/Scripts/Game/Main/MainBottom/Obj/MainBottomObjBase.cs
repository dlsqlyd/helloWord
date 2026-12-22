#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class MainBottomObjBase : UIObject
	{
		public RectTransform e_tabNodesRtf; //root/e_tab_nodes_rtf
		public RectTransform e_instanceRtf; //root/e_tab_nodes_rtf/e_instance_rtf
		public UIClickEvent e_instanceBtn; //root/e_tab_nodes_rtf/e_instance_rtf/e_instance_btn
		public Image e_instanceIconImg; //root/e_tab_nodes_rtf/e_instance_rtf/e_instance_btn/e_instance_icon_img
		public GameObject e_instanceSelectGo; //root/e_tab_nodes_rtf/e_instance_rtf/e_instance_btn/e_instance_select_go
		public TextMeshProUGUI e_instanceTxt; //root/e_tab_nodes_rtf/e_instance_rtf/e_instance_btn/e_instance_txt
		public GameObject e_instanceLockGo; //root/e_tab_nodes_rtf/e_instance_rtf/e_instance_lock_go
		public RectTransform e_adventureRtf; //root/e_tab_nodes_rtf/e_adventure_rtf
		public UIClickEvent e_adventureBtn; //root/e_tab_nodes_rtf/e_adventure_rtf/e_adventure_btn
		public Image e_adventureIconImg; //root/e_tab_nodes_rtf/e_adventure_rtf/e_adventure_btn/e_adventure_icon_img
		public GameObject e_adventureSelectGo; //root/e_tab_nodes_rtf/e_adventure_rtf/e_adventure_btn/e_adventure_select_go
		public TextMeshProUGUI e_adventureTxt; //root/e_tab_nodes_rtf/e_adventure_rtf/e_adventure_btn/e_adventure_txt
		public RectTransform e_roleRtf; //root/e_tab_nodes_rtf/e_role_rtf
		public UIClickEvent e_roleBtn; //root/e_tab_nodes_rtf/e_role_rtf/e_role_btn
		public Image e_roleIconImg; //root/e_tab_nodes_rtf/e_role_rtf/e_role_btn/e_role_icon_img
		public GameObject e_roleSelectGo; //root/e_tab_nodes_rtf/e_role_rtf/e_role_btn/e_role_select_go
		public TextMeshProUGUI e_roleTxt; //root/e_tab_nodes_rtf/e_role_rtf/e_role_btn/e_role_txt
		public RectTransform e_skillRtf; //root/e_tab_nodes_rtf/e_skill_rtf
		public UIClickEvent e_skillBtn; //root/e_tab_nodes_rtf/e_skill_rtf/e_skill_btn
		public Image e_skillIconImg; //root/e_tab_nodes_rtf/e_skill_rtf/e_skill_btn/e_skill_icon_img
		public TextMeshProUGUI e_skillTxt; //root/e_tab_nodes_rtf/e_skill_rtf/e_skill_btn/e_skill_txt
		public GameObject e_skillLockGo; //root/e_tab_nodes_rtf/e_skill_rtf/e_skill_btn/e_skill_lock_go
		public RectTransform e_guildRtf; //root/e_tab_nodes_rtf/e_guild_rtf
		public UIClickEvent e_guildBtn; //root/e_tab_nodes_rtf/e_guild_rtf/e_guild_btn
		public Image e_guildIconImg; //root/e_tab_nodes_rtf/e_guild_rtf/e_guild_btn/e_guild_icon_img
		public GameObject e_guildSelectGo; //root/e_tab_nodes_rtf/e_guild_rtf/e_guild_btn/e_guild_select_go
		public TextMeshProUGUI e_guildTxt; //root/e_tab_nodes_rtf/e_guild_rtf/e_guild_btn/e_guild_txt
		public GameObject e_guildLockGo; //root/e_tab_nodes_rtf/e_guild_rtf/e_guild_lock_go
		public RectTransform e_shopRtf; //root/e_tab_nodes_rtf/e_shop_rtf
		public UIClickEvent e_shopBtn; //root/e_tab_nodes_rtf/e_shop_rtf/e_shop_btn
		public Image e_shopIconImg; //root/e_tab_nodes_rtf/e_shop_rtf/e_shop_btn/e_shop_icon_img
		public GameObject e_shopSelectGo; //root/e_tab_nodes_rtf/e_shop_rtf/e_shop_btn/e_shop_select_go
		public TextMeshProUGUI e_shopTxt; //root/e_tab_nodes_rtf/e_shop_rtf/e_shop_btn/e_shop_txt
		public override void Init()
		{
			e_instanceBtn.AddClickListener(OnInstanceBtn);
			e_adventureBtn.AddClickListener(OnAdventureBtn);
			e_roleBtn.AddClickListener(OnRoleBtn);
			e_skillBtn.AddClickListener(OnSkillBtn);
			e_guildBtn.AddClickListener(OnGuildBtn);
			e_shopBtn.AddClickListener(OnShopBtn);
		}
		protected virtual void OnInstanceBtn()
		{
		}
		protected virtual void OnAdventureBtn()
		{
		}
		protected virtual void OnRoleBtn()
		{
		}
		protected virtual void OnSkillBtn()
		{
		}
		protected virtual void OnGuildBtn()
		{
		}
		protected virtual void OnShopBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
