using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using DH.NativeCore;
using DHFramework;
using Facebook.MiniJSON;
using UnityEngine;

namespace DH.Tests.Runtime
{
    public class ThirdEventLogExample : MonoBehaviour
    {
        private void Awake()
        {
            //DHGameActivityUtil.OnShowNativeExitWindowComplete += OnShowNativeExitWindowComplete;
            //DHGameActivityUtil.OnSocialCloseComplete += OnCloseComplete;
        }

        private void OnDestroy()
        {
            //DHGameActivityUtil.OnShowNativeExitWindowComplete -= OnShowNativeExitWindowComplete;
            //DHGameActivityUtil.OnSocialCloseComplete -= OnCloseComplete;
        }

        /// <summary>
        /// 对应之前方法，roleCreated，
        /// </summary>
        /// <param name="role"></param>
        public void CreateRole(RoleInfo role)
        {
            Usdk.RoleCreated(role);
            Usdk.ThirdEvent.TrackEvent("Registration");
        }
        
        /// <summary>
        /// 对应Android之前方法，roleEnterGame
        /// </summary>
        /// <param name="role"></param>
        public void RoleEnterGame(RoleInfo role)
        {
            Usdk.RoleEnterGame(role);
        }
        
        /// <summary>
        /// 对应之前Android方法，roleLevelUp
        /// </summary>
        /// <param name="roleInfo"></param>
        public static void RoleLevelUp(RoleInfo roleInfo)
        {
            Usdk.RoleLevelUp(roleInfo);
        }

        /// <summary>
        /// 对应之前方法：新手引导打点，completeTutorial
        /// </summary>
        public void Tutorial()
        {
            Usdk.ThirdEvent.TrackEvent("Tutorial");
        }

        /// <summary>
        /// 对应之前方法的：支付打点，uploadPayData
        /// </summary>
        /// <param name="eventKey"></param>
        /// <param name="eventValue"></param>
        public void UploadPayDataFB(string eventKey, string eventValue)
        {
            if (string.IsNullOrEmpty(eventValue))
            {
                Usdk.ThirdEvent.TrackEvent(eventKey,new string[]{Usdk.ThirdEvent.Facebook});
                return;
            }
            
            Dictionary<string, object> argsDic = new Dictionary<string, object>();
            argsDic.Add(eventKey, eventValue);

            var eventValueObj = Json.Deserialize(eventValue) as Dictionary<string, object>;
            if (eventValueObj == null)
            {
                return;
            }

            string amountStr = eventValueObj["amount"].ToString();
            decimal amount = 0;
            if(eventValueObj.ContainsKey("price_amount_micros")){
                amountStr = eventValueObj["price_amount_micros"].ToString();
                amount = decimal.Parse(amountStr)/1000000;
            }else{
                StringBuilder sb = new StringBuilder();
                foreach (var ch in amountStr)
                {
                    if ((ch < '0' || ch > '9'))
                        continue;
                    
                    sb.Append(ch);
                }
                
                amount = decimal.Parse(sb.ToString())/100;
            }
            
            string currency = eventValueObj["currency"].ToString();
            
            string jsonArgs = DHUtility.Json.ToJson(argsDic);
            
            //支付统计，目前仅Facebook
            Usdk.ThirdEvent.TrackPurchase(amount.ToString(CultureInfo.InvariantCulture), currency, jsonArgs);
            
            //事件数量统计，目前仅Facebook
            Usdk.ThirdEvent.TrackEvent(eventKey, amount.ToString(CultureInfo.InvariantCulture), jsonArgs);

        }

        #region Show Exit Window
        
        /// <summary>
        /// 检测点击返回按键，调用显示返回窗口
        /// </summary>
        // public void ShowGameExitWindow()
        // {
        //     DHGameActivityUtil.ShowNativeExitWindow();
        // }
        
        /// <summary>
        /// Android原生打开退出窗口回调
        /// </summary>
        /// <param name="isThirdPop">代表是否有SDK内部的第三方平台打开了退出窗口，如果第三方平台打开退出框，返回 true；否则返回 false</param>
        private void OnShowNativeExitWindowComplete(bool isThirdPop)
        {
            if (isThirdPop)
            {
                //第三方平台弹出了退出窗口，游戏不要再弹出
                return;
            }
            
            //没有第三方平台弹出退出窗口，游戏弹出自定义的退出窗口
            //PopGameExitMessageBox(ClickYesBtnForExitGame);
            
            //在游戏弹出自定义退出窗口时，如果需要调用第三方sdk退出功能，调用ConfirmExitGame()；否则可以直接Application.Quit();
        }
        
        public void ConfirmHasExitDialog()
        {
            DHGameActivityUtil.ConfirmHasExitDialog();
        }
        
        
        private void ClickYesBtnForExitGame()
        {
            Application.Quit();
            //or
            //ConfirmExitGame();
        }

        #endregion
        
        /// <summary>
        /// 打开客服系统
        /// </summary>
        /// <param name="json">传入的参数(原生此处参数废弃)</param>
        public void OpenRNActivity(string json = "")
        {
            Usdk.CallService(Usdk.Customer.Open,"");
        }

        /// <summary>
        /// 初始化客服系统
        /// </summary>
        /// <param name="json"></param>
        public void InitRNActivity(string json = "")
        {
            Debug.Log("Removed, Usdk Auto Invoke");
        }

        /// <summary>
        /// 初始化社区
        /// </summary>
        /// <param name="json">传入的参数</param>
        public void InitSocial(string json = "")
        {
            Debug.Log("Removed, Usdk Auto Invoke");
        }
        
        /// <summary>
        /// 打开社区
        /// </summary>
        /// <param name="url">传入的参数</param>
        public void OpenSocial(string url = "")
        {
            if (string.IsNullOrEmpty(url))
            {
                Usdk.CallService(Usdk.Social.Open,"");
            }
            else
            {
                Dictionary<string, object> dic = new Dictionary<string, object>();
                dic.Add("url", url);
                string json = DHUtility.Json.ToJson(dic);
                Usdk.CallService(Usdk.Social.Open, json);
            }
        }

        /// <summary>
        /// 是否有红点
        /// </summary>
        /// <param name="json"></param>
        public void SocialHasNews(string json = "")
        {
            Usdk.CallService(Usdk.Social.IsRedPoint,"");
        }
        
        /// <summary>
        /// 关闭社区，回调
        /// </summary>
        private void OnCloseComplete()
        {
            Debug.Log("社区被关闭了。。。");
        }
        
    }
}