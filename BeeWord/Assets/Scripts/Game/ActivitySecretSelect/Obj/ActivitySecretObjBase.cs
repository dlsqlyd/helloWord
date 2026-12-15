//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivitySecretObjBase : UIObject
	{
		public GameObject e_safeGo; //root/e_safe_go
		public TextMeshProUGUI e_titleTxt; //root/e_safe_go/e_title_img
		public TextMeshProUGUI e_timeTxt; //root/e_safe_go/time_node/e_time_txt
		public UIClickEvent e_helpBtn; //root/e_safe_go/e_help_btn
		public UIClickEvent e_chooseBtn; //root/choose_btn/e_choose_btn
		public TextMeshProUGUI e_SummonTipsTxt; //root/e_safe_go/e_title_img
		public UIClickEvent e_chooseBtn1; 
		public UIClickEvent e_chooseBtn2; 
		public TextMeshProUGUI e_chooseBtnTxt; //root/choose_btn/e_choose_btn/e_choose_btn_txt
		public GameObject e_summonOneGo; //root/summon_one_go/e_summon_one_go
		public TextMeshProUGUI e_oneConsumeTxt; //root/summon_one_go/e_summon_one_go/consume_go/e_one_consume_txt
		public UIClickEvent e_oneGachaBtn; //root/summon_one_go/e_summon_one_go/e_one_gacha_btn
		public TextMeshProUGUI e_oneGachaTxt; //root/summon_one_go/e_summon_one_go/e_one_gacha_btn/e_one_gacha_txt
		public GameObject e_summonTenGo; //root/summon_ten_go/e_summon_ten_go
		public TextMeshProUGUI e_tenConsumeTxt; //root/summon_ten_go/e_summon_ten_go/consume_go/e_ten_consume_txt
		public UIClickEvent e_tenGachaBtn; //root/summon_ten_go/e_summon_ten_go/e_ten_gacha_btn
		public TextMeshProUGUI e_tenGachaTxt; //root/summon_ten_go/e_summon_ten_go/e_ten_gacha_btn/e_ten_gacha_txt
		public override void Init()
		{
			e_helpBtn.AddClickListener(OnHelpBtn);
			e_chooseBtn.AddClickListener(OnChooseBtn);
			e_chooseBtn1.AddClickListener(OnChooseBtn);
			e_chooseBtn2.AddClickListener(OnChooseBtn);
			e_oneGachaBtn.AddClickListener(OnOneGachaBtn);
			e_tenGachaBtn.AddClickListener(OnTenGachaBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnHelpBtn()
		{
		}
		protected virtual void OnChooseBtn()
		{
		}
		protected virtual void OnOneGachaBtn()
		{
		}
		protected virtual void OnTenGachaBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
