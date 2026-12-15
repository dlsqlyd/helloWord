using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
    public class ActivityMainUI : ActivityMainUIBase
    {
        public CommonBottomPagesObj BottomPageObj;
        private BottomPageTag curBottomPageTag;
        private int subTag;
        private Dictionary<int, UIObject> activityObjDic;
        private UIObject selectUIObject;

        public override void Init()
        {
            base.Init();
            BottomPageObj.SetBaseUI(this);
            BottomPageObj.Init();
            BottomPageObj.SetBackCallback(() => { CloseUI(); });
            activityObjDic = new Dictionary<int, UIObject>();
            e_payClickMaskGo.SetActive(false);
            selectUIObject = null;
        }

        public override void Refresh()
        {
            curBottomPageTag = (BottomPageTag)uiParams[0];
            subTag = (int)uiParams[1];
            RefreshBottomTags();
        }

        private void RefreshBottomTags()
        {
            // 判断七日登录奖励是否全部领取
            bool sevenLoginGetAll = DataCenter.SevenLoginDataHub.CheckSevenLoginGetAll();

            // 判断七日任务所有任务奖励是否全部领取
            bool sevenTaskAllGot = DataCenter.ActivitySevenData.CheckAllTaskRewardGotComplete();

            // 判断所有礼包是否全部买完
            bool allSevenTaskGiftSoldOut = DataCenter.ActivitySevenData.CheckAllGiftPackageSoldOut();

            // 判断所有积分礼物是否全部领完
            bool allSevenTaskScoreGot = DataCenter.ActivitySevenData.CheckAllScoreRewardGotComplete();

            //判断新人特惠礼包是否全部买完
            bool newPlayerGiftSoldOut = DataCenter.GiftData.CheckAllNewPlayerGiftSoldOut();

            //还要判断这些活动的开启时间，时间到了也不显示
            bool sevenTaskIsOpen =
                DataCenter.ActivitySevenData.Open; // Seven day task uses the Open property from BaseActivityDataHub
            bool newPlayerGiftIsOpen = DataCenter.GiftData.NewPlayerGiftCd > 0; // New player gift is open if CD > 0

            var isShowSevenLogin = !sevenLoginGetAll;
            var isShowSevenTask =
                sevenTaskIsOpen && (!sevenTaskAllGot || !allSevenTaskGiftSoldOut || !allSevenTaskScoreGot);
            var isShowNewPlayerGift = newPlayerGiftIsOpen && !newPlayerGiftSoldOut;

            //排列组合一下显示情况
            List<BottomPageTag> visibleTags = new List<BottomPageTag>();

            if (isShowSevenLogin)
                visibleTags.Add(BottomPageTag.ActivitySevenLogin);
            if (isShowSevenTask)
                visibleTags.Add(BottomPageTag.ActivitySevenTask);
            if (isShowNewPlayerGift)
                visibleTags.Add(BottomPageTag.ActivityNewPlayerGift);

            if (!visibleTags.Contains(curBottomPageTag))
                curBottomPageTag = visibleTags[0];

            BottomPageObj.SetAllTag(
                visibleTags.ToArray(),
                BottomPageTag.ActivityDefault, OnTabClick, curBottomPageTag);
        }

        private void OnTabClick(BottomPageTag pageTab)
        {
            curBottomPageTag = pageTab;
            RefreshObj(pageTab, subTag).Forget();
            subTag = 0;
        }

        private async UniTaskVoid RefreshObj(BottomPageTag pageTab, int subTag)
        {
            if (selectUIObject != null)
            {
                selectUIObject.gameObject.SetActive(false);
                selectUIObject.OnClose();
            }

            selectUIObject = await GetUIObj(curBottomPageTag);
            UIObject curUIObj = selectUIObject;
            curUIObj.gameObject.SetActive(true);


            if (curBottomPageTag == BottomPageTag.ActivitySevenLogin)
            {
            }
            else if (curBottomPageTag == BottomPageTag.ActivitySevenTask)
            {
                var obj = curUIObj as ActivitySevenTaskObj;
                obj?.SetTabType(subTag);
            }
            else if (curBottomPageTag == BottomPageTag.ActivityNewPlayerGift)
            {
                // var obj = curUIObj as ShopGiftObj;
                // obj?.SetTabType(subTag);
            }

            curUIObj.RefreshContent();
        }

        private async UniTask<UIObject> GetUIObj(BottomPageTag type)
        {
            if (activityObjDic.TryGetValue((int)type, out var obj))
            {
                return obj;
            }

            string path = string.Empty;
            switch (type)
            {
                case BottomPageTag.ActivitySevenLogin:
                    path = "prefabs/ui/activity/sevenLogin/activity_sevenLogin_obj.prefab";
                    break;
                case BottomPageTag.ActivitySevenTask:
                    path = "prefabs/ui/activity/sevenTask/activity_sevenTask_obj.prefab";
                    break;
                case BottomPageTag.ActivityNewPlayerGift:
                    path = "prefabs/ui/activity/newPlayer/activity_newPlayer_obj.prefab";
                    break;
            }

            obj = await LoadUIObject<UIObject>(path, e_contentRtf);
            activityObjDic.Add((int)type, obj);
            return obj;
        }

        public override void InitEventListener()
        {
            GameEvent.PayContainer.AddListener(PayEventType.DisableClick, HandleDisableClick);
            GameEvent.PayContainer.AddListener(PayEventType.EnableClick, HandleEnableClick);
            // DataEvent.AllActivityContainer.AddListener(AllActivityEventType.WarriorCheckRewardGet,
            // HandleSevenLoginCheckRewardGet);
        }

        public override void RemoveEventListener()
        {
            GameEvent.PayContainer.RemoveListener(PayEventType.DisableClick, HandleDisableClick);
            GameEvent.PayContainer.RemoveListener(PayEventType.EnableClick, HandleEnableClick);
            // DataEvent.AllActivityContainer.RemoveListener(AllActivityEventType.WarriorCheckRewardGet,
            // HandleSevenLoginCheckRewardGet);
        }

        // private void HandleSevenLoginCheckRewardGet()
        // {
        //     if (!DataCenter.ActivitySevenData.Open)
        //     {
        //         RefreshBottomTags();
        //     }
        // }


        private void HandleDisableClick()
        {
            e_payClickMaskGo.SetActive(true);
        }

        private void HandleEnableClick()
        {
            e_payClickMaskGo.SetActive(false);
        }
    }
}