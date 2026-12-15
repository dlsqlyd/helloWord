using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using System.Collections.Generic;
using Slot.Data;

namespace Slot.Game
{
	public class TitleScrollItemObj : TitleScrollItemObjBase
	{
        public List<CommonAttrItem3Obj> AttrObjs;
        private RectTransform rectTran;
        private TitleMainCfg titleMainCfg;
        private TitleEntity titleEntity;
        private int titleId;
        private bool isFold; // 是否折叠
        private bool isUnLock;
        private bool needRefreshTimeTick;

        public int TitleId => titleId;

        public override void Init()
        {
            base.Init();
            rectTran = GetComponent<RectTransform>();
            for (int i = 0; i < AttrObjs.Count; i++)
            {
                var obj = AttrObjs[i];
                obj.SetBaseUI(baseUI);
                obj.Init();
            }
        }

        public void Refresh(TitleMainCfg cfg, bool fold, bool forceLayout = true)
        {
            titleMainCfg = cfg;
            titleId = cfg.Id;
            isFold = fold;
            titleEntity = DataCenter.TitleData.GetTitle(cfg.Id);
            RefreshLanguage();
            RefreshTopInfo();
            RefreshNode(forceLayout);
        }

        public void RefreshWearState(int wearTitleId, bool forceLayout = true)
        {
            if (!isFold)
            {
                RefreshDetailBtns(wearTitleId);
            }

            if (forceLayout)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(rectTran);
                LayoutRebuilder.ForceRebuildLayoutImmediate(transform.parent.GetComponent<RectTransform>());
                LayoutRebuilder.ForceRebuildLayoutImmediate(transform.parent.parent.GetComponent<RectTransform>());
            }
        }

        public void UpdateTime()
        {
            if (!needRefreshTimeTick || !gameObject.activeSelf)
            {
                return;
            }

            RefreshTimeInfo();
        }

        private void RefreshLanguage()
        {
            e_baseInfoLockTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTitle7);
            e_noAttrTipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTitle30);
            e_wearedTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTitle8);
            e_wearBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTitle24);
        }

        private void RefreshNode(bool forceLayout = true)
        {
            e_simpleNodeGo.SetActive(isFold);
            e_detailNodeGo.SetActive(!isFold);
            if (isFold)
            {
                RefreshSimpleNode();
            }
            else
            {
                RefreshDetailNode(forceLayout);
            }

            if (forceLayout)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(rectTran);
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(transform.parent.GetComponent<RectTransform>());
            LayoutRebuilder.ForceRebuildLayoutImmediate(transform.parent.parent.GetComponent<RectTransform>());
        }

        private void RefreshSimpleNode()
        { 
        
        }

        private void RefreshDetailNode(bool forceLayout = true)
        {
            RefreshAttrs(titleMainCfg.TitleAttri, forceLayout);
            RefreshDetailBtns();
        }

        private void RefreshDetailBtns(int wearTitleId = 0)
        {
            e_lockTipsTxt.gameObject.SetActive(false);
            e_wearedTxt.gameObject.SetActive(false);
            e_wearBtn.gameObject.SetActive(false);
            if (isUnLock)
            {
                int curTitle = wearTitleId > 0 ? wearTitleId : DataCenter.TitleData.CurTitle;
                e_wearedTxt.gameObject.SetActive(curTitle == titleId);
                e_wearBtn.gameObject.SetActive(curTitle != titleId);
            }
            else
            {
                var language = ConfigCenter.TitleMainLanguageCfgColl.GetDataById(titleId);
                e_lockTipsTxt.text = language.TitleGetWay;
                e_lockTipsTxt.gameObject.SetActive(true);
            }
        }

        private void RefreshTopInfo()
        {
            GameUtils.SetTitle(baseUI, titleId, e_baseInfoTitleNameTxt);
            RefreshTimeInfo();
        }

        private void RefreshTimeInfo()
        {
            e_baseInfoTitleTimeTxt.text = null;
            e_baseInfoLockGo.SetActive(false);
            isUnLock = titleEntity != null && titleEntity.Cd != 0;
            needRefreshTimeTick = false;
            if (isUnLock)
            {
                long cd = titleEntity.Cd;
                needRefreshTimeTick = cd > 0;
                if (cd > 0)
                {
                    e_baseInfoTitleTimeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTitle10, GameUtils.FormatSimpleTime(cd));
                }
                else
                {
                    e_baseInfoTitleTimeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTitle13);
                }
            }
            else
            {
                e_baseInfoLockGo.SetActive(true);
            }

            if (!isFold)
            {
                RefreshDetailBtns();
            }
        }

        private void RefreshAttrs(List<Attribute> titleAttri, bool forceLayout = true)
        {
            bool haveAttr = titleAttri != null && titleAttri.Count > 0;
            e_noAttrTipsTxt.gameObject.SetActive(!haveAttr);
            e_attrsLayoutRtf.gameObject.SetActive(haveAttr);
            if (!haveAttr) return;

            int attrCount = titleAttri.Count;
            for (int i = 0; i < AttrObjs.Count; i++)
            {
                var attrObj = AttrObjs[i];
                if (i >= attrCount)
                {
                    attrObj.gameObject.SetActive(false);
                    continue;
                }
                attrObj.gameObject.SetActive(true);
                var attr = titleAttri[i];
                attrObj.Refresh(attr.Id, attr.Count, false);
            }
            if (forceLayout)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(e_attrsLayoutRtf);
            }
        }

        protected override void OnWearBtn()
        {
            int curTitleId = DataCenter.TitleData.CurTitle;
            if (curTitleId > 0)
            {
                var tipsData = new CommonRewardTipsUI.CommonRewardTipUIData();
                var strCurTitle = GameUtils.GetTitleName(curTitleId, false);
                tipsData.Content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTitle12, strCurTitle);
                tipsData.TipsType = CommonTipsType.WearTitle;
                tipsData.OkCallBack = () =>
                {
                    TitleController.Instance.SendWearTitle(titleId);
                };
                CommonPopUIController.Instance.OpenSecondTips(tipsData);
                return;
            }

            TitleController.Instance.SendWearTitle(titleId);
        }

        protected override void OnSimpleInfoBtn()
        {
            isFold = false;
            RefreshNode();
        }

        protected override void OnDetailInfoBtn()
        {
            isFold = true;
            RefreshNode();
        }
    }
}
