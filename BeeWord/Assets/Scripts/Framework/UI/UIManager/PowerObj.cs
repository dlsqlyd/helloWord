using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using SP.Base;
namespace Slot.Game
{
    public class PowerObj : PowerObjBase
    {
        private int powerTimeId;
        private long heroPower = -1;
        public void ShowPower(long power, BaseUI baseUI)
        {
            //         if(power == heroPower)
            //             return;
            //          //RELog.LogWarning($"---上次战力{heroPower},当前服务器下发战力:{power}");
            //         if(powerTimeId != 0)
            //{
            //	RETime.Instance.UnSchedule(powerTimeId);
            //	powerTimeId = 0;
            //}
            ////第一次同步，不显示
            //if(heroPower == -1)
            //{
            //	heroPower = power;
            //	return;
            //         }
            this.gameObject.SetActive(false);
            this.gameObject.SetActive(true);
            //long addPower = power - heroPower;
            // Config 已删除
            //e_basePowerTxt.text = $"{ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPower)}{power}";
            //e_addPowerTxt.text = (addPower > 0 ? "+":"")+addPower.ToString();
            //         string imageCommonPath = "ui/img/common.spriteatlas[{0}]";
            //baseUI.SetImageSprite(e_powerUpImg,imageCommonPath,(addPower > 0 ? "common_icon_up":"common_icon_down"));
            heroPower = power;
            if (powerTimeId > 0)
            {
                RETime.Instance.UnSchedule(powerTimeId);
                powerTimeId = 0;
            }

            powerTimeId = RETime.Instance.CreateSchedule(() =>
            {
                this.gameObject.SetActive(false);
            }, 1.5f);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_basePowerTxt.rectTransform);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_addPowerTxt.rectTransform);
        }
        public void SetPower(long power)
        {
            if (power != 0)
                heroPower = power;
        }
    }
}
