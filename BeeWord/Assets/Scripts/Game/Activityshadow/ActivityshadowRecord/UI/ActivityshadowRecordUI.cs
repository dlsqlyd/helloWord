using System.Collections.Generic;
using Slot.Config;
using Qd.Proto;

namespace Slot.Game
{
    public class ActivityshadowRecordUI : ActivityshadowRecordUIBase
    {
        private List<PVPBattleLog> logList;
        private List<PVPBattleLog> globalLogList;

        public enum TabEnum
        {
            None,
            Assist,
            Record
        }

        public enum RecordEnum
        {
            None,
            Total,
            Personal
        }

        public override bool FullScreen => false;

        private TabEnum tabType;
        private RecordEnum recordType;

        protected override void OnAssistBtn()
        {
            RefreshTableType(TabEnum.Assist);
        }

        protected override void OnRecordBtn()
        {
            RefreshTableType(TabEnum.Record);
        }

        protected override void OnPersonalBtn()
        {
            RefreshRecordType(RecordEnum.Personal);
        }

        protected override void OnTotalBtn()
        {
            RefreshRecordType(RecordEnum.Total);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        public override void Refresh()
        {
            logList = uiParams[0] as List<PVPBattleLog>;
            globalLogList = uiParams[1] as List<PVPBattleLog>;
            // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips21);
            tabType = TabEnum.None;
            RefreshTableType(TabEnum.Assist);
        }

        private void RefreshTableType(TabEnum tabEnum)
        {
            if (tabType == tabEnum)
                return;
            switch (tabEnum)
            {
                case TabEnum.Assist:
                    e_selectState.SetState("assist");
                    e_assistObj.gameObject.SetActive(true);
                    e_recordGo.SetActive(false);
                    e_assistObj.RefreshContent();
                    // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips50);
                    break;
                case TabEnum.Record:
                    e_selectState.SetState("record");
                    e_assistObj.gameObject.SetActive(false);
                    e_recordGo.SetActive(true);
                    recordType = RecordEnum.None;
                    RefreshRecordType(RecordEnum.Total);
                    // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips21);
                    break;
            }

            tabType = tabEnum;
        }

        private void RefreshRecordType(RecordEnum recordEnum)
        {
            if (recordType == recordEnum)
                return;
            switch (recordEnum)
            {
                case RecordEnum.Personal:
                    e_recordSelectState.SetState("personal");
                    e_recordPersonalObj.gameObject.SetActive(true);
                    e_recordTotalObj.gameObject.SetActive(false);
                    ((ActivityshadowRecordUIRecordPersonalObj)e_recordPersonalObj).RefreshContent(logList);
                    break;
                case RecordEnum.Total:
                    e_recordSelectState.SetState("total");
                    e_recordPersonalObj.gameObject.SetActive(false);
                    e_recordTotalObj.gameObject.SetActive(true);
                    ((ActivityshadowRecordUIRecordTotalObj)e_recordTotalObj).RefreshContent(globalLogList);
                    break;
            }

            recordType = recordEnum;
        }
    }
}