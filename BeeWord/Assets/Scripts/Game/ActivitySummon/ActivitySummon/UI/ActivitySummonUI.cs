using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Data;
using Slot.Config;

namespace Slot.Game
{
    public class ActivitySummonUI : ActivitySummonUIBase
    {
        public enum SubType
        {
            Task,
            Gift
        }

        private readonly string[] togTextColors = new string[] { "#ffe9b2", "#cebc88" }; // 选中/未选中

        private List<PackageCfg> curDayPackages;
        private ActivitySummonStandardDataHub dataHub => DataCenter.ActivitySummonStandardData;

        private SubType curSubType;
        private ActSummonSubType mainSubType;
        private List<ActivityGlyphsSummonCfg> glyphsTaskCfgs;
        private List<ActivityPartnerSummonCfg> petTaskCfgs;
        private List<ActivityFossilSummonCfg> fossilTaskCfgs;

        public override void Init()
        {
            base.Init();
            AdaptUI();
        }

        private void AdaptUI()
        {
            //float bgPaperSizeY = BgPaper.sizeDelta.y;
            //float y = GameUtils.GetAdaptHeight(bgPaperSizeY);
            //BgPaper.sizeDelta = new Vector2(BgPaper.sizeDelta.x, y);

            //var scrollRect = e_taskScroll.GetComponent<ScrollRect>();
            //var rectScroll = e_taskScroll.GetComponent<RectTransform>();
            //var rectViewPort = scrollRect.viewport;
            //rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
            //rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y));

            //scrollRect = e_giftScroll.GetComponent<ScrollRect>();
            //rectScroll = e_giftScroll.GetComponent<RectTransform>();
            //rectViewPort = scrollRect.viewport;
            //rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
            //rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y));

            //var pos = e_petBgTopGo.transform.localPosition;
            //e_petBgTopGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
        }

        public override void Refresh()
        {
            dataHub.SetSeen();
            mainSubType = dataHub.CurSubType;
            fossilTaskCfgs = dataHub.FossilTaskCfgs;
            glyphsTaskCfgs = dataHub.GlyphsTaskCfgs;
            petTaskCfgs = dataHub.PetTaskCfgs;

            RefreshTexts();
            RefreshContent();
        }

        private void RefreshContent()
        {
            e_petBgsGo.SetActive(mainSubType == ActSummonSubType.Pet);
            e_glyphsBgsGo.SetActive(mainSubType == ActSummonSubType.Glyphs);
            e_fossilBgsGo.SetActive(mainSubType == ActSummonSubType.Fossil);
            e_fossilContentBgGo.SetActive(mainSubType == ActSummonSubType.Fossil);
            e_normalContentBgGo.SetActive(mainSubType != ActSummonSubType.Fossil);
            OnChangeSubTab(SubType.Task);
            RefreshTime();
        }

        private void RefreshTexts()
        {
            // e_taskTabTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivitySevenDay1);
            // e_giftTabTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivitySevenDay2);

            // if (mainSubType == ActSummonSubType.Glyphs)
            // {
            //     e_descTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips25);
            //     GameUtils.SetLanImage(this, e_titleImg, "activity_summon_title1");
            // }
            // else if (mainSubType == ActSummonSubType.Pet)
            // {
            //     e_descTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips29);
            //     GameUtils.SetLanImage(this, e_titleImg, "activity_summon_title2");
            // }
            // else if (mainSubType == ActSummonSubType.Fossil)
            // {
            //     e_descTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips35);
            //     GameUtils.SetLanImage(this, e_titleImg, "activity_summon_title3");
            // }
        }

        private void RefreshRound()
        {
            int turn = dataHub.CurRound;
            int maxTurn = dataHub.MaxTaskTurn;
            // e_turnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips26, turn, maxTurn);
        }

        private void RefreshTime()
        {
            long cd = dataHub.Cd;
            e_timeTxt.text = GameUtils.FormatTime(cd);
        }


        private void OnChangeSubTab(SubType subType)
        {
            curSubType = subType;
            e_taskScroll.gameObject.SetActive(subType == SubType.Task);
            e_giftScroll.gameObject.SetActive(subType == SubType.Gift);
            e_giftTabLightGo.SetActive(subType == SubType.Gift);
            e_taskTabLightGo.SetActive(subType == SubType.Task);
            e_turnGo.SetActive(subType == SubType.Task);

            ColorUtility.TryParseHtmlString(togTextColors[0], out var color1);
            ColorUtility.TryParseHtmlString(togTextColors[1], out var color2);

            if (subType == SubType.Task)
            {
                RefreshRound();
                int count = 0;
                if (mainSubType == ActSummonSubType.Glyphs)
                {
                    count = glyphsTaskCfgs.Count;
                }
                else if (mainSubType == ActSummonSubType.Pet)
                {
                    count = petTaskCfgs.Count;
                }
                else if (mainSubType == ActSummonSubType.Fossil)
                {
                    count = fossilTaskCfgs.Count;
                }
                e_taskScroll.RefillCells(count);
                e_taskTabTxt.color = color1;
                e_giftTabTxt.color = color2;
            }
            else
            {
                curDayPackages = dataHub.GetPkgCfgs((int)mainSubType);
                e_giftScroll.RefillCells(curDayPackages.Count);
                e_taskTabTxt.color = color2;
                e_giftTabTxt.color = color1;
            }
            CheckGiftRedPoint();
            CheckTaskRedPoint();
        }


        private void CheckTaskRedPoint()
        {
            bool haveTaskReward = dataHub.HaveTaskReward();
            e_taskRedPointGo.SetActive(haveTaskReward);
        }

        private void CheckGiftRedPoint()
        {
            bool haveGiftReward = dataHub.HaveGiftReward();
            e_giftRedPointGo.SetActive(haveGiftReward);
        }


        protected override void OnTaskScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as ActivitySummonUITaskCell;
            cell.SetParentUI(this);
            cell.Init();
        }

        protected override void OnTaskScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as ActivitySummonUITaskCell;

            if (mainSubType == ActSummonSubType.Glyphs)
            {
                cell.Refresh(mainSubType, glyphsTaskCfgs[idx]);
            }
            else if (mainSubType == ActSummonSubType.Pet)
            {
                cell.Refresh(mainSubType, petTaskCfgs[idx]);
            }
            else if (mainSubType == ActSummonSubType.Fossil)
            {
                cell.Refresh(mainSubType, fossilTaskCfgs[idx]);
            }
        }

        protected override void OnGiftScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as ActivitySummonUICell;
            cell.SetParentUI(this);
            cell.Init();
        }

        protected override void OnGiftScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as ActivitySummonUICell;
            var packageCfg = curDayPackages[idx];
            var rechargeCfg = ConfigCenter.RechargeCfgColl.GetDataById(packageCfg.RechargeId);
            int buyTimes = dataHub.GetShopBuyTimes(packageCfg.Id);
            cell.Refresh(rechargeCfg, packageCfg, dataHub.ActType, buyTimes);
        }

        protected override void OnHelpBtn()
        {
            
        }

        protected override void OnBackBtn()
        {
            CloseUI();
        }

        protected override void OnGiftTabBtn()
        {
            OnChangeSubTab(SubType.Gift);
        }

        protected override void OnTaskTabBtn()
        {
            OnChangeSubTab(SubType.Task);
        }


        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTick);
            DataEvent.AllActivityContainer.AddListener<ActivityType>(AllActivityEventType.ActRoundChanged, HandleTaskRoundChanged);
            DataEvent.AllActivityContainer.AddListener(AllActivityEventType.MasterScoreChanged, HandleMasterScoreChanged);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSummonStandardReward, HandleRspSummonStandardReward);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSummonStandardFreePkg, HandleRspSummonStandardFreePkg);
            GameEvent.PayContainer.AddListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSummonStandardSync, HandleRspSummonStandardSync);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTick);
            DataEvent.AllActivityContainer.RemoveListener<ActivityType>(AllActivityEventType.ActRoundChanged, HandleTaskRoundChanged);
            DataEvent.AllActivityContainer.RemoveListener(AllActivityEventType.MasterScoreChanged, HandleMasterScoreChanged);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSummonStandardReward, HandleRspSummonStandardReward);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSummonStandardFreePkg, HandleRspSummonStandardFreePkg);
            GameEvent.PayContainer.RemoveListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSummonStandardSync, HandleRspSummonStandardSync);
        }

        private void HandleTick()
        {
            RefreshTime();
        }


        private void HandleTaskRoundChanged(ActivityType actType)
        {
            if (actType == ActivityType.GlyphsSummon || actType == ActivityType.PetSummon)
            {
                if (curSubType == SubType.Task)
                {
                    e_taskScroll.RefreshAll();
                    RefreshRound();
                }
            }
        }

        private void HandleMasterScoreChanged()
        {
            if (curSubType == SubType.Task)
            {
                e_taskScroll.RefreshAll();
            }
        }

        private void HandleRspSummonStandardReward(IMessage message)
        {
            var data = message as RspSummonStandardReward;
            if (data.Status != 0) return;

            RefreshContent();
        }

        private void HandlePayReward(int id, Rewards reward)
        {
            var packageCfgList = ConfigCenter.PackageCfgColl.GetDataByRechargeId(id);
            if (DataUtils.IsNull(packageCfgList))
            {
                return;
            }

            var packageCfg = packageCfgList[0];
            if (packageCfg.Rule == (int)PackageRuleType.ActSummonStandard)
            {
                e_giftScroll.RefreshAll();
                GameUtils.ShowServerRewards(reward);
                CheckGiftRedPoint();
            }
        }

        private void HandleRspSummonStandardFreePkg(IMessage message)
        {
            var data = message as RspSummonStandardFreePkg;
            if (data.Status != 0) return;

            e_giftScroll.RefreshAll();
            CheckGiftRedPoint();
        }

        private void HandleRspSummonStandardSync(IMessage message)
        {
            var data = message as RspSummonStandardSync;
            if (data.Status != 0) return;

            Refresh();
        }
    }
}
