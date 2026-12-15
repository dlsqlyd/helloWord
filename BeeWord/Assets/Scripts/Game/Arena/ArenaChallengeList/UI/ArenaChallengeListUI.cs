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
	public class ArenaChallengeListUI : ArenaChallengeListUIBase
	{
        public override bool FullScreen => false;
        public CommonResObj commonRes1Obj;
        public CommonConsume2Obj CommonConsumeObj;
        //public CommonRes1Obj commonRes2Obj;

        private ArenaDataHub dataHub;

        public override void Init()
        {
            base.Init();
            dataHub = DataCenter.ArenaData;

            commonRes1Obj.SetBaseUI(this);
            commonRes1Obj.Init();
            CommonConsumeObj.SetBaseUI(this);
            CommonConsumeObj.Init();
        }

        public override void Refresh()
        {
            base.Refresh();

            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaChallengeList);
            e_firstTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaTips15);
            e_secondTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaTips16);
            if (dataHub.RankSelfInfo != null)
            {
                e_heroRankScoreTxt.text = dataHub.RankSelfInfo.Score.ToString();
            }
            else
                e_heroRankScoreTxt.text = "---";

            e_heroPowerTxt.text = GameUtils.Num2Str(DataCenter.RoleData.Power);

            ArenaController.Instance.SendRecommendListSingleArena();
        }

        private void RefreshContent()
        {
            commonRes1Obj.Refresh();

            e_refreshBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon15);

            //有免费刷新次数
            if (dataHub.FreeRefreshTimes < dataHub.MaxFreeTimes)
            {
                e_refreshCostGo.SetActive(false);
            }
            else
            {
                e_refreshCostGo.SetActive(true);
                int cost = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.solo_arena_refresh_diamonds).Value;
                CommonConsumeObj.Refresh(ItemConst.DiamondId, cost, true, false);
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(e_refreshBtn.GetComponent<RectTransform>());

            e_scroll.RefillCells(dataHub.RecommerRankList.Count);
        }

        protected override void OnScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as ArenaChallengeListUICell;
            cell.SetParentUI(this);
            cell.Init();
        }

        protected override void OnScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as ArenaChallengeListUICell;
            cell.Refresh();
            cell.Refresh(dataHub.RecommerRankList[idx]);
        }

        protected override void OnRefreshBtn()
        {
            //有免费刷新次数
            if (dataHub.FreeRefreshTimes < dataHub.MaxFreeTimes)
                ArenaController.Instance.SendRefreshRecommendListSingleArena();
            else
            {
                int num = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.solo_arena_refresh_diamonds).Value;
                if (DataCenter.BagData.GetItemNum(ItemConst.DiamondId) < num)
                {
                    GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon4));
                    return;
                }


                var tipsData = new CommonRewardTipsUI.CommonRewardTipUIData();
                tipsData.Content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaChallengeList1, num);
                tipsData.TipsType = CommonTipsType.ArenaChallenge;
                //tipsData.RewardItemId = ItemConst.DiamondId;
                //tipsData.RewardNum = num;
                tipsData.OkCallBack = () =>
                {
                    ArenaController.Instance.SendRefreshRecommendListSingleArena();
                };
                CommonPopUIController.Instance.OpenSecondTips(tipsData);
            }
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }


        public override void InitEventListener()
        {
            base.InitEventListener();
            commonRes1Obj.InitEventListener();
            CommonConsumeObj.InitEventListener();
            DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemChange);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRecommendListSingleArena, HandleRecommendListSingleArena);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRefreshRecommendListSingleArena, HandleRefreshRecommendListSingleArena);


        }

        public override void RemoveEventListener()
        {
            base.RemoveEventListener();
            commonRes1Obj.RemoveEventListener();
            CommonConsumeObj.RemoveEventListener();
            DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleItemChange);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRecommendListSingleArena, HandleRecommendListSingleArena);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRefreshRecommendListSingleArena, HandleRefreshRecommendListSingleArena);
        }

        private void HandleItemChange(int id)
        {
            RefreshContent();
        }


        //获取推荐列表
        private void HandleRecommendListSingleArena(IMessage message)
        {
            var data = message as RspRecommendListSingleArena;
            if (data.Status != 0) return;
            RefreshContent();
        }

        //刷新匹配推荐对手列表
        private void HandleRefreshRecommendListSingleArena(IMessage message)
        {
            var data = message as RspRefreshRecommendListSingleArena;
            if (data.Status != 0) return;
            RefreshContent();
        }
    }
}
