//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivitySevenProgressItemObjBase : UIObject
	{
		public TextMeshProUGUI e_valueTxt; //root/e_value_txt
		public GameObject e_canRewardGo; //root/e_can_reward_go
		public UIClickEvent e_rewardBtn; //root/e_can_reward_go/e_reward_btn
		public GameObject e_rewardedGo; //root/e_rewarded_go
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
