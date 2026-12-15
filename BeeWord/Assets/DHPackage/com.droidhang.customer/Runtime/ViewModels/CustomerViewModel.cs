using System;
using System.Collections.Generic;
#if BEEWORD_DH_ONLINE
using System.Net.Sockets;
#endif
using System.Security.Cryptography;
using System.Text;
using Cysharp.Threading.Tasks;
using DH.Customer.Model;
#if BEEWORD_DH_ONLINE
using DH.Log;
#endif
#if BEEWORD_DH_ONLINE
using DH.NativeCore;
#endif
using DH.UIFramework.Commands;
using DH.UIFramework.Observables;
using DHFramework;
using UnityEngine;
#if BEEWORD_DH_ONLINE
using UnityEngine.Networking;
#endif
using UnityEngine.Scripting;

namespace DH.Customer
{
    public partial class CustomerViewModel : ObservableObject
    {
        [Preserve]
        internal class UnreadResponse
        {
            public int unreadCount;
        }
        
        private static long requestId = 0;
        
#if BEEWORD_DH_ONLINE
        private CustomerNetworkManager networkManager;
#endif
        private ICustomerAdapter adapter;
        private bool loading;
        private FormConfig formConfig;
        private WorkRecordItemModel currentWorkRecord;
        private SubmitFormItemModel submitFormItemModel = new SubmitFormItemModel();
        private ObservableList<FormItemModel> formItemModels = new ObservableList<FormItemModel>();
        private ObservableList<WorkRecordItemModel> workRecordItemModels = new ObservableList<WorkRecordItemModel>();

        private string token;
        private bool canSubmitForm;
        private string httpAddress;
        private string redPointAddress;
        private bool loadingForms;
#if BEEWORD_DH_ONLINE
        private UsdkConfig initInfo;
#endif
#if BEEWORD_DH_ONLINE
        private RoleInfo roleInfo;
#endif

        public bool Loading
        {
            get => loading;
            private set
            {
                if (!Set(ref loading, value))
                {
                    return;
                }

                adapter.ShowLoading(loading);
            }
        }

        public string CustomerTips => adapter.GetTipContent(UCustomer18NConfig.CustomerTips);

        public SubmitFormItemModel SubmitFormItemModel => submitFormItemModel;

        public FormConfig FormConfig
        {
            get => formConfig;
            private set => Set(ref formConfig,value);
        }
        
        
        public ObservableList<FormItemModel> FormItemModels => formItemModels;

        public bool LoadingForms
        {
            get => loadingForms;
            set => Set(ref loadingForms,value);
        }

        public ObservableList<WorkRecordItemModel> WorkRecordItemModels => workRecordItemModels;

        public WorkRecordItemModel CurrentWorkRecord
        {
            get => currentWorkRecord;
            set => Set(ref currentWorkRecord,value);
        }

        public async UniTask Init(ICustomerAdapter customerAdapter)
        {
#if BEEWORD_DH_ONLINE
            token = GenerateToken();
            adapter = customerAdapter;
            networkManager = new CustomerNetworkManager();
            initInfo = DHFramework.DHUtility.Json.ToObject<UsdkConfig>(Usdk.UsdkInfoJson);
            roleInfo = DHFramework.DHUtility.Json.ToObject<RoleInfo>(Usdk.RoleInfoJson);
            var loginCenterConfig = Usdk.LoginCenterConfigDic;
            var address = loginCenterConfig["aics_ws_addr"].ToString();
            var httpUrl = loginCenterConfig["aics_http_addr"];
            httpAddress = $"{httpUrl}/dh_aics_gate/work/history";
            redPointAddress = $"{httpUrl}/dh_aics_gate/work/unread_comment_num";
            networkManager.Init(address,customerAdapter,token);
            await UniTask.CompletedTask;
#else
            adapter = customerAdapter;
            await UniTask.CompletedTask;
#endif
        }

        public async UniTask<bool> CheckRedPoint()
        {
#if BEEWORD_DH_ONLINE
            var req = new getCommentHistoryReq()
            {
                BundleId = Usdk.CallFunction("Utils_getUsdkId", ""),
                Game = initInfo.gameName,
                Page = 1,
                PageSize = 15,
                RoleId = roleInfo.userId,
                Sid = roleInfo.sid
            };
          
            string requestArgsJson = Newtonsoft.Json.JsonConvert.SerializeObject(req,SnakeCaseConverterSetting.Default);

            using (var request = CustomerUtil.CreatePost(redPointAddress,requestArgsJson))
            {
                var result = await request.SendWebRequest();
                if (result.result != UnityWebRequest.Result.Success)
                {
                    adapter.LogError($"Load work forms history failed with {result.error}");
                    adapter.Toast(UCustomer18NConfig.LoadHistoryFailed);
                    return false;
                }

                var jsonData = result.downloadHandler.text;
                if (string.IsNullOrEmpty(jsonData))
                {
                    adapter.LogError($"Load work forms history failed with empty result");
                    adapter.Toast(UCustomer18NConfig.LoadHistoryFailed);
                    return false;
                }
                try
                {
                    var data =
                        Newtonsoft.Json.JsonConvert.DeserializeObject<UnreadResponse>(request.downloadHandler.text,SnakeCaseConverterSetting.Default);
                    return data?.unreadCount > 0;
                }
                catch (Exception e)
                {
                    adapter.LogError($"Load work forms history failed with deserialize failed with exception: {e}");
                    adapter.Toast(UCustomer18NConfig.LoadHistoryFailed);
#if BEEWORD_DH_ONLINE
                    ULogClient.ReportError("Customer","LoadHistory",e.ToString());
#endif
                }
            }

            return false;
#else
            return false;
#endif
        }

        public void OpenCustomer()
        {
            OpenCustomerInternal().Forget();
        }

        public void CloseCustomer()
        {
            CloseCustomerDlg();
        }

        public void CloseSubmitDlg()
        {
            adapter.CloseDlg(UCustomerUIKey.CustomerFormDlg);
        }

        public void CloseCustomerDlg()
        {
            adapter.CloseDlg(UCustomerUIKey.CustomerDlg);
#if BEEWORD_DH_ONLINE
            networkManager.Close();
#endif
        }

        public void CloseSubmitRecordDlg()
        {
            adapter.CloseDlg(UCustomerUIKey.CustomerFormRecordDlg);
        }
        
        public void Shutdown()
        {
#if BEEWORD_DH_ONLINE
            networkManager.Release();
#endif
        }

        private async UniTask<wsResp> Sync()
        {
#if BEEWORD_DH_ONLINE
            var req = new wsMsgInfo()
            {
                Cmd = "sync",
                Data = new wsMsgInfo.Types.Data()
                {
                    Game = initInfo.gameName,
                    BundleId = Usdk.CallFunction(Usdk.Utility.GetUsdkId,string.Empty),
                    Sid = roleInfo.sid,
                    RoleId = roleInfo.userId,
                    Language = initInfo.language,
                    Vip = roleInfo.vip,
                    Ico = roleInfo.avatar,
                    Name = roleInfo.userName,
                    Time =  DHUtility.GetGameTime(DHUtility.TicksType.S).ToString(),
                    MsgNum = 0,
                    ReqId = (requestId++).ToString()
                },
                Token = token
            };

            return await networkManager.Send(req);
#else
            return null;
#endif
        }
        
        
        public void Update(float elapseSeconds, float realElapseSeconds)
        {
#if BEEWORD_DH_ONLINE
            networkManager.Update(elapseSeconds,realElapseSeconds);
#endif
        }
        
        private async UniTask<bool> WaitUserConfirmRetry()
        {
            var message = adapter.GetTipContent(UCustomer18NConfig.ConnectFailed);
            var cts = new UniTaskCompletionSource<bool>();
            adapter.OpenMessageDlg((result) =>
            {
                cts.TrySetResult(result);
            },message);
            return await cts.Task;
        }

        private async UniTask<bool> WaitUserConfirmRetry(wsResp resp)
        {
            var message = adapter.GetTipContent(UCustomer18NConfig.SendMsgFailed);
            if (!string.IsNullOrEmpty(resp?.Data?.Errmsg))
            {
#if BEEWORD_DH_ONLINE
                ULogClient.ReportError("Customer","SendMsg",resp?.Data.Errmsg);    
#endif
            }
            
            var cts = new UniTaskCompletionSource<bool>();
            adapter.OpenMessageDlg((result) =>
            {
                cts.TrySetResult(result);
            },message);
            return await cts.Task;
        }
        
        public void OpenSubmitForm()
        {
            if (!canSubmitForm)
            {
                adapter.Toast(UCustomer18NConfig.AlreadySubmit);
                return;
            }
            
            adapter.OpenDlg(UCustomerUIKey.CustomerFormDlg,this);
        }

        public void SubmitForm()
        {
            SubmitFormAsync().Forget();
        }

        private void OnOpenWorkRecordDetail(WorkRecordItemModel model)
        {
            CurrentWorkRecord = model;
            adapter.OpenDlg(UCustomerUIKey.CustomerFormRecordDlg,this);
        }
        
        private async UniTaskVoid OpenCustomerInternal()
        {
#if BEEWORD_DH_ONLINE
            adapter.OpenDlg(UCustomerUIKey.CustomerDlg,this);
            Loading = true;
            if (!await DoTaskWithUserConfirm(networkManager.Connect))
            {
                return;
            }
            
            adapter.Debug("Connected");
            wsResp rsp = await DoTaskWithUserConfirm(Sync);
            if (rsp == null)
            {
                return;
            }

            canSubmitForm = rsp.Data.ChatMsg.Count == 0;
            LoadHistoryAsync().Forget();
            rsp = await DoTaskWithUserConfirm(GetFormInfo);
            if (rsp == null)
            {
                return;
            }

            submitFormItemModel.Question = rsp.Data.Question;
            GenerateFormModels(rsp);
#else
            adapter.Toast(UCustomer18NConfig.ConnectFailed);
#endif
        }

        private async UniTaskVoid LoadHistoryAsync()
        {
#if BEEWORD_DH_ONLINE
            var req = new getCommentHistoryReq()
            {
                BundleId = Usdk.CallFunction("Utils_getUsdkId", ""),
                Game = initInfo.gameName,
                Page = 1,
                PageSize = 15,
                RoleId = roleInfo.userId,
                Sid = roleInfo.sid
            };
          
            string requestArgsJson = Newtonsoft.Json.JsonConvert.SerializeObject(req,SnakeCaseConverterSetting.Default);

            using (var request = CustomerUtil.CreatePost(httpAddress,requestArgsJson))
            {
                var result = await request.SendWebRequest();
                if (result.result != UnityWebRequest.Result.Success)
                {
                    adapter.LogError($"Load work forms history failed with {result.error}");
                    adapter.Toast(UCustomer18NConfig.LoadHistoryFailed);
                    return;
                }
                
                var jsonData = result.downloadHandler.text;
                if (string.IsNullOrEmpty(jsonData))
                {
                    adapter.LogError($"Load work forms history failed with empty result");
                    adapter.Toast(UCustomer18NConfig.LoadHistoryFailed);
                    return;
                }
                try
                {
                    var data =
                        Newtonsoft.Json.JsonConvert.DeserializeObject<getCommentHistoryResp>(request.downloadHandler.text,SnakeCaseConverterSetting.Default);
                    if (data == null || data?.Errno != 0)
                    {
#if BEEWORD_DH_ONLINE
                        ULogClient.ReportError("Customer","LoadHistory",data?.Errmsg ?? "Unknown error");
#endif
                        adapter.LogError($"Load work forms history failed with error {data?.Errmsg}");
                        adapter.Toast(UCustomer18NConfig.LoadHistoryFailed);
                        return;
                    }

                    var comments = data.ChatMsg;
                    workRecordItemModels.Clear();
                    var maxCount = comments.Count;
                    List<CommentInfo> replyComments = new List<CommentInfo>();
                    for(int index = 0;index < maxCount;index++)
                    {
                        var comment = comments[index];
                        if (comment.RecvType == (int)ReceiveType.Customer)
                        {
                            replyComments.Add(comment);
                        }
                        else
                        {
                            var itemModel = new WorkRecordItemModel(replyComments, comment);
                            workRecordItemModels.Add(itemModel);
                            itemModel.OpenDetailCmd = new RelayCommand(() => OnOpenWorkRecordDetail(itemModel));
                            replyComments.Clear();
                        }
                    }
                }
                catch (Exception e)
                {
                    adapter.LogError($"Load work forms history failed with deserialize failed with exception: {e}");
                    adapter.Toast(UCustomer18NConfig.LoadHistoryFailed);
#if BEEWORD_DH_ONLINE
                    ULogClient.ReportError("Customer","LoadHistory",e.ToString());
#endif
                }
            }
#else
            return;
#endif
        }

        private void GenerateFormModels(wsResp rsp)
        {
            var json = rsp.Data.Question;
            var models = Newtonsoft.Json.JsonConvert.DeserializeObject<List<FormItemModel>>(json,SnakeCaseConverterSetting.Default);
            FormItemModels.Clear();
            FormItemModels.AddRange(models);
            
            FormConfig = Newtonsoft.Json.JsonConvert.DeserializeObject<FormConfig>(rsp.Data.Config,SnakeCaseConverterSetting.Default);
        }

        private async UniTask<bool> DoTaskWithUserConfirm(Func<UniTask<bool>> handler)
        {
            bool rsp;
            while (true)
            {
                Loading = true;
                rsp = await handler.Invoke();
                Loading = false;
                if (rsp)
                {
                    break;
                }
                
                var result = await WaitUserConfirmRetry();
                if (!result)
                {
                    CloseCustomer();
                    return false;
                }
            }

            return rsp;
        }
        
        private async UniTask<wsResp> DoTaskWithUserConfirm(Func<UniTask<wsResp>> handler)
        {
            wsResp rsp;
            while (true)
            {
                Loading = true;
                rsp = await handler.Invoke();
                Loading = false;
                if (rsp?.Data.Errno == 0)
                {
                    break;
                }
                
                var result = await WaitUserConfirmRetry(rsp);
                if (!result)
                {
                    CloseCustomer();
                    return null;
                }
            }

            return rsp;
        }

        private async UniTask<wsResp> GetFormInfo()
        {
#if BEEWORD_DH_ONLINE
            var req = new wsMsgInfo()
            {
                Cmd = "form_info",
                Data = new wsMsgInfo.Types.Data()
                {
                    ReqId = (requestId++).ToString()
                },
                Token = token
            };
            
            return await networkManager.Send(req);
#else
            return null;
#endif
        }

        private async UniTask<bool> UploadImages()
        {
            if (submitFormItemModel.PictureExplain.Count == 0)
            {
                return true;
            }

            return false;
        }

        private async UniTaskVoid SubmitFormAsync()
        {
#if BEEWORD_DH_ONLINE
            Loading = true;
            var req = new wsMsgInfo()
            {
                Cmd = "player_comment",
                Data = new wsMsgInfo.Types.Data()
                {
                    Comment = submitFormItemModel.GetMsgJson(formConfig),
                    MsgType = "form",
                    ReqId = (requestId++).ToString()
                },
                Token = token
            };
            var rsp = await networkManager.Send(req);
            if (rsp?.Data.Errno == 0)
            {
                adapter.Debug($"Submit message success");
            }
            else
            {
                adapter.Debug($"Submit message failed with {rsp?.Data.Errmsg}");
            }
            CloseSubmitDlg();
            Loading = false;
            adapter.Toast(adapter.GetTipContent(UCustomer18NConfig.SubmitSuccess));
#else
            adapter.Toast(UCustomer18NConfig.ConnectFailed);
#endif
        }
        
        private async UniTaskVoid UploadImage()
        {
#if BEEWORD_DH_ONLINE
            var req = new wsMsgInfo()
            {
                Cmd = "cos_temp_token",
                Data = new wsMsgInfo.Types.Data(),
                Token = token,
            };
            
            var rsp = await networkManager.Send(req);
            var url = rsp.Data.TokenInfo.PutUrl;
            var accessKeyId = rsp.Data.TokenInfo.Cred.TempSecretId;
            var accessKeySecret = rsp.Data.TokenInfo.Cred.TempSecretKey;
            var unixNow = DHUtility.GetGameTime(DHUtility.TicksType.S);
            var unixEnd = unixNow + 2000;
            var signKey = GetHMAC($"{unixNow};{unixEnd}",accessKeySecret);
            
            var date = DateTime.Now.ToString("ddd, dd MMM yyy HH':'mm':'ss 'GMT'");
            var verb = "PUT";
            var bucketName = "aics-file-1253910622";
            var objectName = "testtool/test.png";
            var canonicalizedResource = $"/{bucketName}/{objectName}";
            var signData = $"{verb}{date}{canonicalizedResource}";
            var signature = CustomerViewModel.GetHMACBase64(signData, accessKeySecret);
            var authorization = $"OSS {accessKeyId}:{signature}";
            var data = System.IO.File.ReadAllBytes("GameAssets/UI/Image/announcement/announcement_banner.png");
            var request = UnityWebRequest.Put(url,data);
            request.SetRequestHeader("Authorization",authorization);
            request.SetRequestHeader("Content-Length",data.Length.ToString());
            var result = await request.SendWebRequest();
            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(request.error);
            }
            else
            {
                Debug.Log("upload file success");
            }
#else
            return;
#endif
        }
    }
}