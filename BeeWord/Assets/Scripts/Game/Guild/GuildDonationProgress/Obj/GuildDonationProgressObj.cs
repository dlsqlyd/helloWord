#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;

namespace Slot.Game
{
	public class GuildDonationProgressObj : GuildDonationProgressObjBase
	{
        public override void Init()
        {
            base.Init();
        }

        public void Refresh(GuildDonateProgressCfg cfg)
        {
            e_progressTxt.text = cfg.Progress.ToString();
        }
    }
}

#endif  // [disabled]
