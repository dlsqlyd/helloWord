//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class AdventureBannerObjBase : UIObject
	{
		public GameObject e_bossNormalGo; //root/e_boss_normal_go
		public GameObject e_lockObjGo; //root/e_lock_obj_go
		public GameObject e_passObjGo; //root/e_pass_obj_go
		public GameObject e_curObjGo; //root/e_cur_obj_go
		public TextMeshProUGUI e_levelTxt; //root/e_level_txt
		public UIClickEvent e_btn; //root/e_btn
		public override void Init()
		{
			e_btn.AddClickListener(OnBtn);
		}
		protected virtual void OnBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
