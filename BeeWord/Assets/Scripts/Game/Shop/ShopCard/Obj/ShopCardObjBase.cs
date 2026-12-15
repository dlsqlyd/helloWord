//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ShopCardObjBase : UIObject
	{
		public TextMeshProUGUI e_getNowTxt; //root/getNowBg/e_getNow_txt
		public TextMeshProUGUI e_getDailyTxt; //root/getDailyBg/e_getDaily_txt
		public GameObject e_timeNodeGo; //root/e_timeNode_go
		public TextMeshProUGUI e_timeTxt; //root/e_timeNode_go/e_time_txt
		public GameObject e_normalGo; //root/e_normal_go
		public TextMeshProUGUI e_normalEffect1Txt; //root/e_normal_go/effect1/e_normal_effect1_txt
		public TextMeshProUGUI e_normalEffect2Txt; //root/e_normal_go/effect2/e_normal_effect2_txt
		public Image e_titleImg; //root/e_normal_go/e_title_img
		public UIClickEvent e_cardBtn; //root/e_card_btn
		public TextMeshProUGUI e_cardTxt; //root/e_card_btn/e_card_txt
		public Image e_cardBuyImg; //root/e_card_btn/e_card_buy_img
		public override void Init()
		{
			e_cardBtn.AddClickListener(OnCardBtn);
		}
		protected virtual void OnCardBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
