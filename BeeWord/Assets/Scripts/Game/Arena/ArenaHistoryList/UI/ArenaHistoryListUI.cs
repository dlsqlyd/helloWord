using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
	public class ArenaHistoryListUI : ArenaHistoryListUIBase
	{
        public override bool FullScreen => false;

        private ArenaDataHub dataHub;
        public override void Init()
        {
            base.Init();
            dataHub = DataCenter.ArenaData;
        }

        public override void Refresh()
        {
            base.Refresh();
            ArenaController.Instance.SendBattleLogSingArena();
        }

        public override void LanguageChange()
        {
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaRecordTitle);
            e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaRecordTips);
            e_emptyTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaTips11);
        }

        private void RefreshContent()
        {
            e_emptyGo.SetActive(dataHub.BattleLogs.Count == 0);
            e_scroll.RefillCells(dataHub.BattleLogs.Count);
        }


        protected override void OnScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as ArenaHistoryListUICell;
            cell.SetParentUI(this);
            cell.Init();
        }

        protected override void OnScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as ArenaHistoryListUICell;
            cell.Refresh(dataHub.BattleLogs[idx]);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        public override void InitEventListener()
        {
            base.InitEventListener();
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBattleLogSingleArena, HandleBattleLogSingleArena);
        }

        public override void RemoveEventListener()
        {
            base.RemoveEventListener();
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBattleLogSingleArena, HandleBattleLogSingleArena);
        }

        private void HandleBattleLogSingleArena(IMessage message)
        {
            var data = message as RspBattleLogSingleArena;
            if (data.Status != 0) return;
            RefreshContent();
        }
    }
}
