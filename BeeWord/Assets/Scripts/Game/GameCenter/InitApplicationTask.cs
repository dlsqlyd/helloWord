using UnityEngine;
using DG.Tweening;
using DH.Launch;

namespace Slot.Game
{
    public class InitApplicationTask : SP.Framework.TaskBase
    {
        public override void StartTask()
        {
            Application.targetFrameRate = 60;

            DOTween.Init(true, true, null);
            StartupEntry.Instance.SendULogEvent("2100210006", "client_launch");

            IsDone = true;
        }
    }
}