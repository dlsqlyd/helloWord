using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using System.Collections.Generic;
using Qd.Proto;
using Google.Protobuf;
namespace Slot.Game
{
	public class HuntingGuildDescUI : HuntingGuildDescUIBase
	{
        public override bool FullScreen => false;
        private List<HuntBookCfg> bookCfgs;
        public override void Refresh()
        {
            base.Refresh();
            bookCfgs = (List<HuntBookCfg>)this.uiParams[0];
            e_listScroll.RefillCells(bookCfgs.Count);
            e_huntingTxt.text = ConfigCenter.GetGlobalString("ConfHuntText27");
            e_titleTxt.text = ConfigCenter.GetGlobalString(bookCfgs[0].BookName);
        }

        protected override void OnListScrollInit(BaseCell baseCell)
        {
            HuntingGuildDescCell guildDescCell = baseCell as HuntingGuildDescCell;
            guildDescCell.SetParentUI(this);
            guildDescCell.Init();
        }

        protected override void OnListScrollRefresh(int idx, BaseCell baseCell)
        {
            HuntingGuildDescCell guildDescCell = baseCell as HuntingGuildDescCell;
            guildDescCell.SetData(bookCfgs[idx]);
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
            Refresh();
        }

        protected override void OnHuntingBtn()
        {
            CloseUI();
            ManagerCenter.UiMgr.CloseUI(HuntingController.HuntingGuildUI);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }
    }
}
