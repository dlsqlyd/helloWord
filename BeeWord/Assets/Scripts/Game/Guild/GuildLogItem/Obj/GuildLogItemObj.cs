#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto;
using Slot.Config;

namespace Slot.Game
{
	public class GuildLogItemObj : GuildLogItemObjBase
	{
        public override void Init()
        {
            base.Init();
        }

        public void Refresh(GuildLog log, string hourTime)
        {
            e_timeInfoTxt.text = hourTime;
            gameObject.SetActive(true);
            switch (log.Type)
            {
                case GuildLog.Types.GuildLogType.Join:
                    e_contentInfoTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild52, log.Tar);
                    break;
                case GuildLog.Types.GuildLogType.Quit:
                    e_contentInfoTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild57, log.Src);
                    break;
                case GuildLog.Types.GuildLogType.Kick:
                    e_contentInfoTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild58, log.Tar);
                    break;
                case GuildLog.Types.GuildLogType.Pos:
                    if (log.Pos == (int)GuildPos.President)
                    {
                        e_contentInfoTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild60, log.Tar);
                    }
                    else if (log.Pos == (int)GuildPos.VicePresident)
                    {
                        e_contentInfoTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild59, log.Tar);
                    }
                    else
                    {
                        gameObject.SetActive(false);
                    }
                    break;
                case GuildLog.Types.GuildLogType.Trans:
                    e_contentInfoTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild60, log.Tar);
                    break;
                case GuildLog.Types.GuildLogType.Create:
                    e_contentInfoTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild124, log.Src);
                    break;
                case GuildLog.Types.GuildLogType.Name:
                    e_contentInfoTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild54, log.Src, log.SrcName, log.TarName);
                    break;
                case GuildLog.Types.GuildLogType.IconId:
                    e_contentInfoTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild55, log.Src);
                    break;
                case GuildLog.Types.GuildLogType.LvUp:
                    e_contentInfoTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild53, log.GuildLv);
                    break;
                default:
                    gameObject.SetActive(false);
                    break;
            }
        }
    }
}

#endif  // [disabled]
