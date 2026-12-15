//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class AdventureHangupRewardObjBase : UIObject
	{
		public GameObject e_effectGo; //root/e_effect_go
		public GameObject e_rewardGo; //root/e_reward_go
		public UIClickEvent e_rewardBtn; //root/e_reward_go/e_reward_btn
		public Image e_rewardImg; //root/e_reward_img
		public override void Init()
		{
			e_rewardBtn.AddClickListener(OnRewardBtn);
		}
		protected virtual void OnRewardBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
