#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class CommonArenaSkillObjBase : UIObject
	{
		public Image e_skillIconImg; //root/e_skill_icon_img
		public TextMeshProUGUI e_skillLvTxt; //root/e_skill_lv_txt
		public TextMeshProUGUI e_noEnergeTxt; //root/e_no_energe_txt
		public Image e_cdImg; //root/e_cd_img
		public TextMeshProUGUI e_cdTxt; //root/e_cd_img/e_cd_txt
		public Image e_commonCdImg; //root/e_common_cd_img
		public GameObject e_releaseEffectGo; //root/e_release_effect_go
		public GameObject e_cdCompleteEffectGo; //root/e_cd_complete_effect_go
		public override void Init()
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
