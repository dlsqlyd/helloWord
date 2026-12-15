using BGame.Battle;
using Slot.Config;
using SP.Framework;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace Slot.Game
{
	public class SoulGearAttributeUI : SoulGearAttributeUIBase
	{
        public CommonNormalAttrItemObj attrItemObj;
        public override void Refresh()
        {
            e_part1AttrRtf.DestroyChild(); 
            MapList<int, long> attr = (MapList<int, long>)this.uiParams[0];
            attr.Keys.Sort((a,b) =>
            {
                return a - b;
            });
            e_titleTxt.text = ConfigCenter.GetGlobalString("ConfDinoSoul_Tips2");
            e_emptyTxt.text = ConfigCenter.GetGlobalString("ConfDinoSoul_Tips41");
            e_emptyGo.SetActive(attr.Count == 0);
            List<int> attarIds = attr.Keys;
            for (int i = 0; i < attarIds.Count; i++)
            {
                int attrId = attarIds[i];
                long attrVal = attr[attrId];
                if (attrVal == 0)
                    continue;
                CommonNormalAttrItemObj commonNormal = GameObject.Instantiate(attrItemObj);
                commonNormal.Refresh(attrId, attrVal);
                commonNormal.gameObject.SetActive(true);
                commonNormal.transform.SetParent(e_part1AttrRtf, false);
            }
        }
        protected override void OnCloseBtn()
        {
            CloseUI();
        }
    }
}
