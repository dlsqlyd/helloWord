#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;

namespace Slot.Game
{
	public class CommonAttrUpgradeItemObj : CommonAttrUpgradeItemObjBase
	{
        public UIEffect UpgradeEffect;

        public override void Init()
        {
            base.Init();
        }

        public void Refresh(int attrId, int curAttrValue, int nextAttrValue, bool isMax, bool checkPercent = false)
        {
            var attrCfg = ConfigCenter.AttributesCfgColl.GetDataById(attrId);
            var attrLanguage = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attrId);
            e_attrNameTxt.text = attrLanguage.AttribName;

            string curValueStr = $"+{(float)curAttrValue / 10}%";
            string nextValueStr = $"+{(float)nextAttrValue / 10}%";
            if (checkPercent)
            {
                curValueStr = GameUtils.FormatAttrValue(attrCfg.AttribType, curAttrValue, true);
                nextValueStr = GameUtils.FormatAttrValue(attrCfg.AttribType, nextAttrValue, true);
            }
 
            e_curAttrValueTxt.text = null;
            e_arrowGo.SetActive(!isMax);
            if (isMax)
            {
                e_nextAttrValueTxt.text = curValueStr;
            }
            else
            {
                e_curAttrValueTxt.text = curValueStr;
                e_nextAttrValueTxt.text = nextValueStr;
            }
        }

        public void Refresh(string title, string curValue, string nextValue)
        { 
            e_attrNameTxt.text = title;
            e_curAttrValueTxt.text = curValue;
            e_nextAttrValueTxt.text = nextValue;
        }

        public void PlayEffect()
        {
            //UpgradeEffect.Play();
            UpgradeEffect.gameObject.SetActive(false);
            UpgradeEffect.gameObject.SetActive(true);
        }

        public void OnDisable()
        {
            UpgradeEffect.gameObject.SetActive(false);
        }

    }
}

#endif  // [disabled]
