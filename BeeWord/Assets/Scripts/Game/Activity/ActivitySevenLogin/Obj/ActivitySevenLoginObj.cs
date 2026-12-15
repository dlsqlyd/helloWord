using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
    public class ActivitySevenLoginObj : ActivitySevenLoginObjBase
    {
        private ActivitySevenLoginDataHub dataHub => DataCenter.SevenLoginDataHub;
        public List<ActivitySevenLoginDayObj> dayList;

        public override void LanguageChange()
        {
            base.LanguageChange();
            e_msgTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActNoviceLogin2);
            e_loginTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActNoviceLogin3);
            e_msgTxt.text =
                ConfigCenter.GetGlobalString(ConfigCenter.ActNoviceLoginCfgColl
                    .GetDataById(dataHub.DayNow > 7 ? 7 : dataHub.DayNow).Text);
        }

        public override void Refresh()
        {
            for (var i = 0; i < dayList.Count; i++)
            {
                dayList[i].Refresh(i + 1);
            }
        }

        public override void Init()
        {
            base.Init();
            foreach (var t in dayList)
            {
                t.SetBaseUI(baseUI);
                t.Init();
            }
        }

        public override void InitEventListener()
        {
            base.InitEventListener();
            foreach (var t in dayList)
            {
                t.InitEventListener();
            }
        }

        public override void OnShow()
        {
            base.OnShow();
            foreach (var t in dayList)
            {
                t.InitEventListener();
            }
        }

        public override void OnHide()
        {
            base.OnHide();
            foreach (var t in dayList)
            {
                t.RemoveEventListener();
            }
        }

        public override void RemoveEventListener()
        {
            base.RemoveEventListener();
            foreach (var t in dayList)
            {
                t.RemoveEventListener();
            }
        }

        protected override void OnTipBtn()
        {
            InformController.Instance.OpenInformUI(HelpInfoType.SevenLogin);
        }
    }
}