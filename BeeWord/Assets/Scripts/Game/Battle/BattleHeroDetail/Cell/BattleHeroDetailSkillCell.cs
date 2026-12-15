using BGame.Battle;
using Slot.Config;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{
    public class BattleHeroDetailSkillCell : BaseCell
    {
        // 技能图标
        [SerializeField] private Image _skillImage;

        [SerializeField]private Image skillTagImg;

        // 技能类型文本
        [SerializeField] private TextMeshProUGUI _skillTypeText;

        // 技能名称与说明文本
        [SerializeField] private TextMeshProUGUI _skillText;

        // 刷新技能类型图标和说明
        public void Refresh(HeroMergeSkillSlot skillSlot, string typeName, int skillGroupId, int skillLevel)
        {
            _skillTypeText.text = typeName;
            SkillCfg skillCfg = skillGroupId > 0 && skillLevel > 0
                ? ConfigCenter.SkillCfgColl?.GetDataBySkillSkillLevel(skillGroupId, skillLevel)
                : null;
            gameObject.SetActive(skillCfg != null);
            if (skillCfg == null)
                return;

            SkillLanguageCfg languageCfg = ConfigCenter.SkillLanguageCfgColl?.GetDataById(skillCfg.Id);
            string skillName = string.IsNullOrEmpty(languageCfg?.SkillName) ? $"技能 {skillCfg.Id} 缺少语言包配置" : languageCfg.SkillName;
            string description = languageCfg?.SkillDescription ?? string.Empty;
            _skillText.text = $"{skillName}:{description}";
            _skillImage.enabled = !string.IsNullOrEmpty(skillCfg.SkillIcon);
            if (_skillImage.enabled)
                SetImageSprite(_skillImage, GameConst.IconSkillPath, skillCfg.SkillIcon);
            var slotTag = GameUtils.GetSkillSlotTag(skillSlot);
            SetImageSprite(skillTagImg, GameConst.ImageAdventurePath, slotTag);
        }
    }
}
