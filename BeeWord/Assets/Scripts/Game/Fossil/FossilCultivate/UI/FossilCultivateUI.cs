using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
	public class FossilCultivateUI : FossilCultivateUIBase
	{
        public enum TabType
        { 
            UpLevel,
            UpStar,
            Combine
        }
        public override bool FullScreen => false;
        public FossialItemObj FossilItemObj;
        public CommonAttrUpgradeItemObj BaseAttr1;
        public CommonAttrUpgradeItemObj BaseAttr2;
        public CommonAttrUpgradeItemObj ExtraAttr1;
        public CommonAttrUpgradeItemObj ExtraAttr2;
        public CommonRes1Obj UpLevelCostObj;
        public GameObject[] effectObjs;
        private FossilEntity entity;
        private bool isUnlock;
        private TabType curTab;
        public override void Init()
        {
            base.Init();
            FossilItemObj.SetBaseUI(this);
            FossilItemObj.Init();
            BaseAttr1.SetBaseUI(this);
            BaseAttr2.SetBaseUI(this);
            BaseAttr1.Init();
            BaseAttr2.Init();
            ExtraAttr1.SetBaseUI(this);
            ExtraAttr2.SetBaseUI(this);
            ExtraAttr1.Init();
            ExtraAttr2.Init();
            UpLevelCostObj.SetBaseUI(this);
            UpLevelCostObj.Init();
        }

        public override void Refresh()
        {
            RefreshTexts();
            entity = (FossilEntity)uiParams[0];
            isUnlock = entity.IsUnLock;
            e_tabsNodeGo.SetActive(isUnlock);

            if (!isUnlock) curTab = TabType.Combine;
            else
            {
                curTab = (TabType)uiParams[1];
            }
            OnChangeTab(curTab);
            RefreshUpStarRedPoint();
            RefreshUpLevelRedPoint();
            SetEffectShow(false);
        }

        private void RefreshTexts()
        {
            // e_baseAttrTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossil12);
            // e_extraAttrTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossil13);
            // e_upLevelTabBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkill12);
            // e_upStarTabBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPartnerText16);
            // e_upgradeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkill12);
            // e_synthesisBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossil15);
            // e_upStarBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPartnerText16);
            e_maxStarTxt.text = ConfigCenter.GetGlobalString("ConfPartner39");
            e_maxLvTxt.text = ConfigCenter.GetGlobalString("ConfSkill13");
            e_maxStarTxt.gameObject.SetActive(false);
            e_maxLvTxt.gameObject.SetActive(false);
        }

        private void RefreshTitle()
        {
            if (curTab == TabType.Combine)
            {
                // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossil15);
            }
            else if(curTab == TabType.UpLevel) 
            {
                // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkill12);
            }
            else if (curTab == TabType.UpStar)
            {
                // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPartnerText16);
            }
        }

        private void RefreshInfo()
        {
            RefreshTitle();
            FossilItemObj.Refresh(entity, true, false, false);
            RefreshBaseAttr();
            RefreshExtraAttr();
            RefreshBottomBtns();
            e_maxStarTxt.gameObject.SetActive(false);
            e_maxLvTxt.gameObject.SetActive(false);
            switch (curTab)
            {
                case TabType.UpStar:
                    e_shadowGo.SetActive(!entity.IsMaxStar);
                    e_maxStarTxt.gameObject.SetActive(entity.IsMaxStar);
                    break;
                case TabType.UpLevel:
                    e_upgradeGo.SetActive(!entity.IsMaxLevel);
                    e_maxLvTxt.gameObject.SetActive(entity.IsMaxLevel);
                    break;
            }
        }

        private void RefreshBottomBtns()
        {
            e_upgradeGo.SetActive(curTab == TabType.UpLevel);
            e_shadowGo.SetActive(curTab != TabType.UpLevel);
            e_synthesisBtn.gameObject.SetActive(curTab == TabType.Combine);
            e_upStarBtn.gameObject.SetActive(curTab == TabType.UpStar);

            if (curTab == TabType.Combine)
            {
                long ownShadow = DataCenter.BagData.GetItemNum(entity.Id);
                long needShadow = entity.GetCombineCostShadow();
                float r = ownShadow / (float)needShadow;
                if (r > 1) r = 1;
                if (r < 0) r = 0;
                e_sliderImg.fillAmount = r;
                e_sliderNumTxt.text = $"{GameUtils.Num2Str(ownShadow)}/{needShadow}";
            }
            else if (curTab == TabType.UpStar)
            {
                long ownShadow = DataCenter.BagData.GetItemNum(entity.Id);
                long needShadow = entity.GetUpStarCostShadow(entity.Star);
                float r = ownShadow / (float)needShadow;
                if (r > 1) r = 1;
                if (r < 0) r = 0;
                e_sliderImg.fillAmount = r;
                e_sliderNumTxt.text = $"{GameUtils.Num2Str(ownShadow)}/{needShadow}";
                

            }
            else
            {
                int cost = entity.GetUpLevelCost(entity.Level);
                UpLevelCostObj.SetData(ItemConst.FossilLevelUpID, cost);
            }

        }

        private void RefreshBaseAttr()
        {
            int star = entity.Star;
            var curBaseAttr1 = entity.FossilCfg.BaseAtt1[star - 1];
            var curBaseAttr2 = entity.FossilCfg.BaseAtt2[star - 1];
            bool isMaxStar = entity.IsMaxStar;
            if (isMaxStar || curTab == TabType.UpLevel || curTab == TabType.Combine)
            {
                BaseAttr1.Refresh(curBaseAttr1.Id, curBaseAttr1.Count, curBaseAttr1.Count, true, true);
                BaseAttr2.Refresh(curBaseAttr2.Id, curBaseAttr2.Count, curBaseAttr2.Count, true, true);
            }
            else
            {
                var nextBaseAttr1 = entity.FossilCfg.BaseAtt1[star];
                var nextBaseAttr2 = entity.FossilCfg.BaseAtt2[star];
                BaseAttr1.Refresh(curBaseAttr1.Id, curBaseAttr1.Count, nextBaseAttr1.Count, false, true);
                BaseAttr2.Refresh(curBaseAttr2.Id, curBaseAttr2.Count, nextBaseAttr2.Count, false, true);
            }
        }

        private void RefreshExtraAttr()
        {
            int taskType = entity.FossilCfg.PassiveAttTask;
            e_extra1Txt.gameObject.SetActive(taskType > 0);
            e_extra2Txt.gameObject.SetActive(taskType > 0);
            ExtraAttr2.gameObject.SetActive(taskType > 0);

            bool isMaxLevel = entity.IsMaxLevel;
            bool isMaxStar = entity.IsMaxStar;
            int attrId = entity.FossilCfg.PassiveAtt;

            int curlevelAdd = entity.FossilCfg.PassiveAttlevelUpEnlarge[entity.Level - 1];
            int curStarAdd = entity.FossilCfg.PassiveAttRisingStarEnlarge[entity.Star - 1];
            int nextLevelAdd = curlevelAdd;
            int nextStarAdd = curStarAdd;
            if (!isMaxLevel)
            {
                nextLevelAdd = entity.FossilCfg.PassiveAttlevelUpEnlarge[entity.Level];
            }

            if (!isMaxStar)
            {
                nextStarAdd = entity.FossilCfg.PassiveAttRisingStarEnlarge[entity.Star];
            }

            if (taskType > 0)
            {
                string taskName = entity.GetTaskDesc();
                e_extra1Txt.text = taskName;
                // e_extra2Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossil14, entity.TaskProgress, entity.FossilCfg.PassiveAttTaskLimit);

                int taskNum = entity.TaskProgress;
                int baseValue = entity.FossilCfg.PassiveAttTaskAdd;

                if (curTab == TabType.UpLevel)
                {
                    float curPerLevelValue = baseValue * (1 + (curlevelAdd + curStarAdd) / 1000f);
                    float nextPerLevelValue = baseValue * (1 + (nextLevelAdd + curStarAdd) / 1000f);

                    float curTotalUpLevelValue = baseValue * taskNum * (1 + (curlevelAdd + curStarAdd) / 1000f);
                    float nextTotalUpLevelValue = baseValue * taskNum * (1 + (nextLevelAdd + curStarAdd) / 1000f);

                    ExtraAttr1.Refresh(attrId, (int)curPerLevelValue, (int)nextPerLevelValue, isMaxLevel, true);
                    ExtraAttr2.Refresh(attrId, (int)curTotalUpLevelValue, (int)nextTotalUpLevelValue, isMaxLevel, true);
                }
                else if (curTab == TabType.UpStar)
                {
                    float curPerStarValue = baseValue * (1 + (curlevelAdd + curStarAdd) / 1000f);
                    float nextPerStarValue = baseValue * (1 + (curlevelAdd + nextStarAdd) / 1000f);

                    float curTotalUpStarValue = baseValue * taskNum * (1 + (curlevelAdd + curStarAdd) / 1000f);
                    float nextTotalUpStarValue = baseValue * taskNum * (1 + (curlevelAdd + nextStarAdd) / 1000f);

                    ExtraAttr1.Refresh(attrId, (int)curPerStarValue, (int)nextPerStarValue, isMaxStar, true);
                    ExtraAttr2.Refresh(attrId, (int)curTotalUpStarValue, (int)nextTotalUpStarValue, isMaxStar, true);
                }
                else if (curTab == TabType.Combine)
                {
                    ExtraAttr1.Refresh(attrId, baseValue, baseValue, true, true);
                    ExtraAttr2.Refresh(attrId, baseValue * taskNum, baseValue * taskNum, true, true);
                }
            }
            else
            {
                int baseValue = entity.FossilCfg.PassiveAttTaskAdd;

                if (curTab == TabType.UpLevel)
                {
                    float curPerLevelValue = baseValue * (1 + (curlevelAdd + curStarAdd) / 1000f);
                    float nextPerLevelValue = baseValue * (1 + (nextLevelAdd + curStarAdd) / 1000f);

                    ExtraAttr1.Refresh(attrId, (int)curPerLevelValue, (int)nextPerLevelValue, isMaxLevel, true);
                }
                else if (curTab == TabType.UpStar)
                {
                    float curPerStarValue = baseValue * (1 + (curlevelAdd + curStarAdd) / 1000f);
                    float nextPerStarValue = baseValue * (1 + (curlevelAdd + nextStarAdd) / 1000f);

                    ExtraAttr1.Refresh(attrId, (int)curPerStarValue, (int)nextPerStarValue, isMaxStar, true);
                }
                else if (curTab == TabType.Combine)
                {
                    ExtraAttr1.Refresh(attrId, baseValue, baseValue, true, true);
                }
            }
        }

        private void OnChangeTab(TabType tab)
        {
            curTab = tab;
            e_upStarLightBgGo.SetActive(tab == TabType.UpStar);
            e_upLevelLightBgGo.SetActive(tab == TabType.UpLevel);
            RefreshInfo();
        }

        private void ChangeTab(TabType tab)
        {
            if (curTab == tab) return;
            OnChangeTab(tab);
        }

        private void RefreshUpStarRedPoint()
        {
            bool canCultivate = false;
            long ownShadow = DataCenter.BagData.GetItemNum(entity.FossilCfg.ItemId);
            if (entity.IsUnLock)
            {
                if (!entity.IsMaxStar)
                {
                    int star = entity.Star;
                    int levelStarNeedCost = entity.GetUpStarCostShadow(star);
                    if (ownShadow >= levelStarNeedCost)
                    {
                        canCultivate = true;
                    }
                }
            }
            else
            {
                int combineNeedShadow = entity.GetCombineCostShadow();
                if (ownShadow >= combineNeedShadow)
                {
                    canCultivate = true;
                }
            }
            e_upStarRedPointGo.SetActive(canCultivate);
        }

        private void RefreshUpLevelRedPoint()
        {
            bool canCultivate = false;
            long ownShadow = DataCenter.BagData.GetItemNum(entity.FossilCfg.ItemId);
            if (entity.IsUnLock)
            {
                if (!entity.IsMaxLevel)
                {
                    int level = entity.Level;
                    int levelUpNeedCost = entity.GetUpLevelCost(level);
                    long ownItem = DataCenter.BagData.GetItemNum(ItemConst.FossilLevelUpID);
                    if (ownItem >= levelUpNeedCost)
                    {
                        canCultivate = true;
                    }
                }
            }

            e_upLevelRedPointGo.SetActive(canCultivate);
        }


        protected override void OnUpStarClickBtn()
        {
            ChangeTab(TabType.UpStar);
        }

        protected override void OnUpLevelClickBtn()
        {
           ChangeTab(TabType.UpLevel);
        }

        protected override void OnUpgradeBtn()
        {
            // 检测货币是否充足
            if (entity.IsMaxLevel) return;
            int cost = entity.GetUpLevelCost(entity.Level);
            long ownNum = DataCenter.BagData.GetItemNum(ItemConst.FossilLevelUpID);
            if (ownNum < cost)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon3));
                return;
            }

            FossilController.Instance.SendReqFossilUpLv(entity.Id);
        }

        protected override void OnSynthesisBtn()
        {
            int needShadow = entity.GetCombineCostShadow();
            long ownNum = DataCenter.BagData.GetItemNum(entity.FossilCfg.ItemId);
            if (ownNum < needShadow)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon3));
                return;
            }

            FossilController.Instance.SendReqFossilUnlock(entity.Id);
        }

        protected override void OnUpStarBtn()
        {
            if (entity.IsMaxStar) return;

            int needShadow = entity.GetUpStarCostShadow(entity.Star);
            long ownNum = DataCenter.BagData.GetItemNum(entity.FossilCfg.ItemId);
            if (ownNum < needShadow)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon3));
                return;
            }

            FossilController.Instance.SendReqFossilUpStar(entity.Id);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        public override void InitEventListener()
        {
            UpLevelCostObj.InitEventListener();
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFossilUnlock, HandleRspFossilUnlock);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFossilUpLv, HandleRspFossilUpLv);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFossilUpStar, HandleRspFossilUpStar);
        }

        public override void RemoveEventListener()
        {
            UpLevelCostObj.RemoveEventListener();
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFossilUnlock, HandleRspFossilUnlock);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFossilUpLv, HandleRspFossilUpLv);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFossilUpStar, HandleRspFossilUpStar);
        }

        private void HandleRspFossilUnlock(IMessage message)
        {
            var data = message as RspFossilUnlock;
            if (data.Status != 0) return;
            isUnlock = true;
            e_tabsNodeGo.SetActive(isUnlock);
            OnChangeTab(TabType.UpStar);
            RefreshUpStarRedPoint();
            RefreshUpLevelRedPoint();
            SetEffectShow(true);
        }

        private void HandleRspFossilUpLv(IMessage message)
        {
            var data = message as RspFossilUpLv;
            if (data.Status != 0) return;
            OnChangeTab(curTab);
            RefreshUpStarRedPoint();
            RefreshUpLevelRedPoint();
            SetEffectShow(true,2);
        }

        private void HandleRspFossilUpStar(IMessage message)
        {
            var data = message as RspFossilUpStar;
            if (data.Status != 0) return;
            OnChangeTab(curTab);
            RefreshUpStarRedPoint();
            RefreshUpLevelRedPoint();
            SetEffectShow(true);
        }

        private void SetEffectShow(bool show, int hideIndex = 0)
        {
            foreach(GameObject effect in effectObjs)
            {
                effect.CheckSetActive(false);
                effect.CheckSetActive(show);
            }

            for(int i=0;i< hideIndex;i++)
            {
                effectObjs[i].SetActive(false);
            }
        }

    }
}
