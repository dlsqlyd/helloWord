#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class MainUIChapterProgressNodeObjBase : UIObject
	{
		public GameObject e_normalBgGo; //root/e_normal_bg_go
		public GameObject e_getBgGo; //root/e_get_bg_go
		public GameObject e_normalGo; //root/e_normal_go
		public GameObject e_lightGo; //root/e_light_go
		public GameObject e_effectGo; //root/e_effect_go
		public UIClickEvent e_goBtn; //root/e_go_btn
		public GameObject e_greyGo; //root/e_grey_go
		public TextMeshProUGUI e_challengeTxt; //root/e_challenge_txt
		public override void Init()
		{
			e_goBtn.AddClickListener(OnGoBtn);
		}
		protected virtual void OnGoBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
