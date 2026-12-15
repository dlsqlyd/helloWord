using Slot.Config;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{
    public class BattleHeroDetailAttrCell : BaseCell
    {
        // 属性图标
        [SerializeField]
        private Image _attributeImage;

        // 属性名称与数值文本
        [SerializeField]
        private TextMeshProUGUI _attributeText;

        // 刷新属性名称数值与图标
        public void Refresh(int attributeId, long value)
        {
            AttributesCfg cfg = ConfigCenter.AttributesCfgColl?.GetDataById(attributeId);
            AttributesLanguageCfg languageCfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attributeId);
            if (cfg == null)
            {
                _attributeImage.enabled = false;
                _attributeText.text = $"Attribute {attributeId} {value}";
                Debug.LogError($"英雄详情缺少属性配置 Id={attributeId}", this);
                return;
            }

            string attributeName = string.IsNullOrEmpty(languageCfg?.AttribName)
                ? cfg.Attrib
                : languageCfg.AttribName;
            _attributeText.text = $"{attributeName} {GameUtils.FormatAttrValue(cfg.AttribType, value, false)}";
            _attributeImage.enabled = !string.IsNullOrEmpty(cfg.Icon);
            if (_attributeImage.enabled)
                SetImageSprite(_attributeImage, GameConst.IconAttributePath, cfg.Icon);
        }
    }
}
