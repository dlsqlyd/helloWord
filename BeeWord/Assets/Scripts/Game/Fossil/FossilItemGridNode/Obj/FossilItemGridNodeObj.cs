using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
	public class FossilItemGridNodeObj : FossilItemGridNodeObjBase
	{
        public FossialItemObj TemplateItemObj;

        public override void Init()
        {
            base.Init();
            TemplateItemObj.SetBaseUI(baseUI);
            TemplateItemObj.Init();
        }

        public void Refresh(List<FossilEntity> datas, FossilMainUIMuseumObj.TabType curTab)
        {
            int unlockCount = 0;
            int totalCount = datas.Count;

            e_itemsGridRtf.SetShowChild(false);
            int qlt = 0;
            int childCount = e_itemsGridRtf.childCount;
            for (int i = 0; i < datas.Count; i++)
            {
                var data = datas[i];
                qlt = data.FossilCfg.Qlt;
                if (data.IsUnLock) unlockCount++;
                FossialItemObj obj = null;
                if( i < childCount)
                {
                    obj = e_itemsGridRtf.GetChild(i).GetComponent<FossialItemObj>();
                }
                else
                {
                    obj = GetItem();
                }
                obj.gameObject.SetActive(true);
                obj.SetBaseUI(baseUI);
                obj.Init();
                obj.Refresh(data);
                obj.SetFrom(curTab);
            }

            var sameQualityFossils = DataCenter.FossilData.GetFossilsByQlt(qlt);

            GameUtils.SetTmpTextQltColor(e_titleTxt, qlt);
            // string qltName = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossil2, GameUtils.GetQualityName(qlt));
            // e_titleTxt.text = $"{qltName}({unlockCount}/{sameQualityFossils.Count})";
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_itemsGridRtf);
        }

        private FossialItemObj GetItem()
        {
            FossialItemObj obj = Instantiate(TemplateItemObj);
            obj.transform.SetParent(e_itemsGridRtf);
            obj.transform.localScale = Vector3.one;
            obj.transform.localPosition = Vector3.zero;
            obj.SetBaseUI(baseUI);
            obj.Init();
            return obj;
        }

    }
}
