using SP.Framework;
using DH;
using DHFramework;
using Slot.Data;
using SP.Base;
using UnityEngine.Scripting;

namespace Slot.Game
{
    public class CustomerController : BaseController<CustomerController>
    {
        [Preserve]
        public CustomerController() { }
        public string hasNewsStr;

        public override void InitController()
        {
            //注册客服被关闭回调，用于处理声音恢复或者其他事件
            Usdk.Subscribe(Usdk.CustomerCallback.Close, OnCustomerClosed);

            //注册客服是否有新消息回调函数
            Usdk.Subscribe(Usdk.CustomerCallback.IsRedPoint, OnCustomerRedpointRefresh);
        }

        public override void ClearController()
        {
            //取消客服被关闭回调
            Usdk.Unsubscribe(Usdk.CustomerCallback.Close, OnCustomerClosed);

            //取消客服新消息通知回调
            Usdk.Unsubscribe(Usdk.CustomerCallback.IsRedPoint, OnCustomerRedpointRefresh);
        }

        private void OnCustomerClosed(string data)
        {

        } 
        
        //红点刷新
        private void OnCustomerRedpointRefresh(string hasNews)
        {
            hasNewsStr = hasNews;
            if(GetCustomerRedPoint())
            {
                RELog.LogWarning("客服红点触发 OnCustomerRedpointRefresh:"+hasNews);
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.GameServiceTriger); 
            } 
        }

        public void Test()
        {
            OnCustomerRedpointRefresh("True");
        }

        public void OpenCustomerService(string args = "")
        {
            Usdk.CallService(Usdk.Customer.Open, args);
        }

        public void CheckNews()
        {
            Usdk.CallService("Customer_asyncCheckNews", "");
        }

        public bool GetCustomerRedPoint()
        {
            if (string.Equals(hasNewsStr, "True", System.StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
            return false;
        }
    }
}