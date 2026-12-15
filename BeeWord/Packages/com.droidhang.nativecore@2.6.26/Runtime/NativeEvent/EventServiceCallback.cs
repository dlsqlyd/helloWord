
using System;
using System.Collections.Generic;
using DH.NativeCore;
using DHFramework;
using Facebook.MiniJSON;
using LitJson;
using UnityEngine;

namespace DH.Foundations.Event
{
    public class EventServiceCallback : MonoBehaviour
    {
        private void Awake()
        {
            //DontDestroyOnLoad(gameObject);
        }
        
        [ContextMenu("Init")]
        void InitTestFunc()
        {
            EventEntity testJson = new EventEntity()
            {
                method = "initCallback",
                argsJson = new ArgsJsonEntity()
                {
                    data = "init success",
                    statusCode = 0,
                }
            };
            NativeNotifyCallback(DHUtility.Json.ToJson(testJson));
        }

        [ContextMenu("Login")]
        void LoginTestFunc()
        {
            Dictionary<string, object> testDic = new Dictionary<string, object>();
            testDic.Add("third_plat","");
            testDic.Add("third_name","万一波");
            testDic.Add("third_uid","116108280429810882213");
            testDic.Add("third_token","116108280429810882213");
            string dataJson = DHUtility.Json.ToJson(testDic);
            EventEntity testJson = new EventEntity()
            {
                method = "Login_loginCallback",
                argsJson = new ArgsJsonEntity()
                {
                    data = dataJson,
                    statusCode = 0,
                }
            };
            NativeNotifyCallback(DHUtility.Json.ToJson(testJson));
        }

        [ContextMenu("PayQueryUncompleteTransaction")]
        void PayQueryUncompleteTransactionTestFunc()
        {
            Config.PayQueryUncompleteTransactionByData payQuery = new Config.PayQueryUncompleteTransactionByData();
            string dataJson = DHUtility.Json.ToJson(payQuery);
            EventEntity eventJson = new EventEntity()
            {
                method = "Pay_queryUncompleteTransactionCallback",
                argsJson = new ArgsJsonEntity()
                {
                    data = dataJson,
                    statusCode = 0,
                }
            };
            NativeNotifyCallback(DHUtility.Json.ToJson(eventJson));
        }

        [ContextMenu("Pay_pay")]
        void OnNativePay()
        {
            Config.PayNativeByData payQuery = new Config.PayNativeByData();
            payQuery.acknowledged = false;
            payQuery.orderId = "GPA.3349-3341-7337-13543";
            payQuery.productId = "com.droidhang.aod.diamond2";
            payQuery.purchaseState = 0;
            payQuery.purchaseTime = 1623915294271;
            payQuery.purchaseToken =
                "nahaoehapodgagibjdcbholl.AOJ1Oz90mNV8SXEwJSSf6vGMTI0g1d_D4-iXhnFIQ27zYoGHti0QOLDRF3JqnGw5gIgMm3ITTg_6nr7RW-rCJGSUAv76Zl2YA";
            payQuery.obfuscatedProfileId = "123456";
            string dataJson = DHUtility.Json.ToJson(payQuery);
            EventEntity eventJson = new EventEntity()
            {
                method = "Pay_payCallback",
                argsJson = new ArgsJsonEntity()
                {
                    data = dataJson,
                    statusCode = 0,
                }
            };
            NativeNotifyCallback(DHUtility.Json.ToJson(eventJson));
        }
        
        
        [ContextMenu("Social_checkNews")]
        void OnNativeSocialHasNews()
        {
            Config.IsRedPointByData isRedPoin = new Config.IsRedPointByData();
            isRedPoin.isRedPoint = false;
            string dataJson = DHUtility.Json.ToJson(isRedPoin);
            EventEntity eventJson = new EventEntity()
            {
                method = "Social_checkNewsCallback",
                argsJson = new ArgsJsonEntity()
                {
                    data = dataJson,
                    statusCode = 0,
                }
            };
            NativeNotifyCallback(DHUtility.Json.ToJson(eventJson));
        }



        /// <summary>
        /// 通用原生回调
        /// </summary>
        /// <param name="jsonArgs"></param>
        [DHServiceCallback(EventCallback.NativeNotifyCallback)]
        private void NativeNotifyCallback(string jsonArgs)
        {
            try
            {
                EventEntity eventEntity = JsonMapper.ToObject<EventEntity>(jsonArgs);
                if (eventEntity == null)
                {
                    return;
                }
            
                //触发回调
                string argsJson = JsonMapper.ToJson(eventEntity.argsJson);
                if (eventEntity.argsJson == null)
                {
                    return;
                }
                
                try
                {
                    EventDispatcher.TriggerEvent(eventEntity.method, argsJson);
                }
                catch (Exception e)
                {
                    DHLog.Error(e.ToString());
                }
            }
            catch (Exception e)
            {
                DHLog.Error($"Try deserialize callback json {jsonArgs} failed,please check the json format");
                DHLog.Error(e.ToString());
            }
        }

        
    }
    
    
    

}
