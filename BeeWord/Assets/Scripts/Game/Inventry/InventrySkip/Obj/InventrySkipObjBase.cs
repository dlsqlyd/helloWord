//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class InventrySkipObjBase : UIObject
	{
		public UIClickEvent e_skipBtn; //root/e_skip_btn
		public TextMeshProUGUI e_routeNameTxt; //root/e_skip_btn/e_routeName_txt
		public override void Init()
		{
			e_skipBtn.AddClickListener(OnSkipBtn);
		}
		protected virtual void OnSkipBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
