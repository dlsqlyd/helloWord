using System;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using UnityEngine.Serialization;

namespace Slot.Game
{
	public class ShopMonthCardObj : ShopMonthCardObjBase
	{
		public ShopCardObj normalCard;
		public ShopCardObj foreverCard;
		public RectTransform SafePanel;

        public override void Init()
        {
            base.Init();
            var pos = SafePanel.transform.localPosition;
            SafePanel.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
        }

        public override void RefreshContent()
		{
			gameObject.GetComponent<UISortObjHelper>().SortObjList(baseUI.BaseCanvas.sortingOrder);
			RefreshPanel();
		}

		private void RefreshPanel()
		{
			if (normalCard.gameObject.activeSelf)
            {
                normalCard.Refresh(MonthCardType.Normal);
            }

            if (foreverCard.gameObject.activeSelf)
            {
                foreverCard.Refresh(MonthCardType.Forever);
            }

			// GameUtils.SetLanImage(baseUI, lanImageAttr, "monthcard_slogan");
			// GameUtils.SetLanImage(baseUI, lanImageMonth, "monthcard_cardname1");
			// GameUtils.SetLanImage(baseUI, lanImagePermanent, "monthcard_cardname2");
		}
		
		public override void InitEventListener()
		{
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMonthCardSync, HandleMonthCardSync);
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMonthCardDraw, HandleMonthCardDraw);
			GameEvent.PayContainer.AddListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
			DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay); 
		}

		public override void RemoveEventListener()
		{
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMonthCardSync, HandleMonthCardSync);
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMonthCardDraw, HandleMonthCardDraw);
			GameEvent.PayContainer.RemoveListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
			DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
			
		}

		private void HandleCrossDay()
		{
			RefreshPanel();
		}

		private void HandleMonthCardSync(IMessage message)
		{
			var data = message as RspMonthCardSync;
			if (data == null)
			{
				return;
			}
			RefreshPanel();
		}

		private void HandleMonthCardDraw(IMessage message)
		{
			var data = message as RspMonthCardDraw;
			if (data.Status == 0)
			{
				RefreshPanel();
				if (data.CardTyp == 1)
					normalCard.Refresh(MonthCardType.Normal);
				else
					foreverCard.Refresh(MonthCardType.Forever);
			}
		}

		private void HandlePayReward(int id, Rewards rewards)
		{
			var rechargeCfg = ConfigCenter.RechargeCfgColl.GetDataById(id);
			var actType = (RechargeActType)rechargeCfg.ActType;
			if (actType != RechargeActType.AdCard && actType != RechargeActType.MonthCard)
			{
				return;
			}
			if (actType == RechargeActType.MonthCard)
				normalCard.Refresh(MonthCardType.Normal);
			else
				foreverCard.Refresh(MonthCardType.Forever);
			
			DataCenter.RoleData.SendSyncCampDigest();
		}
	}
}
