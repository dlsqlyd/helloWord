using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Base;
using SP.Framework;
using System;
using System.Collections.Generic;

namespace Slot.Game
{
    public class GemSummonObj : GemSummonObjBase
    {
        public CommonRes1Obj advanceGachaTenResObj;
        public GemSummonItemObj[] summonItemObjs;
        private int freshCostId;
        private int freshCostNum;
        private GemDataHub gemDataHub => DataCenter.GemData;
        private int _summonSid;
        public override void Init()
        {
            base.Init();
            freshCostId = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.gem_refresh_cost).Value;
            freshCostNum = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.gem_refresh_cost_num).Value;
            advanceGachaTenResObj.SetId(freshCostId);
            advanceGachaTenResObj.LimitNum = freshCostNum;
            advanceGachaTenResObj.RefreshData();


        }

        public override void RefreshContent()
        {
            RefreshGemChoice();
            e_stopEffectBtn.gameObject.SetActive(false);
            ClearSid();
            RefreshAdvanceRemainTimes();
            ShowSummon();
            //审核模式
            bool isIOSExamine = PayController.Instance.IsIOSExamine;
            this.e_advanceGacaOneGo.gameObject.SetActive(!isIOSExamine);
        }

        private void RefreshGemChoice()
        {
            if (gemDataHub.HopeGemCfgId > 0)
            {
                e_gemSelectedGo.SetActive(true);
                var GemItemConfig = ConfigCenter.ItemCfgColl.GetDataById(gemDataHub.HopeGemCfgId);
                var GemConfig = ConfigCenter.GemCfgColl.GetDataById(gemDataHub.HopeGemCfgId);
                baseUI.SetImageSprite(e_gemSelectIconImg, GameConst.IconItemPath, GemItemConfig.Icon);
                GameUtils.SetIconQuality(baseUI, e_gemSelectQualityImg, GemItemConfig.Qlt);
                //baseUI.SetImageSprite(typeImg, GameConst.ImageGemPath, "gem_type_" + (int)gemData.GType);

                var itemLangCfg = ConfigCenter.ItemLanguageCfgColl.GetDataById(gemDataHub.HopeGemCfgId);
                var hopeWishAdd = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.gem_refresh_wish_add).Value;

                e_gemSelectTxt.text = ConfigCenter.GetGlobalString("ConfAmuletText5", itemLangCfg.Name, hopeWishAdd / 100);
            }
            else
            {
                e_gemSelectedGo.SetActive(false);
                e_gemSelectTxt.text = ConfigCenter.GetGlobalString("ConfAmuletText4");
            }
        }

        //处理新的召唤
        private void ShowSummon()
        {
            IDictionary<int, RefreshGemPer> summonGems = DataCenter.GemData.ReRefreshGems;
            e_summonGemGo.SetActive(summonGems != null && summonGems.Count > 0);
            foreach (int index in summonGems.Keys)
            {
                RefreshGemPer petPer = summonGems[index];
                summonItemObjs[index].SetData(petPer.Id, index);
            }
        }

        protected override void OnMouthBtn()
        {
            ManagerCenter.UiMgr.CloseUI(this.baseUI.UiPath);
            GameEvent.MainUIContainer.TriggerEvent(MainUIType.SwitchTag, MainTagType.Battle);
            //ShopController.Instance.OpenShopMainUI(BottomPageTag.ShopMonthCard, 0);
        }

        public override void LanguageChange()
        {
            // e_advanceGacaOneTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfAmuletText6);
            // e_advanceGacaTenTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfAmuletText7);
            GameUtils.SetLanImage(this.baseUI, e_advancetitleImg, "gem_img_sumon");
        }

        private void RefreshAdvanceRemainTimes()
        {
            var remainAdvanceTimes = gemDataHub.GetDailyGachaRemainTimes();
            var color = remainAdvanceTimes <= 0 ? GameConst.Red1Color : GameConst.Green2Golor;
            var str = $"<color={color}>{remainAdvanceTimes}</color>";
            // e_advanceTipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPartnerText61, str, gemDataHub.MaxDailyTotalRefreshTimes);
            int freeNum = gemDataHub.GetAdGachaRemainTimes();
            int maxFreeRefreshTimes = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.gem_refresh_ad_time).Value;
            e_freeTxt.text = ConfigCenter.GetGlobalString("ConfFossil18", freeNum, maxFreeRefreshTimes);

            if (PayController.Instance.IsIOSExamine)
            {
                e_mouthBtn.gameObject.SetActive(false);
            }
        }

        private void ClearSid()
        {
            if (_summonSid > 0)
            {
                RETime.Instance.UnSchedule(_summonSid);
                _summonSid = 0;
            }
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGemChoice, HandleGemChoice);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGemRefresh, HandleRspRefreshGem);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGemGaCha, HandleRspGaChaGem);
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGemChoice, HandleGemChoice);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGemRefresh, HandleRspRefreshGem);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGemGaCha, HandleRspGaChaGem);
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
        }

        private void HandleRspGaChaGem(IMessage message)
        {
            RspGemGaCha data = message as RspGemGaCha;
            if (data.Status != 0)
            {
                return;
            }
            // 奖励表现
            GameUtils.ShowServerRewards(data.Rewards);
            ShowSummon();
        }


        private void HandleRspRefreshGem(IMessage message)
        {
            RspGemRefresh data = message as RspGemRefresh;
            if (data.Status != 0)
            {
                return;
            }
            ShowSummon();
            RefreshAdvanceRemainTimes();

        }


        private void HandleGemChoice(IMessage message)
        {
            RefreshGemChoice();
        }

        private void HandleCrossDay()
        {
            RefreshAdvanceRemainTimes();
        }

        protected override void OnStopEffectBtn()
        {
            ClearSid();
            e_stopEffectBtn.gameObject.SetActive(false);
            ShowSummon();
            RefreshAdvanceRemainTimes();
        }

        //检测是否召唤过
        private bool CheckSummon()
        {
            IDictionary<int, RefreshGemPer> datas = gemDataHub.ReRefreshGems;
            if (datas == null || datas.Count == 0)
            {
                return true;
            }
            int index = 0;
            foreach (int key in datas.Keys)
            {
                RefreshGemPer gemPer = datas[key];
                if (gemPer.GachaAt > 0)
                    index++;

            }
            if (index > 0)
            {
                return true;
            }
            return false;
        }

        private bool CheckSelectedHopeId()
        {
            if (gemDataHub.HopeGemCfgId == 0)
            {
                return false;
            }
            return true;
        }

        private void GachaBtnCallBack(Action callback)
        {
            //判断是否选择心愿宝石
            bool isSelected = CheckSelectedHopeId();
            //判断是否召唤过
            bool isSummon = CheckSummon();

            //当前刷新宝石未召唤
            if (!isSummon)
            {
                var tipsData = new CommonRewardTipsUI.CommonRewardTipUIData();
                // tipsData.Content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfAmuletText24);
                tipsData.RewardItemId = 0;
                tipsData.RewardNum = 0;
                tipsData.TipsType = CommonTipsType.GemSummonRefreshTip;
                tipsData.OkCallBack = callback;
                CommonPopUIController.Instance.OpenSecondTips(tipsData);
            }
            //未选择心愿宝石但已召唤
            else if (!isSelected && isSummon)
            {
                var tipsData = new CommonRewardTipsUI.CommonRewardTipUIData();
                // tipsData.Content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfAmuletText10);
                tipsData.RewardItemId = 0;
                tipsData.RewardNum = 0;
                tipsData.TipsType = CommonTipsType.GemSelectHopeIdTip;
                tipsData.OkCallBack = callback;
                CommonPopUIController.Instance.OpenSecondTips(tipsData);
            }
            else
                callback?.Invoke();
        }

        protected override void OnAdvanceGacaOneBtn()
        {
            int count = gemDataHub.GetAdGachaRemainTimes();
            if (count <= 0)
            {
                ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfAmuletText8"));
                return;
            }
            int remainAdvanceTimes = gemDataHub.GetDailyGachaRemainTimes();
            if (remainAdvanceTimes <= 0)
            {
                //GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkill20));
                return;
            }

            Action Callback = () =>
            {
                if (DataCenter.MonthCardData.AdCardIsBuy)
                {
                    GemController.Instance.SendReqRefreshGem(1);
                }
                else
                {
                    AdsController.Instance.ShowRewardAds("Gem_Summon_Ad", () =>
                    {
                        GemController.Instance.SendReqRefreshGem(1);
                    });
                }
            };

            GachaBtnCallBack(Callback);
        }

        protected override void OnAdvanceGacaTenBtn()
        {
            if (DataCenter.BagData.GetItemNum(freshCostId) < freshCostNum)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkill20));
                return;
            }
            int remainAdvanceTimes = gemDataHub.GetDailyGachaRemainTimes();
            if (remainAdvanceTimes <= 0)
            {
                //GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkill20));
                return;
            }

            Action Callback = () =>
            {
                GemController.Instance.SendReqRefreshGem(2);
            };

            GachaBtnCallBack(Callback);
        }

        protected override void OnAdvanceHelpBtn()
        {
          
        }

        protected override void OnGemSummonSelectBtn()
        {
            GemController.Instance.OpenGemSummonSelectPopUI();
        }
    }
}
