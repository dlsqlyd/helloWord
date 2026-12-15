//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class InvasionRewardsUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/bg/e_close_btn
		public Image e_titleImg; //root/bg/title_img1/title_img/e_title_img
		public GameObject e_damageGo; //root/bg/e_damage_go
		public TextMeshProUGUI e_damageTitleTxt; //root/bg/e_damage_go/e_damage_title_txt
		public RectTransform e_damageLayoutRtf; //root/bg/e_damage_go/e_damage_layout_rtf
		public TextMeshProUGUI e_damageValueTxt; //root/bg/e_damage_go/e_damage_layout_rtf/e_damage_value_txt
		public GameObject e_arrowUpGo; //root/bg/e_damage_go/e_damage_layout_rtf/e_arrow_up_go
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
