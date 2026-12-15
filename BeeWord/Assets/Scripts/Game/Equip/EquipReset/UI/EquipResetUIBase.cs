//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class EquipResetUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/content/e_close_btn
		public Image e_bottomImg; //root/content/panel/e_bottom_img
		public GameObject e_btnGo; //root/content/panel/e_btn_go
		public UIClickEvent e_btnBtn; //root/content/panel/e_btn_go/e_btn_btn
		public TextMeshProUGUI e_btnTxt; //root/content/panel/e_btn_go/e_btn_txt
		public Image e_bgImg; //root/content/panel/e_bg_img
		public Image e_itemImg; //root/content/panel/e_item_img
		public TextMeshProUGUI e_describeTxt; //root/content/panel/e_describe_txt
		public TextMeshProUGUI e_titleTxt; //root/content/panel/e_title_txt
		public GameObject e_rewardsGo; //root/content/panel/e_rewards_go
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_btnBtn.AddClickListener(OnBtnBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnBtnBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
