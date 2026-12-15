using Google.Protobuf;
using Qd.Proto;
using Slot.Data;
using SP.Framework;
using UnityEngine.Scripting;

namespace Slot.Game
{
    public class InventoryController : BaseController<InventoryController>
    {
        [Preserve]
        public InventoryController() { }
        public const string InventoryUIPath = "prefabs/ui/inventry/inventry_main_ui.prefab";
        public const string InventoryInfoUIPath = "prefabs/ui/inventry/inventry_info_ui.prefab";
        
        public void OpenInventoryUI()
        {
            ManagerCenter.UiMgr.OpenUI<InventryMainUI>(InventoryUIPath);
        }
        
        public void CloseInventoryUI()
        {
            ManagerCenter.UiMgr.CloseUI(InventoryUIPath);
        }
        
        public void OpenInventoryInfoUI(ItemEntity itemEntity)
        {
            ManagerCenter.UiMgr.OpenUI<InventryInfoUI>(InventoryInfoUIPath, itemEntity);
        }

        public void SendRecoveryItem(int itemId, long num)
        {
            var data = new ReqRecoveryItem();
            data.ItemId = itemId;
            data.Num = num;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqRecoveryItem, data);
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRecoveryItem, HandleRecoveryItem);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRecoveryItem, HandleRecoveryItem);
        }

        private void HandleRecoveryItem(IMessage message)
        {
            var data = message as RspRecoveryItem;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspRecoveryItem, data.Status);
                return;
            }
            GameUtils.ShowServerRewards(data.Rewards);
        }
    }
}