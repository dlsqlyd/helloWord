//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GemSummonItemObjBase : UIObject
	{
		public GameObject e_gemItemGo; //root/bg/content/e_gemItem_go
		public Image e_qualityImg; //root/bg/content/e_gemItem_go/e_quality_img
		public Image e_iconImg; //root/bg/content/e_gemItem_go/e_icon_img
		public GameObject e_typeIconGo; //root/bg/content/e_gemItem_go/e_type_Icon_go
		public Image e_typeIconImg; //root/bg/content/e_gemItem_go/e_type_Icon_go/e_type_icon_img
		public TextMeshProUGUI e_summonNumTxt; //root/bg/content/e_summon_num_txt
		public UIClickEvent e_gemItemBtn; //root/bg/content/e_gemItem_btn
		public TextMeshProUGUI e_summonNameTxt; //root/e_summon_name_txt
		public UIClickEvent e_summonBtn; //root/summon_btn/e_summon_btn
		public Image e_summinIconImg; //root/summon_btn/e_summon_btn/content/e_summin_icon_img
		public TextMeshProUGUI e_summonTxt; //root/summon_btn/e_summon_btn/content/e_summon_txt
		public GameObject e_gemAppearEffectGo; //root/e_gem_appear_effect_go
		public override void Init()
		{
			e_gemItemBtn.AddClickListener(OnGemItemBtn);
			e_summonBtn.AddClickListener(OnSummonBtn);
		}
		protected virtual void OnGemItemBtn()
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
