#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using SP.Framework;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Slot.Config;
using Slot.Data;
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
    public class GuildLogInfoCell : BaseCell
    {
        public TextMeshProUGUI timeInfoTxt;
        public TextMeshProUGUI contentInfoTxt;

        public void Refresh(GuildLog log, string time, bool isLast)
        {
            timeInfoTxt.text = time;
            //if (isLast)
            //{
            //    lineImg.gameObject.SetActive(false);
            //}
            //else
            //{
            //    lineImg.gameObject.SetActive(true);
            //}

            gameObject.SetActive(true);
            // switch (log.Type)
            // {
            //     case GuildLog.Types.GuildLogType.Join:
            //         // var content = ConfigCenter.GlobalLanguageCfgColl.GetDataById(GlobalLanguageId.ConfGuildTIPS49).Name;
            //         // contentInfoTxt.text = string.Format(content, log.Tar);
            //         break;
            //     case GuildLog.Types.GuildLogType.Quit:
            //         content = ConfigCenter.GlobalLanguageCfgColl.GetDataById(GlobalLanguageId.ConfGuildTIPS50).Name;
            //         contentInfoTxt.text = string.Format(content, log.Src);
            //         break;
            //     case GuildLog.Types.GuildLogType.Kick:
            //         content = ConfigCenter.GlobalLanguageCfgColl.GetDataById(GlobalLanguageId.ConfGuildTIPS50).Name;
            //         contentInfoTxt.text = string.Format(content, log.Tar);
            //         break;
            //     case GuildLog.Types.GuildLogType.Pos:
            //         if (log.Pos == 1)
            //         {
            //             gameObject.SetActive(false);
            //         }
            //         else if (log.Pos == 2)
            //         {
            //             content = ConfigCenter.GlobalLanguageCfgColl.GetDataById(GlobalLanguageId.ConfGuildTIPS52).Name;
            //             contentInfoTxt.text = string.Format(content, log.Tar);
            //         }
            //         else
            //         {
            //             content = ConfigCenter.GlobalLanguageCfgColl.GetDataById(GlobalLanguageId.ConfGuildTIPS51).Name;
            //             contentInfoTxt.text = string.Format(content, log.Tar);
            //         }
            //         break;
            //     case GuildLog.Types.GuildLogType.Create:
            //         content = ConfigCenter.GlobalLanguageCfgColl.GetDataById(GlobalLanguageId.ConfGuildTIPS106).Name;
            //         contentInfoTxt.text = string.Format(content, log.Src);
            //         break;
            //     case GuildLog.Types.GuildLogType.Name:
            //         content = ConfigCenter.GlobalLanguageCfgColl.GetDataById(GlobalLanguageId.ConfGuildTIPS54).Name;
            //         contentInfoTxt.text = string.Format(content, log.Src, log.SrcName, log.TarName);
            //         break;
            //     case GuildLog.Types.GuildLogType.IconId:
            //         //content = ConfigCenter.GlobalLanguageCfgColl.GetDataById(GlobalLanguageId.ConfGuildTIPS55).Name;
            //         //contentInfoTxt.text = string.Format(content, log.Src);
            //         break;
            //     case GuildLog.Types.GuildLogType.LvUp:
            //         content = ConfigCenter.GlobalLanguageCfgColl.GetDataById(GlobalLanguageId.ConfGuildTIPS53).Name;
            //         contentInfoTxt.text = string.Format(content, log.Tar);
            //         break;
            //     default:
            //         gameObject.SetActive(false);
            //         break;
            // }

            GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, contentInfoTxt.preferredHeight + 30);
        }
    }
}
#endif  // [disabled]
