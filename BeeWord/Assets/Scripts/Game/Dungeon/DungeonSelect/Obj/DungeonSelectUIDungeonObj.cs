using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class DungeonSelectUIDungeonObj : DungeonSelectUIDungeonObjBase
	{
		public TagGroup tagGroup;
		private List<DungeonCfg> cfgs;
		public override void Init()
		{
			base.Init();
			tagGroup.SetClickCallback(i=>
			{
				Refresh();
			});
		}

		public override void Refresh()
		{
			base.Refresh();
			cfgs = ConfigCenter.DungeonCfgColl.GetDataByChapter(tagGroup.lightingIdx + 1);
			e_dungeonScroll.RefillCells(cfgs.Count);
			e_titleTxt.text = ConfigCenter.GetGlobalString(cfgs[0].NameDungeonChapter);
		}

		protected override void OnHelpBtn()
		{
			
		}

		protected override void OnDungeonScrollInit(BaseCell baseCell)
		{
			base.OnDungeonScrollInit(baseCell);
			var cell = baseCell as DungeonSelectUIDungeonCell;
			cell.Init();
		}

		protected override void OnDungeonScrollRefresh(int idx, BaseCell baseCell)
		{
			base.OnDungeonScrollRefresh(idx, baseCell);
			var cell = baseCell as DungeonSelectUIDungeonCell;
			cell.Refresh(cfgs[idx]);
		}
		
	}
}
