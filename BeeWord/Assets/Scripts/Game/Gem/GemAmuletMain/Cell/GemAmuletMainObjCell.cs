using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using System.Collections.Generic;
namespace Slot.Game
{
	public class GemAmuletMainObjCell : GemAmuletMainObjCellBase
	{
        public List<GemAmuletItemObj> ItemObjs;
        public override void Init()
        {
            base.Init();
            for (int i = 0; i < ItemObjs.Count; i++)
            {
                var obj = ItemObjs[i];
                obj.SetBaseUI(baseUI);
                obj.Init();
            }
        }

        public void Refresh(GemType gemType, List<GemAmuletEntity> datas)
        {
            string name = string.Empty; 

            // if (gemType == GemType.Sun) name = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGem3);
            // else if (gemType == GemType.Moon) name = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGem4);
            // else if (gemType == GemType.Star) name = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGem5);
            e_titleBg1Go.SetActive(gemType == GemType.Sun);
            e_titleBg2Go.SetActive(gemType == GemType.Moon);
            e_titleBg3Go.SetActive(gemType == GemType.Star);
            e_titleTxt.text = name;

            int unlockLevel = 0;
            datas.Sort((a,b)=> a.Cfg.UnlockCondi.CompareTo(b.Cfg.UnlockCondi));
            for (int i = 0; i < datas.Count; i++)
            {
                var data = datas[i];
                var obj = ItemObjs[i];
                obj.Refresh(data, false, true, true);
                bool isUnLock = data.IsUnLock;
                if (!isUnLock && unlockLevel == 0)
                {
                    unlockLevel = data.Cfg.UnlockCondi;
                }
            }

            // e_tipTxt.text = unlockLevel > 0 ? ConfigCenter.GetGlobalString(GlobalLanguageId.ConfAmuletText26, name) : null;
        }
    }
}
