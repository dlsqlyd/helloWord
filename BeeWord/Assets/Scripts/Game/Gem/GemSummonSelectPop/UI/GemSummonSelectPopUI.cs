using Slot.Config;
using Slot.Data;
using SP.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{
	public class GemSummonSelectPopUI : GemSummonSelectPopUIBase
	{
        public TextMeshProUGUI attriTxtGo;
        public RectTransform attrRtf;

        private int curSelectIdx;
        private List<GemCfg> gemDataList;
        private List<TextMeshProUGUI> attrGoList;

        public override void Init()
        {
            base.Init();

            gemDataList = new List<GemCfg>();
            e_gemScroll.baseUI = this;
            e_gemScroll.SetSelectedAction(OnCellSelect);
            attrGoList = new List<TextMeshProUGUI>();

            for (int i = 0; i < ConfigCenter.GemCfgColl.DataItems.Count; i++)
            {
                gemDataList.Add(ConfigCenter.GemCfgColl.DataItems[i]);
            }
        }

        public override void Refresh()
        {
            // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfAmuletText33);
            // e_descTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfAmuletText34);
            e_equipBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfOk);
            
            if (gemDataList == null)
                return;

            curSelectIdx = 0;
            for (int i = 0; i < gemDataList.Count; i++)
            {
                if (gemDataList[i].Id == DataCenter.GemData.HopeGemCfgId)
                {
                    curSelectIdx = i;
                }
            }

            e_gemScroll.RefillCells(gemDataList.Count);
            e_gemScroll.SetSelected(curSelectIdx);
            RefreshAttr();
            RefreshSelectItemInfo();

            e_equipBtn.gameObject.SetActive(gemDataList != null && e_gemScroll.selectedIndex >= 0);
        }

        public override void InitEventListener()
        {

        }

        public override void RemoveEventListener()
        {

        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        protected override void OnEquipBtn()
        {
            if (gemDataList == null)
                return;
            if (e_gemScroll.selectedIndex < 0 || e_gemScroll.selectedIndex >= gemDataList.Count)
                return;

            var gemData = gemDataList[e_gemScroll.selectedIndex];
            if (gemData == null)
                return;

            GemController.Instance.SendHopeGem(gemData.Id);

            CloseUI();
        }

        private void OnCellSelect(bool selectFlag, BaseCell baseCell)
        {
            var mailCell = baseCell as GemItemCell;
            mailCell.SetSelectActive(selectFlag);
            RefreshAttr();
            curSelectIdx = e_gemScroll.selectedIndex;
            RefreshSelectItemInfo();

            e_equipBtn.gameObject.SetActive(gemDataList != null && e_gemScroll.selectedIndex >= 0);
        }

        protected override void OnGemScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as GemItemCell;
            cell.SetParentUI(this);
            cell.Init();
            cell.SetLongClickFlag(true);
            cell.SetClickAction((gemData) =>
            {
                e_gemScroll.SetSelected(cell.dataIndex);
            });
        }

        protected override void OnGemScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as GemItemCell;
            if (idx >= gemDataList.Count)
            {
                baseCell.gameObject.SetActive(false);
                return;
            }
            baseCell.gameObject.SetActive(true);
            cell.Refresh(gemDataList[idx]);

            cell.SetSelectActive(e_gemScroll.selectedIndex == idx);
        }

        private void RefreshSelectItemInfo()
        {
            var itemLangCfg = ConfigCenter.ItemLanguageCfgColl.GetDataById(gemDataList[curSelectIdx].Id);
            var itemCfg = ConfigCenter.ItemCfgColl.GetDataById(gemDataList[curSelectIdx].Id);
            if (itemLangCfg != null)
                e_gemNameTxt.text = itemLangCfg.Name;
            GameUtils.SetTmpTextQltColor(e_gemNameTxt, itemCfg.Qlt);

            var gemItemCfg = ConfigCenter.ItemCfgColl.GetDataById(gemDataList[curSelectIdx].Id);

            this.SetImageSprite(e_iconImg, GameConst.IconItemPath, gemItemCfg.Icon);
            GameUtils.SetIconQuality(this, e_qualityImg, gemItemCfg.Qlt);
            this.SetImageSprite(e_typeIconImg, GameConst.ImageGemPath, "gem_type_" + gemDataList[curSelectIdx].GemType);
        }

        private void RefreshAttr()
        {
            GameUtils.ClearAllChild(attrRtf);

            var gemData = gemDataList[e_gemScroll.selectedIndex];
            if (gemData == null)
                return;

            attrGoList.Clear();
            var attrGo = Instantiate<TextMeshProUGUI>(attriTxtGo, attrRtf, false);
            attrGo.gameObject.SetActive(true);
            SetAttrTxt(attrGo, gemData.Attribute1, gemData.Num1[0]);
            attrGoList.Add(attrGo);

            attrGo = Instantiate<TextMeshProUGUI>(attriTxtGo, attrRtf, false);
            attrGo.gameObject.SetActive(true);
            SetAttrTxt(attrGo, gemData.Attribute2, gemData.Num2[0]);
            attrGoList.Add(attrGo);

            LayoutRebuilder.ForceRebuildLayoutImmediate(attrRtf);
        }

        private void SetAttrTxt(TextMeshProUGUI attrTxt, int attrId, int attrValue)
        {
            var attrCfg = ConfigCenter.AttributesCfgColl.GetDataById(attrId);
            var attrLangCfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attrId);
            if (attrCfg != null && attrLangCfg != null)
            {
                string attrStr = attrLangCfg.AttribName;
                if (attrCfg.AttribType == 1)
                    attrStr = attrStr + $"<color=#49B777>+{attrValue}</color>";
                else
                    attrStr = attrStr + $"<color=#49B777>+{(float)attrValue / 10}%</color>";

                attrTxt.text = attrStr;
            }
        }
    }
}
