//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ShopNormalObjBase : UIObject
	{
		public GameObject e_groceryNodeGo; //root/e_grocery_node_go
		public Image e_groceryLanguageTitleImg; //root/e_grocery_node_go/language_bg/e_grocery_language_title_img
		public REScrollRectBase e_groceryScroll; //root/e_grocery_node_go/e_grocery_scroll
		public GameObject e_guildNodeGo; //root/e_guild_node_go
		public Image e_guildLanguageTitleImg; //root/e_guild_node_go/language_bg/e_guild_language_title_img
		public REScrollRectBase e_guildScroll; //root/e_guild_node_go/e_guild_scroll
		public GameObject e_arenaNodeGo; //root/e_arena_node_go
		public Image e_arenaLanguageTitleImg; //root/e_arena_node_go/language_bg/e_arena_language_title_img
		public REScrollRectBase e_arenaScroll; //root/e_arena_node_go/e_arena_scroll
		public GameObject e_safeGo; //root/content/e_safe_go
		public RectTransform e_tabsLayoutRtf; //root/e_tabs_layout_rtf
		public UIClickEvent e_groceryBtn; //root/e_tabs_layout_rtf/e_grocery_btn
		public TextMeshProUGUI e_groceryTxt; //root/e_tabs_layout_rtf/e_grocery_btn/e_grocery_txt
		public UIClickEvent e_guildBtn; //root/e_tabs_layout_rtf/e_guild_btn
		public Image e_guildNormalRightImg; //root/e_tabs_layout_rtf/e_guild_btn/normal/e_guild_normal_right_img
		public Image e_guildNormalMiddleImg; //root/e_tabs_layout_rtf/e_guild_btn/normal/e_guild_normal_middle_img
		public Image e_guildSelectRightImg; //root/e_tabs_layout_rtf/e_guild_btn/select/e_guild_select_right_img
		public Image e_guildSelectMiddleImg; //root/e_tabs_layout_rtf/e_guild_btn/select/e_guild_select_middle_img
		public TextMeshProUGUI e_guildTxt; //root/e_tabs_layout_rtf/e_guild_btn/e_guild_txt
		public UIClickEvent e_arenaBtn; //root/e_tabs_layout_rtf/e_arena_btn
		public TextMeshProUGUI e_arenaTxt; //root/e_tabs_layout_rtf/e_arena_btn/e_arena_txt
		public override void Init()
		{
			e_groceryBtn.AddClickListener(OnGroceryBtn);
			e_guildBtn.AddClickListener(OnGuildBtn);
			e_arenaBtn.AddClickListener(OnArenaBtn);
			e_groceryScroll.SetOnInstantiateCellAction(OnGroceryScrollInit);
			e_groceryScroll.SetRefreshAction(OnGroceryScrollRefresh);
			e_guildScroll.SetOnInstantiateCellAction(OnGuildScrollInit);
			e_guildScroll.SetRefreshAction(OnGuildScrollRefresh);
			e_arenaScroll.SetOnInstantiateCellAction(OnArenaScrollInit);
			e_arenaScroll.SetRefreshAction(OnArenaScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnGroceryBtn()
		{
		}
		protected virtual void OnGuildBtn()
		{
		}
		protected virtual void OnArenaBtn()
		{
		}
		protected virtual void OnGroceryScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnGroceryScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		protected virtual void OnGuildScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnGuildScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		protected virtual void OnArenaScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnArenaScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
}
