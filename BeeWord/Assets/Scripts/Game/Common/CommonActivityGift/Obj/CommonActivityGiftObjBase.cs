#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class CommonActivityGiftObjBase : UIObject
	{
		public GameObject e_normalBgGo; //root/e_normal_bg_go
		public GameObject e_gotBgGo; //root/e_got_bg_go
		public TextMeshProUGUI e_titleTxt; //root/e_title_txt
		public TextMeshProUGUI e_limitTxt; //root/e_limit_txt
		public UIClickEvent e_freeBtn; //root/e_free_btn
		public TextMeshProUGUI e_freeBtnTxt; //root/e_free_btn/e_free_btn_txt
		public UIClickEvent e_freeAdBtn; //root/e_free_ad_btn
		public TextMeshProUGUI e_freeAdBtnTxt; //root/e_free_ad_btn/e_free_ad_btn_txt
		public UIClickEvent e_buyBtn; //root/e_buy_btn
		public TextMeshProUGUI e_buyBtnTxt; //root/e_buy_btn/e_buy_btn_txt
		public GameObject e_gotGo; //root/e_got_go
		public TextMeshProUGUI e_gotTxt; //root/e_got_go/e_got_txt
		public GameObject e_priceMarkGo; //root/e_price_mark_go
		public TextMeshProUGUI e_priceMarkTxt; //root/e_price_mark_go/e_price_mark_txt
		public override void Init()
		{
			e_freeBtn.AddClickListener(OnFreeBtn);
			e_freeAdBtn.AddClickListener(OnFreeAdBtn);
			e_buyBtn.AddClickListener(OnBuyBtn);
		}
		protected virtual void OnFreeBtn()
		{
		}
		protected virtual void OnFreeAdBtn()
		{
		}
		protected virtual void OnBuyBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
