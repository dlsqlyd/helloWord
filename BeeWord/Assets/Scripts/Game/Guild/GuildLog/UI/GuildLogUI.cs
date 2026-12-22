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
using System;
using System.Collections;

namespace Slot.Game
{
    public class GuildLogUI : BaseUI
    {
        public override bool FullScreen => false;

        public UIClickEvent closeBtn;
        public TextMeshProUGUI titleTxt;
        public RectTransform LayoutRtf;
        public RectTransform ScrollContent;
        public GuildLogCell LogTemaplate;

        private List<GuildLog> guildLogs;
        private List<string> timeList = new List<string>();
        private Dictionary<string, List<GuildLog>> guildLogDic = new Dictionary<string, List<GuildLog>>();
        private Dictionary<string, List<string>> guildLogTimeDic = new Dictionary<string, List<string>>();

        public override void Init()
        {
            closeBtn.AddClickListener(CloseUI);
        }

        public override void Refresh()
        {
            timeList.Clear();
            guildLogDic.Clear();
            guildLogTimeDic.Clear();

            guildLogs = new List<GuildLog>();
            guildLogs.AddRange(uiParams[0] as IList<GuildLog>);

            guildLogs.Sort((GuildLog a, GuildLog b) => (int)(b.Timestamp - a.Timestamp));
            DateTime origin = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            foreach (var item in guildLogs)
            {
                DateTime curTime = origin.AddSeconds(item.Timestamp).ToLocalTime();
                var key = string.Format("{0:0000}-{1:00}-{2:00}", curTime.Year, curTime.Month, curTime.Day);
                var time = string.Format("{0:00}:{1:00}", curTime.Hour, curTime.Minute);
                if (guildLogDic.TryGetValue(key, out List<GuildLog> value))
                {
                    value.Add(item);
                    guildLogTimeDic[key].Add(time);
                }
                else
                {
                    timeList.Add(key);
                    guildLogDic.Add(key, new List<GuildLog>() { item });
                    guildLogTimeDic.Add(key, new List<string>() { time });
                }
            }

            // titleTxt.text = ConfigCenter.GlobalLanguageCfgColl.GetDataById(GlobalLanguageId.ConfGuildTIPS19).Name;
            LogTemaplate.gameObject.SetActive(false);
            ScrollContent.SetShowChild(false);
            int childCount = ScrollContent.childCount - 1;
            for (int i = 0; i < timeList.Count; i++)
            {
                var data = timeList[i];
                GuildLogCell cell;
                if (i >= childCount)
                {
                    cell = GetCell();
                }
                else
                {
                    cell = ScrollContent.GetChild(i).GetComponent<GuildLogCell>();
                }
                cell.gameObject.SetActive(true);
                cell.Refresh(data, guildLogDic[data], guildLogTimeDic[data]);
            }
            StartCoroutine(DelayFrameResetListScroll());
        }

        IEnumerator DelayFrameResetListScroll()
        {
            yield return new WaitForEndOfFrame();
            ScrollContent.anchoredPosition = Vector2.up;
            LayoutRebuilder.ForceRebuildLayoutImmediate(ScrollContent);
        }

        public GuildLogCell GetCell()
        {
            var obj = Instantiate(LogTemaplate);
            obj.transform.parent = ScrollContent;
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localScale = Vector3.one;
            obj.Init();
            obj.SetParentUI(this);
            return obj;
        }

    }
}
#endif  // [disabled]
