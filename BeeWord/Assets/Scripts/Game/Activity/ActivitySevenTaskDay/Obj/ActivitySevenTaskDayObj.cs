using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System;
using Slot.Config;

namespace Slot.Game
{
	public class ActivitySevenTaskDayObj : ActivitySevenTaskDayObjBase
	{
        private int day;
        private Action<int> clickCallBack;

        public override void Init()
        {
            base.Init();
            var btn = transform.GetComponent<UIClickEvent>();
            btn.AddClickListener(OnClickBtn);
        }

        public void InitClickListenerEvent(Action<int> callBack)
        {
            clickCallBack = callBack;
        }

        public void Refresh(int day, bool select, bool isLock)
        {
            this.day = day;

            e_dayTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips30, day);
            e_lockImgGo.SetActive(isLock);

            e_normalBgGo.SetActive(!select);
            e_selectedGo.SetActive(select);

            e_infoRtf.SetParent(select ? e_selectedGo.transform : e_normalBgGo.transform);
            e_infoRtf.localPosition = Vector3.zero;
        }
        
        public void RefreshRedPoint(bool showRedPoint)
        {
            e_redPointGo.SetActive(showRedPoint);
        }

        private void OnClickBtn()
        {
            clickCallBack?.Invoke(day);
        }


    }
}
