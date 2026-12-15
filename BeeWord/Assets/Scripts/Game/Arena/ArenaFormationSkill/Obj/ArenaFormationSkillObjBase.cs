//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ArenaFormationSkillObjBase : UIObject
	{
		public GameObject e_addIconGo; //root/mark_bg/e_add_icon_go
		public UIClickEvent e_lockBtn; //root/mark_bg/e_lock_btn
		public TextMeshProUGUI e_lockTxt; //root/mark_bg/e_lock_btn/e_lock_txt
		public override void Init()
		{
			e_lockBtn.AddClickListener(OnLockBtn);
		}
		protected virtual void OnLockBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
