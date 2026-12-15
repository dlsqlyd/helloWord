using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using System.Collections.Generic;
namespace Slot.Game
{
	public class SoulRefineAttriTipsObj : SoulRefineAttriTipsObjBase
	{
        public override void Refresh()
        { 
            e_getTxt.text = ConfigCenter.GetGlobalString("ConfDinoSoul_Tips47");
            e_tipsTxt.text = ConfigCenter.GetGlobalString("ConfDinoSoul_Tips48");
        }

        protected override void OnCloseBtn()
        {
            gameObject.SetActive(false);
        }

        public void SetData(SoulGearEntity gearEntity, int index)
        {
            //读取属性区间
            int randomAttrId;
            if (gearEntity.IsWash(index))
                randomAttrId = gearEntity.Cfg.RefineAtt[gearEntity.Lv - 1];
            else
                randomAttrId = gearEntity.Cfg.AdjAtt[gearEntity.Lv - 1];
            DinoSoulRandomAttrCfg randomAttrCfg = ConfigCenter.DinoSoulRandomAttrCfgColl.GetDataById(randomAttrId);
            e_attrsRtf.SetShowChild(false);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_getTxt.rectTransform);
            for (int i = 0;i< randomAttrCfg.RandomAttr.Count;i++)
            {
                List<int> randomAttr = randomAttrCfg.RandomAttr[i];
                int attrId = randomAttr[0];
                AttributesLanguageCfg cfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attrId);
                TextMeshProUGUI attrText = null;
                if (i< e_attrsRtf.childCount)
                {
                    attrText = e_attrsRtf.GetChild(i).GetComponent<TextMeshProUGUI>(); 
                }
                else
                {
                    attrText = GameObject.Instantiate(e_attrsRtf.GetChild(0), e_attrsRtf, false).GetComponent<TextMeshProUGUI>();
                }
                attrText.text = cfg.AttribName;
                attrText.gameObject.SetActive(true);
                LayoutRebuilder.ForceRebuildLayoutImmediate(attrText.rectTransform);
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_tipsTxt.rectTransform);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_attrsRtf);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_contentRtf);
        }
    }
}
