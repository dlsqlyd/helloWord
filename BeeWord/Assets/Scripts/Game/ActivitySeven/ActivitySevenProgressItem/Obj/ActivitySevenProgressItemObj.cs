using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
	public class ActivitySevenProgressItemObj : ActivitySevenProgressItemObjBase
	{
        public CommonItemObj RewardItemObj;

        private ActivityActiveTaskProgressCfg cfg;

        private Animator animator;

        public override void Init()
        {
            base.Init();
            RewardItemObj.SetParentUI(baseUI);
            animator = GetComponent<Animator>();
        }

        public void Refresh(ActivityActiveTaskProgressCfg cfg)
        { 
            this.cfg = cfg;
            RewardItemObj.SetData(cfg.Reward[0]);
            e_valueTxt.text = cfg.ActiveLevel.ToString();
            bool isRewarded = DataCenter.ActivitySevenData.IsGotScoreReward(cfg.Id);
            bool isCanReward = DataCenter.ActivitySevenData.Score >= cfg.ActiveLevel;
            e_canRewardGo.SetActive(!isRewarded && isCanReward);
            e_rewardedGo.SetActive(isRewarded);

            if (animator && !isRewarded && isCanReward)
            {
                animator.enabled = isCanReward;
                if (isCanReward) animator.Play(transform.name);
            }
        }

        protected override void OnRewardBtn()
        {
            ActivityController.Instance.SendActActiveProgressReward(cfg.Id);
        }

    }
}
