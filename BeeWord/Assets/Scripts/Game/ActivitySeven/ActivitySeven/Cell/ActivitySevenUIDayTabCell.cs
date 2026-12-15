using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using System;
using Slot.Config;

namespace Slot.Game
{
	public class ActivitySevenUIDayTabCell : ActivitySevenUIDayTabCellBase
	{
        private enum TabState
        {
            LockState,
            NormalState,
            GotState
        }

        private ActivitySevenDataHub dataHub => DataCenter.ActivitySevenData;

        public override void Init()
        {
            base.Init();
        }

        private int index;
        private int day;
        private Action<int> btnCallBack;
        private TabState tabState;

        private bool bSelected;

        public void Refresh(int idx, int selectIdx, Action<int> callback)
        {
            index = idx;
            btnCallBack = callback;

            day = idx + 1; // 对应第几天
            e_dayTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips30, day);

            bool bGotAll = dataHub.HaveGotAllDayReward(day);
            if (day > dataHub.CurDay) tabState = TabState.LockState;
            else if (bGotAll) tabState = TabState.GotState;
            else tabState = TabState.NormalState;

            e_lockMarkGo.SetActive(tabState == TabState.LockState);
            //GotNode.SetActive(bGotAll);

            bool haveTaskReward = dataHub.GetDayTaskRedPoint(day);
            bool haveGiftReward = dataHub.GetGiftRedPoint(day);
            e_redPointGo.SetActive(haveTaskReward || haveGiftReward);

            bSelected = idx == selectIdx;
            e_normalBgGo.gameObject.SetActive(!bSelected);
            e_lightBgGo.gameObject.SetActive(bSelected);
        }

        protected override void OnClickBtn()
        {
            if (bSelected) return;
            if (day > dataHub.CurDay)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivitySevenDay5));
                return;
            }

            btnCallBack?.Invoke(index);
        }

    }
}
