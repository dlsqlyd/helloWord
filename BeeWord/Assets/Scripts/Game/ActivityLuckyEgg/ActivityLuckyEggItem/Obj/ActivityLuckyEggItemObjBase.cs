//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityLuckyEggItemObjBase : UIObject
	{
		public GameObject e_normalEggGo; //root/egg_node/e_normal_egg_go
		public GameObject e_hammerGo; //root/egg_node/e_normal_egg_go/e_hammer_go
		public GameObject e_breakEggGo; //root/egg_node/e_break_egg_go
		public GameObject e_breakEggTopGo; //root/egg_node/e_break_egg_go/e_break_egg_top_go
		public UIClickEvent e_clickBtn; //root/e_click_btn
		public override void Init()
		{
			e_clickBtn.AddClickListener(OnClickBtn);
		}
		protected virtual void OnClickBtn()
		{
		}
	}
}
