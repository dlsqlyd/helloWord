#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class MainCenterObjBase : UIObject
	{
		public RectTransform e_objsNodeRtf; //root/e_objs_node_rtf
		public UIClickEvent e_challengeBtn; //root/e_challenge_btn
		public TextMeshProUGUI e_powerCostTxt; //root/e_challenge_btn/bg/e_power_cost_txt
		public TextMeshProUGUI e_challengeBtnTxt; //root/e_challenge_btn/e_challenge_btn_txt
		public override void Init()
		{
			e_challengeBtn.AddClickListener(OnChallengeBtn);
		}
		protected virtual void OnChallengeBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
