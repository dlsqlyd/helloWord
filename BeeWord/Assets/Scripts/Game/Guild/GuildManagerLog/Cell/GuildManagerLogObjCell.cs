#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto;
using System.Collections.Generic;

namespace Slot.Game
{
	public class GuildManagerLogObjCell : GuildManagerLogObjCellBase
	{
        public override void Init()
        {
            base.Init();
            for (int i = 0; i < e_logContentLayoutRtf.childCount; i++)
            {
                var obj = e_logContentLayoutRtf.GetChild(i).GetComponent<GuildLogItemObj>();
                obj.SetBaseUI(baseUI);
                obj.Init();
            }
        }

        public void Refresh(GuildLogUIData data)
        {
            e_titlteTimeTxt.text = data.YearTime;
            RefreshContents(data.GuildLogs, data.HourTimes);
        }

        private void RefreshContents(List<GuildLog> logs, List<string> hourTimes)
        {
            int childCount = e_logContentLayoutRtf.childCount;
            var template = e_logContentLayoutRtf.GetChild(0);

            for (int i = 0; i < childCount; i++)
            {
                var child = e_logContentLayoutRtf.GetChild(i);
                child.gameObject.SetActive(false);
            }

            for (int i = 0; i < logs.Count; i++)
            {
                var log = logs[i];
                var hourTime = hourTimes[i];
                GuildLogItemObj cell;
                if (i >= childCount)
                {
                    var child = GameObject.Instantiate(template);
                    child.SetParent(e_logContentLayoutRtf);
                    child.localPosition = Vector3.zero;
                    child.localScale = Vector3.one;
                    child.localRotation = Quaternion.identity;
                    cell = child.GetComponent<GuildLogItemObj>();
                    cell.SetBaseUI(baseUI);
                    cell.Init();
                }
                else
                {
                    cell = e_logContentLayoutRtf.GetChild(i).GetComponent<GuildLogItemObj>();
                }
                cell.gameObject.SetActive(true);
                cell.Refresh(log, hourTime);
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(e_logContentLayoutRtf);
        }

    }
}

#endif  // [disabled]
