using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using System.Collections.Generic;
using Slot.Data;

namespace Slot.Game
{
	public class FossilMainUICell : FossilMainUICellBase
	{
        private FossilDataHub dataHub => DataCenter.FossilData;
        private FossilBookCfg bookCfg;
        private List<FossilEntity> fossils;
        public override void Init()
        {
            base.Init();
            fossils = new List<FossilEntity>();
        }

        public void Refresh(FossilBookCfg cfg)
        {
            bookCfg = cfg;

            var fossilIds = cfg.FossilId;
            fossils.Clear();
            int unlockCount = 0;
            int curGroupStar = 0; // 当前化石组星级
            for (int i = 0; i < fossilIds.Count; i++)
            { 
                int fossilId = fossilIds[i];
                var entity = dataHub.GetFossil(fossilId);
                if (entity != null)
                {
                    fossils.Add(entity);
                    int star = entity.Star;
                    if (entity.IsUnLock)
                    {
                        if (curGroupStar == 0 || star < curGroupStar) curGroupStar = star;
                        unlockCount++;
                    }
                }
            }
            fossils.Sort((a, b) => b.Id.CompareTo(a.Id));
            int totalCount = fossils.Count;
            bool isActive = unlockCount > 0 && unlockCount >= totalCount;
            if (!isActive)
            {
                curGroupStar = 0;
            }

            string name = ConfigCenter.GetGlobalString(cfg.Name);
            e_titleTxt.text = $"{name}({unlockCount}/{totalCount})";

            e_normalBgGo.SetActive(!isActive);
            e_lightBgGo.SetActive(isActive);

            int curActiveIdx = 0;
            int totalAttrValue = 0;
            for (int i = 0; i < cfg.EqualLevel.Count; i++)
            {
                int targetStar = cfg.EqualLevel[i];
                if (targetStar <= curGroupStar)
                {
                    curActiveIdx = i;
                    totalAttrValue += cfg.Attributes[0][i];
                }
            }

            bool isFull = curActiveIdx == cfg.EqualLevel.Count - 1;

            int attrId = cfg.AttributeValue[0];
            var attrCfg = ConfigCenter.AttributesCfgColl.GetDataById(attrId);
            var attrLanguage = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attrId);

            if (isActive)
            {
                // 激活  第一条显示当前的效果
                e_condition1Txt.gameObject.SetActive(true);
                e_condition2Txt.gameObject.SetActive(!isFull);
                int star = cfg.EqualLevel[curActiveIdx];
                // if (curActiveIdx == 0)
                // {
                //     e_condition1TitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossil24);
                // }
                // else
                // {
                //     e_condition1TitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossil25, star);
                // }

                e_condition1Txt.text = $"{attrLanguage.AttribName}{GameUtils.FormatAttrValue(attrCfg.AttribType, totalAttrValue)}";
                GameUtils.SetGreyText(e_condition1Txt, false);
                GameUtils.SetGreyText(e_condition1TitleTxt, false);

                // 第二条效果
                if (!isFull)
                {
                    int nextIdx = curActiveIdx + 1;
                    int nextAttrValue = totalAttrValue + cfg.Attributes[0][nextIdx];
                    int nextStar = cfg.EqualLevel[nextIdx];
                    e_condition2Txt.text = $"{attrLanguage.AttribName}{GameUtils.FormatAttrValue(attrCfg.AttribType, nextAttrValue)}";
                    // e_condition2TitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossil25, nextStar);
                    GameUtils.SetGreyText(e_condition2Txt, true);
                    GameUtils.SetGreyText(e_condition2TitleTxt, true);
                }
            }
            else
            {
                int attrValue = cfg.Attributes[0][curActiveIdx];
                e_condition1Txt.gameObject.SetActive(true);
                e_condition2Txt.gameObject.SetActive(false);
                // e_condition1TitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossil24);
                e_condition1Txt.text = $"{attrLanguage.AttribName}{GameUtils.FormatAttrValue(attrCfg.AttribType, attrValue)}";
                GameUtils.SetGreyText(e_condition1Txt, true);
                GameUtils.SetGreyText(e_condition1TitleTxt, true);
            }

            e_fossilNodeRtf.SetShowChild(false);
            int childCount = e_fossilNodeRtf.childCount;
            for (int i = 0; i < fossils.Count; i++)
            {
                var fossil = fossils[i];
                var obj = e_fossilNodeRtf.GetChild(i).GetComponent<FossialItemObj>();
                obj.SetBaseUI(baseUI);
                obj.Init();
                obj.Refresh(fossil);
                obj.gameObject.SetActive(true);
            }
        }

    }
}
