using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
	public class FossilMainUIBookObj : FossilMainUIBookObjBase
	{
        private List<FossilBookCfg> bookCfgs;

        public override void Init()
        {
            base.Init();
            if (bookCfgs == null) bookCfgs = new List<FossilBookCfg>();
            else bookCfgs.Clear();
            AdpatUI();
        }

        public override void RefreshContent()
        {
            RefreshTexts();
            bookCfgs.Clear();
            var cfgs = ConfigCenter.FossilBookCfgColl.DataItems;
            for (int i = 0; i < cfgs.Count; i++)
            {
                bookCfgs.Add(cfgs[i]);
            }

            e_scroll.RefillCells(bookCfgs.Count);
        }

        private void AdpatUI()
        {
            var scrollRect = e_scroll.GetComponent<ScrollRect>();
            var rectScroll = e_scroll.GetComponent<RectTransform>();
            var rectViewPort = scrollRect.viewport;
            float oldScrollHeight = rectScroll.sizeDelta.y;
            float oldViewPortHeight = rectViewPort.sizeDelta.y;

            float adaptScrollHeight = GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y);
            float adaptViewPortHeight = GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y);

            if (oldScrollHeight != adaptScrollHeight)
            {
                rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y) - 150);
            }

            if (oldViewPortHeight != adaptViewPortHeight)
            {
                rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y) - 150);
            }
        }

        private void RefreshTexts()
        {
            // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossil23);
        }

        protected override void OnScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as FossilMainUICell;
            cell.SetParentUI(baseUI);
            cell.Init();
        }

        protected override void OnScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as FossilMainUICell;
            var data = bookCfgs[idx];
            cell.Refresh(data);
        }

        protected override void OnHelpBtn()
        {
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFossilUnlock, HandleRspFossilUnlock);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFossilUpLv, HandleRspFossilUpLv);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFossilUpStar, HandleRspFossilUpStar);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFossilUnlock, HandleRspFossilUnlock);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFossilUpLv, HandleRspFossilUpLv);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFossilUpStar, HandleRspFossilUpStar);
        }

        private void HandleRspFossilUnlock(IMessage message)
        {
            var data = message as RspFossilUnlock;
            if (data.Status != 0) return;
            e_scroll.RefreshAll();
        }

        private void HandleRspFossilUpLv(IMessage message)
        {
            var data = message as RspFossilUpLv;
            if (data.Status != 0) return;
            e_scroll.RefreshAll();
        }

        private void HandleRspFossilUpStar(IMessage message)
        {
            var data = message as RspFossilUpStar;
            if (data.Status != 0) return;
            e_scroll.RefreshAll();
        }

    }
}
