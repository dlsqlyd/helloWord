//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class PetSummonItemObjBase : UIObject
	{
		public RectTransform e_effectRtf; //root/e_effect_rtf
		public RectTransform e_petRtf; //root/e_pet_rtf
		public TextMeshProUGUI e_summonNameTxt; //root/e_summon_name_txt
		public TextMeshProUGUI e_summonNumTxt; //root/bg/content/e_summon_num_txt
		public UIClickEvent e_lickBtn; //root/e_lick_btn
		public UIClickEvent e_summonBtn; //root/e_summon_btn
		public Image e_summinIconImg; //root/e_summon_btn/content/e_summin_icon_img
		public TextMeshProUGUI e_summonTxt; //root/e_summon_btn/content/e_summon_txt
		public override void Init()
		{
			e_lickBtn.AddClickListener(OnLickBtn);
			e_summonBtn.AddClickListener(OnSummonBtn);
		}
		protected virtual void OnLickBtn()
		{
		}
		protected virtual void OnSummonBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
