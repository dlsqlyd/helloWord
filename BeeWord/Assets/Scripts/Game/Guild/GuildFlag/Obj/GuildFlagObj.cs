#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
using Slot.Config;

namespace Slot.Game
{
	public class GuildFlagObj : GuildFlagObjBase
	{
        public int LogoId { get; private set; }

        public override void Init()
        {
            base.Init();
        }

        public void Refresh(int logoId, bool canClickChange, int level = -1)
        {
            int flagId = 0;
            int patternId = 0;
            if (logoId > 0)
            {
                flagId = logoId / 100;
                patternId = logoId % 10;
            }
            else
            {
                List<int> patternIds = new List<int>() { };
                List<int> flagIds = new List<int>() { };
                var cfgs = ConfigCenter.GuildIconCfgColl.DataItems;
                for (int i = 0; i < cfgs.Count; i++)
                {
                    var cfg = cfgs[i];
                    if (cfg.Type == 1) flagIds.Add(cfg.Id % 10);
                    else patternIds.Add(cfg.Id % 10);
                }

                int patternIdx = Random.Range(0, patternIds.Count);
                int flagIdx = Random.Range(0, flagIds.Count);
                flagId = flagIds[flagIdx];
                patternId = patternIds[patternIdx];
            }

            Refresh(flagId, patternId, canClickChange, level);
        }

        public void Refresh(int flagId, int patternId, bool canClick, int level = -1)
        {
            LogoId = flagId * 100 + patternId;

            e_changeBtn.SetActive(canClick);
            e_levelGo.SetActive(level > 0);
            e_levelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, level);
            baseUI.SetImageSprite(e_flagImg, GameConst.IconGuildFlagPath, $"guild_flag_{flagId}");
            baseUI.SetImageSprite(e_patternImg, GameConst.IconGuildFlagPath, $"guild_pattern_{patternId}");
        }

        protected override void OnChangeBtn()
        {
            GuildController.Instance.OpenGuildFlagUI(LogoId);
        }
    }
}

#endif  // [disabled]
