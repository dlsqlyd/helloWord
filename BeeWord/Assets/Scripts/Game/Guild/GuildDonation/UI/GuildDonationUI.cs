#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using System.Collections.Generic;

namespace Slot.Game
{
	public class GuildDonationUI : GuildDonationUIBase
	{
        public override bool FullScreen => false;

        private IReadOnlyList<GuildDonateProgressCfg> cfgs;
        public override void Init()
        {
            base.Init();
        }

        public override void Refresh()
        {
            RefershTexts();
            cfgs = ConfigCenter.GuildDonateProgressCfgColl.DataItems;
            e_scroll.RefillCells(cfgs.Count);
        }

        private void RefershTexts()
        {
            e_progressTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild25);
            e_rewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild26);
        }

        protected override void OnScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as GuildDonationUICell;
            cell.SetParentUI(this);
            cell.Init();
        }

        protected override void OnScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as GuildDonationUICell;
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
