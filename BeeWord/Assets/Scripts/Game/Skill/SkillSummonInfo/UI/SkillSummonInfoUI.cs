using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
    public class SkillSummonInfoUI : SkillSummonInfoUIBase
    {
        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        public override void LanguageChange()
        {
            base.LanguageChange();
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText33);
            e_desTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText34);
            e_curProbabilityTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText35);
            e_preProbabilityTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText37);
            var skillDataHub = DataCenter.SkillData;
            var level = skillDataHub.GetGachaLevel(out _, out _, out _, out _);
            var gachaProbabilityCur = skillDataHub.GetGachaProbability(level - 1);
            var gachaProbabilityNext = skillDataHub.GetGachaProbability(level);
            if (gachaProbabilityCur == null)
            {
                return;
            }
            e_curProbabilityNumTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText36),
                GameUtils.GetF2(gachaProbabilityCur[0]/100f),
                GameUtils.GetF2(gachaProbabilityCur[1]/100f),
                GameUtils.GetF2(gachaProbabilityCur[2]/100f),
                GameUtils.GetF2(gachaProbabilityCur[3]/100f));
            if (gachaProbabilityNext == null)
            {
                e_preLineImg.gameObject.SetActive(false);
                e_preProbabilityTxt.gameObject.SetActive(false);
                e_preProbabilityImg.gameObject.SetActive(false);
            }
            else
            {
                e_preLineImg.gameObject.SetActive(true);
                e_preProbabilityTxt.gameObject.SetActive(true);
                e_preProbabilityImg.gameObject.SetActive(true);
                e_preProbabilityNumTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText36),
                    GameUtils.GetF2(gachaProbabilityNext[0]/100f),
                    GameUtils.GetF2(gachaProbabilityNext[1]/100f),
                    GameUtils.GetF2(gachaProbabilityNext[2]/100f),
                    GameUtils.GetF2(gachaProbabilityNext[3]/100f));
            }
        }
    }
}
