using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using Spine.Unity;
using TMPro;

namespace Slot.Game
{
    public class ActivityshadowMainUIRestObj : ActivityshadowMainUIRestObjBase
    {
        public GameObject spine;

        private ActivityShadowDataHub data => DataCenter.ActivityShadowData;

        public void RefreshContent(bool playAnim)
        {
            // e_restDesTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips2);
            // e_restTimeDesTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips3);
            GameUtils.SetSpineAnimation(spine, 0, "animation", true);
            RefreshTime();
        }

        private void RefreshTime()
        {
            if (gameObject.activeSelf)
            {
                e_restTimeTxt.text = GameUtils.FormatTime(data.ExploreCd);
            }
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, RefreshTime);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, RefreshTime);
        }
    }
}