#if BEEWORD_DH_ONLINE
using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityWebSocket;

namespace DH.Customer
{
    public class CustomerWebSocketService
    {
        private IWebSocket socket;
        private ICustomerAdapter customerAdapter;
        private UniTaskCompletionSource<bool> connectedCts;
        private string socketAddress;
        
        internal event EventHandler<MessageEventArgs> OnMessage;
        internal event EventHandler<CloseEventArgs> OnClose;

        public void Init(string address,ICustomerAdapter adapter)
        {
            customerAdapter = adapter;
            socketAddress = address;
        }

        public bool IsOpen()
        {
            return socket != null && socket.ReadyState == WebSocketState.Open;
        }
        
        public async UniTask<bool> Connect()
        {
            if (connectedCts != null)
            {
                customerAdapter.LogError("Already connecting");
                return true;
            }
            
            CreateWebSocketInstance(socketAddress);
            connectedCts = new UniTaskCompletionSource<bool>();
            socket.ConnectAsync();
            return await connectedCts.Task;
        }

        public void Close()
        {
            socket?.CloseAsync();
            socket = null;
        }

        public void Send(string message)
        {
            if (socket == null || connectedCts != null)
            {
                return;
            }
            
            socket.SendAsync(message);
        }

        private void OnSocketOpen(object sender, OpenEventArgs args)
        {
            if (socket == null)
            {
                return;
            }

            var cts = connectedCts;
            connectedCts = null;
            cts?.TrySetResult(true);
        }

        private void SocketOnOnError(object sender, ErrorEventArgs e)
        {
            customerAdapter.LogError(e.Message);
            connectedCts?.TrySetResult(false);
            connectedCts = null;
        }

        private void SocketOnOnMessage(object sender, MessageEventArgs args)
        {
            OnMessage?.Invoke(sender,args);
        }

        private void SocketOnOnClose(object sender, CloseEventArgs e)
        {
            customerAdapter.Debug( $"Socket disconnect complete, Error:{e.StatusCode}! Reason : {e.Reason}");
            connectedCts?.TrySetResult(false);
            connectedCts = null;
            OnClose?.Invoke(sender,e);
        }
        
        private void CreateWebSocketInstance(string address)
        {
            socket = new WebSocket(address);
            socket.OnOpen += OnSocketOpen;
            socket.OnClose += SocketOnOnClose;
            socket.OnMessage += SocketOnOnMessage;
            socket.OnError += SocketOnOnError;
        }

        public void Release()
        {
            if (socket == null)
            {
                return;
            }
            
            socket.OnOpen -= OnSocketOpen;
            socket.OnClose -= SocketOnOnClose;
            socket.OnMessage -= SocketOnOnMessage;
            socket.OnError -= SocketOnOnError;
            socket = null;
        }
    }
}
#endif
