using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using Google.Protobuf;
using Qd.Proto;
using System.Collections.Generic;

namespace Slot.Game
{
	public class WeaponCombineUI : WeaponCombineUIBase
	{
        public override bool FullScreen => false;

        public RewardCell CurWeaponCell;
        public RewardCell NextWeaponCell;
        public TMP_InputField InputFieldNum;

        private WeaponDataHub dataHub => DataCenter.WeaponData;
        private int curWeaponId;
        private WeaponEntity curWeapon;
        private WeaponEntity nextWeapon;
        private int curCombineNum; // 当前合成数量

        private bool canCombine;

        public override void Init()
        {
            base.Init();
            CurWeaponCell.SetParentUI(this);
            NextWeaponCell.SetParentUI(this);
            CurWeaponCell.btn.enabled = false;
            NextWeaponCell.btn.enabled = false;
        }

        public override void Refresh()
        {
            RefreshLanguage();
            curWeaponId = (int)uiParams[0];
            canCombine = false;
            curCombineNum = 1; // 默认选择1个
            RefreshCombineInfo();
        }

        private void RefreshLanguage()
        {
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText6);
            e_operateTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips);
            e_combineBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText6);
        }

        private void RefreshCombineInfo()
        {
            curWeapon = dataHub.GetWeapon(curWeaponId);
            nextWeapon = dataHub.GetWeapon(curWeapon.WeaponCfg.Compose);

            int maxCombineNum = curWeapon.Num / curWeapon.WeaponCfg.ComposeNum;
            if (curCombineNum < 1) curCombineNum = 1;
            if (curCombineNum > maxCombineNum) curCombineNum = maxCombineNum;

            int cost = curCombineNum * curWeapon.WeaponCfg.ComposeNum;
            canCombine = maxCombineNum > 0 && curWeapon.Num >= cost;
            RefreshCombineBtn();
            RefreshCurWeaponInfo(curWeapon, curCombineNum);
            RefreshNextWeaponInfo(nextWeapon, curCombineNum);

            InputFieldNum.SetTextWithoutNotify(curCombineNum.ToString());
            e_operateDescTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText16, cost, curWeapon.Stage, curCombineNum, nextWeapon.Stage);
        }


        private void RefreshCurWeaponInfo(WeaponEntity weapon, int combineNum)
        {
            CurWeaponCell.Refresh((int)RewardType.Weapon, weapon.Id, weapon.Num, false, false, false, true);
            var curLanguage = ConfigCenter.WeaponLanguageCfgColl.GetDataById(weapon.Id);
            e_curWeaponNameTxt.text = GameUtils.GetQualityColorTxt(curLanguage.Name, weapon.Quality);

            int costNum = combineNum * weapon.WeaponCfg.ComposeNum;
            e_curWeaponSliderValueTxt.text = $"{weapon.Num}(<color={GameConst.Red1Color}>-{costNum}</color>)";

            float r = 0;
            if (weapon.WeaponCfg.Id == 0) r = 1;
            else r = (float)weapon.Num / weapon.WeaponCfg.ComposeNum;
            if (r > 1) r = 1;
            e_curWeaponSliderImg.fillAmount = r;
        }

        private void RefreshNextWeaponInfo(WeaponEntity weapon, int combineNum)
        {
            NextWeaponCell.Refresh((int)RewardType.Weapon, weapon.Id, weapon.Num, false, false, false, true);
            var language = ConfigCenter.WeaponLanguageCfgColl.GetDataById(weapon.Id);
            e_nextWeaponNameTxt.text = GameUtils.GetQualityColorTxt(language.Name, weapon.Quality);

            e_nextWeaponSliderValueTxt.text = $"{weapon.Num}(<color={GameConst.Green1Golor}>+{combineNum}</color>)";

            float r = 0;
            if (weapon.WeaponCfg.Id == 0) r = 1;
            else r = (float)weapon.Num / weapon.WeaponCfg.ComposeNum;
            if (r > 1) r = 1;
            e_nextWeaponSliderImg.fillAmount = r;
        }

        private void RefreshCombineBtn()
        {
            GameUtils.SetGrey(e_combineBtn.transform, !canCombine);
            GameUtils.SetGreyText(e_combineBtnTxt, !canCombine);
        }

        private void ShowRewardsUI(int combineNum)
        {
            var rewardData = new RewardData(RewardType.Weapon, nextWeapon.Id, combineNum);
            var rewards = new List<RewardData>();
            rewards.Add(rewardData);
            GameUtils.ShowRewards(rewards);
            if (curWeapon.Num < curWeapon.WeaponCfg.ComposeNum) CloseUI(); // 如果没有继续可以合成的武器就关闭合成弹窗
        }

        protected override void OnMaxBtn()
        {
            curCombineNum = 99999;
            RefreshCombineInfo();
        }

        protected override void OnMinBtn()
        {
            curCombineNum = 1;
            RefreshCombineInfo();
        }

        protected override void OnReduceBtn()
        {
            curCombineNum--;
            RefreshCombineInfo();
        }

        protected override void OnAddBtn()
        {
            curCombineNum++;
            RefreshCombineInfo();
        }

        protected override void OnCombineBtn()
        {
            if (!canCombine)
            {
                return;
            }

            WeaponController.Instance.SendWeaponCombine(1, curWeapon.Id, curCombineNum, 0);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }


        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWeaponCombine, HandleRspWeaponCombine);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWeaponCombine, HandleRspWeaponCombine);
        }

        private void HandleRspWeaponCombine(IMessage message)
        {
            var data = message as RspWeaponCombine;
            if (data.Status != 0) return;
            int lastCombineNum = curCombineNum;
            RefreshCombineInfo();
            ShowRewardsUI(lastCombineNum);
        }

    }
}
