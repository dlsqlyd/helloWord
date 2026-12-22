#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
    public class PlayerAdvanceHangupInfoUI : PlayerAdvanceHangupInfoUIBase
    {
        private PlayerAdvanceDataHub dataHub => DataCenter.PlayerAdvanceData;
        public List<CommonAttrItemObj> attrObjs;
        private long previewSecond;
        private long nowSecond;
        private int intervalTime = 1;

        public override void Init()
        {
            base.Init();
            foreach (var commonAttrItemObj in attrObjs)
            {
                commonAttrItemObj.SetBaseUI(this);
            }
        }

        public override void Refresh()
        {
            e_expNumTxt.text = $"{dataHub.CurAdvanceCfg.Output}/{dataHub.CurAdvanceCfg.OutputTime}s";
            foreach (var commonAttrItemObj in attrObjs)
            {
                commonAttrItemObj.gameObject.SetActive(false);
            }

            for (int i = 0; i < dataHub.CurAdvanceCfg.Attribute.Count; i++)
            {
                attrObjs[i].gameObject.SetActive(true);
                attrObjs[i].Refresh(dataHub.CurAdvanceCfg.Attribute[i].Id,
                    dataHub.CurAdvanceCfg.Attribute[i].Count);
            }

            RefreshTime();
        }

        private void RefreshTime()
        {
            previewSecond = nowSecond;
            nowSecond = dataHub.BlackSoul / dataHub.CurAdvanceCfg.Output * dataHub.CurAdvanceCfg.OutputTime;
            if (nowSecond >= dataHub.CurAdvanceCfg.OutputLimitShow * 3600)
            {
                e_timeTxt.text =
                    $"<color={GameConst.Red1Color}>{dataHub.CurAdvanceCfg.OutputLimitShow}h</color>/{dataHub.CurAdvanceCfg.OutputLimitShow}h";
            }
            else
            {
                if (nowSecond == previewSecond)
                {
                    e_timeTxt.text =
                        $"<color={GameConst.Green1Golor}>{GameUtils.FormatTime(nowSecond+intervalTime)}s</color>/{dataHub.CurAdvanceCfg.OutputLimitShow}h";
                    intervalTime++;
                }
                else
                {
                    e_timeTxt.text =
                        $"<color={GameConst.Green1Golor}>{GameUtils.FormatTime(nowSecond)}s</color>/{dataHub.CurAdvanceCfg.OutputLimitShow}h";
                    intervalTime = 1;
                }
            }
        }

        public override void LanguageChange()
        {
            base.LanguageChange();
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPlayerAdvanceTips8);
            e_messageTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPlayerAdvanceTips9);
            e_bonusTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPlayerAdvanceTips11);
            e_contentTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPlayerAdvanceTips12);
            e_timeLimitTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPlayerAdvanceTips10);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
        }

        private void HandleTimeTick()
        {
            RefreshTime();
        }
    }
}
#endif  // [disabled]
