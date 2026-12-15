using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using Qd.Proto;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
    public class ActivityshadowAssistUI : ActivityshadowAssistUIBase
    {
        public override bool FullScreen => false;

        private List<AssistEntity> assistEntities;

        protected override void OnAssistScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as ActivityshadowAssistUIAssistCell;
            cell.Init();
            cell.SetParentUI(this);
        }

        protected override void OnAssistScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as ActivityshadowAssistUIAssistCell;
            cell.Refresh(assistEntities[idx]);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        public override void Refresh()
        {
            var data = uiParams[0] as IList<ActShadowDefFlagLog>;
            RefreshScroll(data);
            RefreshLanguage();
        }

        private void RefreshLanguage()
        {
            // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips55);
            // e_emptyTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS101);
        }

        private void RefreshScroll(IList<ActShadowDefFlagLog> data)
        {
            assistEntities ??= new List<AssistEntity>();
            assistEntities.Clear();
            foreach (var item in data)
            {
                assistEntities.Add(new AssistEntity(item));
            }

            if (assistEntities.Count == 0)
            {
                e_noAssistGo.gameObject.SetActive(true);
                e_assistScroll.RefillCells(0);
            }
            else
            {
                e_noAssistGo.gameObject.SetActive(false);
                e_assistScroll.RefillCells(assistEntities.Count);
            }
        }
    }
}