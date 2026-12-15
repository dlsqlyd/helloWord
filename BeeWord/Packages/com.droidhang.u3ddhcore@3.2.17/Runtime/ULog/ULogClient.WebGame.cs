using DHFramework;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.Assertions;

namespace DH.Log
{
#if UNITY_WEBGL
    public partial class ULogClient
    {
        private readonly Queue<string> sendQueue = new Queue<string>();
        private float saveTimer;
        private string url;

        /// <summary>
        ///  Send http request
        /// </summary>
        public void Update(float elapseSeconds, float realElapseSeconds)
        {
            // post data BI server after ULogClient initialized by Game
            if (!initialized)
            {
                return;
            }

            saveTimer += realElapseSeconds;
            if (saveTimer > SaveStatiticDataRate)
            {
                saveTimer = 0;
                OnSaveStatisticData();
            }

            SendMessageToBi();
        }

        /// <summary>
        ///  Run in unity main thread
        /// </summary>
        private void SendMessageToBi()
        {
            if(sendQueue.Count == 0)
            {
                return;
            }

            // network unreachable ignore send data
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                return;
            }

            // data sending 
            if (!CheckHttpPostState())
            {
                return;
            }
           var biDataEntity = sendQueue.Dequeue();

            // create identifier data to identify sql data when post data completed
            RequestIdentifier identifier = new RequestIdentifier()
            {
                DbId = 0,
                Category = 0,
            };

            // 反序列化发生错误，直接丢弃该数据
            if (biDataEntity == null)
            {
                OnWebRequestPostComplete(identifier);
                return;
            }
            // post data to BI
            UnitySendMsgByHttpPost(url, biDataEntity, identifier, OnWebRequestPostComplete);
        }

        /// <summary>
        /// Post成功回调
        ///  callback in Unity main thread
        /// </summary>
        /// <param name="identifier"></param>
        private void OnWebRequestPostComplete(RequestIdentifier identifier)
        {
            // DO NOTHING
        }
    }
#endif
            }
