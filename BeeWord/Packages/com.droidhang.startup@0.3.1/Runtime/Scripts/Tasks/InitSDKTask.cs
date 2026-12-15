using Cysharp.Threading.Tasks;
using DH;
using DH.HotService;
using DH.HttpsDns;
using DH.NativeCore.Platform;
using DHFramework;
using UnityEngine;
using DHFramework.Localization;

namespace DH.Launch
{
    public class InitSDKTask : TaskBase
    {
        private string gameCode;
        
        public override async UniTask Start(TaskManager taskMgr, object userData)
        {
            base.Start(taskMgr, userData);

            if (userData is GameConfig config)
            {
                gameCode = config.GameCode;
            }
            
            await InitSdk();
        }

        private async UniTask InitSdk()
        {
            var startupConfig = StartupEntry.Instance.StartupConfig;
            
            UsdkConfig config = new UsdkConfig()
            {
                area = DnsArea.Global,
                gameCode = gameCode,
                gameName = startupConfig.GameName,
                language = Localization.GetCurrentLanguage(),
                channel = startupConfig.EnableRelease ? "Release" : "UnityDev",
                vsn = HotUpdateUtils.GetVersion()
            };
            
            var initSuccess = await Usdk.Init(config);

            if (!initSuccess)
            {
                Owner.OpenMessageBox(LanguageId.DialogTitle, LanguageId.ConfigError, ReStartTask, yesBtnText:LanguageId.Retry).Forget();
                DHLog.Error("[startup]SDK初始化失败");
                return;
            }
#if !UNITY_WEBGL && !WECHAT_MINI
            AttSystem.Init();
#else
            StartupEntry.ReportSceneToWeChat(1014, 0);
#endif
            SetResult(UserData);
            IsDone = true;
        }
    }
}