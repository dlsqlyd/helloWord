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
    public class GuildLogCell : BaseCell
    {
        public TextMeshProUGUI timeTxt;
        public GameObject infoCellParent;
        public GameObject infoCell;

        private List<GameObject> list = new List<GameObject>();

        public void Init()
        {
            infoCell.gameObject.SetActive(false);
        }

        public void Refresh(string key, List<GuildLog> log, List<string> time)
        {
            Clear();
            timeTxt.text = key;
            for (int i = 0; i < log.Count; i++)
            {
                var cell = GameObject.Instantiate(infoCell).GetComponent<GuildLogInfoCell>();
                cell.gameObject.SetActive(true);
                cell.transform.SetParent(infoCellParent.transform, false);
                cell.Refresh(log[i], time[i], i == log.Count - 1);
                list.Add(cell.gameObject);
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate(infoCellParent.GetComponent<RectTransform>());
            GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, timeTxt.preferredHeight + infoCellParent.GetComponent<VerticalLayoutGroup>().preferredHeight + 10);

            gameObject.SetActive(false);
            foreach (var item in list)
            {
                if (item.activeSelf)
                {
                    gameObject.SetActive(true);
                    break;
                }
            }
        }

        private void Clear()
        {
            foreach (var go in list)
            {
                DestroyImmediate(go);
            }
            list.Clear();
        }
    }
}
#endif  // [disabled]
