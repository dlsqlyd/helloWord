using System;
using Slot.Data;
using SP.Framework;
using UnityEngine;

namespace Slot.Game
{
    public class EquipSlotObj : EquipSlotObjBase
    {
        private EquipSprites _sprites; // 装备图标和品质框
        private EquipEntity _equip; // 当前格子展示的装备

        public override void Init()
        {
            base.Init();
            _sprites = new EquipSprites(baseUI);
            // 装备图标等配置资源加载后再显示，避免显示模板占位图
            e_iconImg.sprite = null;
            e_iconImg.enabled = false;
        }

        public void SetClick(Action click)
        {
            GetComponent<UIClickEvent>().AddClickListener(click);
        }

        public void ShowEquipTips()
        {
            EquipController.Instance.OpenEquipPreviewUI(_equip.CfgId, _equip.StageLevel);
        }

        public void Refresh(EquipEntity equip, bool canUpgrade = false, int overrideLevel = -1, bool showLevel = true)
        {
            _equip = equip;
            // 合成材料槽传 0，灰显同款装备并隐藏等级
            int level = overrideLevel >= 0 ? overrideLevel : equip.StageLevel;
            SetOccupied(true);
            e_arrowImg.gameObject.SetActive(canUpgrade);
            bool displayLevel = showLevel && level > 0;
            e_equipLevelTxt.gameObject.SetActive(displayLevel);
            if (displayLevel)
                e_equipLevelTxt.SetText("Lv.{0}", level);
            int grade = equip.QualityRank;
            e_grade3Img.gameObject.SetActive(grade > 0);
            e_gradeTxt.text = $"+{GameUtils.Num2Str(grade)}";
            Color tint = level > 0 ? Color.white : Color.gray;
            e_qualityImg.color = tint;
            e_iconImg.color = tint;

            _sprites.Set(e_qualityImg, GameConst.ImageCommonQualityPath, $"common_quality_{equip.Quality}");
            _sprites.Set(e_iconImg, GameConst.IconEquipPath, equip.Icon);
        }

        public void ShowEmpty(bool hasCandidate)
        {
            _equip = null;
            // 空槽仍处于启用状态，切换时使占用态的图片回调失效
            _sprites.Clear();
            SetOccupied(false);
            e_addImg.gameObject.SetActive(hasCandidate);
            e_commonRedotImg.gameObject.SetActive(hasCandidate);
        }

        private void OnDisable()
        {
            _sprites?.Clear();
        }

        private void SetOccupied(bool occupied)
        {
            e_occupiedGo.SetActive(occupied);
            e_emptyGo.SetActive(!occupied);
        }
    }
}
