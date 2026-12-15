using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
using Slot.Config;
using System;
using Qd.Proto;
using Slot.Data;
using Google.Protobuf;
using BGame.Battle;
namespace Slot.Game
{
    public class SoulGearGuideUI : SoulGearGuideUIBase
    {
        public override bool FullScreen => false;
        public GameObject[] selectObj;
        private List<SoulGearGuideData> guideScrollDatas = new List<SoulGearGuideData>();
        private List<SoulGearGuideData> suitsScrollDatas = new List<SoulGearGuideData>();
        private int tabIndex = 0;
        public override void Init()
        {
            base.Init();
            e_titleTxt.text = ConfigCenter.GetGlobalString("ConfDinoSoul_Tips5");
            e_tab1Txt.text = ConfigCenter.GetGlobalString("ConfDinoSoul_Tips23");
            e_tab2Txt.text = ConfigCenter.GetGlobalString("ConfDinoSoul_Tips24");
            MapList<int, List<DinoSoulCfg>> guideDatas = new MapList<int, List<DinoSoulCfg>>();
            MapList<int, List<DinoSoulCfg>> suitsDatas = new MapList<int, List<DinoSoulCfg>>();
            IReadOnlyList<DinoSoulCfg> dinoSoulCfg = ConfigCenter.DinoSoulCfgColl.DataItems;
            int maxQlt = 0;
            int maxSuit = 0;
            for (int i = 0; i < dinoSoulCfg.Count; i++)
            {
                DinoSoulCfg soulCfg = dinoSoulCfg[i];
                if (soulCfg.Suit == 0)
                {
                    if (!guideDatas.TryGetValue(soulCfg.Qlt, out List<DinoSoulCfg> soulDatas))
                    {
                        soulDatas = new List<DinoSoulCfg>();
                        guideDatas.Add(soulCfg.Qlt, soulDatas);
                    }
                    soulDatas.Add(soulCfg);
                    if (soulCfg.Qlt > maxQlt)
                        maxQlt = soulCfg.Qlt;
                }
                else
                {
                    if (!suitsDatas.TryGetValue(soulCfg.Suit, out List<DinoSoulCfg> soulSuitDatas))
                    {
                        soulSuitDatas = new List<DinoSoulCfg>();
                        suitsDatas.Add(soulCfg.Suit, soulSuitDatas);
                    }
                    soulSuitDatas.Add(soulCfg);
                    if (soulCfg.Suit > maxSuit)
                        maxSuit = soulCfg.Suit;
                }
            }

            for (int i = maxQlt; i >= 0; i--)
            {
                string langueId = "ConfDinoSoul_Tips22";
                if (guideDatas.TryGetValue(i, out List<DinoSoulCfg> soulDatas) && soulDatas.Count > 0)
                {
                    switch (i)
                    {
                        case 2:
                            langueId = "ConfDinoSoul_Tips22";
                            break;
                        case 3:
                            langueId = "ConfDinoSoul_Tips21";
                            break;
                        case 4:
                            langueId = "ConfDinoSoul_Tips20";
                            break;
                        case 5:
                            langueId = "ConfDinoSoul_Tips19";
                            break;
                        case 6:
                            langueId = "ConfDinoSoul_Tips18";
                            break;
                    }
                    langueId = ConfigCenter.GetGlobalString(langueId);
                    SoulGearGuideData gearGuideData = new SoulGearGuideData(langueId, null, soulDatas[0].Qlt);
                    guideScrollDatas.Add(gearGuideData);
                    int count = Math.Max(1, soulDatas.Count / 5);
                    for (int q = 0; q <= count; q++)
                    {
                        int len = (q + 1) * 5;
                        if (len > soulDatas.Count)
                            len = soulDatas.Count;
                        len = len - q * 5;
                        if (len == 0)
                            break;
                        List<DinoSoulCfg> datas = soulDatas.GetRange(q * 5, len);
                        guideScrollDatas.Add(new SoulGearGuideData(null, datas, soulDatas[0].Qlt));
                    }
                }
            }

            for (int i = 0; i <= maxSuit; i++)
            {
                if (suitsDatas.TryGetValue(i, out List<DinoSoulCfg> soulDatas))
                {
                    soulDatas.Sort((a, b) =>
                    {
                        if (a.Qlt == b.Qlt)
                            return a.Id - b.Id;
                        return b.Qlt - a.Qlt;
                    });
                    
                }
            }
            e_soulScroll.SetOnInstantiateCellAction(OnInitAction);
            e_soulScroll.SetRefreshAction(OnRefreshAction);
            //InitScrollSize(e_soulScroll);
        }

        private void InitScrollSize(REScrollRectBase scrollRectBase)
        {
            var scrollRect = scrollRectBase.GetComponent<ScrollRect>();
            var rectScroll = scrollRectBase.GetComponent<RectTransform>();
            var rectViewPort = scrollRect.viewport;
            rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
            rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y));
        }

        public override void Refresh()
        {
            if (tabIndex == 0)
                OnTab1Btn();
            else
                OnTab2Btn();
            CheckRed();
        }

        private void CheckRed()
        {
            e_tab1RedGo.SetActive(false);
            e_tab2RedGo.SetActive(false);
            foreach (SoulGearGuideData data in guideScrollDatas)
            {
                if(data.dinoSoulCfgs == null)
                    continue;
                foreach (DinoSoulCfg cfg in data.dinoSoulCfgs)
                {
                    if (DataCenter.SoulGearData.IsHaveBook(cfg.Id))
                    {
                        e_tab1RedGo.SetActive(true);
                        break;
                    }
                }
            }

            foreach (SoulGearGuideData data in suitsScrollDatas)
            {
                if (data.dinoSoulCfgs == null)
                    continue;
                foreach (DinoSoulCfg cfg in data.dinoSoulCfgs)
                {
                    if (DataCenter.SoulGearData.IsHaveBook(cfg.Id))
                    {
                        e_tab2RedGo.SetActive(true);
                        break;
                    }
                }
            }
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawBookDinoSoul, HandleDrawBookDinoSoul);   //首次领取奖励
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawBookDinoSoul, HandleDrawBookDinoSoul);   //首次领取奖励
        }

        private void HandleDrawBookDinoSoul(IMessage message)
        {
            var data = message as RspDrawBookDinoSoul;
            if (data.Status != 0)
            {
                return;
            }
            GameUtils.ShowServerRewards(data.RewardRes);
            Refresh();
        }

        private void OnInitAction(BaseCell cell)
        {
            SoulGearGuideCell guideCell = cell as SoulGearGuideCell;
            guideCell.SetParentUI(this);
            guideCell.Init();
        }

        private void OnRefreshAction(int index, BaseCell cell)
        {
            SoulGearGuideCell guideCell = cell as SoulGearGuideCell;
            List<SoulGearGuideData> guideData;
            if (tabIndex == 0)
                guideData = guideScrollDatas;
            else
                guideData = suitsScrollDatas;
            SoulGearGuideData soulGearGuide = guideData[index];
            soulGearGuide.tabIndex = tabIndex;
            guideCell.SetData(soulGearGuide);
            guideCell.SetCellData(guideData);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        protected override void OnTab1Btn()
        {
            selectObj[0].CheckSetActive(true);
            selectObj[1].CheckSetActive(false);
            tabIndex = 0;
            e_soulScroll.RefillCells(guideScrollDatas.Count);
        }

        protected override void OnTab2Btn()
        {
            selectObj[0].CheckSetActive(false);
            selectObj[1].CheckSetActive(true);
            tabIndex = 1;
            e_soulScroll.RefillCells(suitsScrollDatas.Count);
        }
    }
}
