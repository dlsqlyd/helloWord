#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using System.Collections.Generic;
using DH;
#if BEEWORD_DH_ONLINE
using DH.Log;
#endif
using DHFramework;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Framework;
using UnityEngine;
using UnityEngine.Scripting;

namespace Slot.Game
{
    public partial class AdsController : BaseController<AdsController>
    {
        [Preserve]
        public AdsController() { }

#if !UNITY_WEBGL && !WECHAT_MINI
        #region json 序列化/反序列化所用的对象。字段不做规范化

        public class AdsParam : IReference
        {
            public string advertising_type;
            public string advertising_id;
            public string button_id;
            public string placements;

            public void Clear()
            {
            }
        }

        public class DataInMsg
        {
            public string advertising_type;
            public string advertising_id;
            public string method_name;
        }

        public class RetMsg
        {
            public int statusCode;
            public string data;
            public string message;
        }

        #endregion

        private enum AdsStatus
        {
            Loading = 1, //加载中
            Loaded = 2, //已加载
        }

        public readonly List<string> AdsIdList = new List<string>()
        {
#if UNITY_IOS
            //"ca-app-pub-3940256099942544/1712485313" //测试id
            "ca-app-pub-1022820009422209/3968130160",
            "ca-app-pub-1022820009422209/9122138512"
#else
            //"ca-app-pub-3940256099942544/6978759866" //测试id
            "ca-app-pub-1022820009422209/3454784956",
            "ca-app-pub-1022820009422209/5941347496"
#endif
        };

        private readonly string LogTag = "ad";
        private readonly string placements = "[\"SLOT_IOS-3622001\"]";

        //保存已经加载成功的广告id列表
        private Dictionary<string, AdsStatus> adsStatusDic = new Dictionary<string, AdsStatus>(); //记录加载中或已加载好的Ads
        private Dictionary<string, Action> adsShowCallbackDic = new Dictionary<string, Action>();
        private Dictionary<string, float> adsShowTimeDic = new Dictionary<string, float>(); //记录当前显示的广告开始的时间
#endif
        public bool IsOpenAds = true;
        public override void InitController()
        {
#if !UNITY_WEBGL && !WECHAT_MINI
            IsOpenAds = true;
            // 监听加载广告
#if BEEWORD_DH_ONLINE
            Usdk.Subscribe("Advertising_addAdCallback", OnAddAdResult);
#endif
            // 监听展示广告
#if BEEWORD_DH_ONLINE
            Usdk.Subscribe("Advertising_showAdCallback", OnShowAdResult);
#endif
#else
            IsOpenAds = true;
            InitForWechat();
#endif
        }

        public override void ClearController()
        {
#if !UNITY_WEBGL && !WECHAT_MINI
            //取消绑定监听
#if BEEWORD_DH_ONLINE
            Usdk.Unsubscribe("Advertising_addAdCallback", OnAddAdResult);
#endif
#if BEEWORD_DH_ONLINE
            Usdk.Unsubscribe("Advertising_showAdCallback", OnShowAdResult);
#endif
#else
            ClearForWechat();
#endif
        }

        /// <summary>
        /// 加载广告
        /// </summary>
        /// <param name="adsIdList">广告位id列表</param>
        public void InitLoadRewardAds()
        {
#if !UNITY_WEBGL && !WECHAT_MINI
            foreach (var adsId in AdsIdList)
            {
                LoadRewardAds(adsId);
            }
#endif
        }

        public void SendLookAd()
        {
            var data = new ReqLookAdv();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqLookAdv, data);
        }

        /// <summary>
        /// 展示广告
        /// </summary>
        /// <param name="buttonId">激励点位，自定义字符串</param>
        /// <param name="rewardCallback">给奖励的回调</param>
        public void ShowRewardAds(string buttonId, Action rewardCallback)
        {
#if !UNITY_WEBGL && !WECHAT_MINI
            SendLookAd();
            // 判断是否有免广告特权
            if (DataCenter.MonthCardData.AdCardIsBuy)
            {
                rewardCallback?.Invoke();
                return;
            }
            
            var showSuccess = false;
            var adsCount = AdsIdList.Count;
            Action cb = () =>
            {
                PayController.Instance.SendLookAdvComplete();
                rewardCallback.Invoke();
            };
            
            
            for (int i = 0; i < adsCount; ++i)
            {
                var adsId = AdsIdList[0];
                AdsIdList.RemoveAt(0);
                AdsIdList.Add(adsId); //放到最后面去，避免一直播放第一个广告id

                if (ShowRewardAds(adsId, buttonId, cb))
                {
                    showSuccess = true;
                    break;
                }
            }

            if (!showSuccess)
            {
                // string str = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfAdLoading);
                // ManagerCenter.UiMgr.ShowToast(str);
            }
#else
            if (!IsOpenAds)
            {
                rewardCallback?.Invoke();
                return;
            }
            ShowRewardAdsForWechat(rewardCallback);
#endif
        }

        /// <summary>
        /// 加载广告
        /// </summary>
        /// <param name="adsId">广告位id</param>
        private void LoadRewardAds(string adsId)
        {
#if !UNITY_WEBGL && !WECHAT_MINI
            if (adsStatusDic.ContainsKey(adsId))
            {
                DHLog.Debug($"[Ads]LoadRewardAds {adsId} is loading");
                return;
            }

            DHLog.Debug($"[Ads]LoadRewardAds begin load {adsId}");
            adsStatusDic.Add(adsId, AdsStatus.Loading);

            AdsCallService(adsId, "Advertising_addAd");
#endif
        }
#if !UNITY_WEBGL && !WECHAT_MINI
        /// <summary>
        /// 展示广告
        /// </summary>
        /// <param name="adsId">广告位id</param>
        /// <param name="buttonId">激励点位，自定义字符串</param>
        /// <param name="rewardCallback">给奖励的回调</param>
        private bool ShowRewardAds(string adsId, string buttonId, Action rewardCallback)
        {
            DHLog.Debug($"[Ads]ShowRewardAds for {adsId}");

#if UNITY_EDITOR
            rewardCallback?.Invoke();
#else
            if (!adsStatusDic.ContainsKey(adsId) || adsStatusDic.TryGetValue(adsId, out var status) && status != AdsStatus.Loaded)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips51));
                LoadRewardAds(adsId); //没有加载过需要重新加载
                return false;
            }

            adsStatusDic.Remove(adsId);
            ManagerCenter.UiMgr.netWaittingUI.Show();

            if (adsShowCallbackDic.ContainsKey(adsId))
            {
                adsShowCallbackDic[adsId] = rewardCallback;
            }
            else
            {
                adsShowCallbackDic.Add(adsId, rewardCallback);
            }

            if (adsShowTimeDic.ContainsKey(adsId))
            {
                adsShowTimeDic[adsId] = Time.realtimeSinceStartup;
            }
            else
            {
                adsShowTimeDic.Add(adsId, Time.realtimeSinceStartup);
            }

            AdsCallService(adsId, "Advertising_showAd", buttonId);
#endif
            return true;
        }

        private void AdsCallService(string adsId, string serviceName, string buttonId = "")
        {
            var param = ReferencePool.Acquire<AdsParam>();
            param.advertising_id = adsId;
            param.advertising_type = "reward";
            param.button_id = buttonId;
            param.placements = placements;

            var paramJson = DHUtility.Json.ToJson(param);
#if BEEWORD_DH_ONLINE
            Usdk.CallService(serviceName, paramJson);
#endif
            ReferencePool.Release(param);
        }

        private void OnShowAdsFinish(string adsId)
        {
            ManagerCenter.UiMgr.netWaittingUI.Close();

            adsShowCallbackDic.Remove(adsId);
            adsShowTimeDic.Remove(adsId);
            LoadRewardAds(adsId);
        }

        #region 监听回调

        public void OnAddAdResult(string msg)
        {
            DHLog.Debug($"[Ads]OnAddAdResult: {msg}");

            try
            {
                var ret = DHUtility.Json.ToObject<RetMsg>(msg);
                var data = DHUtility.Json.ToObject<DataInMsg>(ret.data);
                var adsId = data.advertising_id;

                if (ret.statusCode == 0)
                {
                    if (!adsStatusDic.ContainsKey(adsId))
                    {
                        adsStatusDic.Add(adsId, AdsStatus.Loaded);
                    }
                    else
                    {
                        adsStatusDic[adsId] = AdsStatus.Loaded;
                    }
                }
                else
                {
                    if (adsStatusDic.ContainsKey(adsId))
                    {
                        adsStatusDic.Remove(adsId);
                    }
                }
            }
            catch (Exception e)
            {
                adsStatusDic.Clear();
#if BEEWORD_DH_ONLINE
                ULogClient.ReportError(LogTag, "OnAddAdResult", $"[Ads] OnAddAdResult {e.Message}\n{e.StackTrace}");
#endif
                DHLog.Error($"[Ads] OnAddAdResult {e.Message}\n{e.StackTrace}");
            }
        }

        private void OnShowAdResult(string msg)
        {
            DHLog.Debug($"[Ads]OnShowAdResult: {msg}");

            try
            {
                var ret = DHUtility.Json.ToObject<RetMsg>(msg);
                var data = DHUtility.Json.ToObject<DataInMsg>(ret.data);
                var adsId = data.advertising_id;
                var methodName = data.method_name;

                if (ret.statusCode == 0)
                {
                    if (methodName == "onEarnedReward" && adsShowCallbackDic.TryGetValue(adsId, out var callback))
                    {
                        callback?.Invoke();
                        adsShowCallbackDic.Remove(adsId);
                    }
                    else if (methodName == "onAdClosed")
                    {
                        if (adsShowCallbackDic.TryGetValue(adsId, out callback) && 
                            adsShowTimeDic.TryGetValue(adsId, out var beginTime) && Time.realtimeSinceStartup - beginTime > 30)
                        {
                            var debugStr = $"[Ads] {adsId}超过30秒没有收到 onEarnedReward, 手动给奖励 ";
                            DHLog.Debug(debugStr);
                            
                            callback?.Invoke();
#if BEEWORD_DH_ONLINE
                            ULogClient.ReportError(LogTag, "OnShowAdResult", debugStr);
#endif
                        }
                        
                        OnShowAdsFinish(adsId);
                    }
                }
                else
                {
                    // ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfAdLoading2)); // 播放广告失败，请稍候再试

                    OnShowAdsFinish(adsId);
                }
            }
            catch (Exception e)
            {
                ManagerCenter.UiMgr.netWaittingUI.Close();
                adsShowCallbackDic.Clear();
                DHLog.Error($"[Ads] OnShowAdResult {e.Message}\n{e.StackTrace}");
#if BEEWORD_DH_ONLINE
                ULogClient.ReportError(LogTag, "OnShowAdResult", $"[Ads] OnShowAdResult {e.Message}\n{e.StackTrace}");
#endif
            }
        }

        #endregion
#endif
    }
}
#endif  // [disabled]
