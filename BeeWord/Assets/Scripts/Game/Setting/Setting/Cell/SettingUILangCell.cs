#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class SettingUILangCell : SettingUILangCellBase
	{
		public void Refresh(string langName, bool select)
		{
			e_selectedGo.SetActive(select);
			// e_langNameTxt.text = select ? $"<color=#A67762>{langName}</color>" : $"<color=#A67762>{langName}</color>";
			e_langNameTxt.text = $"<color=#513F37>{langName}</color>";
		}
	}
}

#endif  // [disabled]
