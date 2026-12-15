using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
using Slot.Data;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
	public class ToparenaMainUIHonorObj : ToparenaMainUIHonorObjBase
	{
        public List<ToparenaHonorFlagObj> PlayerObjs;

        private ToparenaDataHub dataHub => DataCenter.ToparenaData;
        private int lastSeasonId;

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
            lastSeasonId = dataHub.Season;
            RefreshTexts();
            RefreshPlayers();
        }

        private void RefreshTexts()
        {
        }


        private void RefreshPlayers()
        {
            var datas = dataHub.HonorRankList;
            for (int i = 0; i < PlayerObjs.Count; i++)
            {
                var obj = PlayerObjs[i];
                var data = datas[i];
                obj.Refresh(data);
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

            if (lastSeasonId != dataHub.Season)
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
        }
}
}
