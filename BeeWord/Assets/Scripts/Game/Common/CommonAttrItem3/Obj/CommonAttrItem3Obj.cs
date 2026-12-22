#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using SP.Base;

namespace Slot.Game
{
	public class CommonAttrItem3Obj : CommonAttrItem3ObjBase
	{
        private RectTransform rectTran;
        public override void Init()
        {
            base.Init();
            rectTran = GetComponent<RectTransform>();
        }

        public void Refresh(int attrId, long attrValue, bool showAdd = true,  bool mergeValue = true, int extraValue = 0)
        {
            var attrCfg = ConfigCenter.AttributesCfgColl.GetDataById(attrId);
            var attrLanguage = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attrId);
            if (attrLanguage == null)
            {
                RELog.LogError($"attrId:{attrId}  多语言未配置");
                return;
            }
            e_attrValueTxt.gameObject.SetActive(false);
            string strAttr = GameUtils.FormatAttrValue(attrCfg.AttribType, attrValue, showAdd);
            if (extraValue > 0)
            {
                strAttr = $"{strAttr}<color={GameConst.Green2Golor}>(+{(float)extraValue / 10}%)</color>";
            }

            e_attrValueTxt.gameObject.SetActive(!mergeValue);
            if (mergeValue)
            {
                e_attrNameTxt.text = $"{attrLanguage.AttribName}:{strAttr}";
            }
            else
            {
                e_attrNameTxt.text = attrLanguage.AttribName;
                e_attrValueTxt.text = strAttr;
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(rectTran);
        }
    }
}

#endif  // [disabled]
