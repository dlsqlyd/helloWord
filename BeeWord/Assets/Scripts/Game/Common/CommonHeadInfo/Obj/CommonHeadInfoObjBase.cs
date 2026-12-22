#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class CommonHeadInfoObjBase : UIObject
	{
		public GameObject e_powerGo; //root/e_power_go
		public TextMeshProUGUI e_powerTxt; //root/e_power_go/e_power_txt
		public UIClickEvent e_headBtn; //root/e_head_btn
		public Image e_headImg; //root/e_head_btn/e_head_img
		public UIClickEvent e_playerAdvanceBtn; //root/e_player_advance_btn
		public GameObject e_playerAdvanceEffectGo; //root/e_player_advance_btn/e_player_advance_effect_go
		public TextMeshProUGUI e_playerAdvanceTxt; //root/e_player_advance_btn/e_player_advance_txt
		public TextMeshProUGUI e_playerAdvanceRateTxt; //root/e_player_advance_btn/e_player_advance_rate_txt
		public GameObject e_playerAdvanceRedPointGo; //root/e_player_advance_btn/e_player_advance_red_point_go
		public override void Init()
		{
			e_headBtn.AddClickListener(OnHeadBtn);
			e_playerAdvanceBtn.AddClickListener(OnPlayerAdvanceBtn);
		}
		protected virtual void OnHeadBtn()
		{
		}
		protected virtual void OnPlayerAdvanceBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
