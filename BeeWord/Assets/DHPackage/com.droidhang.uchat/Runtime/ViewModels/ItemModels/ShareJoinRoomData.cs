using DH.UIFramework.Commands;
using DH.UIFramework.Observables;

namespace DH.UChat
{
    public class ShareJoinRoomData : ObservableObject
    {
        public int RoomId { get; set; }

        public bool Valid
        {
            get => valid;
            set => Set(ref valid, value);
        }
        
        public SimpleCommand JoinRoomCmd
        {
            get => joinRoomCmd;
            set => Set(ref joinRoomCmd, value);
        }

        private bool valid;
        private SimpleCommand joinRoomCmd;
        private ChatViewModel ownerChatVM;

        public ShareJoinRoomData(ChatViewModel owner)
        {
            ownerChatVM = owner;
            
            JoinRoomCmd = new SimpleCommand(() =>
            {
                if(!Valid){
                    return;
                }
                
                ownerChatVM.ChatAdapter.JoinRoom(RoomId);
                ownerChatVM.ChatAdapter.PlayClickSound();
            });
        }
    }
}
