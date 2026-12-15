using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using SP.Base;

namespace Slot.Game
{
	public class WeaponAttrDescItemObj : WeaponAttrDescItemObjBase
	{
        public UIEffect EffectObj;
        private RectTransform layoutRtf;
        public override void Init()
        {
            base.Init();
            layoutRtf = GetComponent<RectTransform>();
        }

        public void Refresh(int attrId, int attrValue)
        {
            e_effectGo.SetActive(false);
            e_attrGo.SetActive(true);
            e_wordDescTxt.gameObject.SetActive(false);

            var attrCfg = ConfigCenter.AttributesCfgColl.GetDataById(attrId);
            var attrLanguage = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attrId);
            string strAttr = GameUtils.FormatAttrValue(attrCfg.AttribType, attrValue, false);
            e_attrNameTxt.text = attrLanguage.AttribName;
            e_attrValueTxt.text = strAttr;

            LayoutRebuilder.ForceRebuildLayoutImmediate(layoutRtf);
        }

        public void Refresh(int wordSkillId)
        {
            e_effectGo.SetActive(false);
            e_attrGo.SetActive(false);
            e_wordDescTxt.gameObject.SetActive(true);
            var skillLanguage = ConfigCenter.SkillWeaponLanguageCfgColl.GetDataById(wordSkillId);
            if (skillLanguage == null)
            {
                RELog.LogError($"技能专武多语言配置缺失  skillId = {wordSkillId}");
                return;
            }
            e_wordDescTxt.text = skillLanguage.SkillDescription;

            LayoutRebuilder.ForceRebuildLayoutImmediate(layoutRtf);
        }

        public void PlayEffect()
        {
            e_effectGo.SetActive(true);
            EffectObj?.Play();
        }

    }
}
