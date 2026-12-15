using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
    public class TitleInfoItemObj : TitleInfoItemObjBase
    {
        public List<CommonAttrItem3Obj> AttrObjs;
        private TitleMainCfg titleMainCfg;
        private TitleEntity titleEntity;
        public override void Init()
        {
            base.Init();
            for (int i = 0; i < AttrObjs.Count; i++)
            {
                var obj = AttrObjs[i];
                obj.SetBaseUI(baseUI);
                obj.Init();
            }
        }

        public void Refresh(TitleMainCfg titleCfg)
        {
            int titleId = titleCfg.Id;
            titleEntity = DataCenter.TitleData.GetTitle(titleId);
            titleMainCfg = titleCfg;
            GameUtils.SetTitle(baseUI, titleId, e_titleNameTxt);
            RefreshAttrs(titleMainCfg.TitleAttri);
            RefeshTime();
        }

        private void RefreshAttrs(List<Attribute> titleAttri)
        {
            bool haveAttr = titleAttri != null && titleAttri.Count > 0;
            e_noAttrTxt.text = haveAttr ? string.Empty : ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTitle30);
            e_attrsLayoutRtf.gameObject.SetActive(haveAttr);
            if (!haveAttr) return;

            int attrCount = titleAttri.Count;
            for (int i = 0; i < AttrObjs.Count; i++)
            {
                var attrObj = AttrObjs[i];
                if (i >= attrCount)
                {
                    attrObj.gameObject.SetActive(false);
                    continue;
                }
                attrObj.gameObject.SetActive(true);
                var attr = titleAttri[i];
                attrObj.Refresh(attr.Id, attr.Count, false);
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_attrsLayoutRtf);
        }

        private void RefeshTime()
        {
            long cd = titleEntity != null ? titleEntity.Cd : titleMainCfg.TitleTime;
            e_titleTimeTxt.text = GameUtils.GetTitleTime(cd);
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
            if (titleEntity == null) return;
            RefeshTime();
        }
    }
}
