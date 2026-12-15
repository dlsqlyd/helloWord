using UnityEngine;
using DG.Tweening;
#if BEEWORD_DH_ONLINE
using DH.Launch;
#endif

namespace Slot.Game
{
    public class InitApplicationTask : SP.Framework.TaskBase
    {
        public override void StartTask()
        {
            Application.targetFrameRate = 60;

            DOTween.Init(true, true, null);
#if BEEWORD_DH_ONLINE
            StartupEntry.Instance.SendULogEvent("2100210006", "client_launch");
#endif

            IsDone = true;
        }
    }
}