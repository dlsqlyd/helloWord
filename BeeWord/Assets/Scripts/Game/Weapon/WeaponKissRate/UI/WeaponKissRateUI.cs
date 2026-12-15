using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
using Slot.Data;
using Slot.Config;

namespace Slot.Game
{
	public class WeaponKissRateUI : WeaponKissRateUIBase
	{
        public override bool FullScreen => false;
        private WeaponDataHub dataHub => DataCenter.WeaponData;

        private List<SummonRewardCfg> allRewardCfgs;
        private List<SummonRewardCfg> showRewardCfgs;

        private int curLevel;
        private int maxLevel;
        private int totalWeight;
        private SummonGachaCfg summonCfg;

        private int curRoleId = 1;

        public override void Init()
        {
            base.Init();
            summonCfg = ConfigCenter.SummonGachaCfgColl.GetDataById((int)SummonType.Weapon);
            showRewardCfgs = new List<SummonRewardCfg>();
        }

        public override void Refresh()
        {
            RefreshLanguage();
            curLevel = (int)uiParams[0];
            var cfgs = ConfigCenter.SummonRewardCfgColl.GetDataByPoolType(3);
            allRewardCfgs = cfgs.FindAll(r => r.Hero == curRoleId);
            maxLevel = summonCfg.LvTimes.Count + 1;
            OnChangeLevel();
        }

        private void RefreshLanguage()
        {
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText24);
            e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText26);
        }

        private void OnChangeLevel()
        {
            if (curLevel < 1) curLevel = maxLevel;
            if (curLevel > maxLevel) curLevel = 1;
            totalWeight = 0;
            showRewardCfgs.Clear();
            for (int i = 0; i < allRewardCfgs.Count; i++)
            {
                var cfg = allRewardCfgs[i];
                int weight = cfg.Weight[curLevel - 1];
                if (weight == 0)
                {
                    continue;
                }
                showRewardCfgs.Add(cfg);
                totalWeight += weight;
            }

            e_levelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText25, curLevel);
            e_scroll.RefillCells(showRewardCfgs.Count);
        }

        protected override void OnScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as WeaponKissRateUICell;
            cell.Init();
            cell.SetParentUI(this);
        }

        protected override void OnScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as WeaponKissRateUICell;
            var cfg = showRewardCfgs[idx];
            cell.Refresh(cfg, curLevel, totalWeight);
        }

        protected override void OnLeftBtn()
        {
            curLevel--;
            OnChangeLevel();
        }

        protected override void OnRightBtn()
        {
            curLevel++;
            OnChangeLevel();
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }
    }
}
