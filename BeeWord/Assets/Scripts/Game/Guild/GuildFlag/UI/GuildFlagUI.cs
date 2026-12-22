#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
	public class GuildFlagUI : GuildFlagUIBase
	{
        public override bool FullScreen => false;

        private int logoId;
        private int curFlagId;
        private int curPatternId;

        private List<int> flagIds;
        private List<int> patternIds;

        public override void Init()
        {
            base.Init();
            flagIds = new List<int>();
            patternIds = new List<int>();
        }

        public override void Refresh()
        {
            logoId = (int)uiParams[0];
            curFlagId = logoId / 100;
            curPatternId = logoId % 10;

            flagIds.Clear();
            patternIds.Clear();
            var cfgs = ConfigCenter.GuildIconCfgColl.DataItems;
            for (int i = 0; i < cfgs.Count; i++)
            {
                var cfg = cfgs[i];
                if (cfg.Type == 1) flagIds.Add(cfg.Id % 10);
                else patternIds.Add(cfg.Id % 10);
            }

            e_flagScroll.RefillCells(flagIds.Count);
            e_patternScroll.RefillCells(patternIds.Count);
            RefreshFlag();
        }

        public override void LanguageChange()
        {
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild3);
            e_flagTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild4);
            e_patternTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild5);
            e_confirmBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfOk);
        }

        private void RefreshFlag()
        {
            SetImageSprite(e_bigFlagImg, GameConst.IconGuildFlagPath, $"guild_flag_{curFlagId}");
            SetImageSprite(e_bigPatternImg, GameConst.IconGuildFlagPath, $"guild_pattern_{curPatternId}");
        }

        private void OnChooseFlag(int id)
        {
            if (curFlagId == id) return;
            curFlagId = id;
            e_flagScroll.RefreshAll();
            RefreshFlag();
        }

        private void OnChoosePattern(int id)
        {
            if (curPatternId == id) return;
            curPatternId = id;
            e_patternScroll.RefreshAll();
            RefreshFlag();
        }

        protected override void OnFlagScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as GuildFlagUIFlagCell;
            cell.SetParentUI(this);
            cell.Init();
            cell.AddClickListener(OnChooseFlag);
        }

        protected override void OnFlagScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as GuildFlagUIFlagCell;
            int flagId = flagIds[idx];
            cell.Refresh(flagId, curFlagId);
        }

        protected override void OnPatternScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as GuildFlagUIPatternCell;
            cell.SetParentUI(this);
            cell.Init();
            cell.AddClickListener(OnChoosePattern);
        }

        protected override void OnPatternScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as GuildFlagUIPatternCell;
            int patternId = patternIds[idx];
            cell.Refresh(patternId, curPatternId);
        }

        protected override void OnConfirmBtn()
        {
            int logoId = curFlagId * 100 + curPatternId;
            GameEvent.GuildContainer.TriggerEvent(GuildEventType.ChangeLogo, logoId);
            CloseUI();
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }
    }
}

#endif  // [disabled]
