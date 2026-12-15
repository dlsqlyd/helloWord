using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
    public class ActivityshadowMainUIHoleObj : ActivityshadowMainUIHoleObjBase
    {
        private ActivityShadowDataHub data => DataCenter.ActivityShadowData;

        protected override void OnHoleEnterBtn()
        {
            ActivityShadowController.Instance.SendDoEventShadow(data.ActId);
        }

        public void RefreshContent(bool playAnim)
        {
            // e_holeEnterTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightBtn);

            if (playAnim)
            {
                var animator = GetComponent<Animator>();
                animator.Play("e_hole_obj", 0, 0);
            }
            else
            {
                var animator = GetComponent<Animator>();
                animator.Play("e_hole_obj", 0, 1);
            }
        }
    }
}