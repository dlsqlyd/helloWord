#if BEEWORD_DH_ONLINE
using DH.HotService;
#endif
#if BEEWORD_DH_ONLINE
using DH.Launch;
#endif
#if BEEWORD_DH_ONLINE
using DH.NativeCore;
#endif
// using Slot.Data;  // 已删除
using SP.Framework;
// using Qd.Proto;  // 已删除
using Google.Protobuf;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Slot.Game
{
    public class LoginLoadingUI : BaseUI
    {
        /// <summary>进度条 0 → 1 的动画时长（秒）</summary>
        private const float ProgressDuration = 2.5f;
        /// <summary>进度走满后再停留多久关闭界面（秒）</summary>
        private const float CloseDelay = 0.5f;

        public override bool ExitGame => true;
        public override bool PlaySound => false;
        public TextMeshProUGUI version;
        public Transform year;
        public Image progress;

        private float elapsedTime;
        private bool isFinished;

        public override void Init()
        {
            ResetProgress();
        }

        public override void Refresh()
        {
            ManagerCenter.SoundMgr.PlayLoginBgm();
            ResetProgress();
        }

        private void ResetProgress()
        {
            elapsedTime = 0f;
            isFinished = false;
            if (progress != null)
            {
                progress.fillAmount = 0f;
            }
        }

        private void Update()
        {
            if (isFinished || closed || progress == null)
                return;

            elapsedTime += Time.unscaledDeltaTime;

            // 2.5 秒内把进度从 0 线性推到 1（0% → 100%）
            progress.fillAmount = Mathf.Clamp01(elapsedTime / ProgressDuration);

            // 进度满后停留 0.5 秒再关闭界面
            if (elapsedTime >= ProgressDuration + CloseDelay)
            {
                progress.fillAmount = 1f;
                isFinished = true;
                CloseUI();
            }
        }

        private void ShowDebugLogin()
        {
        }
        
    }
}
