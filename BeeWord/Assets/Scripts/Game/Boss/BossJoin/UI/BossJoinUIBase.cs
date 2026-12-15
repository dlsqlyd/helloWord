//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class BossJoinUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/e_title_txt
		public TextMeshProUGUI e_inputTipsTxt; //root/InputContent/Text Area/e_input_tips_txt
		public TextMeshProUGUI e_inputTxt; //root/InputContent/Text Area/e_input_txt
		public UIClickEvent e_joinPriviteBtn; //root/e_join_privite_btn
		public TextMeshProUGUI e_joinPriviteTxt; //root/e_join_privite_btn/layout/e_join_privite_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_joinPriviteBtn.AddClickListener(OnJoinPriviteBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnJoinPriviteBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
