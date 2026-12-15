using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
using Slot.Data;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto;
using Spine.Unity;
using SP.Base;

namespace Slot.Game
{
    public class TalentTreeObj : TalentTreeObjBase
    {
        public List<TalentTreeFruitObj> FruitObjs;
        public CommonResObj CommonResObj;
        public UIEffect SliderEffect;
        public UIEffect TreeEffect;
        public UIEffect TreeWaterEffect1;
        public UIEffect TreeWaterEffect2;
        public UIEffect TreeWaterEffect3;
        public UIEffect TreeUpEffect1;
        public UIEffect TreeUpEffect2;
        public UIEffect TreeUpEffect3;
        public SkeletonGraphic TreeSpine;

        private TalentDataHub dataHub => DataCenter.TalentData;
        private int treeLevel;
        private int lastTreeLevel;
        private bool isClickedUpgrade;
        private TalentTreeCfg talentTreeCfg;

        private int sid;
        private bool isPlayingAnim;

        public override void Init()
        {
            base.Init();
            CommonResObj.SetBaseUI(baseUI);
            CommonResObj.Init();
            for (int i = 0; i < FruitObjs.Count; i++)
            {
                var obj = FruitObjs[i];
                obj.SetBaseUI(baseUI);
                obj.Init();
            }
            isClickedUpgrade = false;
        }

        public override void Refresh()
        {
            base.Refresh();
            RefreshLanguage();

            TreeWaterEffect1.StopCustom();
            TreeWaterEffect2.StopCustom();
            TreeWaterEffect3.StopCustom();
            TreeUpEffect1.StopCustom(); 
            TreeUpEffect2.StopCustom(); 
            TreeUpEffect3 .StopCustom();
        }

        public override void RefreshContent()
        {
            CommonResObj.SetData(ItemConst.TalentTreeAttrItemId);
            RefreshPanel();
            PlayIdleAnim();
        }

        private void RefreshLanguage()
        {
            e_treeLevelTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText5);
            e_fruitTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText8);
        }

        private void RefreshPanel()
        {
            isPlayingAnim = false;
            RefreshTree();
            RefreshTreeTitle();
            RefreshFruitObjs();
            isClickedUpgrade = false;
        }

        // 刷新树苗状态
        private void RefreshTree()
        {
            treeLevel = dataHub.TreeLevel;
            talentTreeCfg = ConfigCenter.TalentTreeCfgColl.GetDataById(treeLevel);
            RefreshTreeExp();
            TreeEffect.gameObject.SetActive(false);
            if (lastTreeLevel == dataHub.TreeLevel) return;
            lastTreeLevel = treeLevel;
            TreeEffect.gameObject.SetActive(isClickedUpgrade);
        }

        private void RefreshTreeExp()
        {
            SliderEffect.gameObject.SetActive(false);

            e_treeLevelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, treeLevel);
            if (dataHub.TreeIsMaxLevel) // 果树达到满级了
            {
                e_sliderImg.fillAmount = 1;
                e_sliderValueTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText24);
                return;
            }

            SliderEffect.gameObject.SetActive(isClickedUpgrade);
            int count = dataHub.TreeCfg.TreeAttribute.Count;
            int curExp = 0;
            int totalExp = dataHub.TreeCfg.Nees;
            for (int i = 0; i < count; i++)
            {
                int curNum = dataHub.GetTreeAttrCurGrowthNum(i);
                curExp += curNum;
            }

            float r = (float)curExp / totalExp;
            if (r > 1) r = 1;
            e_sliderImg.fillAmount = r;
            e_sliderValueTxt.text = $"{curExp}/{totalExp}";
        }

        private void RefreshTreeTitle()
        {
            //var growTitle = dataHub.TreeCfg.TreeGrowthTitle;
            int curTreeCfgId = dataHub.TreeCfg.Id;
            var cfgs = ConfigCenter.TalentTreeCfgColl.DataItems;
            int curTitle = 0;
            int nextTitle = 0;
            for (int i = 0; i < cfgs.Count; i++)
            {
                var cfg = cfgs[i];
                var growTitle = cfg.TreeGrowthTitle != null ? cfg.TreeGrowthTitle[0].Id : 0;
                if (growTitle == 0) continue;
                int id = cfg.Id;
                if (id <= curTreeCfgId)
                {
                    curTitle = growTitle;
                }
                else
                {
                    nextTitle = growTitle;
                    break;
                }
            }

            string titleName = GameUtils.GetTitleName(curTitle);
            e_treeTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText4, titleName);
            if (dataHub.TreeIsMaxLevel)
            {
                e_treeNextTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText7);
            }
            else
            {
                var nextTitleNearTreeCfg = ConfigCenter.TalentTreeCfgColl.GetData(c => c.TreeGrowthTitle != null && c.TreeGrowthTitle[0].Id == nextTitle);
                if (nextTitle > 0)
                {
                    string nextTitleName = GameUtils.GetTitleName(nextTitle);
                    e_treeNextTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText6, nextTitleNearTreeCfg.Id, nextTitleName);
                }
                else
                {
                    e_treeNextTitleTxt.text = string.Empty;
                }
            }
        }

        private void RefreshFruitObjs()
        {
            for (int i = 0; i < FruitObjs.Count; i++)
            {
                var obj = FruitObjs[i];
                obj.Refresh(i, this);
            }
        }

        public bool IsPlayingAnim()
        {
            return isPlayingAnim;
        }


        #region 天赋树动画+特效

        private void PlayTreeWaterEffect()
        {
            int effectType = talentTreeCfg.FeedEffect;
            if (effectType == 1)
            {
                TreeWaterEffect1.PlayCustom();
            }
            else if (effectType == 2)
            {
                TreeWaterEffect2.PlayCustom();
            }
            else if (effectType == 3)
            {
                TreeWaterEffect3.PlayCustom();
            }
        }

        private void PlayTreeUpEffect()
        {
            int effectType = talentTreeCfg.GrowEffect;
            if (effectType == 1)
            {
                TreeUpEffect1.PlayCustom();
            }
            else if (effectType == 2)
            {
                TreeUpEffect2.PlayCustom();
            }
            else if (effectType == 3)
            {
                TreeUpEffect3.PlayCustom();
            }
        }

        private void PlayIdleAnim()
        {
            string spineName = talentTreeCfg.IdleShow;
            GameUtils.SetSpineAnimation(TreeSpine, 0, spineName, true);
        }

        private void StartPlayFeedAnim()
        {
            // isPlayingAnim = true;
            RemoveScheduleTime();

            // 播放喂养动画
            PlayTreeWaterEffect();
            string spineAnimName = talentTreeCfg.FeedShow;
            GameUtils.SetSpineAnimation(TreeSpine, 0, spineAnimName, false);
            float duration = 0.5f;
            var targetAnimation = TreeSpine.Skeleton.Data.FindAnimation(spineAnimName);
            if (targetAnimation != null)
            {
                duration = targetAnimation.Duration;
                //Debug.LogError($"动画 '{spineAnimName}' 的时长是：{duration} 秒");
            }

            if (treeLevel == dataHub.TreeLevel)
            {
                isClickedUpgrade = true;
                RefreshPanel();
                sid = RETime.Instance.CreateSchedule(() =>
                {
                    PlayIdleAnim();
                }, duration);
            }
            else
            {
                PlayTreeUpAnim();
            }
        }

        // 浇水完成后检测天赋树是否升级
        private void PlayTreeUpAnim()
        {
            isClickedUpgrade = true;
            RefreshPanel();

            RemoveScheduleTime();

            // 播放升级动画
            PlayTreeUpEffect();

            string spineAnimName = talentTreeCfg.GrowShow;
            if (string.IsNullOrEmpty(spineAnimName))
            {
                return;
            }

            GameUtils.SetSpineAnimation(TreeSpine, 0, spineAnimName, false);
            float duration = 0.5f;
            var targetAnimation = TreeSpine.Skeleton.Data.FindAnimation(spineAnimName);
            if (targetAnimation != null)
            {
                duration = targetAnimation.Duration;
                //Debug.LogError($"动画 '{spineAnimName}' 的时长是：{duration} 秒");
            }

            sid = RETime.Instance.CreateSchedule(() =>
            {
                PlayIdleAnim();
            }, duration);
        }

        private void RemoveScheduleTime()
        {
            if (sid > 0)
            {
                RETime.Instance.UnSchedule(sid);
                sid = 0;
            }
        }

        #endregion

        public override void InitEventListener()
        {
            CommonResObj.InitEventListener();
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspTalentSync, HandleRspTalentSync);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpTalentTree, HandleRspUpTalentTree);
        }

        public override void RemoveEventListener()
        {
            CommonResObj.RemoveEventListener();
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspTalentSync, HandleRspTalentSync);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpTalentTree, HandleRspUpTalentTree);
        }

        private void HandleRspTalentSync(IMessage message)
        {
            var data = message as RspTalentSync;
            if (data.Status != 0) return;
            RefreshPanel();
        }

        private void HandleRspUpTalentTree(IMessage message)
        {
            var data = message as RspUpTalentTree;
            if (data.Status != 0) return;
            ManagerCenter.SoundMgr.PlayEffect(SoundEffectConst.UiHeroLevelup);
            StartPlayFeedAnim();
        }

    }
}
