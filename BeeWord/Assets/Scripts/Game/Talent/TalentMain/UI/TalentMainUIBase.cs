//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class TalentMainUIBase : BaseUI
	{
		public GameObject e_safeGo; //root/e_safe_go
		public UIClickEvent e_infoBtn; //root/e_safe_go/e_info_btn
		public TextMeshProUGUI e_titleTxt; //root/e_safe_go/title_bg/e_title_txt
		public override void Init()
		{
			e_infoBtn.AddClickListener(OnInfoBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnInfoBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
