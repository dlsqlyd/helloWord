using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
	public class TitleDetailUI : TitleDetailUIBase
	{
        public override bool FullScreen => false;
        public RewardCell TitleCell;
        private int titleId;
        private TitleMainCfg titleMainCfg;
        public override void Init()
        {
            base.Init();
            TitleCell.SetParentUI(this);
            TitleCell.btn.enabled = false;
        }

        public override void Refresh()
        {
            titleId = (int)uiParams[0];
            RefreshLanguage();
            RefreshPanel();
        }

        private void RefreshLanguage()
        {
            e_attrTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon21);
            e_noAttrTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTitle30);
        }

        private void RefreshPanel()
        {
            var reward = new RewardData(RewardType.Title, titleId, 0);
            TitleCell.Refresh(reward);
            titleMainCfg = ConfigCenter.TitleMainCfgColl.GetDataById(titleId);
            SetImageSprite(e_qualityImg, GameConst.ImageEquipPath, $"equip_infobg{titleMainCfg.TitleQlt}");
            e_titleTxt.text = GameUtils.GetTitleName(titleId);
            e_titleTimeTxt.text = GameUtils.GetTitleTime(titleMainCfg.TitleTime);
            int attrCount = titleMainCfg.TitleAttri?.Count ?? 0;
            e_noAttrTxt.gameObject.SetActive(attrCount == 0);
            e_scroll.gameObject.SetActive(attrCount > 0);
            if (attrCount > 0)
            {
                e_scroll.RefillCells(attrCount);
            }
        }

        protected override void OnScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as TitleDetailUICell;
            cell.SetParentUI(this);
            cell.Init();
        }

        protected override void OnScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as TitleDetailUICell;
            var attr = titleMainCfg.TitleAttri[idx];
            cell.Refresh(attr);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

    }
}
