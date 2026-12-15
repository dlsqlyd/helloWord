using System;
using DH.UIFramework.Commands;
using DH.UIFramework.Observables;
using DH.UIFramework.ViewModels;
using UChat;
using UnityEngine.Scripting;

namespace DH.UChat
{
    public class ReportPlayerViewModel : ViewModelBase
    {
        public ObservableList<ReportPlayerItemModel> ReportReasons => reportReasons;
        
        public string InputContent
        {
            get => inputContent;
            set => Set(ref inputContent, value);
        }

        [Preserve]
        public string InputEditorContent
        {
            get => inputEditorContent;
            set
            {
                inputEditorContent = value;
            }
        }

        public Action CloseAction
        {
            get => closeAction;
            set => Set(ref closeAction, value);
        }
        
        public SimpleCommand ConfirmReportCmd
        {
            get => confirmReportCmd;
            set => Set(ref confirmReportCmd, value);
        }
        
        public SimpleCommand CloseCmd
        {
            get => closeCmd;
            set => Set(ref closeCmd, value);
        }

        private ReportPlayerItemModel currentReport;
        private ChatViewModel chatViewModel;
        protected string inputContent = "";
        protected string inputEditorContent = "";
        protected ObservableList<ReportPlayerItemModel> reportReasons;
        private Action closeAction;
        private long messageID;
        
        private SimpleCommand confirmReportCmd;
        private SimpleCommand closeCmd;

        public ReportPlayerViewModel(ChatViewModel chatVm)
        {
            chatViewModel = chatVm;
            reportReasons = new ObservableList<ReportPlayerItemModel>();

            foreach (var itemKeyPair in ReportConfig.ReportList)
            {
                var itemModel = new ReportPlayerItemModel(this, itemKeyPair.Key, itemKeyPair.Value);
                reportReasons.Add(itemModel);
            }
            
            CloseAction = () =>
            {
                currentReport?.SetSelectedState(false);
                currentReport = null;
                chatViewModel.ChatAdapter.CloseDlg(UChatUIKey.ChatReportPage);
                chatViewModel.ChatAdapter.PlayClickSound();
            };
            
            ConfirmReportCmd = new SimpleCommand(ConfirmReport);
            
            CloseCmd = new SimpleCommand(() =>
            {
                CloseAction();
            });
        }

        public void ReportPlayer(long messageId)
        {
            this.messageID = messageId;
            chatViewModel.ChatAdapter.OpenDlg(UChatUIKey.ChatReportPage, this, false);
            currentReport = null;
            InputContent = string.Empty;
        }
        
        public void Release()
        {
            
        }

        public void OnSelectReportItem(ReportPlayerItemModel item)
        {
            if (currentReport != null)
            {
                currentReport.SetSelectedState(false);
            }
            
            currentReport = item;
            chatViewModel.ChatAdapter.PlayClickSound();
        }

        private void ConfirmReport()
        {
            if (currentReport == null)
            {
                chatViewModel.ChatAdapter.TipSelectReasonForReport();
                return;
            }
            
            var t = new ReportReq()
            {
                MessageID = messageID,
                Type = currentReport.Type,
                Description = InputContent,
            };
            
            ChatNetworkManager.Instance.Send(ChatProtoMsgType.MsgId.Report, t, message =>
            {
                if (message is ReportRsp rspMessage)
                {
                    if (rspMessage.Error.ErrCode == 0)
                    {
                        CloseAction();
                        chatViewModel.ChatAdapter.OnReportMessageSuccess();
                    }
                    else
                    {
                        chatViewModel.OnError(rspMessage.Error.ErrCode, rspMessage.Error.ErrContent);
                    }
                }
            });
        }
    }
}
