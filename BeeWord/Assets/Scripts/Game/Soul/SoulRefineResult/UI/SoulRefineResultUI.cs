using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
    public class SoulRefineResultUI : SoulRefineResultUIBase
    {
        public override void Init()
        {
            base.Init();
        }

        private int selectIndex = -1;
        private SoulGearEntity soulEntity;
        public override void Refresh()
        {
            selectIndex = -1;
            soulEntity = (SoulGearEntity)uiParams[0];
            RefreshTexts();
            RefreshPanel();
        }

        private void RefreshTexts()
        {
            // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDinoSoul_Tips52);
            // e_selectTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDinoSoul_Tips56);
            // e_refineOrigeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDinoSoul_Tips53);
            // e_refineTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDinoSoul_Tips54);
            // e_confirmTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDinoSoul_Tips55);
        }

        private void RefreshPanel()
        {
            RefreshBtnState();
            RefreshOldAttr();
            RefreshNowAttr();
        }

        private void RefreshOldAttr()
        {
            int index = soulEntity.AttrIndex;
            Qd.Proto.AttrKV attrKV = soulEntity.ExtraAttr[index];
            RefreshAttr(attrKV, e_refineOrigeCheckTxt, e_refineOrigeValTxt, e_refineOrigeSliderImg, index);
        }

        private void RefreshNowAttr()
        {
            int index = soulEntity.AttrIndex;
            soulEntity.RefineLog.TryGetValue(index, out var attrKV);
            RefreshAttr(attrKV, e_refineCheckTxt, e_refineValTxt, e_refineSliderImg, index);
        }

        private void RefreshAttr(AttrKV attrKV, TextMeshProUGUI attrNameText, TextMeshProUGUI attrValueText, Image sliderImg, int index)
        {
            AttributesCfg attributesCfg = ConfigCenter.AttributesCfgColl.GetDataById(attrKV.Key);
            AttributesLanguageCfg attributesLanguageCfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attrKV.Key);

            attrNameText.text = attributesLanguageCfg.AttribName;
            attrValueText.text = (attributesCfg.AttribType == 1 ? GameUtils.Num2Str(attrKV.Value) : $"{attrKV.Value / 10f}%");
            //��ȡ��������
            int randomAttrId;
            if (soulEntity.IsWash(index))
                randomAttrId = soulEntity.Cfg.RefineAtt[soulEntity.Lv - 1];
            else
                randomAttrId = soulEntity.Cfg.AdjAtt[soulEntity.Lv - 1];
            DinoSoulRandomAttrCfg randomAttrCfg = ConfigCenter.DinoSoulRandomAttrCfgColl.GetDataById(randomAttrId);
            int[] randoms = SoulGearController.Instance.GetDinoSoulRandom(randomAttrId, attrKV.Key);
            int min = randoms[0];
            int max = randoms[1];
            float showVal = max - min;
            float val = (attrKV.Value - min) / showVal;
            sliderImg.fillAmount = val;
        }

        private void RefreshBtnState()
        {
            e_refineOrigeCheckGo.SetActive(selectIndex == 0);
            e_refineCheckGo.SetActive(selectIndex == 1);

            bool bGrey = selectIndex < 0;
            GameUtils.SetGrey(e_confirmBtn.transform, bGrey);
            GameUtils.SetGreyText(e_confirmTxt, bGrey);
        }

        protected override void OnConfirmBtn()
        {
            if (selectIndex < 0)
            {
                // ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDinoSoul_Tips56));
                return;
            }

            bool isUse = selectIndex == 1;
            SoulGearController.Instance.SendReqUseRefineAttrDinoSoul(soulEntity.PId, soulEntity.AttrIndex, isUse);
        }

        protected override void OnRefineOrigeCheckBtn()
        {
            selectIndex = 0;
            RefreshBtnState();
        }

        protected override void OnRefineCheckBtn()
        {
            selectIndex = 1;
            RefreshBtnState();
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUseRefineAttrDinoSoul, HandleUseRefineAttrDinoSoul);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUseRefineAttrDinoSoul, HandleUseRefineAttrDinoSoul);
        }

        private void HandleUseRefineAttrDinoSoul(IMessage message)
        {
            RspUseRefineAttrDinoSoul data = message as RspUseRefineAttrDinoSoul;
            if (data.Status != 0) return;
            CloseUI();
        }
    }
}
