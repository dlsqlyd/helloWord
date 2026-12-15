//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ArenaRewardListObjBase : UIObject
	{
		public GameObject e_rankGo; //root/e_rank_go
		public TextMeshProUGUI e_rankTxt; //root/e_rank_go/e_rank_txt
		public GameObject e_stageGo; //root/e_stage_go
		public Image e_rankIconImg; //root/e_stage_go/e_rank_icon_img
		public TextMeshProUGUI e_rankStageTxt; //root/e_stage_go/e_rank_stage_txt
		public TextMeshProUGUI e_heroRankNumTxt; //root/e_hero_rank_num_txt
		public Image e_receivedImg; //root/status_rtf/e_received_img
		public TextMeshProUGUI e_receivedTxt; //root/status_rtf/e_received_img/e_received_txt
		public Image e_cantReceiveImg; //root/status_rtf/e_cant_receive_img
		public TextMeshProUGUI e_cantReceiveTxt; //root/status_rtf/e_cant_receive_img/e_cant_receive_txt
		public UIClickEvent e_canReceiveBtn; //root/status_rtf/e_can_receive_btn
		public TextMeshProUGUI e_canReceiveTxt; //root/status_rtf/e_can_receive_btn/e_can_receive_txt
		public override void Init()
		{
			e_canReceiveBtn.AddClickListener(OnCanReceiveBtn);
		}
		protected virtual void OnCanReceiveBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
