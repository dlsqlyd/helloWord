using System;
using System.Collections.Generic;
using System.Text;
using DH.Foundations;
using DH.UNet.Impl;
using DH.UNet.Message;
using DHFramework.Json;
using Facebook.MiniJSON;

namespace DH.UNet.TCPService
{
    internal partial class TCPChannel
    {
        private const byte HeartBeat_Req_Group = 0;
        private const byte HeartBeat_Req_Cmd = 2;
        private const int HeartBeat_Rsp_OK = 0;
        
        // 上一次发送心跳包的时间
        private double lastSendHeartBeatTime = 0;
        //已发送心跳包的数量；接收到任意返回心跳包就重置
        private int sendHeartBeatCount = 0;
        //不发心跳包的最长时间，超过这个时间，就开始重连（因为某些原因，造成网络线程暂停，此时需要这个逻辑）
        private float maxHeartBeatMissTime = 0;
        
        /// <summary>
        /// 心跳包同步的服务器当前时间戳 ms
        /// </summary>
        private long serverTimestamp;
        
        private void InitializeHeartBeat()
        {
            maxHeartBeatMissTime = ownerConnection.configuration.HeartBeatInterval * 
                                   ownerConnection.configuration.MaxHeartBeatMissCount;
            
            ResetHeartBeatStatus();
        }

        private void HeartBeat()
        {
            if (!ownerConnection.configuration.EnableHeartBeat)
            {
                return;
            }

            if (actualStatus != UNetConnectStatus.Connected)
            {
                return;
            }

            var nowSecond = UNetTime.Now;
            ////距离上一次发送心跳包的时间
            var waitHeartBeatInterval = nowSecond - lastSendHeartBeatTime;
            if (waitHeartBeatInterval < ownerConnection.configuration.HeartBeatInterval)
            {
                return;
            }
            
            SendHeartBeat(nowSecond, waitHeartBeatInterval);
        }
        
        /// <summary>
        /// 检测接收的消息是否是心跳包
        /// </summary>
        /// <param name="incomingMessage"></param>
        /// <returns>true: 是心跳包；false: 其他消息</returns>
        private bool FilterHeartBeatIncomingMessage(UNetIncomingMessage incomingMessage)
        {
            if (incomingMessage.Group != HeartBeat_Req_Group || incomingMessage.CMD != HeartBeat_Req_Cmd)
            {
                return false;
            }

            long status = -1;
            long serverTimestamp = 0;
            bool isSuccess = DeserializeHeartBeatRsp(incomingMessage.Data, out status, out serverTimestamp);
            if (!isSuccess)
            {
                //receive heart beat fail
                return true;
            }
            
            if (status != HeartBeat_Rsp_OK)
            {
                //receive heart beat fail
                return true;
            }
            
            //receive heart beat success
            ResetHeartBeatStatus();

            this.serverTimestamp = serverTimestamp;
            
            //release heartbeat message
            var heartbeatMessage = ownerConnection.CreateIncomingMessage(UNetIncomingMessageType.HeartBeatMessage, null);
            heartbeatMessage.HeartbeatSyncTimestamp = this.serverTimestamp;
            ReleaseMessage(heartbeatMessage);
            
            LogDebug("Heart beat success !!!");
            
            return true;
        }

        /// <summary>
        /// receive any message, reset heart beat status
        /// </summary>
        private void ResetHeartBeatStatus()
        {
            sendHeartBeatCount = 0;
            lastSendHeartBeatTime = UNetTime.Now;
        }
        
        /// <summary>
        /// 设置上次心跳时间，立刻发送心跳
        /// </summary>
        private void ForceSendHeartBeatImmediately()
        {
            lastSendHeartBeatTime = UNetTime.Now - ownerConnection.configuration.HeartBeatInterval - 1;
        }
        
        private void SendHeartBeat(double nowSecond, double waitHeartBeatInterval)
        {
            sendHeartBeatCount += 1;
            //miss heart beat message to many, try reconnect.
            if (sendHeartBeatCount > ownerConnection.configuration.MaxHeartBeatMissCount)
            {
                LogDebug("Miss heart beat max count, try reconnect.");
                StartSmartReconnectCountdown();
                ResetHeartBeatStatus();
                return;
            }
            
            // 如果两次心跳包之间的时间间隔，超过了最大心跳次数的间隔，开始重连；
            // 因为某些原因，造成网络线程暂停，此时需要这个逻辑；
            if (waitHeartBeatInterval > maxHeartBeatMissTime)
            {
                LogDebug("Miss heart beat max time, try reconnect.");
                StartSmartReconnectCountdown();
                ResetHeartBeatStatus();
                return;
            }
            
            var heartBeat = CreateHeartBeatOutgoingMessage();
            SendInternal(heartBeat);
            
            lastSendHeartBeatTime = nowSecond;

            LogDebug("Begin send heart beat !!!");
        }

        private UNetOutgoingMessage CreateHeartBeatOutgoingMessage()
        {
            var message = ownerConnection.CreateOutgoingMessage(UNetOutgoingMessageType.UserData);
            
            var heartBeatData = SerializeHeartBeatReq();
            message.Encode(HeartBeat_Req_Group, HeartBeat_Req_Cmd, heartBeatData);
            return message;
        }

        /// <summary>
        /// @TODO Temp
        /// </summary>
        /// <returns></returns>
        private byte[] SerializeHeartBeatReq()
        {
            Dictionary<string, object> heartBeatReqDic = new Dictionary<string, object>();
            heartBeatReqDic["timestamp"] = (ulong) UNetTime.ClientNowSeconds();
            
            string reqString = Json.Serialize(heartBeatReqDic);
            byte[] data = Encoding.UTF8.GetBytes(reqString);
            
            return data;
        }
        
        /// <summary>
        /// @TODO Temp
        /// </summary>
        /// <param name="data"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        private bool DeserializeHeartBeatRsp(byte[] data, out long status, out long serverTimestamp)
        {
            status = -1;
            serverTimestamp = 0;
            
            string rspString = Encoding.UTF8.GetString(data);
            Dictionary<string, object> heartBeatRsp = Json.Deserialize(rspString) as Dictionary<string, object>;
            if (heartBeatRsp == null)
            {
                return false;
            }

            status = 0;//(long)heartBeatRsp["status"];
            serverTimestamp = heartBeatRsp.ReadValue<long>("time"); //单位：ms
            
            return true;
        }
        
    }
}
