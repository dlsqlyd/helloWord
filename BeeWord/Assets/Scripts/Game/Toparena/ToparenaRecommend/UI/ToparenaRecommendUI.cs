using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto;
using System.Collections.Generic;

namespace Slot.Game
{
    public class ToparenaRecommendUI : ToparenaRecommendUIBase
    {
        public override bool FullScreen => false;

        public CommonResObj DiamondResObj;
        private ToparenaDataHub dataHub => DataCenter.ToparenaData;

        private List<RecommendRankPer> recommendsList;

        public override void Init()
        {
            base.Init();
            DiamondResObj.SetBaseUI(this);
            DiamondResObj.Init();
            recommendsList = new List<RecommendRankPer>();
        }

        public override void Refresh()
        {
            e_scroll.gameObject.SetActive(false);
            RefreshTexts();
            DiamondResObj.Refresh();
            ToparenaController.Instance.SendRecommendListTopArena();
            RefreshSelfInfo();
            RefreshBtn();
        }

        private void RefreshTexts()
        {
            // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaText29);
            // e_myPowerTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaText38);
            // e_myScoreTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaText39);
            // e_refreshBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaText18);
        }

        private void RefreshSelfInfo()
        {
            long score = dataHub.TrialRankSelf.Score;
            e_powerTxt.text = GameUtils.Num2Str(DataCenter.RoleData.Power);
            e_scoreTxt.text = GameUtils.Num2Str(score);
            if (score == 0)
            {
                // 如果积分为0，需要同步一下数据
                ToparenaController.Instance.SendSyncTopArena(false);
            }
        }

        private void RefreshBtn()
        {
            long ownNum = DataCenter.BagData.GetItemNum(ItemConst.DiamondId);
            long cost = dataHub.RefreshCostNum;
            if (ownNum >= cost)
            {
                e_refreshCostTxt.text = $"<color={GameConst.Green3Golor}>{GameUtils.Num2Str(cost)}</color>";
            }
            else
            {
                e_refreshCostTxt.text = $"<color={GameConst.Red1Color}>{GameUtils.Num2Str(cost)}</color>";
            }
        }

        private void RefreshScroll()
        {
            e_scroll.gameObject.SetActive(true);
            recommendsList.Clear();
            foreach (var item in dataHub.RecommendRank.List)
            {
                recommendsList.Add(item.Value);
            }
            recommendsList.Sort((a, b) =>
            {
                if (a.RoleDigest.Power != b.RoleDigest.Power)
                {
                    return a.RoleDigest.Power.CompareTo(b.RoleDigest.Power);
                }

                if (a.RoleDigest.LeaderLv != b.RoleDigest.LeaderLv)
                {
                    return a.RoleDigest.LeaderLv.CompareTo(b.RoleDigest.LeaderLv);
                }
                return a.RoleDigest.RoleId.CompareTo(b.RoleDigest.RoleId);
            });
            e_scroll.RefillCells(recommendsList.Count);
        }

        protected override void OnScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as ToparenaRecommendUIRecommendCell;
            cell.SetParentUI(this);
            cell.Init();
        }

        protected override void OnScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as ToparenaRecommendUIRecommendCell;
            var data = recommendsList[idx];
            cell.Refresh(data);
        }


        protected override void OnRefreshBtn()
        {
            long ownNum = DataCenter.BagData.GetItemNum(ItemConst.DiamondId);
            long cost = dataHub.RefreshCostNum;
            if (ownNum < cost)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon3));
                return;
            }

            ToparenaController.Instance.SendRefreshRecommendListTopArena();
        }

        protected override void OnBgBtn()
        {
            CloseUI();
        }

        public override void InitEventListener()
        {
            DiamondResObj.InitEventListener();
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRecommendListTopArena, HandleRspRecommendListTopArena);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRefreshRecommendListTopArena, HandleRspRefreshRecommendListTopArena);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncTopArena, HandleRspSyncTopArena);
        }

        public override void RemoveEventListener()
        {
            DiamondResObj.RemoveEventListener();
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRecommendListTopArena, HandleRspRecommendListTopArena);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRefreshRecommendListTopArena, HandleRspRefreshRecommendListTopArena);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncTopArena, HandleRspSyncTopArena);
        }

        private void HandleRspRecommendListTopArena(IMessage message)
        {
            var data = message as RspRecommendListTopArena;
            if (data.Status != 0) return;
            RefreshScroll();
        }

        private void HandleRspRefreshRecommendListTopArena(IMessage message)
        {
            var data = message as RspRefreshRecommendListTopArena;
            if (data.Status != 0) return;
            RefreshScroll();
            RefreshBtn();
        }

        private void HandleRspSyncTopArena(IMessage message)
        {
            var data = message as RspSyncTopArena;
            if (data.Status != 0) return;

            e_scoreTxt.text = GameUtils.Num2Str(dataHub.TrialRankSelf.Score);
        }
    }
}
