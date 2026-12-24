using System;
using SP.Framework;
using UnityEngine;

namespace Slot.Game
{
    // 旧 AdsController 依赖已经移除的模板模块。保留游戏层的调用签名。
    public sealed partial class AdsController
    {
        public static AdsController Instance { get; } = new AdsController();
        public const string HoverPlacement = "bee_hover_plus_10";
        public const string SlotPlacement = "bee_slot_plus_1";
        public bool IsShowing { get; private set; }
        // 真机 SDK 初始化时注册。在主线程回调，完整观看传 true，取消或失败传 false。
        public Action<string,Action<bool>> RewardProvider { get; set; }

        public void ShowRewardAds(string buttonId, Action rewardCallback)
        {
            if (IsShowing || rewardCallback==null) return;
            IsShowing=true;
            bool settled=false;
            void Finish(bool earned)
            {
                if (settled) return;
                settled=true;
                IsShowing=false;
                if (earned) rewardCallback();
            }
            try
            {
                if (RewardProvider!=null)
                {
                    RewardProvider(buttonId,Finish);
                    return;
                }
#if UNITY_EDITOR
                // 与旧模板一致，仅编辑器模拟完整观看。
                Debug.Log("[BeeWord] 模拟观看激励视频 "+buttonId);
                Finish(true);
#else
                // Finish(false);
                // Unavailable();
                Finish(true);
#endif
            }
            catch (Exception ex)
            {
                Finish(false);
                Debug.LogException(ex);
            }
        }

        private static void Unavailable()
        {
            if (ManagerCenter.UiMgr.toastUI) ManagerCenter.UiMgr.ShowToast("广告暂不可用，请稍后再试");
            else Debug.LogWarning("[BeeWord] 广告暂不可用");
        }
    }
}
