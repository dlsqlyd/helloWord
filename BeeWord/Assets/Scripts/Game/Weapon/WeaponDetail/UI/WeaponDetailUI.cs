using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;

namespace Slot.Game
{
	public class WeaponDetailUI : WeaponDetailUIBase
	{
        public override bool FullScreen => false;
        public RewardCell WeaponCell;
        private WeaponEntity weapon;
        private bool isPreview;
        private bool isShowFirstAttr;
        private bool isShowLevel;
        public override void Init()
        {
            base.Init();
            WeaponCell.SetParentUI(this);
            WeaponCell.btn.enabled = false;
            WeaponCell.Stage.gameObject.SetActive(false);
        }

        public override void Refresh()
        {
            weapon = (WeaponEntity)uiParams[0];
            isPreview = (bool)uiParams[1];
            isShowFirstAttr = (bool)uiParams[2];
            isShowLevel = (bool)uiParams[3];
            RefreshLanguage();
            RefreshWeaponInfo();
        }

        private void RefreshLanguage()
        {
            e_attrTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText14);
            var language = ConfigCenter.WeaponLanguageCfgColl.GetDataById(weapon.Id);
            string name = GameUtils.GetQualityColorTxt(language.Name, weapon.Quality);
            e_titleTxt.text = name;
        }

        private void RefreshWeaponInfo()
        {
            RewardData reward = new RewardData();
            reward.Type = RewardType.Weapon;
            reward.Id = weapon.Id;
            reward.Count = weapon.Num;
            e_weaponStageTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText5, weapon.Stage);
            SetImageSprite(e_qualityImg, GameConst.ImageEquipPath, $"equip_infobg{weapon.Quality}");
            WeaponCell.Refresh(reward, false, false, false, showLevel: isShowLevel);
            RefreshWeaponAttrDesc();
        }

        private void RefreshWeaponAttrDesc()
        {
            var attrs = weapon.GetBaseAttrs(isShowFirstAttr: isShowFirstAttr);
            var words = weapon.GetWordsDescIds();
            int attrsCount = attrs.Count;
            int wordsCount = words?.Count ?? 0;
            int count = attrsCount + wordsCount;

            var node = e_uscroll.content;
            int childCount = node.childCount;
            var tempalte = node.GetChild(0);

            for (int i = 0; i < childCount; i++)
            {
                var child = node.GetChild(i);
                child.gameObject.SetActive(false);
            }

            for (int i = 0; i < count; i++)
            {
                if (i >= childCount)
                {
                    var child = GameObject.Instantiate(tempalte);
                    child.SetParent(node);
                    child.localScale = Vector3.one;
                    child.localPosition = Vector3.zero;
                }

                var obj = node.GetChild(i).GetComponent<WeaponAttrDescItemObj>();
                obj.SetBaseUI(this);
                obj.Init();

                if (i < attrsCount)
                {
                    var attr = attrs[i];
                    obj.gameObject.SetActive(true);
                    obj.Refresh(attr.Id, attr.Count);
                }

                int wordIdx = i - attrsCount;
                if (wordIdx >= 0 && wordIdx < wordsCount)
                {
                    obj.gameObject.SetActive(true);
                    int skillId = words[wordIdx];
                    obj.Refresh(skillId);
                }
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate(node);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }
    }
}
