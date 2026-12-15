//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityshadowNextLevelUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public GameObject e_curGo; //root/e_cur_go
		public Image e_curBgImg; //root/e_cur_go/e_cur_bg_img
		public TextMeshProUGUI e_curLayerNameTxt; //root/e_cur_go/e_cur_layer_name_txt
		public UIClickEvent e_searchBtn; //root/e_cur_go/e_search_btn
		public GameObject e_lockGo; //root/e_lock_go
		public TextMeshProUGUI e_GoTxt; //root/e_lock_go/e_lock_txt
		public TextMeshProUGUI e_lockDesTxt; //root/e_lock_go/e_lock_des_txt
		public GameObject e_enterGo; //root/e_enter_go
		public GameObject e_conditionGo; //root/e_enter_go/e_condition_go
		public GameObject e_monsterGo; //root/e_enter_go/e_condition_go/e_monster_go
		public TextMeshProUGUI e_conditionTxt; //root/e_enter_go/e_condition_go/e_condition_txt
		public UIClickEvent e_conditionBtn; //root/e_enter_go/e_item_go/item_btn/e_item_btn
		public TextMeshProUGUI e_itemBtnTxt; //root/e_enter_go/e_item_go/item_btn/e_item_btn/e_item_btn_txt
		public TextMeshProUGUI e_conditionBtnTxt;
		public TextMeshProUGUI e_tipsTxt; //root/e_enter_go/e_tips_txt
		public Image e_levelBgImg;
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_searchBtn.AddClickListener(OnSearchBtn);
			e_conditionBtn.AddClickListener(OnConditionBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnSearchBtn()
		{
		}
		protected virtual void OnConditionBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
