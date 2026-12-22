#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using BGame.Battle;
using Slot.Config;
using DG.Tweening;
namespace Slot.Game
{
	public class CommonMainSkillObjBase : UIObject
	{
		public Image e_skillIconImg; //root/e_skill_icon_img
		public Image e_commonCdImg; //root/e_common_cd_img
		private SkillCfg skillCfg;
		public override void Init()
		{
		}
		public void Refresh(int skillId)
		{
			if(ConfigCenter.SkillCfgColl != null)
			{
                skillCfg = ConfigCenter.SkillCfgColl.GetDataById(skillId);
                baseUI.SetImageSprite(e_skillIconImg, GameConst.IconSkillPath, skillCfg.SkillIcon);
            } 
		}

		public void SetCommondCD()
		{
			DOTween.Kill(e_commonCdImg);
			if (skillCfg == null)
				return;
            bool hasCommonCd = skillCfg.CommonCd > 0;
            e_commonCdImg.gameObject.SetActive(hasCommonCd);
            if (hasCommonCd)
            {

                e_commonCdImg.fillAmount = 1f;
                e_commonCdImg.DOFillAmount(0, skillCfg.CommonCd / 1000f)
                    .OnComplete(() => e_commonCdImg.gameObject.SetActive(false));
            }
		}

	}
}

#endif  // [disabled]
