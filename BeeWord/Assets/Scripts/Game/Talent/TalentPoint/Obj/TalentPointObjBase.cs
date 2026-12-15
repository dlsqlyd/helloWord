//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class TalentPointObjBase : UIObject
	{
		public GameObject e_safeGo; //root/e_safe_go
		public TextMeshProUGUI e_roleNameTxt; //root/e_safe_go/e_role_name_txt
		public TextMeshProUGUI e_treeLeveTxt; //root/e_safe_go/e_tree_leve_txt
		public TextMeshProUGUI e_ownPointNumTxt; //root/e_safe_go/e_own_point_num_txt
		public TextMeshProUGUI e_usedPointNumTxt; //root/e_safe_go/e_used_point_num_txt
		public TextMeshProUGUI e_treeTipsTxt; //root/e_safe_go/e_tree_tips_txt
		public Image e_pointTitleBgImg; //root/middle_node/e_point_title_bg_img
		public TextMeshProUGUI e_pointTitleTxt; //root/middle_node/e_point_title_txt
		public REScrollRectBase e_scroll; //root/middle_node/e_scroll
		public BaseCell e_cell; //root/middle_node/e_scroll/viewport/content/e_cell
		public TextMeshProUGUI e_saveTipsTxt; //root/bottom_node/e_save_tips_txt
		public UIClickEvent e_saveBtn; //root/bottom_node/e_save_btn
		public TextMeshProUGUI e_saveBtnTxt; //root/bottom_node/e_save_btn/e_save_btn_txt
		public UIClickEvent e_resetBtn; //root/bottom_node/e_reset_btn
		public TextMeshProUGUI e_resetBtnTxt; //root/bottom_node/e_reset_btn/e_reset_btn_txt
		public override void Init()
		{
			e_saveBtn.AddClickListener(OnSaveBtn);
			e_resetBtn.AddClickListener(OnResetBtn);
			e_scroll.SetOnInstantiateCellAction(OnScrollInit);
			e_scroll.SetRefreshAction(OnScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnSaveBtn()
		{
		}
		protected virtual void OnResetBtn()
		{
		}
		protected virtual void OnScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class TalentPointObjCellBase : BaseCell
	{
		public Image e_attrIconImg; //root/talent_point_obj/middle_node/e_scroll/viewport/content/e_cell/attr_node/e_attr_icon_img
		public TextMeshProUGUI e_attrNameTxt; //root/talent_point_obj/middle_node/e_scroll/viewport/content/e_cell/attr_node/e_attr_name_txt
		public GameObject e_operateGo; //root/talent_point_obj/middle_node/e_scroll/viewport/content/e_cell/e_operate_go
		public UIClickEvent e_delBtn; //root/talent_point_obj/middle_node/e_scroll/viewport/content/e_cell/e_operate_go/e_del_btn
		public UIClickEvent e_addBtn; //root/talent_point_obj/middle_node/e_scroll/viewport/content/e_cell/e_operate_go/e_add_btn
		public TextMeshProUGUI e_numTxt; //root/talent_point_obj/middle_node/e_scroll/viewport/content/e_cell/e_operate_go/e_num_txt
		public TextMeshProUGUI e_lockTipsTxt; //root/talent_point_obj/middle_node/e_scroll/viewport/content/e_cell/e_lock_tips_txt
		public virtual void Init()
		{
			e_delBtn.AddClickListener(OnDelBtn);
			e_addBtn.AddClickListener(OnAddBtn);
		}
		protected virtual void OnDelBtn()
		{
		}
		protected virtual void OnAddBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
