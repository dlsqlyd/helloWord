#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class PlayerInfoSkillItemObjBase : UIObject
	{
		public Image e_skillIconImg; //root/e_skill_icon_img
		public GameObject e_smashBgGo; //root/e_smash_bg_go
		public Image e_smashIconImg; //root/e_smash_bg_go/e_smash_icon_img
		public UIClickEvent e_clickBtn; //root/e_click_btn
		public override void Init()
		{
			e_clickBtn.AddClickListener(OnClickBtn);
		}
		protected virtual void OnClickBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
