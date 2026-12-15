//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class RefineAttrItemObjBase : UIObject
	{
		public UIClickEvent e_lockBtn; //root/e_lock_btn
		public GameObject e_contentGo; //root/e_content_go
		public GameObject e_arrowGo; //root/e_content_go/e_arrow_go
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
