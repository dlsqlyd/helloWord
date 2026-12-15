using System;
using System.Collections.Generic;
using DH.NativeCore;
using DH.NativeCore.Platform;
using UnityEngine;
using UnityEngine.UI;

namespace DH.Tests.Runtime
{
    public class ULoginTest : MonoBehaviour, IULoginListener
    {
        public GameObject startLoginUI;
        public GameObject logoutUI;

        public Text inGameInfo;

        public InputField baseUrl;
        
        [Header("Property")]
        public ScrollRect propertyItems;
        public GameObject propertyItemPrefab;
        private List<LoginPropertyName> preparePropertyName = new List<LoginPropertyName>();

        private void Start()
        {
            //Dictionary<string, string> gameInfo = new Dictionary<string, string>();
            //gameInfo["channel"] = "test";
            //gameInfo["language"] = "CN";
            //gameInfo["game_cd"] = "1004";
            //ULogin.Initialize("https://ulogin-vsn.dhgames.cn:18080", gameInfo); //https://ulogin-vsn.dhgames.cn:18080  http://10.0.240.19:8080
            ULogin.SetULoginListener(this);
            
            startLoginUI.SetActive(true);
            logoutUI.SetActive(false);

            InitPropertyItems();
        }

        public void FacebookLogin()
        {
            inGameInfo.text = "";
            
            ULogin.Login(LoginType.Facebook);
        }

        public void GoogleLogin()
        {
            inGameInfo.text = "";
            
            ULogin.Login(LoginType.Google);
        }

        public void GuestLogin()
        {
            inGameInfo.text = "";
            
            ULogin.Login(LoginType.Guest);
        }

        /// <summary>
        /// 测试时使用，accountId使用游戏的accountId
        /// </summary>
        public void AccountIdLogin()
        {
            int accountId = 12234;
            ULogin.AccountIDLogin(accountId);
        }

        public void BindThirdFacebook()
        {
            inGameInfo.text = "";
            
            ULogin.Bind(LoginType.Facebook);
        }
        
        public void BindThirdGoogle()
        {
            inGameInfo.text = "";
            
            ULogin.Bind(LoginType.Google);
        }

        public void Logout()
        {
            inGameInfo.text = "";
            
            ULogin.Logout();
        }
        
        #region IULoginListener

        public void LoginComplete(LoginType loginType, ULoginResult result, string loginInfoJson)
        {
            if (result == ULoginResult.Success)
            {
                startLoginUI.SetActive(false);
                logoutUI.SetActive(true);
            }
            
            Debug.Log($"==> {ULogin.GetLoginType()} {ULogin.VisitorBindPlat()}");
            
            inGameInfo.text = $"LogoutComplete : LoginType = {loginType}, result = {result}, msg = {loginInfoJson}";
        }

        public void LogoutComplete(LoginType loginType, ULoginResult result, string msg)
        {
            if (result == ULoginResult.Success)
            {
                startLoginUI.SetActive(true);
                logoutUI.SetActive(false);
            }
            
            Debug.Log($"==> {ULogin.GetLoginType()} {ULogin.VisitorBindPlat()}");
            
            inGameInfo.text = $"LogoutComplete : LoginType = {loginType}, result = {result}, msg = {msg}";
        }

        public void BindComplete(ULoginResult result, string msg)
        {
            Debug.Log($"==> {ULogin.GetLoginType()} {ULogin.VisitorBindPlat()}");
            
            inGameInfo.text = $"BindComplete : result = {result}, msg = {msg}";
        }
        
        #endregion

        #region Property Change

        private void InitPropertyItems()
        {
            var item = CreateLoginPropertyNameItem();
            item.ItemName.text = "dhid";
            item.ItemValue.text = DeviceUtility.GetOnceDroidHangIDForInstall();
            preparePropertyName.Add(item);

            item = CreateLoginPropertyNameItem();
            item.ItemName.text = "channel";
            item.ItemValue.text = "";
            preparePropertyName.Add(item);
            
            item = CreateLoginPropertyNameItem();
            item.ItemName.text = "bundle_id";
            item.ItemValue.text = Application.identifier;
            preparePropertyName.Add(item);
        }

        private LoginPropertyName CreateLoginPropertyNameItem()
        {
            var newGameObj = Instantiate(propertyItemPrefab) as GameObject;
            newGameObj.transform.SetParent(propertyItems.content);
            newGameObj.transform.localScale = Vector3.one;
            newGameObj.transform.localRotation = Quaternion.identity;
            
            var loginPropertyName = newGameObj.GetComponent<LoginPropertyName>();
            loginPropertyName.owner = this;
            return loginPropertyName;
        }

        public void AddNewPropertyItem()
        {
            var item = CreateLoginPropertyNameItem();
            preparePropertyName.Add(item);
        }

        public void RemovePropertyItem(LoginPropertyName item)
        {
            preparePropertyName.Remove(item);
            
            item.transform.SetParent(null);
            Destroy(item.gameObject);
        }

        public void FilterAllPropertyItem()
        {
#if UNITY_EDITOR || MANAGED_DEVICEINFO
            Dictionary<string, string> gameInfo = new Dictionary<string, string>();
            foreach (var item in preparePropertyName)
            {
                DeviceUtility.deviceTestInfoDic[item.ItemName.text] = item.ItemValue.text;
                if (item.ItemName.text == "channel" || item.ItemName.text == "language")
                {
                    gameInfo[item.ItemName.text] = item.ItemValue.text;
                }
            }

            if (!string.IsNullOrEmpty(baseUrl.text))
            {
                //ULogin.Initialize(baseUrl.text, gameInfo);    //Usdk内部自动调用
            }
#endif
        }

        #endregion
        
    }
}