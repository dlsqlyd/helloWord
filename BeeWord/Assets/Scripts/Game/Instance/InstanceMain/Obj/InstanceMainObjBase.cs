//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class InstanceMainObjBase : UIObject
	{
		public UIClickEvent e_playerAdvanceBtn; //root/e_player_advance_btn
		public RectTransform e_playerAdvanceTitleBgRtf; //root/e_player_advance_btn/e_player_advance_title_bg_rtf
		public TextMeshProUGUI e_playerAdvanceTxt; //root/e_player_advance_btn/e_player_advance_title_bg_rtf/e_player_advance_txt
		public UIClickEvent e_free1Btn; //root/e_free1_btn
		public UIClickEvent e_free2Btn; //root/e_free2_btn
		public UIClickEvent e_free3Btn; //root/e_free3_btn
		public GameObject e_safeGo; //root/e_safe_go
		public override void Init()
		{
			e_playerAdvanceBtn.AddClickListener(OnPlayerAdvanceBtn);
			e_free1Btn.AddClickListener(OnFree1Btn);
			e_free2Btn.AddClickListener(OnFree2Btn);
			e_free3Btn.AddClickListener(OnFree3Btn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnPlayerAdvanceBtn()
		{
		}
		protected virtual void OnFree1Btn()
		{
		}
		protected virtual void OnFree2Btn()
		{
		}
		protected virtual void OnFree3Btn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
