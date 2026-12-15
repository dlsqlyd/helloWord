//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivitySevenLoginObjBase : UIObject
	{
		public TextMeshProUGUI e_msgTitleTxt; //root/bg2/msg_bg/msg_title/e_msg_title_txt
		public TextMeshProUGUI e_msgTxt; //root/bg2/msg_bg/e_msg_txt
		public TextMeshProUGUI e_loginTitleTxt; //root/bg2/msg_title/e_login_title_txt
		public GameObject e_safeGo; //root/centerBg/e_safe_go
		public UIClickEvent e_tipBtn; //root/centerBg/e_safe_go/e_tip_btn
		public override void Init()
		{
			e_tipBtn.AddClickListener(OnTipBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnTipBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
