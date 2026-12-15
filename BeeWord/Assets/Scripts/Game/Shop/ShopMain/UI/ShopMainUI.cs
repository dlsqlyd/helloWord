using System.Collections.Generic;
using Slot.Config;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Cysharp.Threading.Tasks;
using Slot.Data;
using SP.Base;

namespace Slot.Game
{
	public class ShopMainUI : ShopMainUIBase
	{
        public CommonBottomTabsObj BottomPageObj;
        private BottomPageTag curBottomPageTag;
        private int subTag;
        private Dictionary<int, UIObject> shopObjDic;
        private UIObject selectUIObject;

        public override void Init()
        {
            base.Init();
            BottomPageObj.SetBaseUI(this);
            BottomPageObj.Init();
            // BottomPageObj.SetBackCallback(() => { CloseUI(); });
            shopObjDic = new Dictionary<int, UIObject>();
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
            bool passGotAll = DataCenter.WarriorData.IsAllWarriorGetAll();
            if (passGotAll)
            {
                if (curBottomPageTag == BottomPageTag.ShopPass) curBottomPageTag = BottomPageTag.ShopMain;
                BottomPageObj.SetAllTag(new BottomPageTag[]{ BottomPageTag.ShopMonthCard, BottomPageTag.ShopMain, BottomPageTag.ShopGift },
                                        BottomPageTag.ShopDefault, OnTabClick, curBottomPageTag);
            }
            else
            {
                BottomPageObj.SetAllTag(new BottomPageTag[] {BottomPageTag.ShopMonthCard, BottomPageTag.ShopPass, BottomPageTag.ShopMain, BottomPageTag.ShopGift},
                          BottomPageTag.ShopDefault, OnTabClick, curBottomPageTag);
            }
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
                selectUIObject.SetObjActive(false);
                selectUIObject.OnClose();
            }

            selectUIObject = await GetUIObj(curBottomPageTag);
            UIObject curUIObj = selectUIObject;
            curUIObj.SetObjActive(true);


            if (curBottomPageTag == BottomPageTag.ShopPass)
            {
            }
            else if (curBottomPageTag == BottomPageTag.ShopMain)
            {
                var obj = curUIObj as ShopNormalObj;
                obj?.SetTabType(subTag);
            }
            else if (curBottomPageTag == BottomPageTag.ShopGift)
            {
                var obj = curUIObj as ShopGiftObj;
                obj?.SetTabType(subTag);
            }
            else if (curBottomPageTag == BottomPageTag.ShopMonthCard)
            {
            }

            curUIObj.RefreshContent();
        }

        private async UniTask<UIObject> GetUIObj(BottomPageTag type)
        {
            if (shopObjDic.TryGetValue((int)type, out var obj))
            {
                return obj;
            }

            string path = string.Empty;
            switch (type)
            {
                case BottomPageTag.ShopMonthCard:
                    path = "prefabs/ui/shop/monthCard/shop_monthCard_obj.prefab";
                    break;
                case BottomPageTag.ShopPass:
                    path = "prefabs/ui/shop/pass/shop_pass_obj.prefab";
                    break;
                case BottomPageTag.ShopGift:
                    path = "prefabs/ui/shop/gift/shop_gift_obj.prefab";
                    break;
                case BottomPageTag.ShopMain:
                    path = "prefabs/ui/shop/normal/shop_normal_obj.prefab";
                    break;
            }

            obj = await LoadUIObject<UIObject>(path, e_contentRtf);
            shopObjDic.Add((int)type, obj);
            return obj;
        }

        public override void InitEventListener()
        {
            GameEvent.PayContainer.AddListener(PayEventType.DisableClick, HandleDisableClick);
            GameEvent.PayContainer.AddListener(PayEventType.EnableClick, HandleEnableClick);
            DataEvent.AllActivityContainer.AddListener(AllActivityEventType.WarriorCheckRewardGet, HandleWarriorCheckRewardGet);
        }

        public override void RemoveEventListener()
        {
            GameEvent.PayContainer.RemoveListener(PayEventType.DisableClick, HandleDisableClick);
            GameEvent.PayContainer.RemoveListener(PayEventType.EnableClick, HandleEnableClick);
            DataEvent.AllActivityContainer.RemoveListener(AllActivityEventType.WarriorCheckRewardGet, HandleWarriorCheckRewardGet);
        }

        private void HandleWarriorCheckRewardGet()
        {
            if (DataCenter.WarriorData.IsAllWarriorGetAll())
            {
                RefreshBottomTags();
            }
        }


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
