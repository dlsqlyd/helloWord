using Slot.Config;
using Slot.Data;
using Spine.Unity;
using UnityEngine;

namespace Slot.Game
{
    public class ActivityshadowMainUIShopObj : ActivityshadowMainUIShopObjBase
    {
        public GameObject shopSpine;

        private ActivityShadowDataHub data => DataCenter.ActivityShadowData;

        protected override void OnShopCheckBtn()
        {
            ActivityShadowController.Instance.SendDoEventShadow(data.ActId);
        }

        public void RefreshContent(bool playAnim)
        {
          
            // e_shopCheckTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips31);
            GameUtils.SetSpineAnimation(shopSpine, 0, "idle", true);

            if (playAnim)
            {
                var animator = GetComponent<Animator>();
                animator.Play("e_shop_obj", 0, 0);
            }
            else
            {
                var animator = GetComponent<Animator>();
                animator.Play("e_shop_obj", 0, 1);
            }
        }
    }
}