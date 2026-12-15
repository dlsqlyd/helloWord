using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
	public class GemAmuletDetailUI : GemAmuletDetailUIBase
	{
        public override bool FullScreen => false;
        public GemAmuletItemObj AmuletObj;
        public CommonAttrUpgradeItemObj Attr1Obj;
        public CommonAttrUpgradeItemObj Attr2Obj;
        public CommonNormalAttrItemObj Attr1FullObj;
        public CommonNormalAttrItemObj Attr2FullObj;
        public CommonRes1Obj UpLevelObj;
        public CommonRes1Obj UpStageObj;

        private GemDataHub gemDataHub => DataCenter.GemData;
        private GemAmuletEntity entity;
        public override void Init()
        {
            base.Init();
            AmuletObj.SetBaseUI(this);
            AmuletObj.Init();
            UpLevelObj.SetBaseUI(this);
            UpStageObj.SetBaseUI(this);
            UpLevelObj.Init();
            UpStageObj.Init();
            Attr1Obj.SetBaseUI(this);
            Attr2Obj.SetBaseUI(this);
            Attr1Obj.Init();
            Attr2Obj.Init();
            Attr1FullObj.SetBaseUI(this);
            Attr2FullObj.SetBaseUI(this);
            Attr1FullObj.Init();
            Attr2FullObj.Init();
        }

        public override void Refresh()
        {
            entity = (GemAmuletEntity)uiParams[0];
            RefreshTexts();
            RefreshPanel();
        }

        private void RefreshTexts()
        {
            // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfAmuletText2);
            // e_skillTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfAmuletText13);
            // e_fullTipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfAmuletText21);
        }

        private void RefreshPanel()
        {
            AmuletObj.Refresh(entity, true, false, false);
            RefreshAttrs();
            RefreshSkillDesc();
            RefreshBtns();
        }

        private void RefreshAttrs()
        {
            bool isCanStage = entity.IsCanStage();
            // e_attrTitleTxt.text = ConfigCenter.GetGlobalString(isCanStage ? GlobalLanguageId.ConfAmuletText14 : GlobalLanguageId.ConfAmuletText12);
            if (isCanStage)
            {
                int stage = entity.Stage;
                bool isMaxStage = entity.IsMaxStage;
                Attr1Obj.gameObject.SetActive(!isMaxStage);
                Attr2Obj.gameObject.SetActive(!isMaxStage);
                Attr1FullObj.gameObject.SetActive(isMaxStage);
                Attr2FullObj.gameObject.SetActive(isMaxStage);

                int curQuality = entity.Cfg.Quality[stage];
                int curLevel = entity.Cfg.TireUp[stage];
                // string attr1Title = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfAmuletText15);
                // string attr1CurValue = GameUtils.GetQualityName(curQuality, true);
                // string attr2Title = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfAmuletText16);
                // string attr2CurValue = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, curLevel);
                // if (isMaxStage)
                // {
                //     Attr1FullObj.Refresh(attr1Title, attr1CurValue, false);
                //     Attr2FullObj.Refresh(attr2Title, attr2CurValue, false);
                // }
                // else
                // {
                //     int nextQuality = entity.Cfg.Quality[stage + 1];
                //     int nextLevel = entity.Cfg.TireUp[stage + 1];
                //     string attr1NextValue = GameUtils.GetQualityName(nextQuality, true);
                //     string attr2NextValue = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, nextLevel);
                //     Attr1Obj.Refresh(attr1Title, attr1CurValue, attr1NextValue);
                //     Attr2Obj.Refresh(attr2Title, attr2CurValue, attr2NextValue);
                // }
            }
            else
            {
                int level = entity.Level;
                bool isMaxLevel = entity.IsMaxLevel;

                Attr1Obj.gameObject.SetActive(!isMaxLevel); // 升级只有一个属性养成
                Attr1FullObj.gameObject.SetActive(isMaxLevel);
                Attr2Obj.gameObject.SetActive(false);
                Attr2FullObj.gameObject.SetActive(false);

                int attrId = entity.Cfg.Attribute;
                int curValue = entity.GetAttrvalue(level);
                if (isMaxLevel)
                {
                    Attr1FullObj.Refresh(attrId, curValue, false);
                }
                else
                {
                    int nextAttrValue = entity.GetAttrvalue(level + 1);
                    Attr1Obj.Refresh(attrId, curValue, nextAttrValue, false, true);
                }
            }
        }

        private void RefreshSkillDesc()
        {
            int stage = entity.Stage;
            int nextStage = stage + 1;
            int curSkillId = entity.GetSkillIds(stage)[0];
            int nextSkillId = entity.GetSkillIds(nextStage)[0];

            bool isMaxStage = entity.IsMaxStage;
            e_nextSkillDescTxt.gameObject.SetActive(!isMaxStage);
            e_skillTipsTxt.gameObject.SetActive(!isMaxStage);
            if (!isMaxStage)
            {

                int nextQuality = entity.Cfg.Quality[nextStage];
                string strQlt = GameUtils.GetQualityName(nextQuality, false);
                // e_skillTipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfAmuletText20, strQlt);
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(e_skillUscroll.content);
        }

        private void RefreshBtns()
        {
            bool weared = entity.IsWear;
            bool isMaxStage = entity.IsMaxStage;
            bool isMaxLevel = entity.IsMaxLevel;
            bool isCanStage = entity.IsCanStage();

            // e_wearBtnTxt.text = ConfigCenter.GetGlobalString(weared ? GlobalLanguageId.ConfAmuletText19 : GlobalLanguageId.ConfAmuletText18);
            GameUtils.SetGrey(e_wearBtn.transform, weared);
            GameUtils.SetGreyText(e_wearBtnTxt, weared);

            if (isMaxStage && isMaxLevel)                // 满阶满级
            {
                e_upgradeBtnGo.gameObject.SetActive(false);
                e_fullTipsTxt.gameObject.SetActive(true);
                return;
            }

            e_upgradeBtnGo.gameObject.SetActive(true);
            e_fullTipsTxt.gameObject.SetActive(false);
            UpStageObj.gameObject.SetActive(isCanStage);
            UpLevelObj.gameObject.SetActive(!isCanStage);
            if (isCanStage)
            {
                // e_upgradeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfAmuletText17); // 升阶
                long ownNum = DataCenter.BagData.GetItemNum(ItemConst.GemAmuletUpStageID);
                int cost = entity.GetTireUpCost();
                UpStageObj.SetData(ItemConst.GemAmuletUpStageID, cost, this);
                bool isEnough = ownNum >= cost;
                GameUtils.SetGrey(e_upgradeBtn.transform, !isEnough);
                GameUtils.SetGreyText(e_upgradeBtnTxt, !isEnough);
            }
            else
            {
                // e_upgradeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkill12); // 升级
                long ownNum = DataCenter.BagData.GetItemNum(ItemConst.GemAmuletUpLevelID);
                int cost = entity.GetUpLevelCost();
                UpLevelObj.SetData(ItemConst.GemAmuletUpLevelID, cost, this);
                bool isEnough = ownNum >= cost;
                GameUtils.SetGrey(e_upgradeBtn.transform, !isEnough);
                GameUtils.SetGreyText(e_upgradeBtnTxt, !isEnough);
            }
        }

        private void ShowAttrEffect()
        {
            Attr1Obj.PlayEffect();
            Attr2Obj.PlayEffect();
        }

        protected override void OnWearBtn()
        {
            bool weared = entity.IsWear;
            if (weared)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfAmuletText29));
                return;
            }

            var wearedOtherEntity = DataCenter.GemData.GetWearedAmulet(entity.GemType);
            if (wearedOtherEntity != null)
            {
                var tipsData = new CommonRewardTipsUI.CommonRewardTipUIData();
                // tipsData.Content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfAmuletText23);
                tipsData.TipsType = CommonTipsType.GemAmuletWearedTip;
                CommonPopUIController.Instance.OpenSecondTips(tipsData);
                tipsData.OkCallBack = () =>
                {
                    GemController.Instance.SendGemAmuletWear(entity.Id);
                };
                return;
            }

            GemController.Instance.SendGemAmuletWear(entity.Id);
        }

        protected override void OnUpgradeBtn()
        {
            bool isUpStage = entity.IsCanStage();
            if (isUpStage)
            {
                // 升阶
                long ownNum = DataCenter.BagData.GetItemNum(ItemConst.GemAmuletUpStageID);
                int cost = entity.GetTireUpCost();
                if (ownNum < cost)
                {
                    GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon3));
                    return;
                }
                GemController.Instance.SendGemAmuletStageUp(entity.Id);
            }
            else
            {
                // 升级
                long ownNum = DataCenter.BagData.GetItemNum(ItemConst.GemAmuletUpLevelID);
                int cost = entity.GetUpLevelCost();
                if (ownNum < cost)
                {
                    GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon3));
                    return;
                }
                GemController.Instance.SendGemAmuletLvUp(entity.Id);
            }
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        public override void InitEventListener()
        {
            UpLevelObj.InitEventListener();
            UpStageObj.InitEventListener();
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGemAmuletLvUp, HandleRspGemAmuletLvUp);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGemAmuletStageUp, HandleRspGemAmuletStageUp);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGemAmuletWear, HandleRspGemAmuletWear);
        }

        public override void RemoveEventListener()
        {
            UpLevelObj.RemoveEventListener();
            UpStageObj.RemoveEventListener();
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGemAmuletLvUp, HandleRspGemAmuletLvUp);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGemAmuletStageUp, HandleRspGemAmuletStageUp);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGemAmuletWear, HandleRspGemAmuletWear);
        }

        private void HandleRspGemAmuletLvUp(IMessage message)
        {
            var data = message as RspGemAmuletLvUp;
            if (data.Status != 0) return;
            RefreshPanel();
            ShowAttrEffect();
        }

        private void HandleRspGemAmuletStageUp(IMessage message)
        {
            var data = message as RspGemAmuletStageUp;
            if (data.Status != 0) return;
            RefreshPanel();
            ShowAttrEffect();
        }

        private void HandleRspGemAmuletWear(IMessage message)
        {
            var data = message as RspGemAmuletWear;
            if (data.Status != 0) return;
            RefreshBtns();
        }
    }
}
