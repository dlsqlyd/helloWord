using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using SP.Base;
namespace Slot.Game
{
	public class SkillInfoUICell : SkillInfoUICellBase
	{
        public UIEffect UpgradeEffect;
        private SkillLanguageCfg skillLanguageCfg;
        private RectTransform descRectTransform;
        private UIClickEvent descBtn;
        public override void Init()
        {
            base.Init();
            descRectTransform = e_descTxt.GetComponent<RectTransform>();
            descBtn = e_descTxt.GetComponent<UIClickEvent>();
            descBtn.AddClickListener(OnClickDescBtn);
        }

        public void Refresh(SkillCfg cfg, int curLevel, int skillEntityLevel, bool isUpgrade)
        {
            int cfgLevel = cfg.SkillLevel;
            bool isUnlock = curLevel >= cfgLevel;
            skillLanguageCfg = ConfigCenter.SkillLanguageCfgColl.GetDataById(cfg.Id);
            e_lockBgGo.SetActive(!isUnlock);
            e_unlockBgGo.SetActive(isUnlock);
            e_lockMarkGo.SetActive(!isUnlock);
            e_unlockMarkGo.SetActive(isUnlock);

            e_levelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, skillEntityLevel);
            e_unlockTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActActive2);

            e_descTxt.text = skillLanguageCfg.SkillDescription;

            bool enableDescBtn = !string.IsNullOrEmpty(skillLanguageCfg.SkillDescriptionTips) && skillLanguageCfg.SkillDescriptionTips != null;
            descBtn.enabled = enableDescBtn;

            if (isUpgrade && curLevel == cfgLevel)
            {
                UpgradeEffect?.Play();
            }
        }

        private void OnClickDescBtn()
        {
            SkillController.Instance.OpenCommonSkillTipsUI(descRectTransform, skillLanguageCfg.SkillName, skillLanguageCfg.SkillDescriptionTips);
        }
    }
}
