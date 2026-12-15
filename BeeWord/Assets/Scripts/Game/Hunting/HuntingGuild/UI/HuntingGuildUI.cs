using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using System.Collections.Generic;
using BGame.Battle;
using Qd.Proto;
using Slot.Data;
using Google.Protobuf;
namespace Slot.Game
{
	public class HuntingGuildUI : HuntingGuildUIBase
	{
        public override bool FullScreen => false;
        private IReadOnlyList<HuntBookCfg> huntBookCfgs;
        private MapList<int, List<HuntBookCfg>> booksDatas = new MapList<int, List<HuntBookCfg>>();
        public override void Refresh()
        {
            booksDatas.Clear();
            huntBookCfgs = ConfigCenter.HuntBookCfgColl.DataItems;
            foreach(HuntBookCfg bookCfg in huntBookCfgs)
            {
                if (!booksDatas.ContainsKey(bookCfg.BookBelong))
                    booksDatas.Add(bookCfg.BookBelong, new List<HuntBookCfg>());
                booksDatas[bookCfg.BookBelong].Add(bookCfg);
            }
            e_titleTxt.text = ConfigCenter.GetGlobalString("ConfHuntText4");
            e_listScroll.RefillCells(booksDatas.Count);
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntActiveBook, HandleHuntActiveBook);               //狩猎激活图鉴
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntActiveBook, HandleHuntActiveBook);               //狩猎激活图鉴
        }

        private void HandleHuntActiveBook(IMessage message)
        {
            RspHuntActiveBook data = message as RspHuntActiveBook;
            if (data.Status != 0)
            {
                return;
            }
            e_listScroll.RefreshAll();
        }


        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        protected override void OnListScrollInit(BaseCell baseCell)
        {
            HuntingGuildCell huntingGuild = baseCell as HuntingGuildCell;
            huntingGuild.SetParentUI(this);
            huntingGuild.OnInit(); 
        }

        protected override void OnListScrollRefresh(int idx, BaseCell baseCell)
        {
            HuntingGuildCell huntingGuild = baseCell as HuntingGuildCell;
            int key = booksDatas.Keys[idx];
            List<HuntBookCfg> bookCfgs = booksDatas.GetValue(key); 
            huntingGuild.SetData(bookCfgs);
        }

        protected override void OnTippsBtn()
        {
           
        }
    }
}
