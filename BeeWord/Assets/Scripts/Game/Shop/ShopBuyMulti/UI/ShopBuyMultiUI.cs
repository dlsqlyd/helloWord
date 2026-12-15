using System;
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace Slot.Game
{
    public class ShopBuyMultiUI : ShopBuyMultiUIBase
    {
        public override bool FullScreen => false;

        public RewardCell rewardCell;
        public TMP_InputField numInput;
        public CommonConsume2Obj consumeObj;
        public TextMeshProUGUI sureTxt;

        private object shopCfgObj;
        private int goodsIndex;
        private int buyTimes;
        private long curNum;
        private long maxNum;

        private ShopCfg shopCfg;
        private GuildShopCfg guildShopCfg;
        private NormalShopCfg normalShopCfg;

        public override void Init()
        {
            base.Init();
            AddInputClick();
            consumeObj.SetBaseUI(this);
            consumeObj.Init();
            rewardCell.SetParentUI(this);
            rewardCell.InitShowTipsClickListener();

            numInput.onEndEdit.AddListener(onInputEndEdit);
            numInput.onTextSelection.AddListener(onTextSelection);
            numInput.onSelect.AddListener(onSelect);
            numInput.onValueChanged.AddListener(onInputChanged);
        }

        public override void Refresh()
        {
            shopCfgObj = uiParams[0];
            goodsIndex = (int)uiParams[1];
            buyTimes = (int)uiParams[2];

            curNum = 1;
            if (shopCfgObj is ShopCfg)
            {
                shopCfg = (ShopCfg)shopCfgObj;

                List<Reward> item = shopCfg.Item;
                Reward reward = item[goodsIndex];
                int qlt = GameUtils.GetRewardQlt(reward.Id, reward.Type);
                string name = GameUtils.GetRewardName(reward.Id, reward.Type);
                rewardCell.Refresh(reward);
                rewardCell.SetName(name, qlt);
                // e_titleTxt.text = GameUtils.GetQualityColorTxt(name, qlt);
                if (shopCfg.Limit == 0)
                {
                    maxNum = shopCfg.LimitWeek - buyTimes;
                }
                else
                {
                    maxNum = shopCfg.Limit - buyTimes;
                }
            }
            else if (shopCfgObj is GuildShopCfg)
            {
                guildShopCfg = (GuildShopCfg)shopCfgObj;
                List<Reward> Item = guildShopCfg.Item;
                int limit = guildShopCfg.Limit;
                rewardCell.Refresh(Item[0]);
                // if (Item[0].Type == 3)
                // {
                //     // nameText.text = ConfigCenter.HeroLanguageCfgColl.GetDataById(shopCfg.Item[0].Id).Name;
                // }
                // else
                // {
                //     e_titleTxt.text = GameUtils.GetRewardName(Item[0].Id, Item[0].Type);
                // }

                maxNum = limit - buyTimes;
            }
            else if (shopCfgObj is NormalShopCfg)
            {
                normalShopCfg = (NormalShopCfg)shopCfgObj;
                int limit = normalShopCfg.Limit;
                var reward = normalShopCfg.Item == null || normalShopCfg.Item.Count == 0
                    ? normalShopCfg.Box2Reward[goodsIndex]
                    : normalShopCfg.Item[goodsIndex];
                rewardCell.Refresh(reward);
                // if (reward.Type == 3)
                // {
                //     // nameText.text = ConfigCenter.HeroLanguageCfgColl.GetDataById(reward.Id).Name;
                // }
                // else
                // {
                //     e_titleTxt.text = GameUtils.GetRewardName(reward.Id, reward.Type);
                // }

                maxNum = limit - buyTimes;
            }

            RefreshNumShow();
            RefreshBtn(true);
            RefreshLang();
        }

        private void RefreshLang()
        {
            sureTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText18);
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips38);
        }

        protected override void OnAddBtn()
        {
            curNum = Math.Min(maxNum, curNum + 1);
            RefreshNumShow();
            RefreshBtn(false);
        }

        protected override void OnReduceBtn()
        {
            curNum = Math.Max(1, curNum - 1);
            RefreshNumShow();
            RefreshBtn(false);
        }

        protected override void OnMinBtn()
        {
            curNum = 1;
            RefreshNumShow();
            RefreshBtn(false);
        }

        protected override void OnMaxBtn()
        {
            curNum = maxNum;
            RefreshNumShow();
            RefreshBtn(false);
        }

        public void RefreshBtn(bool isInit)
        {
            if (shopCfgObj is ShopCfg)
            {
                int priceDimond = shopCfg.PriceDimond;
                long num = DataCenter.BagData.GetItemNum(shopCfg.BuyType);
                bool isEnough = num >= priceDimond * curNum;
                string color = isEnough ? GameConst.Green1Golor : GameConst.Red1Color;
                consumeObj.Refresh(shopCfg.BuyType, priceDimond * curNum, showOwnNum: false, showItemTips: false);
                // e_confirmTxt.text = string.Format("<color={0}>{1}</color>", color, GameUtils.Num2Str(priceDimond * curNum));
                // if (isInit)
                // {
                //     SetImageSprite(e_consumeIconImg, GameConst.IconItemPath, ConfigCenter.ItemCfgColl.GetDataById(shopCfg.BuyType).Icon);
                // }
            }
            else if (shopCfgObj is GuildShopCfg)
            {
                var temp = ((GuildShopCfg)shopCfgObj).PriceMedal;
                int priceMedal = temp[0].Count;
                int itemId = temp[0].Id;
                if (priceMedal > 0)
                {
                    long num = DataCenter.BagData.GetItemNum(itemId);
                    bool isEnough = num >= priceMedal * curNum;
                    string color = isEnough ? GameConst.Green1Golor : GameConst.Red1Color;
                    consumeObj.Refresh(shopCfg.BuyType, priceMedal * curNum, showOwnNum: false, showItemTips: false);
                    // e_confirmTxt.text = string.Format("<color={0}>{1}</color>", color, GameUtils.Num2Str(priceMedal * curNum));
                    // if (isInit)
                    //     SetImageSprite(e_consumeIconImg, GameConst.IconItemPath, ConfigCenter.ItemCfgColl.GetDataById(itemId).Icon);
                }
            }

            else if (shopCfgObj is NormalShopCfg)
            {
                var temp = normalShopCfg.Price;
                int priceMedal = temp[0].Count;
                int itemId = temp[0].Id;
                if (priceMedal > 0)
                {
                    long num = DataCenter.BagData.GetItemNum(itemId);
                    bool isEnough = num >= priceMedal * curNum;
                    string color = isEnough ? GameConst.Green1Golor : GameConst.Red1Color;
                    consumeObj.Refresh(shopCfg.BuyType, priceMedal * curNum, showOwnNum: false, showItemTips: false);
                    // e_confirmTxt.text = string.Format("<color={0}>{1}</color>", color, GameUtils.Num2Str(priceMedal * curNum));
                    // if (isInit)
                    //     SetImageSprite(e_consumeIconImg, GameConst.IconItemPath, ConfigCenter.ItemCfgColl.GetDataById(itemId).Icon);
                }
            }
            //LayoutRebuilder.ForceRebuildLayoutImmediate(bgBtn.gameObject.GetComponent<RectTransform>());
        }

        private void RefreshNumShow()
        {
            numInput.text = string.Format("{0}/{1}", GameUtils.Num2Str(curNum), GameUtils.Num2Str(maxNum));
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspShopBuy, HandleShopBuy);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildShopBuy, HandleGuildShopBuy);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspElementShopBuy, HandleShopBuy);
            /*   GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildShopBuyRank, HandleShopBuy);*/
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBuyNormalShop, HandleShopBuy);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGemMiningShopBuy, HandleShopBuy);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspShopBuy, HandleShopBuy);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildShopBuy, HandleGuildShopBuy);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspElementShopBuy, HandleShopBuy);
            /* GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildShopBuyRank, HandleShopBuy);*/
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBuyNormalShop, HandleShopBuy);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGemMiningShopBuy, HandleShopBuy);
        }

        private void HandleShopBuy(IMessage message)
        {
            object data = message;
            int status = 0;
            if (data is RspShopBuy)
            {
                status = ((RspShopBuy)data).Status;
            }
            else if (data is RspElementShopBuy)
            {
                status = ((RspElementShopBuy)data).Status;
            }
            /*  else if (data is RspGuildShopBuyRank)
              {
                  status = ((RspGuildShopBuyRank)data).Status;
              }*/
            else if (data is RspBuyNormalShop)
            {
                status = ((RspBuyNormalShop)data).Status;
            }
            else if (data is RspGemMiningShopBuy)
            {
                status = ((RspGemMiningShopBuy)data).Status;
            }

            if (status == 0)
            {
                CloseUI();
            }
        }

        private void HandleGuildShopBuy(IMessage message)
        {
            var data = message as RspGuildShopBuy;
            if (data.Status==0)
            {
                CloseUI();
            }
        }

        private void onInputEndEdit(string txt)
        {
            if (txt != "")
            {
                int temp = int.Parse(txt);
                curNum = (int)Mathf.Clamp(temp, 1, maxNum);
            }

            numInput.text = "";
            numInput.DeactivateInputField();
            RefreshBtn(false);
            // e_curNumTxt.gameObject.SetActive(true);
            numInput.text = string.Format("{0}/{1}", GameUtils.Num2Str(curNum), GameUtils.Num2Str(maxNum));
        }

        private void AddInputClick()
        {
            var eventTrigger = numInput.gameObject.AddComponent<EventTrigger>();
            UnityAction<BaseEventData> selectEvent = OnInputClicked;

            EventTrigger.Entry onClick = new EventTrigger.Entry()
            {
                eventID = EventTriggerType.PointerClick
            };
            onClick.callback.AddListener(selectEvent);
            eventTrigger.triggers.Add(onClick);
        }

        private void OnInputClicked(BaseEventData data)
        {
            // e_curNumTxt.gameObject.SetActive(false);
        }

        private void onTextSelection(string arg0, int arg1, int arg2)
        {
            //Debug.Log("selection");
            // e_curNumTxt.gameObject.SetActive(false);
        }

        private void onInputChanged(string arg0)
        {
            // e_curNumTxt.gameObject.SetActive(false);
        }

        private void onSelect(string arg0)
        {
            //Debug.Log("Select");
            // e_curNumTxt.gameObject.SetActive(false);
        }

        protected override void OnConfirmBtn()
        {
            if (shopCfgObj is ShopCfg)
            {
                if (!GameUtils.CanGetReward(DataUtils.ConvertRewardData(shopCfg.Item[goodsIndex]), (int)curNum))
                {
                    return;
                }

                int priceDimond = shopCfg.PriceDimond;
                if (priceDimond > 0)
                {
                    long num = GameUtils.GetShopConsumeOwnCount(shopCfg.BuyType);
                    bool isEnough = num >= priceDimond * curNum;
                    if (!isEnough)
                    {
                        GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon3));
                        return;
                    }
                }

                if (shopCfg.Type == 2)
                {
                    ShopController.Instance.SendGuildShopBuy(shopCfg.Id, (int)curNum);
                }
                else
                {
                    ShopController.Instance.SendShopBuy(shopCfg.Type, shopCfg.Id, (int)curNum);
                }
            }
            // else if (shopCfgObj is GuildShopCfg)
            // {
            //     var temp = guildShopCfg.PriceMedal;
            //     int priceMedal = temp[0].Count;
            //     int itemId = temp[0].Id;
            //     int id = ((GuildShopCfg)shopCfgObj).Id;
            //     if (priceMedal > 0)
            //     {
            //         long num = DataCenter.BagData.GetItemNum(itemId);
            //         bool isEnough = num >= priceMedal * curNum;
            //         if (!isEnough)
            //         {
            //             GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon3));
            //             return;
            //         }
            //     }
            //     ShopController.Instance.SendGuildShopBuy(id, (int)curNum);
            // }
            // else if (shopCfgObj is NormalShopCfg)
            // {
            //     Consume consume = normalShopCfg.Price[0];
            //     int price = consume.Count;
            //     int consumId = consume.Id;
            //     int shopId = normalShopCfg.Id;
            //     if (price > 0)
            //     {
            //         long num = DataCenter.BagData.GetItemNum(consumId);
            //         bool isEnough = num >= price * curNum;
            //         if (!isEnough)
            //         {
            //             var tipsStr = string.Empty;
            //             switch (normalShopCfg.Type)
            //             {
            //                /* case (int)NormalShopType.ScarletShop:
            //                     tipsStr = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfScarletShopTips1);
            //                     break;*/
            //                 case (int)NormalShopType.TurkeyShop:
            //                     // var tipsLanguage = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityTurkeyText12);
            //                     // string name = GameUtils.GetRewardName(consumId, (int)RewardType.Item);
            //                     // tipsStr = string.Format(tipsLanguage, name);
            //                     break;
            //                 default:
            //                     tipsStr = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon4);
            //                     break;
            //             }
            //             GameUtils.ShowToast(tipsStr);
            //             return;
            //         }
            //     }
            //     ShopController.Instance.SendNormalShopBuy(shopId, (int)curNum);
            // }
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }
    }
}