using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Framework;
using UnityEngine.UI;
using TMPro;
using Slot.Config;
using Slot.Data;
using SP.Base;

namespace Slot.Game
{
    public class GemItemCell : BaseCell
    {
        public Image qualityImg;
        public Image iconImg;
        public Image typeImg;
        public TextMeshProUGUI levelTxt;
        public TextMeshProUGUI nameTxt;
        public GameObject selectGo;
        public UIClickEvent clickBtn;
        public GameObject redpointGo;

        private bool longClickFlag;
        private GemDataEntity gemData;
        private GemCfg gemCfgData;
        private Action<GemDataEntity> clickAction;
        private Action<GemDataEntity> longClickAction;

        public void Init()
        {
            longClickFlag = false;
            if (redpointGo != null)
                redpointGo.SetActive(false);
            clickBtn.AddClickListener(OnClickAction);
            clickBtn.AddLongClickListener(OnLongClickAction);
        }

        public void Refresh(GemDataEntity param)
        {
            if (param == null)
                return;

            gemData = param;

            SetSelectActive(false);
            if (baseUI != null)
            {
                baseUI.SetImageSprite(iconImg, GameConst.IconItemPath, gemData.ItemConfig.Icon);
                GameUtils.SetIconQuality(baseUI, qualityImg, gemData.ItemConfig.Qlt);
                baseUI.SetImageSprite(typeImg, GameConst.ImageGemPath, "gem_type_" + (int)gemData.GType);
            }

            if (redpointGo != null)
            {
                //var ownNum = DataCenter.BagData.GetItemNum(gemData.ItemCost.Id);
                redpointGo.SetActive(gemData.Count >= gemData.CostNum && gemData.Level < gemData.MaxLevel);
            }
            levelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, gemData.Level);
            var itemLangCfg = ConfigCenter.ItemLanguageCfgColl.GetDataById(gemData.Id);
            if (itemLangCfg != null)
                nameTxt.text = itemLangCfg.Name;
        }

        public void Refresh(GemCfg param)
        {
            if (param == null)
                return;

            //gemData = param;
            gemCfgData = param;
            var gemItemCfg = ConfigCenter.ItemCfgColl.GetDataById(gemCfgData.Id);

            SetSelectActive(false);
            if (baseUI != null)
            {
                baseUI.SetImageSprite(iconImg, GameConst.IconItemPath, gemItemCfg.Icon);
                GameUtils.SetIconQuality(baseUI, qualityImg, gemItemCfg.Qlt);
                baseUI.SetImageSprite(typeImg, GameConst.ImageGemPath, "gem_type_" + gemCfgData.GemType);
            }

            levelTxt.gameObject.SetActive(false);
            nameTxt.gameObject.SetActive(false);
        }

        public void SetSelectActive(bool activeFlag)
        {
            selectGo.SetActive(activeFlag);
        }

        public void SetClickAction(Action<GemDataEntity> param)
        {
            clickAction = param;
        }

        public void SetLongClickAction(Action<GemDataEntity> param)
        {
            longClickAction = param;
        }

        public void SetLongClickFlag(bool flag)
        {
            longClickFlag = flag;
        }

        private void OnClickAction()
        {
            if (gemData == null && gemCfgData == null)
                return;

            if (clickAction != null)
            {
                clickAction.Invoke(gemData);
                return;
            }

            GemController.Instance.OpenGemDetailPopUI(gemData.Id);
        }

        private void OnLongClickAction()
        {
            if (gemData == null)
                return;
            if (!longClickFlag)
                return;

            if (longClickAction != null)
            {
                longClickAction.Invoke(gemData);
                return;
            }

            CommonPopUIController.Instance.OpenIconTips(iconImg.transform.position, gemData.Id);
        }
    }
}