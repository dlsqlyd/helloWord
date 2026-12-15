using System;
using Slot.Config;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class InventrySkipObj : InventrySkipObjBase
	{
		public event Action Skip;
		
		private int _skipTypeId;
		
		public void Refresh(int skipType)
		{
			_skipTypeId = skipType;
			var getWayLangCfg = ConfigCenter.GetWaysLanguageCfgColl.GetDataById(skipType);
			e_routeNameTxt.text = $"{getWayLangCfg.Name}";
		}

		protected override void OnSkipBtn()
		{
			Skip?.Invoke();
            GetWaysCfg getWaysCfg = ConfigCenter.GetWaysCfgColl.GetDataById(_skipTypeId);
			SkipController.Instance.SkipByGetWayCfgId(_skipTypeId, showLockTips: true);
				// .OpenUI((SkipUIType)getWaysCfg.FunctionID, getWaysCfg.FunctionParam, getWaysCfg.Id);
        }
	}
}
