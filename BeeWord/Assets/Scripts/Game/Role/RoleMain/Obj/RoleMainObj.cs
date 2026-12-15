using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Qd.Proto;
using Google.Protobuf;
using Slot.Data;
using SP.Base;
using Spine.Unity;
namespace Slot.Game
{
    public class RoleMainObj : RoleMainObjBase
    {
        //public RoleEquipGroupObj EquipGroupObj;
        public RoleAttrGroupObj AttrGroupObj;
        //public RoleEquipForgeObj EquipForgeObj;

        public RoleMainBottomObj BottomObj;
        public SkeletonGraphic MachineHandSpine; // 扭蛋机手spine动画
        public UIEffect RoleUpgradeEffect;
        public UIEffect RoleAddExpEffect;
        private GameObject roleSpineGo;

        public override void Init()
        {
            base.Init();
            var emptyWeaponBtn = e_weaponNotWearedGo.GetComponent<UIClickEvent>();
            emptyWeaponBtn.AddClickListener(OnClickWeapon);

            //EquipGroupObj.SetBaseUI(baseUI);
            //EquipGroupObj.Init();
            AttrGroupObj.SetBaseUI(baseUI);
            AttrGroupObj.Init();
            //EquipForgeObj.SetBaseUI(baseUI);
            //EquipForgeObj.Init();

            BottomObj.SetBaseUI(baseUI);
            BottomObj.Init();
        }

        public override void Refresh()
        {
            var sortObjHelper = GetComponent<UISortObjHelper>();
            sortObjHelper?.SortObjList(baseUI.BaseCanvas.sortingOrder);

            RefreshTexts();
            //EquipGroupObj.Refresh();
            AttrGroupObj.Refresh();
            //EquipForgeObj.Refresh();
            BottomObj.Refresh();
            GameUtils.SetSpineAnimation(MachineHandSpine, 0, "idle", true);
        }

        public override void RefreshContent()
        {
            RoleUpgradeEffect.gameObject.SetActive(false);
            RoleAddExpEffect.gameObject.SetActive(false);
            BottomObj.RefreshContent();
            RefreshSkillBtn();
            RefreshTalentBtn();
            RefreshWeaponBtn();
            RefreshPlayerInfo();
            RefreshEquips();
            RefreshAttrs();
            RefreshForge();

            DataCenter.WeaponData.IsSeenSummonTen = false;
        }

        private void RefreshTexts()
        {
            //EquipGroupObj.LanguageChange();
            AttrGroupObj.LanguageChange();
            //EquipForgeObj.LanguageChange();
            e_talentBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText1);
            e_skillBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText1);
            e_weaponBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText1);
        }

        private void RefreshSkillBtn()
        {
            bool isUnLock = GameUtils.CheckModuleIsOpen(FunctionType.Skill, false);
            e_skillLockGo.SetActive(!isUnLock);
            GameUtils.SetGrey(e_skillBtn.transform, !isUnLock);
        }

        private void RefreshWeaponBtn()
        {
            bool isUnLock = GameUtils.CheckModuleIsOpen(FunctionType.Weapon, false);
            e_weaponLockGo.SetActive(!isUnLock);
            e_weaponWearedGo.SetActive(false);
            e_weaponNotWearedGo.SetActive(false);
            if (!isUnLock)
            {
                e_weaponNotWearedGo.SetActive(true);
                return;
            }

            var curWeapon = DataCenter.WeaponData.GetWearWeaponId(DataCenter.RoleData.CurHeroId);
            var weaponEntity = DataCenter.WeaponData.GetWeapon(curWeapon);
            if (curWeapon <= 0)
            {
                e_weaponNotWearedGo.SetActive(true);
            }
            else
            {
                WeaponEntity weapon = DataCenter.WeaponData.GetWeapon(curWeapon);
                if (weapon == null)
                {
                    weapon = new WeaponEntity(curWeapon);
                }
                int weaponLevel = weapon.Level;
                e_weaponLevelTxt.text = weaponLevel > 0 ? ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, weapon.Level) : string.Empty;
                e_weaponStageTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText5, weapon.Stage);
                GameUtils.SetIconQuality(baseUI, e_weaponQualityImg, weapon.Quality);
                baseUI.SetImageSprite(e_weaponIconImg, GameConst.IconWeaponPath, weapon.WeaponCfg.WeaponPic);
                ShowWeaponEffect(weapon.Quality);
                e_weaponWearedGo.SetActive(true);
            }
        }

        private void ShowWeaponEffect(int quality)
        {
            if (quality < (int)EquipQulity.GodForged || quality > (int)EquipQulity.Origin)
            {
                e_weaponEffectGo.SetActive(false);
                return;
            }

            e_weaponEffectGo.SetActive(true);
            bool needLoadEffect = true;
            var effectNodeTransform = e_weaponEffectGo.transform;
            string nodeName = quality.ToString();
            for (int i = 0; i < effectNodeTransform.childCount; i++)
            {
                var child = effectNodeTransform.GetChild(i);
                child.gameObject.SetActive(false);
                if (child.name == nodeName)
                {
                    var eff = child.GetComponent<UIEffect>();
                    eff.gameObject.SetActive(true);
                    eff.Play();
                    needLoadEffect = false;
                }
            }

            if (!needLoadEffect) return;

            baseUI.InstantiateEffect($"ui_equip_effect_{quality}", effectNodeTransform, OrderLevel.Level0, go =>
            {
                if (GameUtils.IsNull(go))
                    return;
                go.transform.SetParent(effectNodeTransform, false);
                go.transform.name = nodeName;
                go.transform.localScale = Vector3.one;
                go.transform.localPosition = Vector3.zero;
                go.gameObject.SetActive(true);
                go.Play();
            });
        }

        private void RefreshTalentBtn()
        {
            bool isUnLock = GameUtils.CheckModuleIsOpen(FunctionType.Talent, false);
            e_talentLockGo.SetActive(!isUnLock);

            GameUtils.SetGrey(e_talentBtn.transform, !isUnLock);
            //GameUtils.SetGrey(e_talentIconImg, !isUnLock);
        }

        private void RefreshPlayerInfo()
        {
            RefreshPlayerLevel();
            RefreshExpSlider();
            RefreshPlayerSpine();
        }

        private void RefreshPlayerLevel()
        {
            e_roleLevelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, DataCenter.RoleData.RoleLv);
        }

        //private void RefreshPower()
        //{
        //    e_powerTxt.text = GameUtils.Num2Str(DataCenter.RoleData.Power);
        //    LayoutRebuilder.ForceRebuildLayoutImmediate(e_powerRtf);
        //}

        private void RefreshEquips()
        {
            //EquipGroupObj.RefreshContent();
        }

        private void RefreshAttrs()
        {
            AttrGroupObj.RefreshContent();
        }

        private void RefreshForge()
        {
            //EquipForgeObj.RefreshContent();
        }

        private void RefreshPlayerSpine()
        {
            ClearPlayerSpineObject();
            // GameUtils.LoadHeroSpine(baseUI, DataCenter.RoleData.GetCurHeroId(), e_spineNodeRtf, roleSpineGo);
        }


        private void ClearPlayerSpineObject()
        {
            for (int i = 0; i < e_spineNodeRtf.childCount; i++)
            {
                Destroy(e_spineNodeRtf.GetChild(i).gameObject);
            }

            if (roleSpineGo != null)
            {
                baseUI.ReleaseGameObject(roleSpineGo);
                roleSpineGo = null;
            }
        }

        // 刷新玩家经验
        private void RefreshExpSlider()
        {
            e_expProgressImg.fillAmount = RoleController.Instance.GetPlayerUpProgress();
            var maxLv = ConfigCenter.PlayerLevelCfgColl.DataItems.Count;
            if (DataCenter.RoleData.RoleLv >= maxLv)
            {
                e_expProgressTxt.gameObject.SetActive(false);
            }
            else
            {
                e_expProgressTxt.gameObject.SetActive(true);
                int curRoleLevel = DataCenter.RoleData.RoleLv;
                int nextRoleLevel = curRoleLevel + 1;

                var levelCfg = ConfigCenter.PlayerLevelCfgColl.GetDataById(curRoleLevel);
                var nextLevelCfg = ConfigCenter.PlayerLevelCfgColl.GetDataById(nextRoleLevel);

                var curExp = DataCenter.BagData.GetItemNum(ItemConst.PlayerAdvanceExp) - levelCfg.Allitem;
                var nextExp = nextLevelCfg.Allitem - levelCfg.Allitem;
                e_expProgressTxt.text = $"{GameUtils.Num2Str(curExp)}/{GameUtils.Num2Str(nextExp)}";
            }
        }


        private void OnClickWeapon()
        {
            bool isUnLock = GameUtils.CheckModuleIsOpen(FunctionType.Weapon, true);
            if (!isUnLock) return;

            // 打开专武界面
            WeaponController.Instance.OpenWeaponMainUI();
        }


        protected override void OnWeaponWearedBtn()
        {
            OnClickWeapon();
        }

        protected override void OnTalentBtn()
        {
            if (!GameUtils.CheckModuleIsOpen(FunctionType.Talent, true)) return;

            TalentController.Instance.OpenTalentMainUI();
        }

        protected override void OnSkillBtn()
        {
            bool isUnLock = GameUtils.CheckModuleIsOpen(FunctionType.Skill, true);
            if (!isUnLock) return;
            SkillController.Instance.OpenSkillMainUI();
        }

        protected override void OnAttrDetailBtn()
        {
            // 打开属性详情弹窗
            RoleController.Instance.OpenAttributeDetailsUI(PlayerType.Self);
        }

        protected override void OnInfoBtn()
        {
            InformController.Instance.OpenInformUI(HelpInfoType.Equip);
        }


        public override void InitEventListener()
        {
            BottomObj.InitEventListener();
            //EquipForgeObj.InitEventListener();
            DataEvent.EquipContainer.AddListener<bool>(EquipEventType.PlayMachineHandAnim, HandlePlayMachineAnim);
            DataEvent.MainContainer.AddListener<int>(MainDataType.PlayerUP, HandlePlayerUp);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWeaponSync, HandleRspWeaponSync);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWeaponSelect, HandleRspWeaponSelect);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWeaponLvUp, HandleRspWeaponLvUp);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncCampDigest, HandleSyncCampDigest);
            // GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWearEquip, HandleWearEquip);
            DataEvent.MainContainer.AddListener(MainDataType.RefreshExp, HandleRefreshExp);
            DataEvent.FunctionOpenContainer.AddListener<int>(FunctionOpenType.NewFunctionUnLock, HandleFunctionUnLock);
        }

        public override void RemoveEventListener()
        {
            BottomObj.RemoveEventListener();
            //EquipForgeObj.RemoveEventListener();
            DataEvent.EquipContainer.RemoveListener<bool>(EquipEventType.PlayMachineHandAnim, HandlePlayMachineAnim);
            DataEvent.MainContainer.RemoveListener<int>(MainDataType.PlayerUP, HandlePlayerUp);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWeaponSync, HandleRspWeaponSync);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWeaponSelect, HandleRspWeaponSelect);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWeaponLvUp, HandleRspWeaponLvUp);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncCampDigest, HandleSyncCampDigest);
            // GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWearEquip, HandleWearEquip);
            DataEvent.MainContainer.RemoveListener(MainDataType.RefreshExp, HandleRefreshExp);
            DataEvent.FunctionOpenContainer.RemoveListener<int>(FunctionOpenType.NewFunctionUnLock, HandleFunctionUnLock);
        }

        private void HandlePlayMachineAnim(bool play)
        {
            if (play) GameUtils.SetSpineAnimation(MachineHandSpine, 0, "lottery", false);
            else GameUtils.SetSpineAnimation(MachineHandSpine, 0, "idle", true);
        }

        private void HandlePlayerUp(int level)
        {
            RefreshPlayerLevel();
            RefreshExpSlider();

            RoleUpgradeEffect.gameObject.SetActive(true);
            RETime.Instance.CreateSchedule(() =>
            {
                RoleUpgradeEffect.gameObject.SetActive(false);
            }, 1.5f);
        }

        private void HandleRspWeaponSync(IMessage message)
        {
            var data = message as RspWeaponSync;
            if (data.Status != 0) return;
            RefreshWeaponBtn();
        }

        private void HandleRspWeaponSelect(IMessage message)
        {
            var data = message as RspWeaponSelect;
            if (data.Status != 0) return;
            RefreshWeaponBtn();

            int heroId = DataCenter.RoleData.CurHeroId;
            int weaponId = DataCenter.WeaponData.GetWearWeaponId(heroId);
            if (weaponId <= 0) weaponId = DataCenter.WeaponData.GetWearWeaponId(heroId);
            GameUtils.WearHeroSpineWeapon(e_spineNodeRtf.gameObject, heroId, weaponId);
        }

        private void HandleRspWeaponLvUp(IMessage message)
        {
            var data = message as RspWeaponLvUp;
            if (data.Status != 0) return;
            RefreshWeaponBtn();
        }

        private void HandleSyncCampDigest(IMessage message)
        {
            var data = message as RspSyncCampDigest;
            if (data.Status != 0) return;
            RefreshAttrs();
        }

        // private void HandleWearEquip(IMessage message)
        // {
            // var data = message as RspWearEquip;
            // if (data.Status != 0) return;
            // RefreshEquips();
        // }

        private void HandleRefreshExp()
        {
            RefreshExpSlider();

            RoleAddExpEffect.gameObject.SetActive(true);
            RETime.Instance.CreateSchedule(() =>
            {
                RoleAddExpEffect.gameObject.SetActive(false);
            }, 1f);
        }

        private void HandleFunctionUnLock(int functionId)
        {
            if (functionId != (int)FunctionType.Arena) return;

        }

    }
}
