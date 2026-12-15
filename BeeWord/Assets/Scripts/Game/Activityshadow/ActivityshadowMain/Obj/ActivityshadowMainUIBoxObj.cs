using Slot.Config;
using Slot.Data;
using Qd.Proto;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using Spine.Unity;
using TMPro;

namespace Slot.Game
{
    public class ActivityshadowMainUIBoxObj : ActivityshadowMainUIBoxObjBase
    {
        public GameObject normalBox; //普通宝箱
        public GameObject seniorBox; //高级宝箱

        private ActivityShadowDataHub data => DataCenter.ActivityShadowData;
        private BoxShadowEvent boxShadowEvent;

        protected override void OnBoxRecoveryBtn()
        {
            ActivityShadowController.Instance.SendDoEventShadow(data.ActId);
        }

        public void RefreshContent(bool playAnim)
        {
            boxShadowEvent = data.CurShadowEvent as BoxShadowEvent;
            // e_boxRecoveryTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips30);

            if (boxShadowEvent.BoxType == ShadowEvent.BoxEnum.Normal)
            {
                normalBox.SetActive(true);
                seniorBox.SetActive(false);
                GameUtils.SetSpineAnimation(normalBox, 0, "idle", true);
            }
            else
            {
                normalBox.SetActive(false);
                seniorBox.SetActive(true);
                GameUtils.SetSpineAnimation(seniorBox, 0, "idle", true);
            }

            if (playAnim)
            {
                var animator = GetComponent<Animator>();
                animator.Play("e_box_obj", 0, 0);
            }
            else
            {
                var animator = GetComponent<Animator>();
                animator.Play("e_box_obj", 0, 1);
            }
        }
    }
}