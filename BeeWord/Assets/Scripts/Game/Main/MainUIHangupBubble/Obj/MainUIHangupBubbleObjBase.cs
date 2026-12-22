#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class MainUIHangupBubbleObjBase : UIObject
	{
		public UIClickEvent e_bgBtn; //root/e_bg_btn
		public TextMeshProUGUI e_titleTxt; //root/e_title_txt
		public GameObject e_rewardGo; //root/e_reward_go
		public GameObject e_effectGo; //root/e_effect_go
		public RectTransform e_scoreNodeRtf; //root/e_score_node_rtf
		public override void Init()
		{
			e_bgBtn.AddClickListener(OnBgBtn);
		}
		protected virtual void OnBgBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
