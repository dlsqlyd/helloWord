#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class PlayerAdvanceMainUIBase : BaseUI
	{
		public GameObject e_safeGo; //root/e_safe_go
		public UIClickEvent e_infoBtn; //root/e_safe_go/e_info_btn
		public RectTransform e_soulNodeRtf; //root/e_soul_node_rtf
		public RectTransform e_roleNodeRtf; //root/e_role_node_rtf
		public UIClickEvent e_stageBtn; //root/e_role_node_rtf/e_stage_btn
		public TextMeshProUGUI e_stageBtnTxt; //root/e_role_node_rtf/e_stage_btn/e_stage_btn_txt
		public TextMeshProUGUI e_advanceTxt; //root/bottom_node/e_advance_txt
		public Image e_progressImg; //root/bottom_node/progress_node/bg/e_progress_img
		public TextMeshProUGUI e_progressTxt; //root/bottom_node/progress_node/e_progress_txt
		public GameObject e_fullProgressGo; //root/bottom_node/progress_node/e_full_progress_go
		public GameObject e_addProgressGo; //root/bottom_node/progress_node/e_add_progress_go
		public GameObject e_progressAddExpGo; //root/bottom_node/progress_node/e_progress_add_exp_go
		public TextMeshProUGUI e_progressAddTxt; //root/bottom_node/progress_node/e_progress_add_exp_go/e_progress_add_txt
		public TextMeshProUGUI e_dailyLimitTxt; //root/bottom_node/use_btn_node/e_daily_limit_txt
		public TextMeshProUGUI e_remainTimeTxt; //root/bottom_node/use_btn_node/e_remain_time_txt
		public UIClickEvent e_useBtn; //root/bottom_node/use_btn_node/e_use_btn
		public TextMeshProUGUI e_useBtnTxt; //root/bottom_node/use_btn_node/e_use_btn/e_use_btn_txt
		public Image e_consumeImg; //root/bottom_node/use_btn_node/e_use_btn/e_consume_img
		public TextMeshProUGUI e_consumeNumTxt; //root/bottom_node/use_btn_node/e_use_btn/e_consume_img/e_consume_num_txt
		public RectTransform e_fingerRtf; //root/e_finger_rtf
		public RectTransform e_flyExpRtf; //root/e_fly_exp_rtf
		public UIClickEvent e_backBtn; //root/e_back_btn
		public override void Init()
		{
			e_infoBtn.AddClickListener(OnInfoBtn);
			e_stageBtn.AddClickListener(OnStageBtn);
			e_useBtn.AddClickListener(OnUseBtn);
			e_backBtn.AddClickListener(OnBackBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnInfoBtn()
		{
		}
		protected virtual void OnStageBtn()
		{
		}
		protected virtual void OnUseBtn()
		{
		}
		protected virtual void OnBackBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
