using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto;
using System.Collections.Generic;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Slot.Config;

namespace Slot.Game
{
	public class ToparenaRecordUI : ToparenaRecordUIBase
	{
		private RepeatedField<BtLogSingleArena> logLists;

		public override void Init()
		{
			base.Init();
		}

		public override void Refresh()
		{
			// e_noRecordTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS101);
			// e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaText7);
			// e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaText4);
			ToparenaController.Instance.SendBattleLogTopArena();

		}

		public override void InitEventListener()
		{
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBattleLogTopArena, HandleBattleLogTopArena);
		}

		public override void RemoveEventListener()
		{
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBattleLogTopArena, HandleBattleLogTopArena);
		}

		private void HandleBattleLogTopArena(IMessage message)
		{
			var data = message as RspBattleLogTopArena;
			if (data.Status != 0)
			{
				return;
			}
			logLists = data.Lists;
			e_recordScroll.RefillCells(data.Lists.Count);
			e_noRecordTxt.gameObject.SetActive(data.Lists.Count <= 0);
		}

		protected override void OnCloseBtn()
		{
			CloseUI();
		}

		protected override void OnRecordScrollInit(BaseCell baseCell)
		{
			ToparenaRecordUIRecordCell cell = baseCell as ToparenaRecordUIRecordCell;
			cell.InitClickListener();
            cell.SetParentUI(this);
		}

		protected override void OnRecordScrollRefresh(int idx, BaseCell baseCell)
		{
			ToparenaRecordUIRecordCell cell = baseCell as ToparenaRecordUIRecordCell;
			cell.RefreshData(logLists[idx]);
		}

	}
}
