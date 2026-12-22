#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using System.Collections.Generic;

namespace Slot.Game
{
	public class GuildBossDailyRewardUI : GuildBossDailyRewardUIBase
	{
        public override bool FullScreen => false;
        private IReadOnlyList<GuildBossCfg> cfgs;
        public override void Init()
        {
            base.Init();
        }

        public override void Refresh()
        {
            RefreshTexts();
            cfgs = ConfigCenter.GuildBossCfgColl.DataItems;
            e_scroll.RefillCells(cfgs.Count);
        }

        private void RefreshTexts()
        {
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild70);
            e_levelTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild71);
            e_rewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild72);
            e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild73);
        }

        protected override void OnScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as GuildBossDailyRewardUICell;
            cell.SetParentUI(this);
            cell.Init();
        }

        protected override void OnScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as GuildBossDailyRewardUICell;
            var cfg = cfgs[idx];
            cell.Refresh(cfg);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }
    }
}

#endif  // [disabled]
