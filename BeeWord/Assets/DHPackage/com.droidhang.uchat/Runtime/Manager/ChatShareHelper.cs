using System;

namespace DH.UChat
{
    public class ChatShareHelper
    {
        private ChatViewModel ownerChatVM;
        private event Action<int, bool> roomDirtyAction;
        
        public ChatShareHelper(ChatViewModel owner)
        {
            ownerChatVM = owner;
        }
        
        public void RegisterRoomDirtyAction(Action<int, bool> action)
        {
            roomDirtyAction += action;
        }

        public void UnRegisterRoomDirtyAction(Action<int, bool> action)
        {
            if (roomDirtyAction != null)
            {
                roomDirtyAction -= action;
            }
        }

        public void DispatchRoomDirty(int roomId, bool valid)
        {
            roomDirtyAction?.Invoke(roomId, valid);
        }

    }
}