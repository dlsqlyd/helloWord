using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
using Slot.Data;
using Google.Protobuf;
using Slot.Config;
using Qd.Proto;

namespace Slot.Game
{
	public class ToparenaMainUIChampionObj : ToparenaMainUIChampionObjBase
	{
        public List<ToparenaPlayerObj> PlayerObjs;
        private ToparenaDataHub dataHub => DataCenter.ToparenaData;

        public override void Init()
        {
            base.Init();

            for (int i = 0; i < PlayerObjs.Count; i++)
            {
                var obj = PlayerObjs[i];
                obj.SetBaseUI(baseUI);
                obj.Init();
            }
        }

        public override void RefreshContent()
        {
            RefreshTexts();
            RefreshPlayers();
        }

        private void RefreshTexts()
        {
        }


        private void RefreshPlayers()
        {
            bool inChampionGroup = dataHub.IsInChampion();
            var datas = dataHub.ChampionRankList;
            for (int i = 0; i < PlayerObjs.Count; i++)
            {
                var obj = PlayerObjs[i];
                var data = datas[i];
                obj.Refresh(data, true, inChampionGroup);
            }
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncTopArena, HandleRspSyncTopArena);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncTopArena, HandleRspSyncTopArena);
        }

        private void HandleRspSyncTopArena(IMessage message)
        {
            var data = message as RspSyncTopArena;
            if (data.Status != 0) return;

            if (!gameObject.activeSelf) return;

            var curState = dataHub.CurState;
            if (curState != TopArenaState.Taschampion)
            {
                // string content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTopAreanText1);
                // var tipsData = new CommonTipsPopUI.TipsData()
                // {
                //     Title = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips),
                //     Content = content,
                //     OkCall = () =>
                //     {
                //         ToparenaController.Instance.CloseAllUI();
                //     },
                //     CancelCall = () =>
                //     {
                //         ToparenaController.Instance.CloseAllUI();
                //     }
                // };
                // CommonPopUIController.Instance.OpenTips(tipsData);
                return;
            }

            RefreshPlayers();
        }
    }
}
