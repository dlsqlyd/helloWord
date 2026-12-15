//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class WeaponSummonResultUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/content/title_node/bg/e_title_txt
		public ScrollRect e_uscroll; //root/content/e_uscroll
		public BaseCell e_cell; //root/content/e_uscroll/viewport/content/e_cell
		public GameObject e_safeGo; //root/e_safe_go
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnCloseBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class WeaponSummonResultUICellBase : BaseCell
	{
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
