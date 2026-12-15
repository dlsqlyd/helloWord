using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
	public class WeaponMainObj : WeaponMainObjBase
	{
        private WeaponDataHub dataHub => DataCenter.WeaponData;

        public RewardCell WeaponRewardCell;

        private List<WeaponEntity> weapons;

        private int curRoleId = 0;
        private int curLevelCfgId;
        private int nextLevelCfgId;

        private WeaponEntity curChooseWeapon;

        public override void Init()
        {
            base.Init();
            WeaponRewardCell.SetParentUI(baseUI);
            AdaptUI();
        }

        private void AdaptUI()
        {
            var scrollRect = e_weaponScroll.GetComponent<ScrollRect>();
            var rectScroll = e_weaponScroll.GetComponent<RectTransform>();
            var rectViewPort = scrollRect.viewport;
            rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
            rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y));
        }


        public override void Refresh()
        {
            curRoleId = DataCenter.RoleData.GetCurHeroId();
            RefreshLanguage();
        }

        public override void RefreshContent()
        {
            weapons = dataHub.GetWeapons(curRoleId);
            int curWearWeaponId = dataHub.GetWearWeaponId(curRoleId);
            var weapon = weapons.Find(w=> w.Id == curWearWeaponId);
            if (weapon == null) weapon = weapons[0];
            curChooseWeapon = weapon;
            RefreshPanel();
        }

        private void OnDisable()
        {
            DataCenter.WeaponData.ClearNewWeaponRecord();
        }

        private void RefreshLanguage()
        {
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText1);
            e_totalLevelTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText2);
            e_weaponWearAttrTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText4);
            e_combineBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText6);
            e_upgradeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText7);
            e_wearBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText8);
            e_weaponListTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText9);
            e_oneKeyCombineBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText10);
        }

        private void RefreshPanel()
        {
            RefreshTotalLevelPanel();
            RefreshWeaponInfoPanel();
            RefreshWeaponListPanel(); 
            RefreshOneKeyCombineBtn();
        }

        private void RefreshTotalLevelPanel()
        {
            int nowWeaponLevel = dataHub.GetTotalLevel(curRoleId);
            nextLevelCfgId = 0;
            int lastNeedLevel = 0;
            int nextNeedLevel = 0;
            int level = 0;
            List<Attribute> curAttributes = new List<Attribute>();
            List<WeaponLevelCfg> cfgs = new List<WeaponLevelCfg>();
            ConfigCenter.WeaponLevelCfgColl.GetDataItems((c => c.Hero == curRoleId), cfgs);
            int cfgCount = cfgs.Count;
            for (int i = 0; i < cfgCount; i++)
            {
                var cfg = cfgs[i];
                level = i + 1;
                int needLevel = cfg.WeaponLvAll;
                if (nowWeaponLevel < needLevel)
                {
                    curAttributes = cfg.WeaponAttribute;
                    curLevelCfgId = cfg.Id;
                    nextNeedLevel = needLevel;
                    nextLevelCfgId = level >= cfgCount ? 0 : cfgs[level].Id;
                    break;
                }
                lastNeedLevel = needLevel;
            }

            e_totalLevelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText32, level);

            bool isMax = nextLevelCfgId == 0;
            e_totalLevelDetailBtn.gameObject.SetActive(!isMax);
            if (isMax)
            {
                e_totalLevelSliderValueTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText24);
                e_totalLevelSliderImg.fillAmount = 1;
            }
            else
            {
                int totalValue = nextNeedLevel - lastNeedLevel;
                int curValue = nowWeaponLevel - lastNeedLevel;

                e_totalLevelSliderValueTxt.text = $"{curValue}/{totalValue}";
                float r = (float)curValue / totalValue;
                if (r > 1) r = 1;
                e_totalLevelSliderImg.fillAmount = r;
            }
        }

        private void RefreshWeaponInfoPanel()
        {
            RewardData reward = new RewardData();
            reward.Type = RewardType.Weapon;
            reward.Id = curChooseWeapon.Id;
            reward.Count = curChooseWeapon.Num;
            var language = ConfigCenter.WeaponLanguageCfgColl.GetDataById(curChooseWeapon.Id);
            WeaponRewardCell.Refresh(reward, false, false, false, true);
            string name = GameUtils.GetQualityColorTxt(language.Name, curChooseWeapon.Quality);
            WeaponRewardCell.SetName(name);


            RefreshWeaponAttrDesc();
            RefreshBtns();
        }


        private void RefreshWeaponAttrDesc()
        {
            e_wearAttrUscroll.verticalNormalizedPosition = 1;
            var attrs = curChooseWeapon.GetBaseAttrs();
            var words = curChooseWeapon.GetWordsDescIds();
            int attrsCount = attrs.Count;
            int wordsCount = words?.Count ?? 0;
            int count = attrsCount + wordsCount;

            var node = e_wearAttrUscroll.content;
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
                obj.SetBaseUI(baseUI);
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
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate(node);
        }

        private void RefreshBtns()
        {
            bool isUnLock = curChooseWeapon.IsUnLock;
            bool isWeard = dataHub.IsWearedWeapon(curRoleId, curChooseWeapon.Id);

            bool showGrey = !isUnLock;
            bool isMax = curChooseWeapon.WeaponCfg.Compose == 0;
            GameUtils.SetGrey(e_combineBtn.transform, showGrey || isMax);
            GameUtils.SetGreyText(e_combineBtnTxt, showGrey || isMax);
            GameUtils.SetGrey(e_upgradeBtn.transform, showGrey);
            GameUtils.SetGreyText(e_upgradeBtnTxt, showGrey);
            GameUtils.SetGrey(e_wearBtn.transform, showGrey || isWeard);
            GameUtils.SetGreyText(e_wearBtnTxt, showGrey || isWeard);
        }

        private void RefreshWeaponListPanel()
        {
            e_weaponScroll.RefillCells(weapons.Count);
        }

        private void RefreshOneKeyCombineBtn()
        {
            bool canOneKeyCombine = dataHub.CheckOneKeyCombine(curRoleId);
            GameUtils.SetGrey(e_oneKeyCombineBtn.transform, !canOneKeyCombine);
            GameUtils.SetGreyText(e_oneKeyCombineBtnTxt, !canOneKeyCombine);

            e_oneKeyCombineEffectGo.SetActive(false);
        }

        private void PlayOneKeyCombineEffect()
        {
            e_oneKeyCombineEffectGo.SetActive(true);
        }

        // 点击cell
        private void OnCellClick(WeaponEntity weapon)
        {
            curChooseWeapon = weapon;
            RefreshWeaponInfoPanel();
            e_weaponScroll.RefreshAll();
        }

        protected override void OnWeaponScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as WeaponMainObjCell;
            cell.SetParentUI(baseUI);
            cell.Init();
            cell.InitBtnListener(OnCellClick);
        }

        protected override void OnWeaponScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as WeaponMainObjCell;
            var weapon = weapons[idx];
            bool isChoose = curChooseWeapon == weapon;
            bool isWeared = dataHub.IsWearedWeapon(curRoleId, weapon.Id);
            cell.Refresh(weapon, isChoose, isWeared);
        }

        protected override void OnInfoBtn()
        {
            InformController.Instance.OpenInformUI(HelpInfoType.Weapon);
        }

        protected override void OnTotalLevelDetailBtn()
        {
            int cfgId = nextLevelCfgId == 0 ? curLevelCfgId : nextLevelCfgId;
            WeaponController.Instance.OpenWeaponLevelAttrTipsUI(e_totalLevelDetailBtn.GetComponent<RectTransform>(), curLevelCfgId, nextLevelCfgId);
        }

        protected override void OnCombineBtn()
        {
            // 打开合成界面
            if (!curChooseWeapon.IsUnLock) return;
            // 满阶不再打开
            if (curChooseWeapon.WeaponCfg.Compose == 0)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText31));
                return;
            }

            WeaponController.Instance.OpenWeaponCombineUI(curChooseWeapon.Id);
        }

        protected override void OnUpgradeBtn()
        {
            // 打开升级界面
            if (!curChooseWeapon.IsUnLock) return;
            int idx = weapons.FindIndex(w => curChooseWeapon.Id == w.Id);
            WeaponController.Instance.OpenWeaponUpgradeUI(weapons, idx);
        }

        protected override void OnWearBtn()
        {
            // 穿戴
            bool isWeard = dataHub.IsWearedWeapon(curRoleId, curChooseWeapon.Id);
            if (!curChooseWeapon.IsUnLock || isWeard) return;
            WeaponController.Instance.SendWeaponSelect(curRoleId, curChooseWeapon.Id);
        }

        // 一键合成
        protected override void OnOneKeyCombineBtn()
        {
            bool canOneKeyCombine = dataHub.CheckOneKeyCombine(curRoleId);
            if (!canOneKeyCombine)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText12));
                return;
            }
            WeaponController.Instance.SendWeaponCombine(2, 0, 0, curRoleId);
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWeaponSelect, HandleRspWeaponSelect);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWeaponLvUp, HandleRspWeaponLvUp);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWeaponCombine, HandleRspWeaponCombine);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWeaponSelect, HandleRspWeaponSelect);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWeaponLvUp, HandleRspWeaponLvUp);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWeaponCombine, HandleRspWeaponCombine);
        }

        private void HandleRspWeaponSelect(IMessage message)
        {
            var data = message as RspWeaponSelect;
            if (data.Status != 0) return;
            RefreshBtns();
            e_weaponScroll.RefreshAll();
        }

        private void HandleRspWeaponLvUp(IMessage message)
        {
            var data = message as RspWeaponLvUp;
            if (data.Status != 0) return;
            RefreshTotalLevelPanel();
            RefreshWeaponInfoPanel();
            e_weaponScroll.RefreshAll();
        }

        private void HandleRspWeaponCombine(IMessage message)
        {
            var data = message as RspWeaponCombine;
            if (data.Status != 0) return;
            RefreshWeaponInfoPanel();
            e_weaponScroll.RefreshAll();
            RefreshOneKeyCombineBtn();
            PlayOneKeyCombineEffect();
        }

    }
}
