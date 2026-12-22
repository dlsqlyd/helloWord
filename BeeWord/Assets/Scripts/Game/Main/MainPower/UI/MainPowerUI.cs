#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto;
using Google.Protobuf;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
	public class MainPowerUI : MainPowerUIBase
	{
		public List<MainPowerUICellObj> objs;
		protected override void OnCloseBtn()
		{
			CloseUI();
		}

		public override void Refresh()
		{
			e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventurePowerText2);
			if (objs == null)
			{
				Debug.LogError("体力获取弹窗缺少选项列表", this);
				return;
			}
			for (int i = 0; i < objs.Count; i++)
			{
				if (objs[i] != null)
					objs[i].Refresh();
			}
		}	
		
		public override void InitEventListener()
        {
			DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemChanged);
        }

        public override void RemoveEventListener()
        {
			DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleItemChanged);
        }

		private void HandleItemChanged(int itemId)
		{
			if (itemId == ItemConst.BattlePowerItemId
			    || itemId == ItemConst.BuyPowerItemId
			    || itemId == ItemConst.DiamondId)
			{
				Refresh();
			}
		}
	}
}

#endif  // [disabled]
