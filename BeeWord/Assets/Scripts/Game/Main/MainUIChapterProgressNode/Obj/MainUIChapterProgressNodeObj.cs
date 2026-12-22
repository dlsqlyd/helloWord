#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System.Runtime.Remoting.Messaging;
using Qd.Proto;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using SP.Base;

namespace Slot.Game
{
    public class MainUIChapterProgressNodeObj : MainUIChapterProgressNodeObjBase
    {
        private Animator animator;
        private ChapterCfg chapterCfg;
        private bool isBoss;
        private Image normalImg;
        private Image greyImg;
        private Image lightImg;
        private int bossType;

        private int boxIndex;
        private int id;
        private bool canClaim;
        private bool isClaimed;

        public override void Init()
        {
            base.Init();
            normalImg = e_normalGo.GetComponent<Image>();
            greyImg = e_greyGo.GetComponent<Image>();
            lightImg = e_lightGo.GetComponent<Image>();
            animator = transform.GetComponent<Animator>();
        }

        public void Refresh(int boxIndex, int idx, bool canClaim, bool isClaimed)
        {
            // int selfWave = idx + 1;
            // this.chapterCfg = chapterCfg;
            // bool isPassed = curWave > selfWave;
            // isBoss = selfWave >= chapterCfg.Team.Count;
            // bool isCurChallenge = curWave == selfWave;
            // bossType = chapterCfg.Teamtype[idx];
            // e_greyGo.SetActive(!isPassed && !isCurChallenge);
            // e_guideGo.SetActive(false);
            // if (isBoss)
            // {
            //     e_challengeTxt.text = isCurChallenge ? ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter28) : null;
            //     e_effectGo.SetActive(isCurChallenge);
            //     e_lightGo.SetActive(false);
            //     bool showGuide = isCurChallenge && chapterCfg.Id > 1001 && chapterCfg.Id <= 1003;
            //     e_guideGo.SetActive(showGuide);
            //     if (showGuide)
            //     {
            //        /* var ui = baseUI as MainUI;
            //         ui?.ShowBossGuide();*/
            //     }
            //
            //     if (animator)
            //     {
            //         animator.enabled = isCurChallenge;
            //     }
            //
            //     var cfgs = ConfigCenter.ChapterCfgColl.DataItems;
            //     var lastCfg = cfgs[cfgs.Count - 1];
            //     bool isMaxChapterPassed = false;
            //     if (isMaxChapterPassed)  // 所有章节已经通关
            //     {
            //         e_challengeTxt.text = null;
            //         e_effectGo.SetActive(false);
            //         e_greyGo.SetActive(false);
            //     }
            // }
            // else
            // {
            //     RefreshIcon();
            //     e_lightGo.SetActive(isCurChallenge);
            //     e_effectGo.SetActive(false);
            //     e_challengeTxt.text = null;
            // }

            e_challengeTxt.text = $"{idx / 100}-{idx % 100}";
            this.boxIndex = boxIndex;
            id = idx;
            this.canClaim = canClaim;
            this.isClaimed = isClaimed;

            e_challengeTxt.text = $"{idx / 100}-{idx % 100}";
            if (canClaim)
            {
                e_normalGo.SetActive(false);
                e_greyGo.SetActive(false);
                e_lightGo.SetActive(true);
                e_effectGo.SetActive(true);
                e_normalBgGo.SetActive(false);
                e_getBgGo.SetActive(true);
            }
            else if (isClaimed)
            {
                e_normalGo.SetActive(false);
                e_greyGo.SetActive(true);
                e_lightGo.SetActive(false);
                e_effectGo.SetActive(false);
                e_normalBgGo.SetActive(false);
                e_getBgGo.SetActive(true);
            }
            else
            {
                e_normalGo.SetActive(true);
                e_greyGo.SetActive(false);
                e_lightGo.SetActive(false);
                e_effectGo.SetActive(false);
                e_normalBgGo.SetActive(true);
                e_getBgGo.SetActive(false);
            }
        }

        private void RefreshIcon()
        {
            string normalIconRes = bossType == 1 ? "battle_chapter_progress1" : "battle_chapter_progress3";
            string lightIconRes = bossType == 1 ? "battle_chapter_progress2" : "battle_chapter_progress4";
            baseUI.SetImageSprite(normalImg, GameConst.ImageBattlePath, normalIconRes);
            baseUI.SetImageSprite(greyImg, GameConst.ImageBattlePath, normalIconRes);
            baseUI.SetImageSprite(lightImg, GameConst.ImageBattlePath, lightIconRes);
        }

        protected override void OnGoBtn()
        {
            // if (!isBoss) 
            //     return;
            // MainBossController.Instance.OpenChallengeUI(chapterCfg.Id);
            if (canClaim)
            {
                var mainTopObj = GetComponentInParent<AdventureMainObj>();
                AdventureController.Instance.SendStageRewardMainLevel(mainTopObj.canRewardBox, () =>
                {
                    mainTopObj.RefreshChapterBox();
                });
            }
            else
            {
                //展示奖励
                GetComponentInParent<AdventureMainObj>().OnClickChapterBox(boxIndex, id);
                // preRewardsObj.RefreshRewards(ConfigCenter.MainChapterCfgColl.GetDataById(id).StageReward, center: true);
            }
        }
    }
}
#endif  // [disabled]
