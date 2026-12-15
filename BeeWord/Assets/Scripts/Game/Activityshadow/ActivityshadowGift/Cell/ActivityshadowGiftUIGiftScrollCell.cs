using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using SP.Base;

namespace Slot.Game
{
    public class ActivityshadowGiftUIGiftScrollCell : ActivityshadowGiftUIGiftScrollCellBase
    {
        public CommonActivityGiftObj GiftObj;

        public override void Init()
        {
            base.Init();
            GiftObj.SetBaseUI(baseUI);
            GiftObj.Init();
        }

        public void Refresh(RechargeCfg rechargeCfg, PackageCfg packageCfg, ActivityType actType, int buyTimes)
        {
            GiftObj.Refresh(rechargeCfg, packageCfg, actType, buyTimes);
        }
    }
}