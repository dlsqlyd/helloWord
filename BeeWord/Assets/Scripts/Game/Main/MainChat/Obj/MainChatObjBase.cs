//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class MainChatObjBase : UIObject
	{
		public UIClickEvent e_chatBtn; //root/e_chat_btn
		public override void Init()
		{
			e_chatBtn.AddClickListener(OnChatBtn);
		}
		protected virtual void OnChatBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
