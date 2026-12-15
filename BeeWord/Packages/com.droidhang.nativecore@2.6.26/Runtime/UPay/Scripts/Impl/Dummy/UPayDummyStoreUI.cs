using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DH.NativeCore.Impl
{
    public class UPayDummyStoreUI : MonoBehaviour
    {
#pragma warning disable CS0649
        [SerializeField]
        internal Text descLabel;

        [SerializeField]
        private Dropdown failReason;
#pragma warning restore CS0649
        
        internal DummyPayController payController;

        private List<string> options;
        
        private void Start()
        {
            failReason.ClearOptions();
            
            options = new List<string>();
            options.Add("None");
            options.Add("OtherProductPaying");
            options.Add("NativePayFailed");
            options.Add("InvalidProductId");
            options.Add("InitializeFailed");

            failReason.AddOptions(options);
        }

        public void OnClickBuy()
        {
            int index = failReason.value;
            
            switch (options[index])
            {
                case "None":
                    payController.PaySuccess();
                    break;
                
                case "OtherProductPaying":
                    payController.PayFailed(PayFailReason.OtherProductPaying);
                    break;
                
                case "NativePayFailed":
                    payController.PayFailed(PayFailReason.NativePayFailed);
                    break;
                
                case "InvalidProductId":
                    payController.PayFailed(PayFailReason.InvalidProductId);
                    break;
                
                case "InitializeFailed":
                    payController.PayFailed(PayFailReason.InitializeFailed);
                    break;
                
                default:
                    break;
            }
        }

        public void OnClickCancel()
        {
            payController.PayFailed(PayFailReason.UserCancel);
        }
        
    }
}