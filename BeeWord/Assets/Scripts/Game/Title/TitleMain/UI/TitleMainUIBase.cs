//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class TitleMainUIBase : BaseUI
	{
		public ScrollRect e_uscroll; //root/bottom_node/e_uscroll
		public RectTransform e_spineNodeRtf; //root/character_node/e_spine_node_rtf
		public TextMeshProUGUI e_titleNameTxt; //root/character_node/e_title_name_txt
		public TextMeshProUGUI e_roleNameTxt; //root/character_node/Image/e_role_name_txt
		public GameObject e_noWearTitleGo; //root/e_no_wear_title_go
		public TextMeshProUGUI e_noWearTxt; //root/e_no_wear_title_go/e_no_wear_txt
		public GameObject e_safeGo; //root/e_safe_go
		public UIClickEvent e_backBtn; //root/e_back_btn
		public override void Init()
		{
			e_backBtn.AddClickListener(OnBackBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnBackBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
