#if BEEWORD_DH_ONLINE
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using DH.UNet;
using Google.Protobuf;
using DHFramework;
using UnityWebSocket;


namespace DH.Customer
{
    /// <summary>
    /// 客服系统比较特殊，是用Http方式请求
    /// </summary>
    public class CustomerNetworkManager
    {
        private string customerAddress;
        private UniTaskCompletionSource connectTcs;
        private Dictionary<string,UniTaskCompletionSource<wsResp>> receiveTasks = new Dictionary<string, UniTaskCompletionSource<wsResp>>();
        private CustomerWebSocketService customerWebSocketService;
        private ICustomerAdapter customerAdapter;
        private float timer;
        private const float heartBeatTime = 30;
        private string heartBeatJson;

        public void Init(string address,ICustomerAdapter adapter,string token)
        {
            var msg = new wsMsgInfo()
            {
                Cmd = "heart_beat",
                Data = new wsMsgInfo.Types.Data(),
                Token = token,
            };
            heartBeatJson = Newtonsoft.Json.JsonConvert.SerializeObject(msg, SnakeCaseConverterSetting.Default);
            
            customerAdapter = adapter;
            customerAddress = address;
            customerWebSocketService = new CustomerWebSocketService();
            customerWebSocketService.Init(customerAddress,adapter);
            customerWebSocketService.OnMessage += HandleReceiveMessage;
            customerWebSocketService.OnClose += OnClose;
        }
        
        public void Update(float elapseSeconds, float realElapseSeconds)
        {
            if (customerWebSocketService == null)
            {
                return;
            }
            
            timer += realElapseSeconds;
            if (timer > heartBeatTime)
            {
                timer = 0;
                customerWebSocketService.Send(heartBeatJson);
            }
        }

        public void Release()
        {
            Close();
            
            if (customerWebSocketService != null)
            {
                customerWebSocketService.OnMessage -= HandleReceiveMessage;
                customerWebSocketService.OnClose -= OnClose;
                customerWebSocketService.Release();
            }
        }

        private void HandleReceiveMessage(object sender, MessageEventArgs args)
        {
            var message = args.Data;
            customerAdapter.Debug(message);
            var rsp = Newtonsoft.Json.JsonConvert.DeserializeObject<wsResp>(message, SnakeCaseConverterSetting.Default);
            if (receiveTasks.TryGetValue(rsp.Cmd,out var task))
            {
                task.TrySetResult(rsp);
                receiveTasks.Remove(rsp.Cmd);
            }
        }

        public async UniTask<bool> Connect()
        {
            return await customerWebSocketService.Connect();
        }
        
        public async UniTask<wsResp> Send(wsMsgInfo msg)
        {
            if (receiveTasks.ContainsKey(msg.Cmd))
            {
                customerAdapter.LogError($"Already send message {msg.Cmd}");
                return null;
            }

            if (!customerWebSocketService.IsOpen())
            {
                if (!await customerWebSocketService.Connect())
                {
                    return null;
                }
            }

            var json = Newtonsoft.Json.JsonConvert.SerializeObject(msg, SnakeCaseConverterSetting.Default);
            customerAdapter.Debug($"Send message:{json}");
            var cts = new CancellationTokenSource();
            cts.CancelAfterSlim(TimeSpan.FromSeconds(8)); 
            var task = new UniTaskCompletionSource<wsResp>();
            receiveTasks.Add(msg.Cmd,task);
            customerWebSocketService.Send(json);
            try
            {
                var result = await task.Task;
                return result;
            }
            catch (OperationCanceledException  ex)
            {
                if (ex.CancellationToken == cts.Token)
                {
                    customerAdapter.LogError($"Send msg with {json} timeout");
                    receiveTasks.Remove(msg.Cmd);
                }

                return null;
            }
        }


        public void Close()
        {
            receiveTasks.Clear();
            customerWebSocketService.Close();
        }

        private void OnClose(object sender,CloseEventArgs eventArgs)
        {
            foreach (var task in receiveTasks)
            {
                task.Value.TrySetResult(null);
            }
            
            receiveTasks.Clear();
        }
    }
}
#endif
