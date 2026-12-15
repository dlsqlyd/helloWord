using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using Qd.Proto;
using Google.Protobuf;
using System.Collections.Generic;

namespace Slot.Game
{
	public class ToparenaMainUIGroupObj : ToparenaMainUIGroupObjBase
	{
        public enum GroupType
        { 
            Group0 = 0,
            Group1 = 1,
            Group2 = 2,
            Group3 = 3,
            Group4 = 4,
            Group5 = 5,
            Group6 = 6,
            Group7 = 7,
            Group8 = 8,
        }

        public List<ToparenaPlayerObj> PlayerObjs;
        public List<ToparenaGroupTogObj> TogObjs;

        private ToparenaDataHub dataHub => DataCenter.ToparenaData;
        private GroupType curGroup;

        public override void Init()
        {
            base.Init();

            for (int i = 0; i < TogObjs.Count; i++)
            {
                int group = i + 1;
                var obj = TogObjs[i];
                obj.SetBaseUI(baseUI);
                obj.Init();
                obj.SetData(group);
                obj.AddValueChangedListener((isOn) => OnTogChanged((GroupType)group, isOn));
            }

            for (int i = 0; i < PlayerObjs.Count; i++)
            {
                var obj = PlayerObjs[i];
                obj.SetBaseUI(baseUI);
                obj.Init();
            }
        }

        public override void RefreshContent()
        {
            curGroup = (GroupType)dataHub.GroupId;
            if (curGroup == GroupType.Group0)
            {
                curGroup = GroupType.Group1;
            }

            for (int i = 0; i < TogObjs.Count; i++)
            {
                var obj = TogObjs[i];
                obj.Refresh();
                if (obj.Group == (int)curGroup)
                {
                    obj.IsOn(true);
                }
            }

            TogChange(curGroup);
            e_palyerUscroll.verticalNormalizedPosition = 1;
            e_tabUscroll.horizontalNormalizedPosition = curGroup == GroupType.Group1 ? 0 : (float)curGroup / (float)GroupType.Group8;
        }

        private void OnTogChanged(GroupType group, bool isOn)
        {
            if (curGroup == group || !isOn) return;
            TogChange(group);
        }

        private void TogChange(GroupType group)
        {
            curGroup = group;
            var datas = dataHub.GetGroupRank((int)group);
            RefreshPlayers(datas);
        }

        private void RefreshPlayers(IList<NormalRankInfo> datas)
        {
            bool inGroup = (int)curGroup == dataHub.GroupId;
            for (int i = 0; i < PlayerObjs.Count; i++)
            {
                var obj = PlayerObjs[i];
                var data = datas[i];
                int rank = i + 1;
                obj.Refresh(data, false, inGroup, rank);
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
            if (curState != TopArenaState.Tasgroup)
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

            TogChange(curGroup);
        }

    }
}
