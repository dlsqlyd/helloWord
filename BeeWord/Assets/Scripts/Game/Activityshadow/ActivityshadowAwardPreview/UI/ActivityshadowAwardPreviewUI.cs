using System.Collections.Generic;
using Slot.Config;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityshadowAwardPreviewUI : ActivityshadowAwardPreviewUIBase
	{ 
		public override bool FullScreen => false;
		private ActivityShadowMapCfg mapCfg;

		public override void Init()
		{
			base.Init();
		}

		public override void Refresh()
		{
			base.Refresh();
			// e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommonReward);
			mapCfg = ConfigCenter.ActivityShadowMapCfgColl.GetDataById((int)uiParams[0]);
			e_eventScroll.RefillCells(mapCfg.EventPreview.Count);
			e_eventScroll.RefreshAll();
		}
		
		protected override void OnCloseBtn()
		{
			CloseUI();
		}

		protected override void OnEventScrollRefresh(int idx, BaseCell baseCell)
		{
			ActivityshadowAwardPreviewUIBoxCell cell = baseCell as ActivityshadowAwardPreviewUIBoxCell;
			cell.Refresh(mapCfg);
		}
		
	}
}
