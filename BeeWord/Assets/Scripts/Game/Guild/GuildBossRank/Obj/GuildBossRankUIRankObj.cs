#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using Qd.Proto;
using System.Collections.Generic;
using Google.Protobuf;

namespace Slot.Game
{
    public class GuildBossRankUIRankObj// : GuildBossRankUIRankObjBase
    {
        // public enum TabType
        // {
        //     Guild, Self, None
        // }
        //
        // public RankCell SelfRankCell;
        // public CommonGuildRankObj GuildRankCell;
        //
        // private GuildDataHub dataHub => DataCenter.GuildData;
        //
        // private TabType curTab;
        //
        // public override void Init()
        // {
        //     base.Init();
        //     SelfRankCell.Init();
        //     SelfRankCell.SetParentUI(baseUI);
        //     GuildRankCell.Init();
        //     GuildRankCell.SetBaseUI(baseUI);
        // }
        //
        //
        // public override void RefreshContent()
        // {
        //     RefreshTexts();
        //     curTab = TabType.None;
        //     ChangeTab(TabType.Guild);
        // }
        //
        // private void RefreshTexts()
        // {
        //     e_rankTipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText10);
        //     e_selfRankTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMyRank1);
        //     e_guildTabTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildBossText5);
        //     e_selfTabTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildBossText6);
        // }
        //
        // private void ChangeTab(TabType tab)
        // {
        //     if (curTab == tab) return;
        //     OnChangeTab(tab);
        // }
        //
        // private void OnChangeTab(TabType tab)
        // {
        //     curTab = tab;
        //     e_guildTabLightGo.SetActive(tab == TabType.Guild);
        //     e_selfTabLightGo.SetActive(tab == TabType.Self);
        //     e_guildRankGo.SetActive(tab == TabType.Guild);
        //     e_roleRankGo.SetActive(tab == TabType.Self);
        //     GuildRankCell.gameObject.SetActive(tab == TabType.Guild);
        //     SelfRankCell.gameObject.SetActive(tab == TabType.Self);
        //     e_noDataRankTxt.text = null;
        //     if (tab == TabType.Guild)
        //     {
        //         var selfGuild = dataHub.SelfGuild;
        //         var selfData = dataHub.GuildBossSelfGuildRankInfo;
        //         string valueStr = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildBossText3);
        //         GuildRankCell.Refresh(selfData.Index, selfGuild.Name, selfGuild.Lv, selfData.Score, valueStr);
        //         int rankCount = dataHub.GuildBossGuildRankList.Count;
        //         e_guildRankScroll.gameObject.SetActive(rankCount > 0);
        //         if (rankCount == 0) e_noDataRankTxt.text = "";
        //         else
        //         {
        //             e_guildRankScroll.RefillCells(rankCount);
        //         }
        //     }
        //     else
        //     {
        //         int rankCount = dataHub.GuildBossRoleRankList.Count;
        //         SelfRankCell.RefreshBossRoleRank(dataHub.GuildBossSelfRoleRankInfo);
        //         e_roleScroll.gameObject.SetActive(rankCount > 0);
        //         if (rankCount == 0) e_noDataRankTxt.text ="";
        //         else
        //         {
        //             e_roleScroll.RefillCells(rankCount);
        //         }
        //     }
        // }
        //
        // protected override void OnRoleScrollInit(BaseCell baseCell)
        // {
        //     var cell = baseCell as RankCell;
        //     cell.Init();
        //     cell.SetParentUI(baseUI);
        // }
        //
        // protected override void OnRoleScrollRefresh(int idx, BaseCell baseCell)
        // {
        //     var cell = baseCell as RankCell;
        //     var info = dataHub.GuildBossRoleRankList[idx];
        //     cell.RefreshGuildBossRoleRank(info);
        // }
        //
        //
        // protected override void OnGuildRankScrollInit(BaseCell baseCell)
        // {
        //     var cell = baseCell as GuildBossRankUICell;
        //     cell.Init();
        //     cell.SetParentUI(baseUI);
        // }
        //
        // protected override void OnGuildRankScrollRefresh(int idx, BaseCell baseCell)
        // {
        //     var cell = baseCell as GuildBossRankUICell;
        //     var info = dataHub.GuildBossGuildRankList[idx];
        //     cell.Refresh(info);
        // }
        //
        // protected override void OnGuildTabBtn()
        // {
        //     ChangeTab(TabType.Guild);
        // }
        //
        // protected override void OnSelfTabBtn()
        // {
        //     ChangeTab(TabType.Self);
        // }
        //
        // public override void InitEventListener()
        // {
        //     GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildBossRank, HandleRspGuildBossRank);
        // }
        //
        // public override void RemoveEventListener()
        // {
        //     GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildBossRank, HandleRspGuildBossRank);
        // }
        //
        // private void HandleRspGuildBossRank(IMessage message)
        // {
        //     var data = message as RspGuildBossRank;
        //     if (data.Status != 0) return;
        //
        //     OnChangeTab(curTab);
        // }

    }
}

#endif  // [disabled]
