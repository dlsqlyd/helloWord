using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Google.Protobuf;
using Qd.Proto;
using System.Collections.Generic;
using System;

namespace Slot.Game
{
	public class PetBookObj : PetBookObjBase
	{
        public ScrollRect ScrollRect;
        private List<PetBookEntity> bookEntities;
        public override void Init()
        {
            base.Init();
            ScrollRect.onValueChanged.AddListener(OnScrollValueChanged);
            AdaptUI();
        }

        private void AdaptUI()
        {
            var scrollRect = e_scroll.GetComponent<ScrollRect>();
            var rectScroll = e_scroll.GetComponent<RectTransform>();
            var rectViewPort = scrollRect.viewport;
            rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
            rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y));
            //e_paperBgRtf.sizeDelta = new Vector2(e_paperBgRtf.sizeDelta.x, GameUtils.GetAdaptHeight(e_paperBgRtf.sizeDelta.y));
        }

        public override void RefreshContent()
        {
            bookEntities = DataCenter.PetData.GetBookEntities();
            int locateIndex = LocateIndex();
            if (locateIndex > 0) locateIndex++;
            int count = bookEntities.Count + 1;// 需要为实现美术效果预留一个空位
            e_scroll.ClearCacheData();
            e_scroll.RefillCells(count, locateIndex);
            SetImgBlur();
        }

        private void OnScrollValueChanged(Vector2 pos)
        {
            SetImgBlur();
        }

        private void SetImgBlur()
        {
            var scrollNormalPosition = ScrollRect.verticalNormalizedPosition;
            if (scrollNormalPosition >= 1) scrollNormalPosition = 1;
            else if (scrollNormalPosition < 0) scrollNormalPosition = 0;

            int totalCount = e_scroll.GetTotalCount();
            float maxVal = 1.0f / totalCount;
            var calNormalPos = 1 - scrollNormalPosition;
            float alpha = calNormalPos / maxVal;

            if (e_topBgImg.color.a == alpha) return;

            Color color = e_topBgImg.color;
            color.a = alpha;
            e_topBgImg.color = color;
        }

        protected override void OnScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as PetBookObjCell;
            cell.SetParentUI(baseUI);
            cell.Init();
        }

        protected override void OnScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as PetBookObjCell;
            if (idx == 0)
            {
                cell.gameObject.SetActive(false);
                return;
            }

            cell.gameObject.SetActive(true);
            int dataIndex = idx - 1;
            var data = bookEntities[dataIndex];
            cell.Refresh(data);
        }

        private int LocateIndex()
        {
            int index = 0;
            for (int i = 0; i < bookEntities.Count; i++)
            { 
                var book = bookEntities[i];
                if (book.IsDraw) continue;
                bool isAllPetUnLock = book.IsAllPetUnLock();
                if (isAllPetUnLock)
                {
                    index = i;
                    break;
                }
            }

            return index;
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawBookPet, HandleRspDrawBookPet);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawBookPet, HandleRspDrawBookPet);
        }

        private void HandleRspDrawBookPet(IMessage message)
        {
            RspDrawBookPet data = message as RspDrawBookPet;
            if (data.Status != 0) return;
            e_scroll.RefreshAll();
        }
    }
}
