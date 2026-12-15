//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class HuntingObjBase : UIObject
	{
		public Image e_huntingImg; //root/bg/e_hunting_img
		public RectTransform e_huntEffecRtf; //root/bg/e_hunting_img/e_hunt_effec_rtf
		public UIClickEvent e_clickBtn; //root/bg/e_click_btn
		public GameObject e_guideFingerGo; //root/bg/e_guide_finger_go
		public UIClickEvent e_svipBtn; //root/e_svip_btn
		public TextMeshProUGUI e_svipTxt; //root/e_svip_btn/e_svip_txt
		public UIClickEvent e_bagBtn; //root/e_bag_btn
		public TextMeshProUGUI e_bagTxt; //root/e_bag_btn/e_bag_txt
		public UIClickEvent e_guildBtn; //root/e_guild_btn
		public TextMeshProUGUI e_guildTxt; //root/e_guild_btn/e_guild_txt
		public UIClickEvent e_autoBtn; //root/e_auto_btn
		public TextMeshProUGUI e_autoTxt; //root/e_auto_btn/e_auto_txt
		public override void Init()
		{
			e_clickBtn.AddClickListener(OnClickBtn);
			e_svipBtn.AddClickListener(OnSvipBtn);
			e_bagBtn.AddClickListener(OnBagBtn);
			e_guildBtn.AddClickListener(OnGuildBtn);
			e_autoBtn.AddClickListener(OnAutoBtn);
		}
		protected virtual void OnClickBtn()
		{
		}
		protected virtual void OnSvipBtn()
		{
		}
		protected virtual void OnBagBtn()
		{
		}
		protected virtual void OnGuildBtn()
		{
		}
		protected virtual void OnAutoBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
