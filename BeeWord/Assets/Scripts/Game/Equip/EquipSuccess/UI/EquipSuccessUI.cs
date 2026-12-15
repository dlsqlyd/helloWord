using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using UnityEngine;

namespace Slot.Game
{
    public class EquipSuccessUI : EquipSuccessUIBase
    {
        private EquipSlotObj _card; // 合成后的装备
        private readonly List<HeroEquipAffix> _affixes = new List<HeroEquipAffix>(); // 本次合成解锁的词条
        private readonly List<EquipSuccessUIAffixCell> _affixRows = new List<EquipSuccessUIAffixCell>(); // 随弹窗复用的词条行

        public override void Init()
        {
            base.Init();
            _card = e_equip1Go.GetComponentInChildren<EquipSlotObj>(true);
            _card.SetBaseUI(this);
            _card.Init();
            _card.SetClick(_card.ShowEquipTips);
            e_affixUscroll.content.GetComponentsInChildren(true, _affixRows);
        }

        public override void Refresh()
        {
            // 显示合成当时的装备，后续背包变化不影响结果页
            var result = new EquipEntity((int)uiParams[0], (int)uiParams[1]);
            _card.Refresh(result);
            e_equipnameTxt.text = GameUtils.GetHeroEquipDisplayName(result.EquipCfg);
            result.GetUnlockedHeroEquipAffixes(_affixes, currentQualityOnly: true);
            var qualityIcon = _affixes.Count > 0
                ? LoadSpriteSync(GameConst.ImageCommonQualityPath, $"point_quality_{result.Quality}")
                : null;
            RefreshAffixes(qualityIcon, result.QualityRank);
            e_successTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip23);
            e_ulockTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip24);
            e_closeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText37);
        }

        private void RefreshAffixes(Sprite qualityIcon, int rank)
        {
            int count = _affixes.Count;
            e_affixUscroll.gameObject.SetActive(count > 0);
            e_ulockTxt.gameObject.SetActive(count > 0);
            while (_affixRows.Count < count)
            {
                _affixRows.Add(Instantiate(_affixRows[0], e_affixUscroll.content, false));
            }
            for (int i = 0; i < _affixRows.Count; i++)
            {
                var row = _affixRows[i];
                row.gameObject.SetActive(i < count);
                if (i < count)
                    row.Refresh(_affixes[i], qualityIcon, rank);
            }
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }
    }
}
