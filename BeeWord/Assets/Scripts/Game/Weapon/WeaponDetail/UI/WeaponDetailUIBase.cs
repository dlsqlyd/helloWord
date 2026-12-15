//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class WeaponDetailUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public Image e_qualityImg; //root/content/e_quality_img
		public TextMeshProUGUI e_titleTxt; //root/content/e_title_txt
		public TextMeshProUGUI e_weaponStageTxt; //root/content/e_weapon_stage_txt
		public TextMeshProUGUI e_attrTitleTxt; //root/content/attr_title_bg/e_attr_title_txt
		public ScrollRect e_uscroll; //root/content/e_uscroll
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
