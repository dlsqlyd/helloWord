//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityCastleItemObjBase : UIObject
	{
		public GameObject e_lightGo; //root/e_light_go
		public TextMeshProUGUI e_nameTxt; //root/e_name_txt
		public TextMeshProUGUI e_peopleContainTxt; //root/people_contain_node/e_people_contain_txt
		public TextMeshProUGUI e_scoreTxt; //root/score_node/e_score_txt
		public UIClickEvent e_joinBtn; //root/join_btn/e_join_btn
		public Image e_joinBtnImg; //root/join_btn/e_join_btn/e_join_btn_img
		public Image e_joinBtnGreenImg; //root/join_btn/e_join_btn/e_join_btn_green_img
		public Image e_joinBtnGreyImg; //root/join_btn/e_join_btn/e_join_btn_grey_img
		public TextMeshProUGUI e_joinBtnFreeTxt; //root/join_btn/e_join_btn/e_join_btn_free_txt
		public GameObject e_joinBtnCostGo; //root/join_btn/e_join_btn/e_join_btn_cost_go
		public TextMeshProUGUI e_joinBtnCostNumTxt; //root/join_btn/e_join_btn/e_join_btn_cost_go/e_join_btn_cost_num_txt
		public TextMeshProUGUI e_joinBtnCostTxt; //root/join_btn/e_join_btn/e_join_btn_cost_go/e_join_btn_cost_txt
		public GameObject e_curMarkGo; //root/e_cur_mark_go
		public CircleImage e_headCimg; //root/e_cur_mark_go/bg/e_head_cimg
		public override void Init()
		{
			e_joinBtn.AddClickListener(OnJoinBtn);
		}
		protected virtual void OnJoinBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
