using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using SP.Framework;
using TMPro;
using UnityEngine;

namespace Slot.Game
{
	public class DungeonSelectUITowerObj : DungeonSelectUITowerObjBase
	{
		private int[] towerTypeL = new int[] { };

		public Transform ResCell;

		public override void Init()
		{
			base.Init();

			var pos = transform.localPosition;
			transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);

#if UNITY_WEBGL || WECHAT_MINI
			ResCell.localPosition = new Vector3(ResCell.localPosition.x, ResCell.localPosition.y - 110, ResCell.localPosition.z);
			var scrollTran = e_towerScroll.transform;
            scrollTran.localPosition = new Vector3(scrollTran.localPosition.x, scrollTran.localPosition.y - 110, scrollTran.localPosition.z);
#endif
		}

		public override void Refresh()
		{
			if (!this.gameObject.activeSelf)
				return;
			base.Refresh();
			e_towerScroll.RefillCells(towerTypeL.Length);
			// e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTower);
		}

		protected override void OnHelpBtn()
		{
			
		}

		protected override void OnTowerScrollInit(BaseCell baseCell)
		{
			base.OnTowerScrollInit(baseCell);
			var cell = baseCell as DungeonSelectUITowerCell;
			cell.Init();
		}

		protected override void OnTowerScrollRefresh(int idx, BaseCell baseCell)
		{
			base.OnTowerScrollRefresh(idx, baseCell);
			var cell = baseCell as DungeonSelectUITowerCell;
			cell.Refresh();
		}

		public override void OnClose()
		{
			// Debug.LogError("===OnClose =OnClose = OnClose= OnClose");
			this.gameObject.SetActive(false);
		}
		
	}
}
