using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
	public class GemMainObj : GemMainObjBase
	{
        public TextMeshProUGUI attriTxtGo;
        public RectTransform allAttrRtf;
        public RectTransform detailAttrRtf;
        public GemItemCell equipingCell;
        public TagGroup tabObj;

        public List<GemTypeObj> gemTypeObjList;

        private List<TextMeshProUGUI> attrTxtCacheList;
        private GemType curGemType;
        private List<GemDataEntity> curGemDataList;

        private Dictionary<int, int> ShowAttrDic = new Dictionary<int, int>() { [11] = 0, [21] = 0, [31] = 0 };

        public override void Init()
        {
            base.Init();

            attrTxtCacheList = new List<TextMeshProUGUI>();
            curGemDataList = new List<GemDataEntity>();
            tabObj.SetClickCallback(i =>
            {
                curGemType = (GemType)i + 1;

                RefreshGemList();
            });
            e_gemScroll.baseUI = baseUI;
            equipingCell.SetParentUI(baseUI);
            equipingCell.Init();
        }

        public override void RefreshContent()
        {
            e_attriDetailGo.SetActive(false);
            equipingCell.gameObject.SetActive(false);
            e_equipingGo.SetActive(false);
            // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGem11);
            // e_equipingTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGem8);
            // e_attriTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGem2);
            // e_detailTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGem7);
            // e_moreAttrTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGem13);
            // e_emptyTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGem12);
            // e_detailEmptyTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGem14);

            RefreshAttrInfo();
            RefreshEquipInfo();
            RefreshGemList();
        }

        private void RefreshAttrInfo()
        {
            var gemList = DataCenter.GemData.GetAllEquipGem();
            if (gemList == null)
                return;

            for (int i = 0; i < allAttrRtf.childCount; i++)
            {
                var attrGo = allAttrRtf.GetChild(i);
                attrGo.SetActive(false);
            }

            ShowAttrDic[11] = 0;
            ShowAttrDic[21] = 0;
            ShowAttrDic[31] = 0;
            for (int i = 0; i < gemList.Count; i++)
            {
                if (ShowAttrDic.ContainsKey(gemList[i].AttrId1))
                {
                    ShowAttrDic[gemList[i].AttrId1] += gemList[i].AttrValue1;
                }
                if (ShowAttrDic.ContainsKey(gemList[i].AttrId2))
                {
                    ShowAttrDic[gemList[i].AttrId2] += gemList[i].AttrValue2;
                }
            }
            foreach (var attrItem in ShowAttrDic)
            {
                var attrGo = GetAttrObj(allAttrRtf);
                attrGo.gameObject.SetActive(true);
                SetAttrTxt(attrGo, attrItem.Key, attrItem.Value);
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(allAttrRtf);
        }

        private void SetAttrTxt(TextMeshProUGUI attrTxt, int attrId, int attrValue)
        {
            var attrCfg = ConfigCenter.AttributesCfgColl.GetDataById(attrId);
            var attrLangCfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attrId);
            if (attrCfg != null && attrLangCfg != null)
            {
                string attrStr = attrLangCfg.AttribName;
                if (attrCfg.AttribType == 1)
                    attrStr = attrStr + $"<color={GameConst.Green3Golor}>+{attrValue}</color>";
                else
                    attrStr = attrStr + $"<color={GameConst.Green3Golor}>+{(float)attrValue / 10}%</color>";

                attrTxt.text = attrStr;
            }
        }

        private void RefreshEquipInfo()
        {
            for (int i = 0; i < GemDataHub.GEM_SLOT_INDEX; i++)
            {
                var gemTypeObj = gemTypeObjList[i];
                gemTypeObj.Refresh((GemType)i + 1);
            }
        }

        private void RefreshGemList()
        {
            curGemDataList = DataCenter.GemData.GetGemListWithType(curGemType);

            if (curGemDataList == null)
                return;

            if (curGemDataList.Count > 0)
            {
                e_gemScroll.RefillCells(curGemDataList.Count);
                e_gemScroll.gameObject.SetActive(true);
                e_emptyGo.SetActive(false);
            }
            else
            {
                e_gemScroll.gameObject.SetActive(false);
                e_emptyGo.SetActive(true);
            }
        }

        public override void InitEventListener()
        {
            DataEvent.GemContainer.AddListener<int>(GemEventType.GemCountChange, HandleCountChange);
            DataEvent.GemContainer.AddListener<int>(GemEventType.GemLevelUp, HandleGemLevelUp);
            DataEvent.GemContainer.AddListener<int>(GemEventType.GemEquip, HandleGemEquip);
            DataEvent.GemContainer.AddListener<int>(GemEventType.GemTakeOff, HandleGemTakeOff);
            GameEvent.GemContainer.AddListener<int>(GemGameEventType.EquipingGem, HandleGemEquiping);
            GameEvent.GemContainer.AddListener(GemGameEventType.EquipingGemEnd, HandleGemEquipingEnd);
        }

        public override void RemoveEventListener()
        {
            DataEvent.GemContainer.RemoveListener<int>(GemEventType.GemCountChange, HandleCountChange);
            DataEvent.GemContainer.RemoveListener<int>(GemEventType.GemLevelUp, HandleGemLevelUp);
            DataEvent.GemContainer.RemoveListener<int>(GemEventType.GemEquip, HandleGemEquip);
            DataEvent.GemContainer.RemoveListener<int>(GemEventType.GemTakeOff, HandleGemTakeOff);
            GameEvent.GemContainer.RemoveListener<int>(GemGameEventType.EquipingGem, HandleGemEquiping);
            GameEvent.GemContainer.RemoveListener(GemGameEventType.EquipingGemEnd, HandleGemEquipingEnd);
        }

        private void HandleCountChange(int gemId)
        {
            RefreshGemList();
        }

        private void HandleGemLevelUp(int gemId)
        {
            RefreshAttrInfo();
            RefreshEquipInfo();
            RefreshGemList();
        }

        private void HandleGemEquip(int gemId)
        {
            RefreshAttrInfo();
            RefreshEquipInfo();
            RefreshGemList();
        }

        private void HandleGemTakeOff(int gemId)
        {
            RefreshAttrInfo();
            RefreshEquipInfo();
            RefreshGemList();
        }

        private void HandleGemEquiping(int gemId)
        {
            var gemData = DataCenter.GemData.GetGemDataWithId(gemId);
            if (gemData == null)
                return;

            e_gemScroll.gameObject.SetActive(false);
            e_emptyGo.SetActive(false);
            equipingCell.gameObject.SetActive(true);
            e_equipingGo.SetActive(true);
            tabObj.gameObject.SetActive(false);

            equipingCell.Refresh(gemData);

            for (int i = 0; i < GemDataHub.GEM_SLOT_INDEX; i++)
            {
                if (gemData.GType == (GemType)i + 1)
                {
                    var gemTypeObj = gemTypeObjList[i];
                    gemTypeObj.SetGemEquipingMode(true, gemData.Id);
                    break;
                }
            }
        }

        private void HandleGemEquipingEnd()
        {
            if (curGemDataList.Count > 0)
            {
                e_gemScroll.gameObject.SetActive(true);
                e_emptyGo.SetActive(false);
            }
            else
            {
                e_gemScroll.gameObject.SetActive(false);
                e_emptyGo.SetActive(true);
            }
            equipingCell.gameObject.SetActive(false);
            e_equipingGo.SetActive(false);
            tabObj.gameObject.SetActive(true);

            for (int i = 0; i < GemDataHub.GEM_SLOT_INDEX; i++)
            {
                gemTypeObjList[i].SetGemEquipingMode(false, 0);
            }
        }

        public override void OnClose()
        {
            base.OnClose();

            if (equipingCell.gameObject.activeSelf)
            {
                HandleGemEquipingEnd();
            }
        }

        protected override void OnAttriBtn()
        {
            var gemList = DataCenter.GemData.GetAllEquipGem();
            if (gemList == null)
                return;

            for (int i = 0; i < detailAttrRtf.childCount; i++)
            {
                var attrGo = detailAttrRtf.GetChild(i);
                attrGo.SetActive(false);
            }

            var attrDic = new Dictionary<int, int>();
            for (int i = 0; i < gemList.Count; i++)
            {
                if (!ShowAttrDic.ContainsKey(gemList[i].AttrId1))
                {
                    if (attrDic.ContainsKey(gemList[i].AttrId1))
                        attrDic[gemList[i].AttrId1] += gemList[i].AttrValue1;
                    else
                        attrDic.Add(gemList[i].AttrId1, gemList[i].AttrValue1);
                }
                if (!ShowAttrDic.ContainsKey(gemList[i].AttrId2))
                {
                    if (attrDic.ContainsKey(gemList[i].AttrId2))
                        attrDic[gemList[i].AttrId2] += gemList[i].AttrValue2;
                    else
                        attrDic.Add(gemList[i].AttrId2, gemList[i].AttrValue2);
                }
            }

            foreach (var attrItem in attrDic)
            {
                var attrGo = GetAttrObj(detailAttrRtf);
                attrGo.gameObject.SetActive(true);
                SetAttrTxt(attrGo, attrItem.Key, attrItem.Value);
            }
            e_detailEmptyTxt.gameObject.SetActive(attrDic.Count <= 0);

            e_attriDetailGo.SetActive(true);
        }

        protected override void OnHelpBtn()
        {
            
        }

        protected override void OnAttrDetailBtn()
        {
            GameEvent.GemContainer.TriggerEvent(GemGameEventType.EquipingGemEnd);
            e_attriDetailGo.SetActive(false);
        }

        protected override void OnGemScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as GemItemCell;
            cell.SetParentUI(baseUI);
            cell.Init();
        }

        protected override void OnGemScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as GemItemCell;
            if (idx >= curGemDataList.Count)
            {
                baseCell.gameObject.SetActive(false);
                return;
            }
            baseCell.gameObject.SetActive(true);
            cell.Refresh(curGemDataList[idx]);
        }

        private TextMeshProUGUI GetAttrObj(RectTransform toorRtf)
        {
            for (int i = 0; i < attrTxtCacheList.Count; i++)
            {
                if (!attrTxtCacheList[i].gameObject.activeSelf)
                {
                    var attrTxt = attrTxtCacheList[i];
                    attrTxt.transform.SetParent(toorRtf);
                    return attrTxtCacheList[i];
                }
            }

            var attrGo = Instantiate<TextMeshProUGUI>(attriTxtGo, toorRtf, false);
            attrTxtCacheList.Add(attrGo);

            return attrGo;
        }
    }
}
