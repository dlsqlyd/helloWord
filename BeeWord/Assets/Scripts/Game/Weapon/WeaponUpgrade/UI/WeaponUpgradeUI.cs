using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
	public class WeaponUpgradeUI : WeaponUpgradeUIBase
	{
        public override bool FullScreen => false;
        public RewardCell WeaponCell;
        public CommonResObj ResObj;
        public CommonConsume2Obj UpgradeConsumeObj;

        private List<WeaponEntity> weapons;
        private int curIndex;
        private WeaponEntity weapon;
        private bool isUpgrade;
        public override void Init()
        {
            base.Init();
            WeaponCell.SetParentUI(this);
            ResObj.SetBaseUI(this);
            ResObj.Init();
            UpgradeConsumeObj.SetBaseUI(this);
            UpgradeConsumeObj.Init();

            WeaponCell.btn.enabled = false;
        }

        public override void Refresh()
        {
            weapons = (List<WeaponEntity>)uiParams[0];
            curIndex = (int)uiParams[1];
            isUpgrade = false;
            RefreshLanguage();
            ChangeWeapon();
            ResObj.Refresh();
        }

        private void RefreshLanguage()
        {
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText13);
            e_attrTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText14);
            e_fullLevelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText15);
            e_lockTipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText18);
            e_upgradeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipmentText7);
        }


        private void ChangeWeapon()
        {
            isUpgrade = false;
            if (curIndex >= weapons.Count) curIndex = 0;
            if(curIndex < 0) curIndex = weapons.Count - 1;
            weapon = DataCenter.WeaponData.GetWeapon(weapons[curIndex].Id); // 保证可以获取到最新的武器数据
            RefreshWeaponInfo();
        }

        private void RefreshWeaponInfo()
        {
            RewardData reward = new RewardData();
            reward.Type = RewardType.Weapon;
            reward.Id = weapon.Id;
            reward.Count = weapon.Num;
            WeaponCell.Refresh(reward, false, false, false, true);
            RefreshWeaponAttrDesc();

            RefreshBottomInfo();
        }

        private void RefreshWeaponAttrDesc()
        {
            e_uscroll.verticalNormalizedPosition = 1;
            var attrs = weapon.GetBaseAttrs();
            var words = weapon.GetWordsDescIds();
            int attrsCount = attrs.Count;
            int wordsCount = words?.Count ?? 0;
            int count = attrsCount + wordsCount;

            var node = e_uscroll.content;
            int childCount = node.childCount;
            var tempalte = node.GetChild(0);

            for (int i = 0; i < childCount; i++)
            {
                var child = node.GetChild(i);
                child.gameObject.SetActive(false);
            }

            for (int i = 0; i < count; i++)
            {
                if (i >= childCount)
                {
                    var child = GameObject.Instantiate(tempalte);
                    child.SetParent(node);
                    child.localScale = Vector3.one;
                    child.localPosition = Vector3.zero;
                }

                var obj = node.GetChild(i).GetComponent<WeaponAttrDescItemObj>();
                obj.SetBaseUI(this);
                obj.Init();

                if (i < attrsCount)
                {
                    var attr = attrs[i];
                    obj.gameObject.SetActive(true);
                    obj.Refresh(attr.Id, attr.Count);
                }

                int wordIdx = i - attrsCount;
                if (wordIdx >= 0 && wordIdx < wordsCount)
                {
                    obj.gameObject.SetActive(true);
                    int skillId = words[wordIdx];
                    obj.Refresh(skillId);
                }

                if (isUpgrade)
                {
                    var rectTran = obj.transform as RectTransform;
                    bool inViewPort = rectTran.IsPartiallyVisibleInViewPort(e_uscroll.viewport);
                    if (inViewPort)
                    {
                        obj.PlayEffect();
                    }
                } 
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate(node);
        }

        private void RefreshBottomInfo()
        {
            bool isUnLock = weapon.IsUnLock;
            bool isMax = weapon.IsMaxLevel;

            e_upgradeBtn.gameObject.SetActive(isUnLock && !isMax);
            e_fullLevelTxt.gameObject.SetActive(isUnLock && isMax);
            e_lockTipsTxt.gameObject.SetActive(!isUnLock);

            if (isUnLock && !isMax)
            {
                int cost = weapon.GetUpgradeCost();
                UpgradeConsumeObj.Refresh(ItemConst.WeaponUpgradeItemId, cost, true, false, false, false);
            }
        }

        protected override void OnLeftBtn()
        {
            curIndex--;
            ChangeWeapon();
        }

        protected override void OnRightBtn()
        {
            curIndex++;
            ChangeWeapon();
        }

        protected override void OnUpgradeBtn()
        {
            if (!UpgradeConsumeObj.Enough)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText40));
                return;
            }

            WeaponController.Instance.SendWeaponLvUp(weapon.Id);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        public override void InitEventListener()
        {
            ResObj.InitEventListener();
            UpgradeConsumeObj.InitEventListener();
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWeaponLvUp, HandleRspWeaponLvUp);
        }

        public override void RemoveEventListener()
        {
            ResObj.RemoveEventListener();
            UpgradeConsumeObj.RemoveEventListener();
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWeaponLvUp, HandleRspWeaponLvUp);
        }

        private void HandleRspWeaponLvUp(IMessage message)
        {
            var data = message as RspWeaponLvUp;
            if (data.Status != 0) return;
            isUpgrade = true;
            RefreshWeaponInfo();
        }

    }
}
