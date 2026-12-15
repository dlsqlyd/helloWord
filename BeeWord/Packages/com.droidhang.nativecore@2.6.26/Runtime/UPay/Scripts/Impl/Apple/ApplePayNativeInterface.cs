using System.Collections.Generic;
using System.Runtime.InteropServices;
using DH.Foundations.Event;
using DHFramework;
using Facebook.MiniJSON;
using UnityEngine;

namespace DH.NativeCore.Apple
{
    public static class ApplePayNativeInterface
    {
        public static void RequestProducts(List<string> productIds)
        {
            if (Application.platform != RuntimePlatform.IPhonePlayer)
            {
                Log.ULogClient.ReportFatal(Log.ULogClient.TagPay,
                    "RequestProducts","Application.platform is not IPhonePlayer");
                return;
            }
            
            Config.PayQueryProductDetailsByData payDetails = new Config.PayQueryProductDetailsByData();
            foreach (string productId in productIds)
            {
                payDetails.products.Add(productId);
            }
            
            string json = DHUtility.Json.ToJson(payDetails);
            Log.ULogClient.ReportInfo(
                Log.ULogClient.TagPay,
                "RequestProducts",$"Apple Pay NativeInit. productData json:{json}");
            
            EventServiceCall.NativeCallFuncWithCallback(EventCall.PayQueryProductDetails,json);
        }

        public static void FinishTransaction(string transactionId, bool noCallback)
        {
            if (Application.platform != RuntimePlatform.IPhonePlayer)
            {
                Log.ULogClient.ReportFatal(
                    Log.ULogClient.TagPay,
                    "FinishTransaction","Application.platform is not IPhonePlayer");
                return;
            }

            Log.ULogClient.ReportInfo(
                Log.ULogClient.TagPay,
                "FinishTransaction", $"call finish transaction, transactionId:{transactionId}");
            
            Config.ConsumeArgument argument = new Config.ConsumeArgument()
            {
                purchaseToken = transactionId,
                noCallback = noCallback,
            };
            
            EventServiceCall.NativeCallFuncWithCallback(EventCall.ConsumeProduct,DHUtility.Json.ToJson(argument));
        }

        public static void RemovePendingTransactionItem(string transactionId, bool isCache)
        {
            if (Application.platform != RuntimePlatform.IPhonePlayer)
            {
                Log.ULogClient.ReportFatal(
                    Log.ULogClient.TagPay,
                    "RemovePendingTransactionItem","Application.platform is not IPhonePlayer");
                return;
            }

  
            Config.RemoveTransactionArgument argument = new Config.RemoveTransactionArgument()
            {
                transactionId = transactionId,
                isCacheForRetry = isCache,
            };
            
            EventServiceCall.NativeCallFuncWithCallback(EventCall.RemoveTransactionItem,DHUtility.Json.ToJson(argument));
        }

        public static void RetryVerifyCacheRemovePendingTransactions()
        {
            if (Application.platform != RuntimePlatform.IPhonePlayer)
            {
                Log.ULogClient.ReportFatal(
                    Log.ULogClient.TagPay,
                    "RetryVerifyCacheRemovePendingTransactions","Application.platform is not IPhonePlayer");
                return;
            }

            EventServiceCall.NativeCallFuncWithCallback(EventCall.RetryVerifyTransactionItem);
        }
        
        public static string DequeuePendingTransactionItem()
        {
            if (Application.platform != RuntimePlatform.IPhonePlayer)
            {
                Log.ULogClient.ReportFatal(
                    Log.ULogClient.TagPay,
                    "DequeuePendingTransactionItem","Application.platform is not IPhonePlayer");
                return "";
            }
            
            return EventServiceCall.NativeCallWithReturn(EventCall.DequeueTransactionItem);
        }
        
        public static ulong CheckPendingTransactionsCount()
        {
            if (Application.platform != RuntimePlatform.IPhonePlayer)
            {
                Log.ULogClient.ReportFatal(
                    Log.ULogClient.TagPay,
                    "CheckPendingTransactionsCount", "Application.platform is not IPhonePlayer");
                return 0;
            }

            string countJson = EventServiceCall.NativeCallWithReturn(EventCall.CheckPendingTransactionsCount);
            Config.IntArgument argument = DHUtility.Json.ToObject<Config.IntArgument>(countJson);
            return (ulong)argument.count;
        }
        
        
    }
}