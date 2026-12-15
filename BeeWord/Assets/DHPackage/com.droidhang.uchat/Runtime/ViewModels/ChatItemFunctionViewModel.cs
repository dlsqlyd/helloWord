using System;
using DH.UIFramework.Commands;
using DH.UIFramework.ViewModels;
using UnityEngine;

namespace DH.UChat
{
    public class ChatItemFunctionViewModel : ViewModelBase
    {
        public bool Show
        {
            get => show;
            set => Set(ref show, value);
        }
        
        public bool IsRight
        {
            get => isRight;
            set => Set(ref isRight, value);
        }
        
        public RectTransform AdapterRectTrans
        {
            get => adapterRectTrans;
            set => Set(ref adapterRectTrans, value);
        }
        
        public SimpleCommand CopyChatContentCmd
        {
            get => copyChatContentCmd;
            set => Set(ref copyChatContentCmd, value);
        }
        
        public SimpleCommand ReportChatContentCmd
        {
            get => reportChatContentCmd;
            set => Set(ref reportChatContentCmd, value);
        }

        public Action CloseAction
        {
            get => closeAction;
            set => Set(ref closeAction, value);
        }

        private ChatViewModel ownerVM;
        private ChatItemModel chatItemVM;
        private Action closeAction;
        private bool show = false;
        private bool isRight = false;
        private RectTransform adapterRectTrans;

        private SimpleCommand copyChatContentCmd;
        private SimpleCommand reportChatContentCmd;
        
        public ChatItemFunctionViewModel(ChatViewModel ownerVM)
        {
            this.ownerVM = ownerVM;
            
            CopyChatContentCmd = new SimpleCommand(() =>
            {
                Close();
                
                if (chatItemVM != null)
                {
                    chatItemVM.CopyChatContent();
                }
            });
            
            ReportChatContentCmd = new SimpleCommand(() =>
            {
                Close();
                
                if (chatItemVM != null)
                {
                    chatItemVM.ReportChatContentFunc();
                }
            });

            CloseAction = Close;
        }
        
        public void Open(RectTransform rectTrans, ChatItemModel chatItemVM, bool isRightMenu)
        {
            this.chatItemVM = chatItemVM;
            Show = true;
            IsRight = isRightMenu;
            AdapterRectTrans = rectTrans;

            chatItemVM.IsShowingFuncItem = true;
            
            ownerVM.ChatAdapter.OpenDlg(UChatUIKey.ChatItemFunctionPage, this, false);
        }

        public void Close()
        {
            ownerVM.ChatAdapter.CloseDlg(UChatUIKey.ChatItemFunctionPage);
            Show = false;
            chatItemVM.IsShowingFuncItem = false;
            AdapterRectTrans = null;
        }

        public void Release()
        {
        }
    }
}
