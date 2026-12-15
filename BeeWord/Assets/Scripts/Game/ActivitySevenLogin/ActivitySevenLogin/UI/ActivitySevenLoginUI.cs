using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Qd.Proto;
using Slot.Data;
using Google.Protobuf;
namespace Slot.Game
{
	public class ActivitySevenLoginUI : ActivitySevenLoginUIBase
	{
        public override void Init()
        {
			base.Init();
			e_rewardScroll.SetOnInstantiateCellAction(OnInitAction);
            e_rewardScroll.SetRefreshAction(OnRefreshAction);
            InitScrollSize(e_rewardScroll);
        }

        public override void Refresh()
        {
            e_dialogTxt.text = ConfigCenter.GetGlobalString("ConfActNoviceLogin");
			int count = ConfigCenter.ActNoviceLoginCfgColl.Count;
			e_rewardScroll.RefillCells(count);
            GameUtils.SetLanImage(this, e_7dayImg, "activity_7day");
        }

        private void InitScrollSize(REScrollRectBase scrollRectBase)
        {
            var scrollRect = scrollRectBase.GetComponent<ScrollRect>();
            var rectScroll = scrollRectBase.GetComponent<RectTransform>();
            var rectViewPort = scrollRect.viewport;
            rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
            rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y));
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawLoginGift, HandleDrawLoginGift);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawLoginGift, HandleDrawLoginGift);
        }

        private void HandleCrossDay()
        {
            Refresh();
        }

        private void HandleDrawLoginGift(IMessage message)
        {
            RspDrawLoginGift rspDraw = message as RspDrawLoginGift;
            if (rspDraw.Status != 0)
            {
                return;
            }
            Refresh();
        }

        private void OnInitAction(BaseCell cell)
		{
			SevenLoginCell sevenLoginCell = cell as SevenLoginCell;
			sevenLoginCell.Init();
		}

		private void OnRefreshAction(int index,BaseCell cell)
		{
			SevenLoginCell sevenLoginCell = cell as SevenLoginCell;
			int id = ConfigCenter.ActNoviceLoginCfgColl.DataItems[index].Id;
			sevenLoginCell.Refresh(id);
		}

        protected override void OnBackBtn()
        {
			CloseUI();
        }
    }
}
