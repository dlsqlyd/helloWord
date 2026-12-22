#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using Qd.Proto;
using Google.Protobuf;

namespace Slot.Game
{
    public class GuildBossRankUI : GuildBossRankUIBase
    {
        public enum TabType
        {
            Reward = 1,
            GuildRank,
            Rank
        }

        public override bool FullScreen => false;
        private GuildDataHub dataHub => DataCenter.GuildData;

        private TabType curSubType;
        public GuildBossRankObj selfToggle1Obj;
        public GuildBossRankObj selfToggle2Obj;
        public GuildBossRankObj selfToggle3Obj;

        public override void Init()
        {
            base.Init();
            selfToggle1Obj.SetBaseUI(this);
            selfToggle2Obj.SetBaseUI(this);
            selfToggle3Obj.SetBaseUI(this);
            selfToggle1Obj.Init();
            selfToggle2Obj.Init();
            selfToggle3Obj.Init();
        }
        public override void LanguageChange()
        {
            base.LanguageChange();
            e_btn1Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips13);
            e_selectedBtn1Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips13);
            e_btn2Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild67);
            e_selectedBtn2Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild67);
            e_btn3Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild74);
            e_selectedBtn3Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild74);
            e_toggle1TitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild81);
            e_toggle2TitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild77);
            e_toggle3TitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild74);
            e_toggle1MyRankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild79);
            e_toggle2MyRankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild79);
            e_toggle3MyRankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips12);
            e_toggle1TipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild80);
            e_toogle2TipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild80);
            e_toggle3TipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild76);
        }

        public override void Refresh()
        {
            curSubType = TabType.Reward;
            var cfgGuildBossRankCount = ConfigCenter.GuildBossRankCfgColl.Count;
            e_scroll.RefillCells(cfgGuildBossRankCount);
            e_scroll1.RefillCells(dataHub.GuildBossGuildRankList.Count);
            e_scroll2.RefillCells(dataHub.GuildBossRoleRankList.Count);
            if (e_toggle1Rtf.gameObject.activeSelf)
            {
                e_toggle2Rtf.gameObject.SetActive(false);
                e_toggle3Rtf.gameObject.SetActive(false);
            }

            selfToggle1Obj.RefreshSelf(TabType.Reward, dataHub.GuildBossSelfGuildRankInfo);
            selfToggle2Obj.RefreshSelf(TabType.GuildRank, dataHub.GuildBossSelfGuildRankInfo);
            selfToggle3Obj.RefreshSelf(TabType.Rank, dataHub.GuildBossSelfRoleRankInfo);
            // ChangeTab(TabType.Rank);
        }

        // private void ChangeTab(TabType subType)
        // {
        //     if (curSubType == subType) return;
        //     curSubType = subType;
        //     OnChange();
        // }
        //
        // private void OnChange()
        // {
        //     e_rankObj.gameObject.SetActive(curSubType == TabType.Rank);
        //     e_rewardObj.gameObject.SetActive(curSubType == TabType.Reward);
        //     e_rankLightBgGo.SetActive(curSubType == TabType.Rank);
        //     e_rewardLightBgGo.SetActive(curSubType == TabType.Reward);
        //     if (curSubType == TabType.Rank)
        //     {
        //         e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter2);
        //         var rankObj = e_rankObj as GuildBossRankUIRankObj;
        //         rankObj.RefreshContent();
        //     }
        //     else
        //     {
        //         e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS70);
        //         e_rewardObj.RefreshContent();
        //     }
        // }

        // protected override void OnRankBtn()
        // {
        //     ChangeTab(TabType.Rank);
        // }
        //
        // protected override void OnRewardBtn()
        // {
        //     ChangeTab(TabType.Reward);
        // }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        public override void InitEventListener()
        {
            // e_rewardObj.InitEventListener();
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildSync, HandleRspGuildSync);
        }

        public override void RemoveEventListener()
        {
            // e_rewardObj.RemoveEventListener();
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildSync, HandleRspGuildSync);
        }

        private void HandleRspGuildSync(IMessage message)
        {
            var data = message as RspGuildSync;
            if (data.Status != 0) return;

            // OnChange();
        }

        protected override void OnScrollInit(BaseCell baseCell)
        {
            GuildBossRankUIToggle1Cell cell = baseCell as GuildBossRankUIToggle1Cell;
            cell.Init();
            cell.SetParentUI(this);
        }

        protected override void OnScrollRefresh(int idx, BaseCell baseCell)
        {
            GuildBossRankUIToggle1Cell cell = baseCell as GuildBossRankUIToggle1Cell;
            cell.Refresh(idx);
        }

        protected override void OnScroll1Init(BaseCell baseCell)
        {
            GuildBossRankUIToggle2Cell cell = baseCell as GuildBossRankUIToggle2Cell;
            cell.Init();
            cell.SetParentUI(this);
        }

        protected override void OnScroll1Refresh(int idx, BaseCell baseCell)
        {
            GuildBossRankUIToggle2Cell cell = baseCell as GuildBossRankUIToggle2Cell;
            cell.Refresh(idx);
        }

        protected override void OnScroll2Init(BaseCell baseCell)
        {
            GuildBossRankUIToggle3Cell cell = baseCell as GuildBossRankUIToggle3Cell;
            cell.Init();
            cell.SetParentUI(this);
        }

        protected override void OnScroll2Refresh(int idx, BaseCell baseCell)
        {
            GuildBossRankUIToggle3Cell cell = baseCell as GuildBossRankUIToggle3Cell;
            cell.Refresh(idx);
        }
    }
}
#endif  // [disabled]
