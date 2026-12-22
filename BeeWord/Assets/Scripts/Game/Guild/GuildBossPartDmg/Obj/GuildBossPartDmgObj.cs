#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;

namespace Slot.Game
{
	public class GuildBossPartDmgObj : GuildBossPartDmgObjBase
	{
        public override void Init()
        {
            base.Init();
        }

        public override void Refresh()
        {
            base.Refresh();
        }

        public void Refresh(double progress, double lastProgress)
        {
            bool killed = progress <= 0;
            bool isLock = lastProgress != 0;
            e_lockGo.SetActive(isLock);
            e_killTxt.text = string.Empty;
            e_progressTxt.text = string.Empty;
            e_greyGo.SetActive(isLock || killed);
            if (killed)
            {
                e_killTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild65);
                e_progressImg.fillAmount = 0;
                return;
            }

            if (isLock)
            {
                e_progressImg.fillAmount = 1;
                return;
            }

            e_progressImg.fillAmount = (float)progress;
            int percentInt = Mathf.RoundToInt((float)(progress * 100));
            e_progressTxt.text = percentInt + "%";
        }
    }
}

#endif  // [disabled]
