using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using System.Collections.Generic;
using Qd.Proto;
using Google.Protobuf;
using Slot.Config;
namespace Slot.Game
{
	public class FunctionPreviewUI : FunctionPreviewUIBase
	{
        private IList<FunctionPreviewEntity> functionDatas;
        public override void Init()
        {
            base.Init();
            e_listScroll.SetOnInstantiateCellAction(ScrollInit);
            e_listScroll.SetRefreshAction(ScrollRefresh);
        }

        public override void Refresh()
        {
            base.Refresh();
            e_titleTxt.text = ConfigCenter.GetGlobalString("ConfPreview_tips1");
            functionDatas = DataCenter.FunctionData.GetSortData();
            e_listScroll.RefillCells(functionDatas.Count);
        }

        private void ScrollInit(BaseCell baseCell)
        {
            FunctionPreviewCell cell = baseCell as FunctionPreviewCell;
            cell.SetParentUI(this);
            cell.Init();
        }

        private void ScrollRefresh(int index,BaseCell baseCell)
        {
            FunctionPreviewCell cell = baseCell as FunctionPreviewCell;
            FunctionPreviewEntity entity = functionDatas[index];
            cell.SetData(entity);
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFunctionReward, HandleFunctionReward);
            DataEvent.FunctionOpenContainer.AddListener(FunctionOpenType.UnlockCaseTriger, HandleUnlockCaseTriger);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFunctionReward, HandleFunctionReward);
            DataEvent.FunctionOpenContainer.RemoveListener(FunctionOpenType.UnlockCaseTriger, HandleUnlockCaseTriger);
        }

        private void HandleUnlockCaseTriger()
        {
            functionDatas = DataCenter.FunctionData.GetSortData();
            e_listScroll.RefreshAll();
        }

        private void HandleFunctionReward(IMessage message)
        {
            RspFunctionReward data = message as RspFunctionReward;
            if (data.Status != 0)
                return;
            functionDatas = DataCenter.FunctionData.GetSortData();
            e_listScroll.RefreshAll();
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }
    }
}
