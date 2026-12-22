#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class MainUIBase : BaseUI
	{
		public RectTransform e_objsNodeRtf; //root/center_node/e_objs_node_rtf
		public GameObject e_safeGo; //root/e_safe_go
		public RectTransform e_tabNodesRtf; //root/bottom_node/e_tab_nodes_rtf
		public RectTransform e_roleRtf; //root/bottom_node/e_tab_nodes_rtf/e_role_rtf
		public UIClickEvent e_roleBtn; //root/bottom_node/e_tab_nodes_rtf/e_role_rtf/e_role_btn
		public GameObject e_roleSelectGo; //root/bottom_node/e_tab_nodes_rtf/e_role_rtf/e_role_btn/e_role_select_go
		public Image e_roleIconImg; //root/bottom_node/e_tab_nodes_rtf/e_role_rtf/e_role_btn/e_role_icon_img
		public TextMeshProUGUI e_roleTxt; //root/bottom_node/e_tab_nodes_rtf/e_role_rtf/e_role_btn/e_role_txt
		public Image e_heroEquipUpImg; //root/bottom_node/e_tab_nodes_rtf/e_role_rtf/e_role_btn/e_hero_equip_up_img
		public GameObject e_roleLockGo; //root/bottom_node/e_tab_nodes_rtf/e_role_rtf/e_role_lock_go
		public RectTransform e_instanceRtf; //root/bottom_node/e_tab_nodes_rtf/e_instance_rtf
		public UIClickEvent e_instanceBtn; //root/bottom_node/e_tab_nodes_rtf/e_instance_rtf/e_instance_btn
		public GameObject e_instanceSelectGo; //root/bottom_node/e_tab_nodes_rtf/e_instance_rtf/e_instance_btn/e_instance_select_go
		public Image e_instanceIconImg; //root/bottom_node/e_tab_nodes_rtf/e_instance_rtf/e_instance_btn/e_instance_icon_img
		public TextMeshProUGUI e_instanceTxt; //root/bottom_node/e_tab_nodes_rtf/e_instance_rtf/e_instance_btn/e_instance_txt
		public GameObject e_instanceLockGo; //root/bottom_node/e_tab_nodes_rtf/e_instance_rtf/e_instance_lock_go
		public RectTransform e_adventureRtf; //root/bottom_node/e_tab_nodes_rtf/e_adventure_rtf
		public UIClickEvent e_adventureBtn; //root/bottom_node/e_tab_nodes_rtf/e_adventure_rtf/e_adventure_btn
		public GameObject e_adventureSelectGo; //root/bottom_node/e_tab_nodes_rtf/e_adventure_rtf/e_adventure_btn/e_adventure_select_go
		public Image e_adventureIconImg; //root/bottom_node/e_tab_nodes_rtf/e_adventure_rtf/e_adventure_btn/e_adventure_icon_img
		public TextMeshProUGUI e_adventureTxt; //root/bottom_node/e_tab_nodes_rtf/e_adventure_rtf/e_adventure_btn/e_adventure_txt
		public GameObject e_adventureLockGo; //root/bottom_node/e_tab_nodes_rtf/e_adventure_rtf/e_adventure_lock_go
		public RectTransform e_guildRtf; //root/bottom_node/e_tab_nodes_rtf/e_guild_rtf
		public UIClickEvent e_guildBtn; //root/bottom_node/e_tab_nodes_rtf/e_guild_rtf/e_guild_btn
		public GameObject e_guildSelectGo; //root/bottom_node/e_tab_nodes_rtf/e_guild_rtf/e_guild_btn/e_guild_select_go
		public Image e_guildIconImg; //root/bottom_node/e_tab_nodes_rtf/e_guild_rtf/e_guild_btn/e_guild_icon_img
		public TextMeshProUGUI e_guildTxt; //root/bottom_node/e_tab_nodes_rtf/e_guild_rtf/e_guild_btn/e_guild_txt
		public GameObject e_guildLockGo; //root/bottom_node/e_tab_nodes_rtf/e_guild_rtf/e_guild_lock_go
		public RectTransform e_shopRtf; //root/bottom_node/e_tab_nodes_rtf/e_shop_rtf
		public UIClickEvent e_shopBtn; //root/bottom_node/e_tab_nodes_rtf/e_shop_rtf/e_shop_btn
		public GameObject e_shopSelectGo; //root/bottom_node/e_tab_nodes_rtf/e_shop_rtf/e_shop_btn/e_shop_select_go
		public Image e_shopIconImg; //root/bottom_node/e_tab_nodes_rtf/e_shop_rtf/e_shop_btn/e_shop_icon_img
		public TextMeshProUGUI e_shopTxt; //root/bottom_node/e_tab_nodes_rtf/e_shop_rtf/e_shop_btn/e_shop_txt
		public GameObject e_shopLockGo; //root/bottom_node/e_tab_nodes_rtf/e_shop_rtf/e_shop_lock_go
		public override void Init()
		{
			e_roleBtn.AddClickListener(OnRoleBtn);
			e_instanceBtn.AddClickListener(OnInstanceBtn);
			e_adventureBtn.AddClickListener(OnAdventureBtn);
			e_guildBtn.AddClickListener(OnGuildBtn);
			e_shopBtn.AddClickListener(OnShopBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnRoleBtn()
		{
		}
		protected virtual void OnInstanceBtn()
		{
		}
		protected virtual void OnAdventureBtn()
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
