using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using System.Collections.Generic;
using System.Linq;
using Google.Protobuf;
using Qd.Proto;
using SP.Base;

namespace Slot.Game
{
	public class FossilMainUIMuseumObj : FossilMainUIMuseumObjBase
	{
        public class GridFossilEntity
        {
            public int Quality;
            public List<FossilEntity> Fossils;
        }

        public enum TabType
        { 
            All, // 全部
            UpStar, // 升星
            UpLevel // 升级
        }

        public FossilDataHub dataHub => DataCenter.FossilData;

        public FossilItemGridNodeObj GridItemObj;

        private TabType curTab;
        private List<GridFossilEntity> panelDatas;

        public override void Init()
        {
            base.Init();
            GridItemObj.SetBaseUI(baseUI);
            GridItemObj.Init();
            panelDatas = new List<GridFossilEntity>();
            AdpatUI();
        }

        public override void RefreshContent()
        {
            RefreshTexts();
            curTab = TabType.All;
            OnChangeTab(curTab);
            RefreshUpStarRedPoint();
            RefreshAllTabRedPoint();
            RefreshUpLevelRedPoint();
        }

        private void AdpatUI()
        {
            var scrollRect = e_uscroll.GetComponent<ScrollRect>();
            var rectScroll = e_uscroll.GetComponent<RectTransform>();
            var rectViewPort = scrollRect.viewport;
            float oldScrollHeight = rectScroll.sizeDelta.y;
            float oldViewPortHeight = rectViewPort.sizeDelta.y;

            float adaptScrollHeight = GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y);
            float adaptViewPortHeight = GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y);

            if (oldScrollHeight != adaptScrollHeight)
            {
                rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y) - 150);
            }

            if (oldViewPortHeight != adaptViewPortHeight)
            {
                rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y) - 150);
            }


        }

        private void RefreshTexts()
        {
            // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossil7);
            // e_allTabBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossil4);
            // e_upStarTabBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossil5);
            // e_upGradeTabBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossil6);
        }

        private void ChangeTab(TabType tab)
        {
            if (curTab == tab) return;
            OnChangeTab(tab);
        }

        private void OnChangeTab(TabType tab, bool scroll = true)
        {
            curTab = tab;
            e_allTabLightGo.SetActive(tab == TabType.All);
            e_upStarTabLightGo.SetActive(tab == TabType.UpStar);
            e_upGradeTabLightGo.SetActive(tab == TabType.UpLevel);

            if (scroll)
            {
                e_uscroll.verticalNormalizedPosition = 1;
            }

            RefreshPanel();
        }

        private bool isNeedFresh;
        private void RefreshPanel()
        {
            CreateDatas(curTab);
            int dataCount = panelDatas.Count;
            e_haveGo.SetActive(dataCount > 0);
            e_noneGo.SetActive(dataCount == 0);
            // e_noneTxt.text = ConfigCenter.GetGlobalString(curTab == TabType.UpStar ? GlobalLanguageId.ConfFossil10 : GlobalLanguageId.ConfFossil11);
            if (dataCount == 0) return;

            int childCount = e_uscroll.content.childCount;
            e_uscroll.content.SetShowChild(false);
            for (int i = 0; i < dataCount; i++)
            {
                FossilItemGridNodeObj obj = null;
                var data = panelDatas[i];
                if (i < childCount)
                {
                    obj = e_uscroll.content.GetChild(i).GetComponent<FossilItemGridNodeObj>();
                }
                else
                {
                    obj = GetItem();
                }

                obj.gameObject.SetActive(true);
                data.Fossils.Sort((a,b)=> b.Id.CompareTo(a.Id));
                obj.Refresh(data.Fossils, curTab);
            }
            ReSize();
            isNeedFresh = true;
        }

        private void LateUpdate()
        {
            if(isNeedFresh)
            {
                isNeedFresh = false;
                ReSize();
            }
        }

        private void ReSize()
        {
            for (int i = 0;i< e_uscroll.content.childCount;i++)
            {
                Transform tran = e_uscroll.content.GetChild(i);
                LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)tran);
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_uscroll.content);
        }

        private void CreateDatas(TabType tab)
        {
            panelDatas.Clear();
             var datas = dataHub.FossilEntities;
            foreach (var item in datas)
            {
                var entity = item.Value;
                if (tab == TabType.UpStar)
                {
                    bool canCombine = entity.IsCanCombine();
                    bool canUpStar = entity.IsCanUpStar();
                    if (!canCombine && !canUpStar) continue;
                }

                if (tab == TabType.UpLevel)
                {
                    bool canUpLevel = entity.IsCanUpGrade();
                    if (!canUpLevel) continue;
                }

                int qlt = entity.FossilCfg.Qlt;
                var oldDatas = panelDatas.Find(f => f.Quality == qlt);
                if (oldDatas == null)
                {
                    GridFossilEntity tmp = new GridFossilEntity();
                    tmp.Quality = qlt;
                    tmp.Fossils = new List<FossilEntity>() { entity };
                    panelDatas.Add(tmp);
                }
                else
                {
                    oldDatas.Fossils.Add(entity);
                }
            }

            panelDatas.Sort((a, b)=> b.Quality.CompareTo(a.Quality));
        }

        private FossilItemGridNodeObj GetItem()
        {
            FossilItemGridNodeObj obj = Instantiate(GridItemObj);
            obj.transform.SetParent(e_uscroll.content.transform);
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localScale = Vector3.one;
            obj.SetBaseUI(baseUI);
            obj.Init();
            return obj;
        }

        private void RefreshAllTabRedPoint()
        {
            bool canCultivate = false;
            foreach (var item in dataHub.FossilEntities)
            {
                var fossil = item.Value;
                long ownShadow = DataCenter.BagData.GetItemNum(fossil.FossilCfg.ItemId);
                if (fossil.IsUnLock)
                {
                    if (!fossil.IsMaxLevel)
                    {
                        int level = fossil.Level;
                        int levelUpNeedCost = fossil.GetUpLevelCost(level);
                        long ownItem = DataCenter.BagData.GetItemNum(ItemConst.FossilLevelUpID);
                        if (ownItem >= levelUpNeedCost)
                        {
                            canCultivate = true;
                            break;
                        }
                    }

                    if (!fossil.IsMaxStar)
                    {
                        int star = fossil.Star;
                        int levelStarNeedCost = fossil.GetUpStarCostShadow(star);
                        if (ownShadow >= levelStarNeedCost)
                        {
                            canCultivate = true;
                            break;
                        }
                    }
                }
                else
                {
                    int combineNeedShadow = fossil.GetCombineCostShadow();
                    if (ownShadow >= combineNeedShadow)
                    {
                        canCultivate = true;
                        break;
                    }
                }
            }

            e_allTabBtnRedPointGo.SetActive(canCultivate);
        }

        private void RefreshUpLevelRedPoint()
        {
            bool canCultivate = false;
            foreach (var item in dataHub.FossilEntities)
            {
                var fossil = item.Value;
                long ownShadow = DataCenter.BagData.GetItemNum(fossil.FossilCfg.ItemId);
                if (fossil.IsUnLock)
                {
                    if (!fossil.IsMaxLevel)
                    {
                        int level = fossil.Level;
                        int levelUpNeedCost = fossil.GetUpLevelCost(level);
                        long ownItem = DataCenter.BagData.GetItemNum(ItemConst.FossilLevelUpID);
                        if (ownItem >= levelUpNeedCost)
                        {
                            canCultivate = true;
                            break;
                        }
                    }
                }
            }

            e_upGradeTabBtnRedPointGo.SetActive(canCultivate);
        }

        private void RefreshUpStarRedPoint()
        {
            bool canCultivate = false;
            foreach (var item in dataHub.FossilEntities)
            {
                var fossil = item.Value;
                long ownShadow = DataCenter.BagData.GetItemNum(fossil.FossilCfg.ItemId);
                if (fossil.IsUnLock)
                {
                    if (!fossil.IsMaxStar)
                    {
                        int star = fossil.Star;
                        int levelStarNeedCost = fossil.GetUpStarCostShadow(star);
                        if (ownShadow >= levelStarNeedCost)
                        {
                            canCultivate = true;
                            break;
                        }
                    }
                }
                else
                {
                    int combineNeedShadow = fossil.GetCombineCostShadow();
                    if (ownShadow >= combineNeedShadow)
                    {
                        canCultivate = true;
                        break;
                    }
                }
            }

            e_upStarTabBtnRedPointGo.SetActive(canCultivate);
        }


        protected override void OnAllTabBtn()
        {
            ChangeTab(TabType.All);
        }

        protected override void OnUpStarTabBtn()
        {
            ChangeTab(TabType.UpStar);
        }

        protected override void OnUpGradeTabBtn()
        {
            ChangeTab(TabType.UpLevel);
        }


        protected override void OnHelpBtn()
        {
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFossilUnlock, HandleRspFossilUnlock);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFossilUpLv, HandleRspFossilUpLv);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFossilUpStar, HandleRspFossilUpStar);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFossilUnlock, HandleRspFossilUnlock);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFossilUpLv, HandleRspFossilUpLv);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFossilUpStar, HandleRspFossilUpStar);
        }

        private void HandleRspFossilUnlock(IMessage message)
        {
            var data = message as RspFossilUnlock;
            if (data.Status != 0) return;
            OnChangeTab(curTab, false);
            RefreshUpStarRedPoint();
            RefreshAllTabRedPoint();
            RefreshUpLevelRedPoint();
        }

        private void HandleRspFossilUpLv(IMessage message)
        {
            var data = message as RspFossilUpLv;
            if (data.Status != 0) return;
            OnChangeTab(curTab, false);
            RefreshUpStarRedPoint();
            RefreshAllTabRedPoint();
            RefreshUpLevelRedPoint();
        }

        private void HandleRspFossilUpStar(IMessage message)
        {
            var data = message as RspFossilUpStar;
            if (data.Status != 0) return;
            OnChangeTab(curTab, false);
            RefreshUpStarRedPoint();
            RefreshAllTabRedPoint();
            RefreshUpLevelRedPoint();
        }

    }
}
