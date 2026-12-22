#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GuildJoinObjBase : UIObject
	{
		public UIObject e_createObj; //root/e_create_obj
		public UIObject e_joinObj; //root/e_join_obj
		public GameObject e_safeGo; //root/e_safe_go
		public TextMeshProUGUI e_titleTxt; //root/e_safe_go/title_bg/e_title_txt
		public UIClickEvent e_createBtn; //root/bottom_node/e_create_btn
		public GameObject e_createBtnLightGo; //root/bottom_node/e_create_btn/e_create_btn_light_go
		public TextMeshProUGUI e_createBtnTxt; //root/bottom_node/e_create_btn/e_create_btn_txt
		public UIClickEvent e_joinBtn; //root/bottom_node/e_join_btn
		public GameObject e_joinBtnLightGo; //root/bottom_node/e_join_btn/e_join_btn_light_go
		public TextMeshProUGUI e_joinBtnTxt; //root/bottom_node/e_join_btn/e_join_btn_txt
		public UIClickEvent e_backBtn; //root/bottom_node/e_back_btn
		public override void Init()
		{
			e_createBtn.AddClickListener(OnCreateBtn);
			e_joinBtn.AddClickListener(OnJoinBtn);
			e_backBtn.AddClickListener(OnBackBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnCreateBtn()
		{
		}
		protected virtual void OnJoinBtn()
		{
		}
		protected virtual void OnBackBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class GuildJoinObjCreateObjBase : UIObject
	{
		public TextMeshProUGUI e_nameTitleTxt; //root/guild_join_obj/e_create_obj/name_node/title_bg/e_name_title_txt
		public TMP_InputField e_nameInput; //root/guild_join_obj/e_create_obj/name_node/e_name_input
		public TextMeshProUGUI e_namePlaceholderTxt; //root/guild_join_obj/e_create_obj/name_node/e_name_input/Text Area/e_name_placeholder_txt
		public TextMeshProUGUI e_noticeTitleTxt; //root/guild_join_obj/e_create_obj/notice_node/title_bg/e_notice_title_txt
		public TMP_InputField e_noticeInput; //root/guild_join_obj/e_create_obj/notice_node/e_notice_input
		public TextMeshProUGUI e_declarationPlaceholderTxt; //root/guild_join_obj/e_create_obj/notice_node/e_notice_input/Text Area/e_declaration_placeholder_txt
		public TextMeshProUGUI e_joinTypeTitleTxt; //root/guild_join_obj/e_create_obj/join_type_node/title_bg/e_join_type_title_txt
		public TextMeshProUGUI e_joinTypeTxt; //root/guild_join_obj/e_create_obj/join_type_node/join_type_bg/e_join_type_txt
		public UIClickEvent e_joinTypeLeftBtn; //root/guild_join_obj/e_create_obj/join_type_node/join_type_bg/e_join_type_left_btn
		public UIClickEvent e_joinTypeRightBtn; //root/guild_join_obj/e_create_obj/join_type_node/join_type_bg/e_join_type_right_btn
		public GameObject e_safeGo; //root/guild_join_obj/e_create_obj/e_safe_go
		public UIClickEvent e_createBtn; //root/guild_join_obj/e_create_obj/e_create_btn
		public TextMeshProUGUI e_createBtnTxt; //root/guild_join_obj/e_create_obj/e_create_btn/e_create_btn_txt
		public override void Init()
		{
			e_joinTypeLeftBtn.AddClickListener(OnJoinTypeLeftBtn);
			e_joinTypeRightBtn.AddClickListener(OnJoinTypeRightBtn);
			e_createBtn.AddClickListener(OnCreateBtn);
			e_nameInput.onEndEdit.AddListener(OnNameInput);
			e_noticeInput.onEndEdit.AddListener(OnNoticeInput);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnJoinTypeLeftBtn()
		{
		}
		protected virtual void OnJoinTypeRightBtn()
		{
		}
		protected virtual void OnCreateBtn()
		{
		}
		protected virtual void OnNameInput(string value)
		{
		}
		protected virtual void OnNoticeInput(string value)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class GuildJoinObjJoinObjBase : UIObject
	{
		public GameObject e_safeGo; //root/guild_join_obj/e_join_obj/e_safe_go
		public UIClickEvent e_refreshBtn; //root/guild_join_obj/e_join_obj/e_safe_go/search_node/e_refresh_btn
		public TMP_InputField e_nameInput; //root/guild_join_obj/e_join_obj/e_safe_go/search_node/e_name_input
		public TextMeshProUGUI e_namePlaceholderTxt; //root/guild_join_obj/e_join_obj/e_safe_go/search_node/e_name_input/Text Area/e_name_placeholder_txt
		public UIClickEvent e_searchBtn; //root/guild_join_obj/e_join_obj/e_safe_go/search_node/e_search_btn
		public UIClickEvent e_cancelBtn; //root/guild_join_obj/e_join_obj/e_safe_go/search_node/e_cancel_btn
		public REScrollRectBase e_scroll; //root/guild_join_obj/e_join_obj/e_safe_go/e_scroll
		public BaseCell e_cell; //root/guild_join_obj/e_join_obj/e_safe_go/e_scroll/viewport/content/e_cell
		public override void Init()
		{
			e_refreshBtn.AddClickListener(OnRefreshBtn);
			e_searchBtn.AddClickListener(OnSearchBtn);
			e_cancelBtn.AddClickListener(OnCancelBtn);
			e_scroll.SetOnInstantiateCellAction(OnScrollInit);
			e_scroll.SetRefreshAction(OnScrollRefresh);
			e_nameInput.onEndEdit.AddListener(OnNameInput);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnRefreshBtn()
		{
		}
		protected virtual void OnSearchBtn()
		{
		}
		protected virtual void OnCancelBtn()
		{
		}
		protected virtual void OnScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		protected virtual void OnNameInput(string value)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class GuildJoinObjCellBase : BaseCell
	{
		public TextMeshProUGUI e_nameTxt; //root/guild_join_obj/e_join_obj/e_safe_go/e_scroll/viewport/content/e_cell/e_name_txt
		public RectTransform e_memberNodeRtf; //root/guild_join_obj/e_join_obj/e_safe_go/e_scroll/viewport/content/e_cell/e_member_node_rtf
		public TextMeshProUGUI e_memberTxt; //root/guild_join_obj/e_join_obj/e_safe_go/e_scroll/viewport/content/e_cell/e_member_node_rtf/e_member_txt
		public TextMeshProUGUI e_strengthTxt; //root/guild_join_obj/e_join_obj/e_safe_go/e_scroll/viewport/content/e_cell/strength_node/e_strength_txt
		public UIClickEvent e_btn; //root/guild_join_obj/e_join_obj/e_safe_go/e_scroll/viewport/content/e_cell/e_btn
		public GameObject e_btnsGo; //root/guild_join_obj/e_join_obj/e_safe_go/e_scroll/viewport/content/e_cell/e_btns_go
		public UIClickEvent e_applyBtn; //root/guild_join_obj/e_join_obj/e_safe_go/e_scroll/viewport/content/e_cell/e_btns_go/e_apply_btn
		public TextMeshProUGUI e_applyBtnTxt; //root/guild_join_obj/e_join_obj/e_safe_go/e_scroll/viewport/content/e_cell/e_btns_go/e_apply_btn/e_apply_btn_txt
		public UIClickEvent e_joinBtn; //root/guild_join_obj/e_join_obj/e_safe_go/e_scroll/viewport/content/e_cell/e_btns_go/e_join_btn
		public TextMeshProUGUI e_joinBtnTxt; //root/guild_join_obj/e_join_obj/e_safe_go/e_scroll/viewport/content/e_cell/e_btns_go/e_join_btn/e_join_btn_txt
		public UIClickEvent e_revokeBtn; //root/guild_join_obj/e_join_obj/e_safe_go/e_scroll/viewport/content/e_cell/e_btns_go/e_revoke_btn
		public TextMeshProUGUI e_revokeBtnTxt; //root/guild_join_obj/e_join_obj/e_safe_go/e_scroll/viewport/content/e_cell/e_btns_go/e_revoke_btn/e_revoke_btn_txt
		public virtual void Init()
		{
			e_btn.AddClickListener(OnBtn);
			e_applyBtn.AddClickListener(OnApplyBtn);
			e_joinBtn.AddClickListener(OnJoinBtn);
			e_revokeBtn.AddClickListener(OnRevokeBtn);
		}
		protected virtual void OnBtn()
		{
		}
		protected virtual void OnApplyBtn()
		{
		}
		protected virtual void OnJoinBtn()
		{
		}
		protected virtual void OnRevokeBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}

#endif  // [disabled]
