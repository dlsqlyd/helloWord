using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
namespace Slot.Game
{
	public class HuntingAttriUI : HuntingAttriUIBase
	{
        private HuntStatueCfg cfg;
        public override void Refresh()
        {
            e_titleTxt.text = ConfigCenter.GetGlobalString("ConfHuntText36");
            int id = (int)this.uiParams[0];
            cfg = ConfigCenter.HuntStatueCfgColl.GetDataById(id);
            StatueEntity statue = DataCenter.HuntingData.GetStatueEntity(id);
            int index = 0;
            if(statue.IsUnlock())
            {
                for (int i = 0; i < cfg.StatueAttachmentLv.Count; i++)
                {
                    int lv = cfg.StatueAttachmentLv[i];
                    if (statue.Lv >= lv)
                        index = i;
                }
            }
            e_listScroll.RefillCells(cfg.StatueAttachmentLv.Count, index);
        }

        protected override void OnListScrollInit(BaseCell baseCell)
        {
            HuntingAttriCell huntingAttri = baseCell as HuntingAttriCell;
            huntingAttri.SetParentUI(this);
        }

        protected override void OnListScrollRefresh(int idx, BaseCell baseCell)
        {
            HuntingAttriCell huntingAttri = baseCell as HuntingAttriCell;
            huntingAttri.SetData(cfg,idx);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }
    }
}
