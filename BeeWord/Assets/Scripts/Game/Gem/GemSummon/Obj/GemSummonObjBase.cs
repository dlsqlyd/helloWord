//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GemSummonObjBase : UIObject
	{
		public GameObject e_summonGemGo; //root/e_summon_gem_go
		public GameObject e_safeGo; //root/info_content/e_safe_go
		public Image e_advancetitleImg; //root/info_content/e_safe_go/titleBg/e_advancetitle_img
		public UIClickEvent e_advanceHelpBtn; //root/info_content/e_safe_go/e_advanceHelp_btn
		public UIClickEvent e_mouthBtn; //root/info_content/e_safe_go/e_mouth_btn
		public TextMeshProUGUI e_mouthTxt; //root/info_content/e_safe_go/e_mouth_btn/bg/e_mouth_txt
		public TextMeshProUGUI e_gemSelectTxt; //root/info_content/e_safe_go/e_gemSelect_txt
		public GameObject e_gemSelectedGo; //root/info_content/e_safe_go/e_gemSelected_go
		public Image e_gemSelectQualityImg; //root/info_content/e_safe_go/e_gemSelected_go/e_gemSelectQuality_img
		public Image e_gemSelectIconImg; //root/info_content/e_safe_go/e_gemSelected_go/e_gemSelectIcon_img
		public Image e_gemSelectTypeIconImg; //root/info_content/e_safe_go/e_gemSelected_go/gem/e_gemSelectType_icon_img
		public UIClickEvent e_gemSummonSelectBtn; //root/info_content/e_safe_go/e_gemSummonSelect_btn
		public GameObject e_advanceGo; //root/e_advance_go
		public GameObject e_advanceGacaOneGo; //root/e_advance_go/e_advanceGacaOne_go
		public TextMeshProUGUI e_freeTxt; //root/e_advance_go/e_advanceGacaOne_go/bg/e_free_txt
		public UIClickEvent e_advanceGacaOneBtn; //root/e_advance_go/e_advanceGacaOne_go/e_advanceGacaOne_btn
		public TextMeshProUGUI e_advanceGacaOneTxt; //root/e_advance_go/e_advanceGacaOne_go/e_advanceGacaOne_btn/content/e_advanceGacaOne_txt
		public UIClickEvent e_advanceGacaTenBtn; //root/e_advance_go/advanceGacaTen/e_advanceGacaTen_btn
		public TextMeshProUGUI e_advanceGacaTenTxt; //root/e_advance_go/advanceGacaTen/e_advanceGacaTen_btn/e_advanceGacaTen_txt
		public TextMeshProUGUI e_advanceTipsTxt; //root/e_advance_go/e_advanceTips_txt
		public UIClickEvent e_stopEffectBtn; //root/e_stopEffect_btn
		public override void Init()
		{
			e_advanceHelpBtn.AddClickListener(OnAdvanceHelpBtn);
			e_mouthBtn.AddClickListener(OnMouthBtn);
			e_gemSummonSelectBtn.AddClickListener(OnGemSummonSelectBtn);
			e_advanceGacaOneBtn.AddClickListener(OnAdvanceGacaOneBtn);
			e_advanceGacaTenBtn.AddClickListener(OnAdvanceGacaTenBtn);
			e_stopEffectBtn.AddClickListener(OnStopEffectBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnAdvanceHelpBtn()
		{
		}
		protected virtual void OnMouthBtn()
		{
		}
		protected virtual void OnGemSummonSelectBtn()
		{
		}
		protected virtual void OnAdvanceGacaOneBtn()
		{
		}
		protected virtual void OnAdvanceGacaTenBtn()
		{
		}
		protected virtual void OnStopEffectBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
