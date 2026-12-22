using System;
using Cysharp.Threading.Tasks;
using DH;
using DH.ComponentUI;
#if BEEWORD_DH_ONLINE
using DH.Launch;
#endif
#if BEEWORD_DH_ONLINE
using DH.Log;
#endif
#if BEEWORD_DH_ONLINE
using DH.NativeCore;
#endif
#if BEEWORD_DH_ONLINE
using DH.NativeCore.Platform;
#endif
using DHFramework;
using Google.Protobuf;
using SP.Framework;
using SP.Base;
using Slot.Data;
using Qd.Proto;
using UnityEngine;
using TMPro;
using Slot.Config;
using UnityEngine.Scripting;
using BGame.Battle;
using DH.Config;
using BGame.Battle.Client;
#if WECHAT_MINI
using WeChatWASM;
#endif

namespace Slot.Game
{
    public class LoginController : BaseController<LoginController>
    {
        public const string LoginUIPath = "prefabs/ui/login/login_ui.prefab";

        public bool IsLogoutSDK { get; set; }
        public int CurrentAccountId { get; private set; }

#if BEEWORD_DH_ONLINE
        private LoginListener loginListener;
#endif
        private string curDhToken;
        private TaskContainer taskContainer = new TaskContainer();
        private InitNetTask initNetTask = new InitNetTask();
        private int configSid;
        private int createHeroSid;
        private bool isInit = false;
        private const int LoadingConfigEndProgress = 60;
        private const int LoadingWaitSyncProgress = 68;
        private const int LoadingSyncDoneProgress = 80;
        private const int LoadingBeforeSceneProgress = 84;
        private const int LoadingSceneDoneProgress = 90;
        private const int LoadingMainUiDoneProgress = 95;
        private const int LoadingStartGameProgress = 98;
        private const int LoadingCompleteProgress = 100;

        [Preserve]
        public LoginController() { }

        public override void InitController()
        {
#if BEEWORD_DH_ONLINE
            if (loginListener == null)
                loginListener = new LoginListener();
            ULogin.SetULoginListener(loginListener);
#endif
            // CustomerController.Instance.CheckNews();
        }

        public override void InitEventListener()
        {
            if (isInit)
                return;
            isInit = true;
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspAccountAuth, HandleAccountAuth);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspCreateRole, HandleRspCreateRole);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspLoginRole, HandleRspLoginRole);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSync, HandleSync);
        }

        public override void RemoveEventListener()
        {
            isInit = false;
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspAccountAuth, HandleAccountAuth);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspCreateRole, HandleRspCreateRole);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspLoginRole, HandleRspLoginRole);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSync, HandleSync);
        }

        public void OpenLoginUI(Action<LoginUI> callback = null)
        {
            // DHFramework.DHLog.Debug($"[Laucher] OpenLoginUI: {Time.time}");
            ManagerCenter.UiMgr.OpenUI<LoginLoadingUI>("prefabs/ui/login/login_loading_ui.prefab", callback);
            ManagerCenter.SceneMgr.ChangeScene<MainScene>("main_scene.unity", (scene) =>
            {
                
            }); 
            RETime.Instance.CreateSchedule(() =>
            {
                ManagerCenter.UiMgr.OpenUI<GamemainUI>("prefabs/ui/gamemain/gamemain_ui.prefab", callback);
            }, 2.5f);
            //todo 不加载登陆界面
            // 1、大楷加载界面（2-3秒）动画
            //2、加载后进入main场景 大楷gamemainui
        }

        /// <summary>
        /// 登录Sdk
        /// </summary>
        /// <param name="loginType"></param>
#if BEEWORD_DH_ONLINE
        public void LoginSdk(LoginType loginType)
        {
            initNetTask.SetConnectEvent(OnNetworkConnectResult);

            ManagerCenter.UiMgr.netWaittingUI.Show(false);

            RELog.Log($"[Login] LoginSdk {loginType}");
            loginListener.SetLoginCallback((loginResult, token) =>
            {
                if (LoginResult(loginResult))
                {
                    curDhToken = token;

                    BeginConnectNetwork();
                }
                else
                {
                    if (ManagerCenter.UiMgr.GetUI(LoginUIPath) is LoginUI loginUI)
                    {
                        loginUI.OnLoginSdkFail();
                    }
                }
            });

            ULogin.Login(loginType);
        }
#endif

        /// <summary>
        /// 登出
        /// </summary>
        /// <param name="logoutSdk">是否需要登录Usdk</param>
        /// <param name="callback">完成回调</param>
        public void Logout(bool logoutSdk, Action callback)
        {
#if BEEWORD_DH_ONLINE
            if (logoutSdk)
            {
                IsLogoutSDK = true;
                loginListener.SetLogoutCallback(loginResult =>
                {
                    if (LoginResult(loginResult))
                    {
                        CurrentAccountId = 0;
                        DataCenter.LoginData.Reset();
                        callback?.Invoke();
                    }
                });

                ULogin.Logout();
            }
            else
#endif
            {
                DataCenter.LoginData.Reset();
                callback?.Invoke();
                CurrentAccountId = 0;
            }
        }

        /// <summary>
        /// 登录选择的服务器
        /// </summary>
        public void LoginGame()
        {
            ManagerCenter.UiMgr.netWaittingUI.Show(false);
            if (DataCenter.LoginData.IsHasRoleInCurrentServer())
            {
                SendLoginRole();
            }
            else
            {
                SendCreateRole();
            }
        }

#if BEEWORD_DH_ONLINE
        public RoleInfo CreateUsdkRoleInfo()
        {
            var serverInfo = DataCenter.LoginData.GetCurrentServerItem();
            var role = DataCenter.LoginData.GetRoleInCurrentServer();
            var roleInfo = DataCenter.RoleData.CurRole;

            return new RoleInfo
            {
                accountId = role.account.ToString(),
                sessionId = ULogClient.Instance.ClientSessionID,
                sid = serverInfo.sid.ToString(),
                serverName = serverInfo.name,
                userId = roleInfo.Id.ToString(),
                userName = roleInfo.Name,
                level = "0", //DataCenter.CharacterDataHub.Lv.ToString(), TODO
                vip = roleInfo.Vexp.ToString(),
                avatar = roleInfo.Logo.ToString(),
                token = curDhToken,
            };
        }
#endif

        #region 消息处理函数

        private void HandleAccountAuth(IMessage message)
        {
            var data = message as RspAccountAuth;
            if (data.Errno == 0)
            {
                CurrentAccountId = data.Accountid;
#if BEEWORD_DH_ONLINE
                StartupEntry.Instance.SendULogEvent("2100210009", "acct_login_end");
#endif
                SendServersAndRoles();
            }
            else
            {
                RELog.LogError($"[Login] RspAccountAuth error : {data.Errno}");
                ManagerCenter.UiMgr.netWaittingUI.Close();

                string content = "网络连接失败，请重新尝试";
                var boxParam = new MessageBoxParam(content, MessageBoxType.OkOnly, null);
                ManagerCenter.UiMgr.ShowMessageBox(boxParam);
            }
        }

#if BEEWORD_DH_ONLINE
        private void HandleServersAndRoles(RspServers data)
        {
            ManagerCenter.UiMgr.netWaittingUI.Close();

            if (data.errno != 0)
            {
                string content = "网络连接失败，请重新尝试";
                var boxParam = new MessageBoxParam(content, MessageBoxType.OkOnly, null);
                ManagerCenter.UiMgr.ShowMessageBox(boxParam);
                return;
            }

            if (data.servers.Length == 0)
            {
                string content = "获取的服务器列表为空";
                var boxParam = new MessageBoxParam(content, MessageBoxType.OkOnly, null);
                ManagerCenter.UiMgr.ShowMessageBox(boxParam);

                return;
            }

            DataCenter.LoginData.HandleServersAndRoles(data);
            UComponentUI.Instance.Init(new GameComponentUIAdapter());

            if (ManagerCenter.UiMgr.GetUI(LoginController.LoginUIPath) is LoginUI loginUI)
            {
                loginUI.OnGetServersAndRoles();
            }
        }
#endif

        private void HandleRspCreateRole(IMessage message)
        {
            var data = message as RspCreateRole;

            if (data != null && data.Errno == 0)
            {
#if BEEWORD_DH_ONLINE
                DataCenter.LoginData.SaveRole2CurrentServer(new DH.NativeCore.RoleDigest
                {
                    account = CurrentAccountId,
                    roleId = data.RoleId,
                    name = data.Name
                });
#endif

                RoleCreate();
                SendLoginRole();
            }
            else
            {
                var errorMsg = $"[Login]创建角色失败: 错误码：{data.Errno}\n错误信息：{data.Errmsg}";
                RELog.LogError(errorMsg);
                ManagerCenter.UiMgr.netWaittingUI.Close();
                var errorMsg2 = "服务器维护";//ConfigCenter.GetGlobalString(GlobalLanguageId.ConfServerCode18);;
                var boxParam = new MessageBoxParam(errorMsg2, MessageBoxType.OkOnly, null);
                ManagerCenter.UiMgr.ShowMessageBox(boxParam);
            }
        }

        private void HandleRspLoginRole(IMessage message)
        {
            var data = message as RspLoginRole;
            if (data.Errno == 0)
            {
                DataCenter.LoginData.SaveCurrentServerId();
                OnLoginSuccess();
            }
            else
            {
                GameUtils.ShowServerCode(RspGameMsg.RspLoginRole, data.Errno);
                //RELog.LogError($"[Login] RspLoginRole error : {data.Errno}");
                //ManagerCenter.UiMgr.ShowToast("server is being maintained");
                ManagerCenter.UiMgr.netWaittingUI.Close();
            }
        }

        private void HandleSync(IMessage message)
        {
            ManagerCenter.UiMgr.UpdateLoading(LoadingSyncDoneProgress);
            ManagerCenter.UiMgr.CloseUI(LoginUIPath);
            // 支付初始化
            PayController.Instance.Initialize();
            //广告初始化
            AdsController.Instance.InitLoadRewardAds();
            // Usdk进入游戏
#if BEEWORD_DH_ONLINE
            var info = CreateUsdkRoleInfo();
            Usdk.RoleEnterGame(info);
            // init 聊天
            DH.UChat.UChat.Instance.Init(new GameChatAdapter()).Forget();
#endif
            SkillController.Instance.InitController();
            FirstTopUpController.Instance.NeedCheckLoginPopUp = true;

            RoleInfoController.Instance.SendRoleInfo(DataCenter.RoleData.CurRole.Id);
            //GuardsController.Instance.SendReqSyncRankEnterPage();
            //ToparenaController.Instance.SendSyncTopArena(false, false);

            ShopController.Instance.SendNormalShopSync();

            GuildController.Instance.SendGuildSync(false);
            if (GameUtils.CheckModuleIsOpen((int)FunctionType.Guild))
            {
                GuildController.Instance.SendGuildBossRank();
            }

            ActivityController.Instance.SendSyncAfterLogin();

            // 天赋数据同步
            TalentController.Instance.SendTalentSync();
            // 武器数据同步
            WeaponController.Instance.SendWeaponSync();
            // 竞技场数据同步
            ArenaController.Instance.SyncArenaData();
            // 世界boss数据同步
            WorldBossController.Instance.SendWorldBossSync();

            GuideController.Instance.ReloadGuideData();
            EquipController.Instance.RefreshHeroEquipEntryRedPoint();

            // 进入主场景
            ManagerCenter.UiMgr.UpdateLoading(LoadingBeforeSceneProgress);
            RETime.Instance.AddDelayOneFrame(GoMainScene);
        }

        public void GoMainScene()
        {
            //GameUtils.StartWatchTime(1, "===>>>>场景加载开始");
            ManagerCenter.SceneMgr.ChangeScene<MainScene>("main_scene.unity", (scene) =>
            {
                //GameUtils.StopWatchTime(1, "===>>>>场景加载结束");
                ManagerCenter.UiMgr.UpdateLoading(LoadingSceneDoneProgress);
                RELog.Log("==>>【open main scene Ok】");
#if BEEWORD_DH_ONLINE
                StartupEntry.Instance.SendULogEvent("2100210005", "scene");
#endif

                // 序幕
                // var isShowFirstStory = ChapterStoryController.Instance.IsShowFirstStory(); // 是否打开序幕
                // if (isShowFirstStory)
                // {
                //     ManagerCenter.UiMgr.UpdateLoading(LoadingCompleteProgress);
                //     ChapterStoryController.Instance.OpenFirstStoryUI(() => OpenMainUI(false));
                // }
                // else 
                // {
                //     OpenMainUI(true);
                // }
                OpenMainUI(true);
            });


            void OpenMainUI(bool showLoading)
            {
                bool shouldUpdateLoading = showLoading;
                if (shouldUpdateLoading)
                {
                    ManagerCenter.UiMgr.UpdateLoading(LoadingCompleteProgress);
                    shouldUpdateLoading = false;
                }

                MainController.Instance.Open(false,isLogin: true, (ui) =>
                {
                    //GameUtils.StopWatchTime(2, "===>>>>主界面打开完成");
                    if (shouldUpdateLoading)
                    {
                         ManagerCenter.UiMgr.UpdateLoading(LoadingMainUiDoneProgress);
                    }

                    GameEvent.BattleContainer.TriggerEvent<bool, bool>(BattleEventType.BattleRest, true, false);
                    if (shouldUpdateLoading)
                    {
                        ManagerCenter.UiMgr.UpdateLoading(LoadingStartGameProgress);
                    }
                    createHeroSid = RETime.Instance.CreateSchedule(() =>
                    {
                        RETime.Instance.UnSchedule(createHeroSid);
                        if (shouldUpdateLoading)
                        {
                            ManagerCenter.UiMgr.UpdateLoading(LoadingCompleteProgress);
                        }
                    }, 1, true);
                });
            }
        }

        #endregion

        #region LoginResult

#if BEEWORD_DH_ONLINE
        private bool LoginResult(ULoginResult loginResult)
        {
            if (loginResult == ULoginResult.Success)
            {
                return true;
            }

            if (loginResult == ULoginResult.Cancel)
            {
                LogError(loginResult, "登录取消");
                return false;
            }

            if (loginResult == ULoginResult.Failed)
            {
                LogError(loginResult, "登录失败");
                return false;
            }

            if (loginResult == ULoginResult.NetworkRequestError)
            {
                LogError(loginResult, "网络请求错误");
                return false;
            }

            if (loginResult == ULoginResult.BindInvalidThirdType)
            {
                LogError(loginResult, "绑定无效的第三种类型");
                return false;
            }

            if (loginResult == ULoginResult.ServerResponseError)
            {
                LogError(loginResult, "服务器响应错误");
                return false;
            }

            LogError(loginResult, $"登录错误码:{loginResult}");
            return false;
        }
#endif

#if BEEWORD_DH_ONLINE
        private void LogError(ULoginResult errorCode, string errorInfo)
        {
            ManagerCenter.UiMgr.netWaittingUI.Close();

            RELog.LogError($"[Login] errorCode:{errorCode}\n LogError:{errorInfo}");

            var boxParam = new MessageBoxParam(errorInfo, MessageBoxType.OkOnly, null);
            ManagerCenter.UiMgr.ShowMessageBox(boxParam);
        }
#endif

        #endregion

        private void BeginConnectNetwork()
        {
            if (ManagerCenter.NetMgr.IsConnect)
            {
                OnNetworkConnectResult(true);
            }
            else
            {
                ManagerCenter.UiMgr.netWaittingUI.Show(false);
                taskContainer.ClearTask();
                taskContainer.AddTask(initNetTask);
                ManagerCenter.TaskMgr.AddContainer(taskContainer);
                taskContainer.RunTask();
            }
        }

        /// <summary>
        /// 登录了sdk后要先连接网络，连接成功后调用此函数
        /// </summary>
        private void OnNetworkConnectResult(bool success)
        {
            if (!success)
            {
                ManagerCenter.UiMgr.netWaittingUI.Close();
                ManagerCenter.NetMgr.Close();

                string content = "网络连接失败，请重新尝试";
                var boxParam = new MessageBoxParam(content, MessageBoxType.OkOnly, BeginConnectNetwork);
                ManagerCenter.UiMgr.ShowMessageBox(boxParam);
                return;
            }

            initNetTask.SetConnectEvent(null);
            SendAccountAuth();
        }

        /// <summary>
        /// 登录帐号
        /// </summary>
        private void SendAccountAuth()
        {
            ManagerCenter.UiMgr.netWaittingUI.Show(false);
            ClientInfo info = CreateClientInfo();

            DHLog.Debug($"[Login] SendAccountAuth info.Adid: {info.Adid}, info.Idfv:{info.Adid}, info.AppsflyerId:{info.AppsflyerId}");
            DHLog.Debug($"[Login] info language：{info.Language}");
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqAccountAuth, new ReqAccountAuth
            {
                Token = ByteString.CopyFromUtf8(curDhToken),
                Client = info,
#if BEEWORD_DH_ONLINE
                ClusterType = Usdk.RspFullCfg.cluster_type
#endif
            });
        }

        /// <summary>
        /// 生成客户端信息
        /// </summary>
        /// <returns></returns>
        private ClientInfo CreateClientInfo()
        {
            return new ClientInfo
            {
#if BEEWORD_DH_ONLINE
                Adid = DeviceUtility.GetGoogleAdvertisingID(),
                Idfv = DeviceUtility.GetIDFV(),
                Dhid = DeviceUtility.GetShuMeiDroidHangID(),
                Imei = DeviceUtility.GetIMEI(),
                AndroidId = DeviceUtility.GetAndroidId(),
                AppsflyerId = DeviceUtility.GetAppflyerID(),
                DeviceToken = DeviceUtility.GetGoogleDeviceToken(),
                MacAddress = DeviceUtility.GetMacAddress(),
                DeviceModel = DeviceUtility.GetDeviceModel(),
                DviceName = DeviceUtility.GetDeviceName(),
                OsVersion = DeviceUtility.GetOS(),
                Language = DeviceUtility.GetLanguage(),
                NetworkType = DeviceUtility.GetNetworkType().ToString(),
                Reserved2 = DeviceUtility.GetOAID(),
                BundleId = DeviceUtility.GetBundleId(),
                Country = DeviceUtility.GetCountry(),
                AppVersion = DeviceUtility.GetAppVersionName(),
                Platform = DeviceUtility.GetPlatform(),
#endif
                Channel = "UnityDev",
                Att = "",
                SubPackage = "",
#if BEEWORD_DH_ONLINE
                ClientSessionId = DH.Log.ULogClient.Instance.ClientSessionID, //BI日志前后端串连标识
#endif
#if UNITY_EDITOR
#elif Mr_MiNi
                Openid = DH.MiniGame.MrMini.LoginManager.Instance.OpenId,
                Openkey = $"plain_{DH.MiniGame.MrMini.LoginManager.Instance.SessionKey}",
                MrInfo = new MaoErInfo()
                {
                    GameCode = DH.MiniGame.MrMini.LoginManager.MrGameCode,
                    Platform = "wxGame",
                    MrUid = DH.MiniGame.MrMini.LoginManager.Instance.UserId,
                },
#endif
            };
        }

        private void SendServersAndRoles()
        {
            RELog.Log($"[Login] ReqServersAndRoles");
#if BEEWORD_DH_ONLINE
            Usdk.GetServerListCallback(HandleServersAndRoles);
#endif
        }

        /// <summary>
        /// 创建角色
        /// </summary>
        private void SendCreateRole()
        {
            var createRole = new ReqCreateRole
            {
                Logo = 0,
                Name = "",
                Sid = DataCenter.LoginData.CurrentServerId,
            };

            RELog.Log($"[Login] SendCreateRole： {DataCenter.LoginData.CurrentServerId}");

            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqCreateRole, createRole);
        }

        public void RoleCreate()
        {
#if BEEWORD_DH_ONLINE
            var serverInfo = DataCenter.LoginData.GetCurrentServerItem();
            var role = DataCenter.LoginData.GetRoleInCurrentServer();
            var info = new RoleInfo
            {
                accountId = role.account.ToString(),
                sessionId = role.sid.ToString(),
                sid = serverInfo.sid.ToString(),
                serverName = serverInfo.name,
                userId = role.roleId.ToString(),
                userName = role.name,
                level = role.exp.ToString(),
                vip = role.vexp.ToString(),
                avatar = role.logo.ToString(),
                token = curDhToken,
            };

            Usdk.RoleCreated(info);
#endif
        }

        /// <summary>
        /// 登录角色
        /// </summary>
        private void SendLoginRole()
        {
#if BEEWORD_DH_ONLINE
            RELog.Log($"[Login] SendLoginRole");
            var role = DataCenter.LoginData.GetRoleInCurrentServer();

            if (role == null)
            {
                RELog.LogError($"[Login] SendLoginRole error : role or server is null");
                return;
            }

            var loginRole = new ReqLoginRole
            {
                RoleId = role.roleId,
                Logicid = DataCenter.LoginData.CurrentServerId,
            };

            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqLoginRole, loginRole);
#endif
        }

        /// <summary>
        /// 角色登录成功即表示可以进入游戏了
        /// </summary>
        private void OnLoginSuccess()
        {
            SendSync();
        }

        private void SendSync()
        {
            ManagerCenter.UiMgr.netWaittingUI.Close();

#if !UNITY_EDITOR && (WECHAT_MINI || Mr_MiNi)
        WX.TriggerGC();
#endif
            LoadBattleObjsAndConfig(() =>
            {
                ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSync, new ReqSync());
            });
        }

        public void SetServerStatusText(uint status, TextMeshProUGUI tmp)
        {
            /// 0 维护 1 流畅 2 拥挤 3 爆满
            switch (status)
            {
                case 0:
#if UNITY_WEBGL || WECHAT_MINI
                    tmp.text = "维护";
#else
                    tmp.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfLogin1);
#endif
                    ColorUtility.TryParseHtmlString("#E1E8EF", out Color color);
                    tmp.color = color;
                    break;
                case 1:
#if UNITY_WEBGL || WECHAT_MINI
                    tmp.text = "流畅";
#else
                    tmp.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfLogin2);
#endif
                    ColorUtility.TryParseHtmlString("#79D420", out Color color1);
                    tmp.color = color1;
                    break;
                case 2:
#if UNITY_WEBGL || WECHAT_MINI
                    tmp.text = "拥挤";
#else
                    tmp.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfLogin3);
#endif
                    ColorUtility.TryParseHtmlString("#FBBF49", out Color color2);
                    tmp.color = color2;
                    break;
                case 3:
#if UNITY_WEBGL || WECHAT_MINI
                    tmp.text = "爆满";
#else
                    tmp.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfLogin4);
#endif
                    ColorUtility.TryParseHtmlString("#FF4D2F", out Color color3);
                    tmp.color = color3;
                    break;
            }
        }

        public string GetServerStatusSprite(uint status)
        {
            switch (status)
            {
                case 0:
                    return "login_status_4";
                case 1:
                    return "login_status_1";
                case 2:
                    return "login_status_2";
                case 3:
                    return "login_status_3";
            }

            return "";
        }

        public void LoadBattleObjsAndConfig(Action action)
        {
            ManagerCenter.UiMgr.InitLoading(GetRollLoginText());
            if (GameCenter.LoadFlag > 0)
            {
                ManagerCenter.UiMgr.UpdateLoading(LoadingWaitSyncProgress);
                action.Invoke();
                return;
            }

            int configCount = ConfigCenter.Configs.Count;
            int loadedCount = 0;
            LoadConfigs(() =>
            {
                loadedCount++;
                ManagerCenter.UiMgr.UpdateLoading(Mathf.FloorToInt(loadedCount / (float)configCount * LoadingConfigEndProgress + 0.0001f));
            }, () =>
            {
                ManagerCenter.UiMgr.UpdateLoading(LoadingWaitSyncProgress);
                action.Invoke();
                GameCenter.LoadFlag = 1;
            });



            //            if (GameCenter.LoadFlag > 0)
            //            {
            //                action.Invoke();
            //                return;
            //            }
            //            int configCount = ConfigCenter.Configs.Count;
            //            int loadedCount = 0;
            //#if UNITY_WEBGL || WECHAT_MINI
            //            ManagerCenter.UiMgr.InitLoading("正在爬上恐龙背......");
            //#else
            //            ManagerCenter.UiMgr.InitLoading(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfLoginText));
            //#endif
            //            LoadConfigs(() =>
            //                {
            //                    loadedCount++;
            //                     RELog.LogError($"==>>【loading ui】  totalCount = {configCount}    loadedCount  = {loadedCount}");
            //                    ManagerCenter.UiMgr.UpdateLoading(Mathf.FloorToInt((float)loadedCount / (float)configCount * 100f * 0.5f + 0.0001f));
            //                }, 
            //                () =>
            //                {
            //                    RELog.Log($"==>>【loading cfg finish】  加载完成");
            //                    ManagerCenter.UiMgr.UpdateLoading(50);
            //                    action.Invoke();
            //                    GameCenter.LoadFlag = 1;
            //                });
        }
        
        private string GetRollLoginText()
        {
            ConstCfg rollCfg = ConfigCenter.ConstCfgColl?.GetDataById((int)ConstCfgId.ConfLoginTextRoll);
            if (rollCfg == null || string.IsNullOrEmpty(rollCfg.ValueString))
            {
                return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfLoginText);
            }

            string[] languageIds = rollCfg.ValueString.Split('|');
            int index = UnityEngine.Random.Range(0, languageIds.Length);
            return ConfigCenter.GetGlobalString(languageIds[index].Trim());
        }

        private void LoadConfigs(Action onLoadOne, Action onLoadEnd)
        {
            ClearConfigSid();

            int loadedCount = 0;
            int total = ConfigCenter.Configs.Count;

            configSid = RETime.Instance.CreateSchedule(() =>
            {
                for (int i = 0; i < 2; i++)
                {
                    ConfigCenter.Configs[loadedCount].Load();
                    onLoadOne?.Invoke();
                    loadedCount++;
                    if (loadedCount >= total)
                    {
                        loadedCount = total;
                        break;
                    }
                }

                if (loadedCount == total)
                {
                    //ClearConfigSid();
                    if (configSid > 0)
                    {
                        RETime.Instance.UnSchedule(configSid);
                        configSid = 0;
                    }
                    onLoadEnd?.Invoke();
                }
            }, 0, true);



            /*    ClearConfigSid();
                int loadedCount = 0;
                int total = ConfigCenter.Configs.Count;

    #if UNITY_WEBGL || WECHAT_MINI
                var list = ConfigCenter.Configs;
                foreach (var cfg in list)
                {
                    cfg.LoadAsyncWithCallback(() =>
                    {
                        loadedCount++;
                        onLoadOne?.Invoke();

                        if (loadedCount == total)
                        {
                            if (configSid > 0)
                            {
                                RETime.Instance.UnSchedule(configSid);
                                configSid = 0;
                            }
                            onLoadEnd?.Invoke();
                        }
                    });
                }
    #else
                configSid = RETime.Instance.CreateSchedule(() =>
                {
                    // Debug.Log($"===load cfg {loadedCount} / {ConfigCenter.Configs.Count}");
                    ConfigCenter.Configs[loadedCount].LoadAsyncWithCallback(() =>
                    {
                        loadedCount++;
                        onLoadOne?.Invoke();

                        if (loadedCount == total)
                        {
                            if (configSid > 0)
                            {
                                RETime.Instance.UnSchedule(configSid);
                                configSid = 0;
                            }
                            onLoadEnd?.Invoke();
                        }
                    });   
                }, 0, true);
    #endif   */
        }

        private void ClearConfigSid()
        {
            if (configSid > 0)
            {
                RETime.Instance.UnSchedule(configSid);
                configSid = 0;
            }

        }

    }
}
