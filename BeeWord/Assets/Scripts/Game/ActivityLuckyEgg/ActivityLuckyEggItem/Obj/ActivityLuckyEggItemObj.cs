using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using System;
using SP.Base;

namespace Slot.Game
{
	public class ActivityLuckyEggItemObj : ActivityLuckyEggItemObjBase
	{
        public int Id => id;

        private Animator hammerAnimator;
        private Animator breakEggAnimator;
        private Animator normalEggAnimator;
        private int id;
        private bool rewarded; // 是否已经被抽奖
        private bool canClick;
        public override void Init()
        {
            base.Init();
            //normalEggAnimator = e_normalEggGo.GetComponent<Animator>();
            hammerAnimator = e_hammerGo.GetComponent<Animator>();
            breakEggAnimator = e_breakEggGo.GetComponent<Animator>();
        }

        public void Refresh(ActivityLuckyEggCfg cfg)
        {
            id = cfg.Id;
            canClick = true;
            rewarded = DataCenter.ActivityLuckyEggData.IsClickEgg(id);
            breakEggAnimator.Rebind();
            breakEggAnimator.enabled = false;
            hammerAnimator.Rebind();
            hammerAnimator.enabled = false;

            e_hammerGo.SetActive(false); 
            e_breakEggTopGo.SetActive(false);
            e_normalEggGo.SetActive(!rewarded);
            e_breakEggGo.SetActive(rewarded);
        }

        public void DisableClick()
        {
            canClick = false;
        }

        // 播放动画流程 播放锤子动画 => 蛋壳破碎 => 回调刷新界面
        public void PlayAnimProgress(Action callback)
        {
            e_hammerGo.SetActive(true);
            hammerAnimator.enabled = true;
            RETime.Instance.CreateSchedule(() =>
            {
                e_normalEggGo.SetActive(false);

                e_breakEggGo.SetActive(true);
                e_breakEggTopGo.SetActive(true);
                breakEggAnimator.enabled = true;
                RETime.Instance.CreateSchedule(callback, 0.5f);
            }, 0.8f);
        }

        protected override void OnClickBtn()
        {
            if (!canClick) return;

            if (rewarded)
            {
                return;
            }

            int canRerwardTime = DataCenter.ActivityLuckyEggData.CanRewardTimes;
            if (canRerwardTime > 0)
            {
                ActivityController.Instance.SendGachaCalRecharge(id);
                return;
            }

            // bool isTodayCharge = DataCenter.ActivityLuckyEggData.IsTodayCharge;
            // if (isTodayCharge)
            // {
            //     GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips126));
            // }
            // else
            // {
            //     GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips125));
            // }
        }
    }
}
