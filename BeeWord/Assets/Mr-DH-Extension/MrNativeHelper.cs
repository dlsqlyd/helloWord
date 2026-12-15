using System;
using System.Collections.Generic;
#if Mr_MiNi && UNITY_WEBGL
using DH;
using DH.Foundations.Event;
using DH.JsSDK;
using DH.NativeCore;
using DH.NativeCore.WebGL;
using DHFramework;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Scripting;
using WeChatWASM;
#endif

namespace DHMr
{
#if Mr_MiNi && UNITY_WEBGL
	public class MrNativeHelper : Singleton<MrNativeHelper>, INativeHelper
	{
		 /// <summary>
        /// 监听微信小游戏的生命周期函数：Show
        /// </summary>
        private Action<string> appShowEvent;
        
        /// <summary>
        /// 监听微信小游戏的生命周期函数：Hide
        /// </summary>
        private Action<string> appHideEvent;

        private GameObject targetGameObject;
        private GameObject Target
        {
            get
            {
                if (!targetGameObject)
                {
                    targetGameObject = GameObject.Find(nameof(EventServiceCallback));
                }

                return targetGameObject;
            }
        }

#if Mr_MiNi
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
#endif
        private static void CreateWxSDK()
        {
            EventNativeHelper.nativeHelper = MrNativeHelper.Instance;
        }
        
        #region INativeHelper

        public void CallNativeInit(string args, string callbackGameObject, string callbackFunc)
        {
            var config = DHUtility.Json.ToObject<UsdkConfig>(args);
            DHJsSDKManager.InitSDK(new InitArgs()
            {
                appid = DH.MiniGame.MrMini.LoginManager.Instance.WxAppid,
                game_version = config.vsn,
            }, (code, data) =>
            {
                if (code < 0)
                {
                    SendNativeCallback(NativeErrorCode.CODE_FAILED, $"code:{code}", data.ToString(), callbackFunc);
                }
                else
                {
                    WX.InitSDK((code) =>
                    {
                        SendNativeCallback(NativeErrorCode.CODE_SUCCEED, $"code:{code}", "", callbackFunc);
                    });
                }
            });
        }

        public void CallNativeUpdateInitData(string args)
        {

        }

        public void NativeSetConfigUrl(string config)
        {

        }

        public void NativeCreateRole(string roleInfo)
        {
            RoleInfo roleInfoObj = JsonConvert.DeserializeObject<RoleInfo>(roleInfo);
            var reportInfoArgs = CreateReportInfoArgs(roleInfoObj);
            reportInfoArgs.reportType = "creatRole";
#if UNITY_WEBGL && Mr_MiNi && !UNITY_EDITOR
            DHJsSDKManager.RoleCreateData(reportInfoArgs, (code, data) =>
            {
                Debug.Log($"ReportInfo NativeCreateRole result : {code}, {data}");
            });
#endif
        }

        public void NativeEnterGame(string roleInfo)
        {
            var reportInfoArgs = CreateReportInfoArgs();
            reportInfoArgs.reportType = "enterGame";
#if UNITY_WEBGL && Mr_MiNi && !UNITY_EDITOR
            DHJsSDKManager.RoleLoginData(reportInfoArgs, (code, data) =>
            {
                Debug.Log($"ReportInfo NativeEnterGame result : {code}, {data}");
            });
#endif
        }

        public void NativeLevelUp(string roleInfo)
        {
            var reportInfoArgs = CreateReportInfoArgs();
            reportInfoArgs.reportType = "updateRole";
#if UNITY_WEBGL && Mr_MiNi && !UNITY_EDITOR
            DHJsSDKManager.RoleLoginData(reportInfoArgs, (code, data) =>
            {
                Debug.Log($"ReportInfo NativeLevelUp result : {code}, {data}");
            });
#endif
        }

        private RoleInfoArgs CreateReportInfoArgs(RoleInfo roleInfoObj = null)
        {
            if (roleInfoObj == null)
            {
                roleInfoObj = DH.MiniGame.MrMini.LoginManager.Instance.GetRoleInfo();
            }
            
            RoleInfoArgs roleInfoArgs = new RoleInfoArgs
            {
                roleID = roleInfoObj.userId,
                serverID = roleInfoObj.sid,
                roleName = roleInfoObj.userName,
                roleLevel = roleInfoObj.level,
                roleVip = roleInfoObj.vip
            };

            return roleInfoArgs;
        }

        public void CallFuncWithCallback(string funcName, string args, string callbackGameObject, string callbackFunc)
        {
            switch (funcName)
            {
                case EventCall.Login:
                {
                    var loginManager = DH.MiniGame.MrMini.LoginManager.Instance;
                    loginManager.Login((int code, string data, string message) =>
                    {
                        SendNativeCallback(code, data, message, callbackFunc);
                    }, NativeLogin);
                    
                    break;
                }

                case EventCall.Logout:
                {
                    var loginManager = DH.MiniGame.MrMini.LoginManager.Instance;
                    loginManager.Logout((int code, string data, string message) =>
                    {
                        SendNativeCallback(code, data, message, callbackFunc);
                        DHJsSDKManager.LogOut();
                    });
                    break;
                }

                case EventCall.ExitSuccess:
                {
                    WX.ExitMiniProgram(new ExitMiniProgramOption()
                    {
                        complete = result =>
                        {
                            Debug.Log($"exit game complete.");
                        }
                    });
                    break;
                }

                case "CleanAllFileCache":
                {
                    WX.CleanAllFileCache();
                    break;
                }

                case "ChooseSystemMedia":
                {
                    ChooseSystemMedia(args, callbackFunc);
                    break;
                }

                default:
                {
                    SendNativeCallback(-1, "", $"Not support call {funcName}", callbackFunc);
                    break;
                }
            }
        }

        #region 使用微信的上传图片功能

        [Preserve]
        private class ChooseSystemMediaArgsInfo
        {
            /// <summary> 
            /// 最多可以选择的文件个数，不能超过9个
            /// </summary>
            public int count;

            /// <summary> 
            /// 仅对 mediaType 为 image 时有效，是否压缩所选文件
            /// </summary>
            public string[] sizeType;
            
            /// <summary> 
            /// 文件类型
            /// 可选值：
            /// - 'image': 只能拍摄图片或从相册选择图片;
            /// - 'video': 只能拍摄视频或从相册选择视频;
            /// - 'mix': 可同时选择图片和视频;
            /// </summary>
            public string[] sourceType;
            
            /// <summary> 
            /// 文件类型
            /// 可选值：
            /// - 'image': 只能拍摄图片或从相册选择图片;
            /// - 'video': 只能拍摄视频或从相册选择视频;
            /// - 'mix': 可同时选择图片和视频;
            /// </summary>
            public string[] mediaType;
        }

        private void ChooseSystemMedia(string args, string callbackFunc)
        {
            var argsInfo = JsonConvert.DeserializeObject<ChooseSystemMediaArgsInfo>(args);
            var sdkVersion = WxDeviceUtilityHelper.GetSDKVersion();
            int compareResult = WxDeviceUtilityHelper.CompareSDKVersion(sdkVersion, "2.23.0");
            if (compareResult >= 0)
            {
                ChooseMediaOption option = new ChooseMediaOption()
                {
                    count = argsInfo.count,
                    mediaType = argsInfo.mediaType,
                    sizeType = argsInfo.sizeType,
                    sourceType = argsInfo.sourceType,
                    success = delegate(ChooseMediaSuccessCallbackResult result)
                    {
                        string[] tempFilePaths = new string[result.tempFiles.Length];
                        for (int i = 0; i < tempFilePaths.Length; i++)
                        {
                            tempFilePaths[i] = result.tempFiles[0].tempFilePath;
                        }

                        var jsonData = JsonConvert.SerializeObject(tempFilePaths);

                        SendNativeCallback(NativeErrorCode.CODE_SUCCEED, jsonData, "", callbackFunc);
                    },
                    fail = delegate(GeneralCallbackResult result)
                    {
                        SendNativeCallback(NativeErrorCode.CODE_FAILED, "", result.errMsg, callbackFunc);
                    },
                };
                WX.ChooseMedia(option);
            }
            else
            {
                ChooseImageOption option = new ChooseImageOption()
                {
                    count = argsInfo.count,
                    sizeType = argsInfo.sizeType,
                    sourceType = argsInfo.sourceType,
                    success = delegate(ChooseImageSuccessCallbackResult result)
                    {
                        string[] tempFilePaths = new string[result.tempFiles.Length];
                        for (int i = 0; i < tempFilePaths.Length; i++)
                        {
                            tempFilePaths[i] = result.tempFilePaths[i];
                        }

                        var jsonData = JsonConvert.SerializeObject(tempFilePaths);

                        SendNativeCallback(NativeErrorCode.CODE_SUCCEED, jsonData, "", callbackFunc);
                    },
                    fail = delegate(GeneralCallbackResult result)
                    {
                        SendNativeCallback(NativeErrorCode.CODE_FAILED, "", result.errMsg, callbackFunc);
                    },
                };
                WX.ChooseImage(option);
            }
            
        }

        #endregion

        #region 获取微信玩家信息接口

        private const string WXUserInfoAuthKey = "DH_WXUserInfoAuthKey";
        
        /// <summary>
        /// 获取微信玩家头像、昵称信息的回调，isSuccess：是否成功，data：返回的参数json信息，errorMsg：失败时的错误信息
        /// </summary>
        public delegate void GetWxUserInfoComplete(bool isSuccess, DHWxUserInfo userInfo, string errorMsg);
        private GetWxUserInfoComplete getWxUserInfoCompleteCallback;
        private GetWxUserInfoComplete onUserInfoButtonTapComplete;
        private WXUserInfoButton wxUserInfoButton;
        
        
        /// <summary>
        /// https://developers.weixin.qq.com/minigame/dev/api/open-api/setting/wx.getSetting.html
        /// </summary>
        /// <param name="lang">显示用户信息的语言 可取（en,zh_CN,zh_TW）的一个</param>
        /// <param name="CompleteCallback">结果回调</param>
        public void GetWxUserInfo(string lang, GetWxUserInfoComplete CompleteCallback)
        {
            ///WX.GetSetting接口调用次数受限，缓存本地，减少调用次数： https://developers.weixin.qq.com/minigame/dev/guide/performance/api-frequency.html
            var infoJson = DHUnityUtil.PlayerPrefs.GetString(WXUserInfoAuthKey, "");
            if (!string.IsNullOrEmpty(infoJson))
            {
                var userInfo = JsonConvert.DeserializeObject<DHWxUserInfo>(infoJson);
                if (!string.IsNullOrEmpty(userInfo.avatarUrl) && !string.IsNullOrEmpty(userInfo.nickName))
                {
                    CompleteCallback?.Invoke(true, userInfo, "");
                    return;
                }
                
            }
            
            getWxUserInfoCompleteCallback = CompleteCallback;
            
            GetSettingOption settingOption = new GetSettingOption();
            settingOption.withSubscriptions = false;
            
            settingOption.success = delegate(GetSettingSuccessCallbackResult result)
            {
                if (result.authSetting.ContainsKey("scope.userInfo"))
                {
                    GetUserInfoOption userInfoOption = new GetUserInfoOption();
                    userInfoOption.lang = lang;
                    userInfoOption.success = delegate(GetUserInfoSuccessCallbackResult callbackResult)
                    {
                        var avatarUrl = callbackResult.userInfo.avatarUrl;
                        var nickName = callbackResult.userInfo.nickName;
                        DHWxUserInfo dhWxUserInfo = new DHWxUserInfo()
                        {
                            avatarUrl = avatarUrl,
                            nickName = nickName,
                        };
                        
                        SaveWxUserInfoToLocal(dhWxUserInfo);
                        
                        getWxUserInfoCompleteCallback?.Invoke(true, dhWxUserInfo, "");
                        getWxUserInfoCompleteCallback = null;
                    };
                    userInfoOption.fail = delegate(GeneralCallbackResult callbackResult)
                    {
                        getWxUserInfoCompleteCallback?.Invoke(false, null, callbackResult.errMsg);
                        getWxUserInfoCompleteCallback = null;
                    };

                    WX.GetUserInfo(userInfoOption);
                }
                else
                {
                    getWxUserInfoCompleteCallback?.Invoke(false, null, "no scope.userInfo");
                    getWxUserInfoCompleteCallback = null;
                }
            };

            settingOption.fail = delegate(GeneralCallbackResult result)
            {
                getWxUserInfoCompleteCallback?.Invoke(false, null, result.errMsg);
                getWxUserInfoCompleteCallback = null;
            };

            settingOption.complete = result =>
            {
                
            };

            WX.GetSetting(settingOption);
        }

        /// <summary>
        /// https://developers.weixin.qq.com/minigame/dev/api/open-api/setting/wx.getSetting.html
        /// </summary>
        /// <param name="x">x 左上角横坐标（以屏幕左上角为0）</param>
        /// <param name="y">y 左上角纵坐标（以屏幕左上角为0）</param>
        /// <param name="width">区域宽度</param>
        /// <param name="height">区域高度</param>
        /// <param name="lang">显示用户信息的语言 可取（en,zh_CN,zh_TW）的一个</param>
        /// <param name="CompleteCallback">结果回调</param>
        public void ShowUserInfoButton(int x, int y, int width, int height, string lang, GetWxUserInfoComplete CompleteCallback)
        {
            if (wxUserInfoButton != null)
            {
                return;
            }
            
            onUserInfoButtonTapComplete = CompleteCallback;
            
            wxUserInfoButton = WX.CreateUserInfoButton(x, y, width, height, lang, false);
            wxUserInfoButton.OnTap(OnUserInfoButtonTap);
            wxUserInfoButton.Show();
        }

        public void OffUserInfoButton()
        {
            wxUserInfoButton?.Hide();
            wxUserInfoButton?.OffTap();
            wxUserInfoButton?.Destroy();
            wxUserInfoButton = null;
        }

        private void OnUserInfoButtonTap(WXUserInfoResponse response)
        {
            //0为成功，非零为失败
            if (response.errCode == 0)
            {
                var avatarUrl = response.userInfo.avatarUrl;
                var nickName = response.userInfo.nickName;
                DHWxUserInfo dhWxUserInfo = new DHWxUserInfo()
                {
                    avatarUrl = avatarUrl,
                    nickName = nickName,
                };

                SaveWxUserInfoToLocal(dhWxUserInfo);

                onUserInfoButtonTapComplete?.Invoke(true, dhWxUserInfo, "");
            }
            else
            {
                onUserInfoButtonTapComplete?.Invoke(false, null, "");
            }

            onUserInfoButtonTapComplete = null;

            OffUserInfoButton();
        }

        private void SaveWxUserInfoToLocal(DHWxUserInfo dhWxUserInfo )
        {
            var infoJson = JsonConvert.SerializeObject(dhWxUserInfo);
            DHUnityUtil.PlayerPrefs.SetString(WXUserInfoAuthKey, infoJson);
            DHUnityUtil.PlayerPrefs.Save();
        }


        #endregion

        #region 微信接口接入

        /// <summary>
        /// 拉起Android支付
        /// </summary>
        /// <param name="isSandbox"></param>
        /// <param name="quantity"></param>
        /// <param name="payComplete"></param>
        private void RequestNativePay(Dictionary<string, object> args, Action<int, object> payComplete)
        {
            RequestPaymentArgs requestPaymentArgs = new RequestPaymentArgs()
            {
                productName = args["productName"].ToString(),
                productID = args["productID"].ToString(),
                money = args["money"].ToString(),
                roleID = args["roleID"].ToString(),
                roleName = args["roleName"].ToString(),
                roleLevel = args["roleLevel"].ToString(),
                serverName = args["serverName"].ToString(),
                serverID = args["serverID"].ToString(),
                cpOrderID = args["cpOrderID"].ToString(),
                notifyurl = args["notifyurl"].ToString(),
                extradata = args["extradata"].ToString(),
            };
            
            DHLog.Debug($"===> NativeWxPay : {JsonConvert.SerializeObject(requestPaymentArgs)}");
            
            DHJsSDKManager.Payment(requestPaymentArgs, payComplete);
        }

        /// <summary>
        /// 为了ios支付，从客服返回时，进行验单逻辑验证
        /// </summary>
        /// <param name="showCallback"></param>
        /// <param name="hideCallback"></param>
        private void AddToWxLifeCycle(Action<string> showCallback, Action<string> hideCallback)
        {
            appShowEvent = showCallback;
            appHideEvent = hideCallback;
            
            WX.OffShow(OnWxLifeCycleShow);
            WX.OffHide(OnWxLifeCycleHide);
            
            WX.OnShow(OnWxLifeCycleShow);
            WX.OnHide(OnWxLifeCycleHide);
        }

        private void OnWxLifeCycleShow(OnShowListenerResult result)
        {
            DHLog.Debug($"OnWxLifeCycleShow result : {JsonConvert.SerializeObject(result)}");
            appShowEvent?.Invoke(result.shareTicket);
        }
        
        private void OnWxLifeCycleHide(GeneralCallbackResult result)
        {
            DHLog.Debug($" OnWxLifeCycleHide result : {JsonConvert.SerializeObject(result)}");
            appHideEvent?.Invoke(result.errMsg);
        }

        #endregion

        #region 微信登录接口调用

        private void NativeLogin(Action<int, object> nativeWxLoginComplete)
        {
            DHJsSDKManager.Login(nativeWxLoginComplete);
        }

        #endregion

        #region 获取微信的冷启动参数

        private Dictionary<string,string> GetLaunchQueryOptions()
        {
            var options = WX.GetLaunchOptionsSync();
            return options.query;
        }

        #endregion

        #region 微信启动场景上报API

        private readonly HashSet<int> alreadyReportSceneIdSet = new HashSet<int>(10);
        
        [Preserve]
        private class WxReportSceneArgs
        {
            public int sceneId;
            public int costTimeMs;

            [Preserve]
            public WxReportSceneArgs()
            {
                
            }
        }
        
        private void ReportSceneToWeChat(string args)
        {
            if (string.IsNullOrEmpty(args))
            {
                return;
            }

            WxReportSceneArgs info = null;

            try
            {
                info = JsonConvert.DeserializeObject<WxReportSceneArgs>(args);
            }
            catch (Exception e)
            {
                DHLog.Error($"ReportSceneToWeChat Failed, {e.Message}");
            }
            
            if (info == null || info.sceneId < 1)
            {
                return;
            }
            
            if (alreadyReportSceneIdSet.Contains(info.sceneId))
            {
                return;
            }
            
            WX.ReportScene(new ReportSceneOption()
            {
                sceneId = info.sceneId,
                costTime = info.costTimeMs,
                success = ReportSceneSuccess,
                fail = ReportSceneFail,
            });
            
            alreadyReportSceneIdSet.Add(info.sceneId);
        }

        private void ReportSceneSuccess(ReportSceneSuccessCallbackResult result)
        {
            DHLog.Debug($"ReportSceneSuccess ===> {result.errMsg}");
        }

        private void ReportSceneFail(ReportSceneFailCallbackErr result)
        {
            DHLog.Debug($"ReportSceneFail ===> {result.errMsg}");
        }

        #endregion

        public string CallNativeMethodWithReturn(string funcName, string args = "")
        {
            switch (funcName)
            {
                case Usdk.Utility.GetUsdkId:
                {
                    return Usdk.GetApplicationIdentifier();
                }

                case Usdk.Utility.AppVersion:
                {
                    return Usdk.GetApplicationVersion();
                }

                case "ReportSceneToWeChat":
                {
                    ReportSceneToWeChat(args);
                    return "";
                }
            }
            
            return "";
        }

        public void SetupParams(INativePlatformChannel channel, UsdkConfig config)
        {
            var webglChannel = channel as WebGLChannelManager.WebGLChannel;

            DH.MiniGame.MrMini.LoginManager.Instance.SetupParameters(webglChannel);
        }
        
        public void SetupCommonHandler(Func<Dictionary<string, string>> clientInfo, Func<Dictionary<string, string>> gameInfo)
        {
            DH.MiniGame.MrMini.LoginManager.Instance.GetClientInfo = clientInfo;
            DH.MiniGame.MrMini.LoginManager.Instance.GetGameInfo = gameInfo;
        }

        public IPayStore CreatePayController()
        {
            var wxMiniPayStore = DH.MiniGame.MrMini.MiniPayController.Instance;
            wxMiniPayStore.SetWxMidasPaymentImpl(RequestNativePay, null, AddToWxLifeCycle);

            DHLog.Debug($"CreatePayController {nameof(DH.MiniGame.MrMini.MiniPayController)}");

            return wxMiniPayStore;
        }

        #endregion


        private void SendNativeCallback(int code, string data, string message, string callbackFunc)
        {
            var entity = new EventEntity()
            {
                method = callbackFunc,
                argsJson = new ArgsJsonEntity()
                {
                    statusCode = code,
                    data = data,
                    message = message,
                },
            };
            var jsonArgs = DHUtility.Json.ToJson(entity);
            var target = Target;
            // 用于保护Editor退出时报错问题
            if (!target)
            {
                return;
            }

            target.SendMessage("NativeNotifyCallback", jsonArgs, SendMessageOptions.DontRequireReceiver);
        }
	}

#endif
    
}