using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using System.Collections.Generic;
using Qd.Proto;
using Google.Protobuf;
namespace Slot.Game
{
	public class HuntingBagUI : HuntingBagUIBase
	{
        public CommonRes3Obj CommonRes3;
        private List<int> items;
        public override void Init()
        {
            base.Init();
            e_listScroll.SetOnInstantiateCellAction(ScrollInit);
            e_listScroll.SetRefreshAction(ScrollRefresh);
        }

        public override void Refresh()
        {
            if (DataCenter.HuntingData.AutoHunting)
                e_autoTxt.text = ConfigCenter.GetGlobalString("ConfHuntText10");
            else
                e_autoTxt.text = ConfigCenter.GetGlobalString("ConfHuntText11");
            e_getAllTxt.text = ConfigCenter.GetGlobalString("ConfHuntText19");
            e_getTxt.text = ConfigCenter.GetGlobalString("ConfTask9");
            e_titleTxt.text = ConfigCenter.GetGlobalString("ConfHuntText3");
            e_getTipsTxt.text = ConfigCenter.GetGlobalString("ConfHuntText60");
            SetItemTime();
            items = DataCenter.HuntingData.GetBagItems();
            e_listScroll.RefillCells(items.Count);
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntPrey, HandleHuntPrey);                           //狩猎
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntPrey, HandleHuntPrey);                           //狩猎
        }

        private void HandleHuntPrey(IMessage message)
        {
            RspHuntPrey data = message as RspHuntPrey;
            if (data.Status != 0)
            {
                return;
            }
            Refresh();
        }

        private void SetItemTime()
        {
            int maxCount = DataCenter.HuntingData.MaxCount;
            int[] restoreItem = HuntingController.Instance.RestoreItem;
            int nextTime = DataCenter.HuntingData.GetNextRestoreTime();
            CommonRes3.SetDatat(RewardType.Item, ItemConst.HuntingArrow, maxCount, nextTime, restoreItem[0]);
        }

        private void ScrollInit(BaseCell baseCell)
        {
            RewardCell rewardCell = baseCell as RewardCell;
            rewardCell.SetParentUI(this);
        }

        private void ScrollRefresh(int index, BaseCell baseCell)
        {
            RewardCell rewardCell = baseCell as RewardCell;
            int id = items[index];
            int num = DataCenter.HuntingData.GetBagItemNum(id);
            rewardCell.Refresh((int)RewardType.Hunt, id, rewardNum: (num));
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        protected override void OnGetBtn()
        {
            List<int> bagItems = DataCenter.HuntingData.GetBagItems();
            if(bagItems.Count == 0)
            {
                ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfHuntText20"));
                return;
            }
            Dictionary<int,int> bagDatas = new Dictionary<int,int>();
            foreach (int id in bagItems)
            {
                int num = DataCenter.HuntingData.GetBagItemNum(id);
                bagDatas.Add(id, num);
            }
            HuntingController.Instance.SendReqHuntRecovery(bagDatas);
            CloseUI();
        }
    }
}
