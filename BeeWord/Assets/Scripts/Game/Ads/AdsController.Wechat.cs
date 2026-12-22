#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using System.Collections.Generic;
using DHFramework;
using Slot.Config;
using Qd.Proto;
using SP.Framework;
#if WECHAT_MINI
using WeChatWASM;
#endif

namespace Slot.Game
{
    public partial class AdsController
    {
#if WECHAT_MINI

        private class CacheRewardItem
        {
            public WXRewardedVideoAd VideoAd;
            public bool Ready;
            public Action adsShowCallback;
        }
        
        public readonly List<string> AdsIdList = new List<string>()
        {
            "adunit-3e553a21e89f7922",
            "adunit-ccf3235a390c7f56",
        };
        
        //保存已经加载成功的广告id列表
        private Dictionary<string, CacheRewardItem> adsStatusDic = new Dictionary<string, CacheRewardItem>(); //广告缓存
        private string showingAdId = "";
        private long startTime = 0;

        private void InitForWechat()
        {
#if !UNITY_EDITOR
            foreach (var adsId in AdsIdList)
            {
                CreateRewardVideoAd(adsId);
            }
#endif
            
        }

        private void ClearForWechat()
        {
            adsStatusDic.Clear();
        }

        public void ShowRewardAdsForWechat(Action rewardCallback)
        {
            var showSuccess = false;
            var adsCount = AdsIdList.Count;

            for (int i = 0; i < adsCount; ++i)
            {
                var unitId = AdsIdList[0];
                AdsIdList.RemoveAt(0);
                AdsIdList.Add(unitId); //放到最后面去，避免一直播放第一个广告id
#if UNITY_EDITOR
                rewardCallback?.Invoke();
                showSuccess = true;
                break;
#else
                if (adsStatusDic.TryGetValue(unitId, out var cacheItem))
                {
                    if (cacheItem.Ready)
                    {
                        cacheItem.adsShowCallback = rewardCallback;
                        cacheItem.VideoAd?.Show();
                        showSuccess = true;
                        OnBeginShowAd(unitId);
                        break;
                    }
                    else
                    {
                        cacheItem.VideoAd?.Load();
                    }
                }
#endif
            }

            if (!showSuccess)
            {
                string str = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfAdLoading);
                ManagerCenter.UiMgr.ShowToast(str);
                PayController.Instance.SendLookAdvComplete();
            }
        }

        private void CreateRewardVideoAd(string unitId)
        {
            //激励视频广告组件是自动拉取广告并进行更新的。在组件创建后会拉取一次广告，用户点击 关闭广告 后会去拉取下一条广告。
            var ad = WX.CreateRewardedVideoAd(new WXCreateRewardedVideoAdParam()
            {
                adUnitId = unitId,
                multiton = true
            });
            
            ad.OnLoad((res) =>
            {
                DHLog.Debug($"[ad] onload callbackId:{res.callbackId} and unitId:{unitId}");
                if (adsStatusDic.TryGetValue(unitId, out var cacheItem))
                {
                    cacheItem.Ready = true;
                }
            });
            
            ad.OnError((WXADErrorResponse res)=>
            {
                DHLog.Debug($"[ad] OnError errCode:{res.errCode}, callbackId:{res.callbackId} and unitId:{unitId}");
                
                switch (res.errCode)
                {
                    case 1004:
                        ManagerCenter.UiMgr.ShowToast("无合适的广告");
                        break;
                    default:
                        var tip = $"播放广告失败，请稍候再试. 错误码: {res.errCode}";
                        ManagerCenter.UiMgr.ShowToast(tip);
                        break;
                }
                
                //发生错误就重新load一下
                if (adsStatusDic.TryGetValue(unitId, out var cacheItem))
                {
                    cacheItem.Ready = false;
                }

                if (unitId.Equals(showingAdId))
                {
                    UploadAdData(0);
                }
            });
            
            ad.OnClose((res) =>
            {
                DHLog.Debug($"[ad] OnClose callbackId:{res.callbackId} and unitId:{unitId}");
                
                //激励视频广告组件是自动拉取广告并进行更新的。在组件创建后会拉取一次广告，用户点击 关闭广告 后会去拉取下一条广告。
                if (res.isEnded)
                {
                    if (adsStatusDic.TryGetValue(unitId, out var cacheItem))
                    {
                        cacheItem.Ready = false;
                        cacheItem.adsShowCallback?.Invoke();
                        cacheItem.adsShowCallback = null;
                    }
                }

                if (unitId.Equals(showingAdId))
                {
                    UploadAdData(res.isEnded ? 1 : 0);
                }
            });
            
            adsStatusDic.TryAdd(unitId, new CacheRewardItem()
            {
                VideoAd = ad,
                Ready = false,
                adsShowCallback = null,
            });
        }

        private void OnBeginShowAd(string adId)
        {
            showingAdId = adId;
            startTime = GameUtils.GetClientUTCTime();
        }
        
        private void UploadAdData(int status)
        {
#if Mr_MiNi
            GameCenter.MrAdapter.UploadAdData(showingAdId, status, startTime, GameUtils.GetClientUTCTime());
#endif
            showingAdId = "";
        }
#endif
    }
}
#endif  // [disabled]
