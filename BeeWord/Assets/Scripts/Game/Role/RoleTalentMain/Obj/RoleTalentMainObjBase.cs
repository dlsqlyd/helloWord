//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class RoleTalentMainObjBase : UIObject
	{
		public GameObject e_safeGo; //root/e_safe_go
		public UIClickEvent e_infoBtn; //root/e_safe_go/e_info_btn
		public TextMeshProUGUI e_titleTxt; //root/e_safe_go/title_bg/e_title_txt
		public UIClickEvent e_treeTabBtn; //root/bottom_node/e_tree_tab_btn
		public GameObject e_treeTabLightGo; //root/bottom_node/e_tree_tab_btn/e_tree_tab_light_go
		public TextMeshProUGUI e_treeTabBtnTxt; //root/bottom_node/e_tree_tab_btn/e_tree_tab_btn_txt
		public UIClickEvent e_pointTabBtn; //root/bottom_node/e_point_tab_btn
		public GameObject e_pointTabLightGo; //root/bottom_node/e_point_tab_btn/e_point_tab_light_go
		public TextMeshProUGUI e_pointTabBtnTxt; //root/bottom_node/e_point_tab_btn/e_point_tab_btn_txt
		public override void Init()
		{
			e_infoBtn.AddClickListener(OnInfoBtn);
			e_treeTabBtn.AddClickListener(OnTreeTabBtn);
			e_pointTabBtn.AddClickListener(OnPointTabBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnInfoBtn()
		{
		}
		protected virtual void OnTreeTabBtn()
		{
		}
		protected virtual void OnPointTabBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
