#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
using System;
using Qd.Proto;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
	public class GuildManagerLogObj : GuildManagerLogObjBase
	{
        private Dictionary<int, List<GuildLogUIData>> guildDatasDic; // key: 日志类型
        private int logType;
        public override void Init()
        {
            base.Init();
            for (int i = 0; i < e_uscroll.content.childCount; i++)
            {
                var cell = e_uscroll.content.GetChild(i).GetComponent<GuildManagerLogObjCell>();
                cell.SetParentUI(baseUI);
                cell.Init();
            }
            guildDatasDic = new Dictionary<int, List<GuildLogUIData>>();
            logType = 0;
        }

        public override void Refresh()
        {
            RefershTexts();
        }

        public override void RefreshContent()
        {
            guildDatasDic.Clear();

            var guildLogs = DataCenter.GuildData.GuildLogs;
            DateTime origin = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            for (int i = 0; i < guildLogs.Count; i++)
            {
                var log = guildLogs[i];
                DateTime curTime = origin.AddSeconds(log.Timestamp).ToLocalTime();
                var key = string.Format("{0:0000}-{1:00}-{2:00}", curTime.Year, curTime.Month, curTime.Day);
                var time = string.Format("{0:00}:{1:00}", curTime.Hour, curTime.Minute);

                if (!guildDatasDic.TryGetValue(logType, out var datas))
                {
                    datas = new List<GuildLogUIData>();
                    guildDatasDic[logType] = datas;
                }

                var oldData = datas.Find(g => g.YearTime == key);
                if (oldData == null)
                {
                    oldData = new GuildLogUIData(key, log.Timestamp);
                    datas.Add(oldData);
                }
                oldData.SetData(log, time);
            }

            foreach (var data in guildDatasDic)
            {
                data.Value.Sort((a, b) => (int)(b.Timestamp - a.Timestamp));
            }

            guildDatasDic.TryGetValue((int)logType, out var nowDatas);
            RefreshLogInfo(nowDatas);
        }


        private void RefershTexts()
        {
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild50);
            e_noneDataTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaTips14);
        }

        private void RefreshLogInfo(List<GuildLogUIData> datas)
        {
            int dataCount = datas?.Count ?? 0;
            e_uscroll.gameObject.SetActive(dataCount > 0);
            e_noneDataGo.SetActive(dataCount == 0);
            if (dataCount == 0)
            {
                return;
            }

            e_uscroll.content.SetShowChild(false);
            int childCount = e_uscroll.content.childCount;
            var template = e_uscroll.content.GetChild(0);
            for (int i = 0; i < datas.Count; i++)
            {
                var data = datas[i];
                GuildManagerLogObjCell cell;
                if (i >= childCount)
                {
                    var child = GameObject.Instantiate(template);
                    child.SetParent(e_uscroll.content);
                    child.localPosition = Vector3.zero;
                    child.localScale = Vector3.one;
                    child.localRotation = Quaternion.identity;
                    cell = child.GetComponent<GuildManagerLogObjCell>();
                    cell.SetParentUI(baseUI);
                    cell.Init();
                }
                else
                {
                    cell = e_uscroll.content.GetChild(i).GetComponent<GuildManagerLogObjCell>();
                }
                cell.gameObject.SetActive(true);
                cell.Refresh(data);
            }

            e_uscroll.content.anchoredPosition = Vector2.up;
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_uscroll.content);
        }
    }

    public class GuildLogUIData
    {
        public long Timestamp;
        public string YearTime;
        public List<GuildLog> GuildLogs;
        public List<string> HourTimes;

        public GuildLogUIData(string yearTime, long timestamp)
        {
            if (GuildLogs == null) GuildLogs = new List<GuildLog>();
            if (HourTimes == null) HourTimes = new List<string>();
            YearTime = yearTime;
            Timestamp = timestamp;
        }

        public void SetData(GuildLog log, string hourTime)
        {
            GuildLogs.Add(log);
            HourTimes.Add(hourTime);
        }

        public void Clear()
        {
            YearTime = null;
            GuildLogs.Clear();
            HourTimes.Clear();
        }
    }
}

#endif  // [disabled]
