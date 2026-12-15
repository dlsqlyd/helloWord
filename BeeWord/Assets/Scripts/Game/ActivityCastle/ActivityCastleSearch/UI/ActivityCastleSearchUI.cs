using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using SP.Base;
using Slot.Data;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
	public class ActivityCastleSearchUI : ActivityCastleSearchUIBase
	{
        public override bool FullScreen => false;

        public ActivityCastleSearchPlayerObj otherPlayer;
        public ActivityCastleSearchPlayerObj selfPlayer;

        private ActivityCastleDataHub dataHub => DataCenter.ActivityCastleData;
        private float prepareTimeCD = 2.0f;
        private int timeId;
        private int wantJoinCastleId;

        private bool isMatched;

        public override void Refresh()
        {
            wantJoinCastleId = (int)uiParams[0];
            isMatched = false;
            RefreshTexts();
            selfPlayer.Init(true);
            otherPlayer.Init(false);
            RefreshSearchNode();
        }

        private void RefreshTexts()
        {
            // e_searchingTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText12);
            // e_searchedTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText13);
        }

        private void RefreshSearchNode()
        {
            e_searchedTxt.gameObject.SetActive(false);
            e_searchingTxt.gameObject.SetActive(true);
            e_searchMarkGo.SetActive(true);
            PlaySearchPrepareAnim();
        }

        private void PlaySearchPrepareAnim()
        {
            float durationTime = Random.Range(1.0f, 3.0f);
            timeId = RETime.Instance.CreateSchedule(() =>
            {
                ActivityController.Instance.SendMatchPvpCastle(dataHub.ActId, wantJoinCastleId);
            }, durationTime);
        }

        // 搜索结束
        private void SearchComplete(Qd.Proto.RoleDigest roleDigest, CampDigestDetail campDigest, long score)
        {
            isMatched = true;
            RETime.Instance.UnSchedule(timeId);
            e_searchedTxt.gameObject.SetActive(true);
            e_searchingTxt.gameObject.SetActive(false);
            e_searchMarkGo.SetActive(false);
            otherPlayer.RefreshContent(roleDigest, campDigest, score);
            WaitStartBattle(roleDigest, campDigest);
        }

        // 等待3秒进入战斗场景
        private void WaitStartBattle(Qd.Proto.RoleDigest roleDigest, CampDigestDetail campDigest)
        {
            timeId = RETime.Instance.CreateSchedule(() =>
            {
                ActivityController.Instance.StartCastlePVPBattle(roleDigest, campDigest, wantJoinCastleId);
            }, prepareTimeCD);
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMatchPvpCastle, HandleRspMatchPvpCastle);
            DataEvent.AllActivityContainer.AddListener<int>(AllActivityEventType.ActivityEnd, HandleActivityEnd);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMatchPvpCastle, HandleRspMatchPvpCastle);
            DataEvent.AllActivityContainer.RemoveListener<int>(AllActivityEventType.ActivityEnd, HandleActivityEnd);
        }

        private void HandleRspMatchPvpCastle(IMessage message)
        {
            var data = message as RspMatchPvpCastle;
            if (data.Status == 0)
            {
                SearchComplete(data.RoleDigest, data.CampDigest, data.Score);
            }
            else
            {
                RETime.Instance.UnSchedule(timeId);
                CloseUI();
            }
        }

        private void HandleActivityEnd(int actId)
        {
            if (actId == DataCenter.ActivityCastleData.ActId && !isMatched)
            {
                RETime.Instance.UnSchedule(timeId);
                CloseUI();
            }
        }
    }
}
