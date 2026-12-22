#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
using Slot.Config;
using Qd.Proto;
#if BEEWORD_DH_ONLINE
using DH.NativeCore.Platform;
#endif
using Google.Protobuf.Collections;
using Slot.Data;
using BGame.Battle;
using SP.Base;

namespace Slot.Game
{
    public class PlayerInfoUI : PlayerInfoUIBase
    {
        public override bool FullScreen => false;

        public List<PlayerInfoSkillItemObj> SkillObjs;
        //public List<CommonMainEquipObj> EquipObjs;
        public UISpineRoleObject RoleSpineObj;
        public MainMountObj mainMountObj;
        private RspRoleInfo roleMsgInfo;
        private int roleId;
        private GameObject pet1SpineGo;
        private GameObject pet2SpineGo;
        private PartnerCfg partnerCfg1;
        private PartnerCfg partnerCfg2;
        private CampDigestDetail campDigestDetail;
        private bool isSelf;
        private long power;

        private Vector3 fightNodeLocalPosition;
        private Vector3 attrNodeLocalPosition;
        private Vector3 equipNodeLocalPosition;
        private Vector3 skillNodeLocalPosition;

        private UpPet petOne;
        private UpPet petTwo;

        public override void Init()
        {
            base.Init();
            for (int i = 0; i < SkillObjs.Count; i++)
            {
                var skillObj = SkillObjs[i];
                skillObj.SetBaseUI(this);
                skillObj.Init();
            }

            //for (int i = 0; i < EquipObjs.Count; i++)
            //{
            //    var equipObj = EquipObjs[i];
            //    equipObj.SetBaseUI(this);
            //    equipObj.Init();
            //}

            fightNodeLocalPosition = e_fightNodeRtf.localPosition;
            attrNodeLocalPosition = e_baseAttrNodeRtf.localPosition;
            equipNodeLocalPosition = e_equipNodeRtf.localPosition;
            skillNodeLocalPosition = e_skillNodeRtf.localPosition;
        }

        public override void Refresh()
        {
            RefreshTexts();
            var roleDigest = (Qd.Proto.RoleDigest)uiParams[0];
            var campDigest = (CampDigestDetail)uiParams[1];
            roleId = roleDigest.RoleId;
            campDigestDetail = campDigest;
            power = roleDigest.Power != 0 ? roleDigest.Power : campDigest.Power;
            isSelf = roleId == DataCenter.RoleData.CurRole.Id;

            petOne = null;
            petTwo = null;

            RefreshServer(roleDigest.Sid);
            RefreshTitle(roleDigest.Title);
            RefreshPlayerName(roleDigest.Name);
            RefreshPlayerId();
            RefreshPlayerSpine(campDigest);
            RefreshPower(power);
            //RefreshPet(campDigest.UpPets);
            RefreshBaseAttrInfo(campDigest.Leader);
            // RefreshEquipObjs(campDigest.Equip);
            RefreshSkillObjs(campDigest.Skill);
            RefreshBottoms(); 
            RefreshNodePosition();
            //RefreshPet(campDigest.MountSlot);
        }

        private void RefreshPet(Qd.Proto.MountSlot mountSlot)
        {
            //坐骑数据
            MountEntity mount = null;
            if(mountSlot != null && mountSlot.CfgId != 0)
                mount = new MountEntity(mountSlot);
            mainMountObj.IsPrew = true;
            mainMountObj.SetBaseUI(this);
            mainMountObj.Init();
            mainMountObj.SetData(mount);
        }

        private void RefreshTexts()
        {
            // e_uiTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPlayerCard1);
            // e_chatBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfChat31);
            // e_playerLevelTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain25);
            // e_skillTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain5);
        }

        private void RefreshServer(int server)
        {
            // e_serverTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPlayerCard2, server);
        }

        private void RefreshTitle(int title)
        {
            GameUtils.SetTitle(this, title, e_playerTitleTxt);
        }

        private void RefreshPlayerName(string name)
        {
            e_playerNameTxt.text = name;
        }

        private void RefreshPlayerId()
        {
            e_roleIdTxt.text = $"{ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingTips2)}{roleId}";
        }

        private void RefreshPower(long power)
        {
            e_fightTxt.text = GameUtils.Num2Str(power);
        }

        private void RefreshPlayerSpine(CampDigestDetail detail)
        {
            RoleSpineObj.SetAnimation(0, "idle", true);
            // var dressArr = GameUtils.GetDressSkinArray(detail.Equip, detail.WearDress);
            // RoleSpineObj.ChangeSkin(GameUtils.GetSkinsByEquip(dressArr));
            RoleSpineObj.SetShadowActive(true);
        }

        private void RefreshPet(MapField<int, UpPet> upPets)
        {
            e_pet1LevelTxt.text = null;
            e_pet2LevelTxt.text = null;
            e_petOneClickBtn.enabled = false;
            e_petTwoClickBtn.enabled = false;
            foreach (var item in upPets)
            {
                var pet = item.Value;
                if (pet.SlotIdx == -1) continue;

                int petCfgId = item.Key;
                var cfg = ConfigCenter.PartnerCfgColl.GetDataById(petCfgId);
                if (pet.SlotIdx == 0)
                {
                    petOne = pet;
                    partnerCfg1 = cfg;
                }

                if (pet.SlotIdx == 1)
                {
                    petTwo = pet;
                    partnerCfg2 = cfg;
                }
            }

            if (petOne != null)
            {
                RefreshPetInfo(pet1SpineGo, e_petOneSpineRtf, e_pet1LevelTxt, partnerCfg1, petOne, e_petOneClickBtn);
            }

            if (petTwo != null)
            {
                RefreshPetInfo(pet2SpineGo, e_petTwoSpineRtf, e_pet2LevelTxt, partnerCfg2, petTwo, e_petTwoClickBtn);
            }
        }

        private void RefreshBaseAttrInfo(LeaderDigest leaderDigest)
        {
            e_playerLevelTxt.text = leaderDigest.LeaderLv.ToString();
            var attrDic = leaderDigest.Attrs;
            var attrIds = BattleConst.BaseAttrIds;
            for (int i = 0; i < attrIds.Count; i++)
            {
                int attrId = attrIds[i];
                attrDic.TryGetValue(attrId, out var attrValue);
                string valueStr = GameUtils.Num2Str(attrValue);
                var attrLang = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attrId);
                if (i == 0)
                {
                    e_hpTitleTxt.text = attrLang.AttribName;
                    e_hpValueTxt.text = valueStr;
                    continue;
                }

                if (i == 1)
                {
                    e_atkTitleTxt.text = attrLang.AttribName;
                    e_atkValueTxt.text = valueStr;
                    continue;
                }

                if (i == 2)
                {
                    e_defTitleTxt.text = attrLang.AttribName;
                    e_defValueTxt.text = valueStr;
                    continue;
                }
            }
        }

        private void RefreshEquipObjs(MapField<int, Equip> equips)
        {
            //for (int i = 0; i < EquipObjs.Count; i++)
            //{
            //    var equipObj = EquipObjs[i];
            //    int part = (int)equipObj.EquipParts;
            //    equips.TryGetValue(part, out var info);
            //    equipObj.Refresh(part, info, true);
            //    equipObj.gameObject.SetActive(true);
            //}
        }

        private void RefreshSkillObjs(SkillMgr skillMgr)
        {
            //if (skillMgr == null)
            //    return;
            //var skillInfos = skillMgr.ActSkills;
            //var wearSkills = skillMgr.WearActSkill;
            //var glyphs = skillMgr.GlyphsTeam;

            //for (int i = 0; i < SkillObjs.Count; i++)
            //{
            //    var skillObj = SkillObjs[i];
            //    int typ = i + 1;
            //    wearSkills.TryGetValue(typ, out int skillGroupId);
            //    skillObj.gameObject.SetActive(skillGroupId > 0);
            //    if (skillGroupId <= 0) continue;

            //    skillInfos.TryGetValue(skillGroupId, out int glyGroupId);
            //    glyphs.TryGetValue(glyGroupId, out var glyPerInfo);
            //    skillObj.Refresh(skillGroupId, typ, glyGroupId, glyPerInfo);
            //}
        }

        private void RefreshBottoms()
        {
            e_bottomLayoutRtf.SetActive(!isSelf);
            if (isSelf)
            {
                return;
            }
            RefreshBottomBtnState();
        }

        private void RefreshBottomBtnState()
        {
#if BEEWORD_DH_ONLINE
            var isBlocked = DH.UChat.UChat.Instance.IsPlayerBlocked(roleId);
#else
            var isBlocked = false;
#endif
            if (isBlocked)
                e_shieldBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfChat32);
            else
                e_shieldBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfChat30);
        }

        private void RefreshPetInfo(GameObject spineGo, RectTransform parentTf, TextMeshProUGUI levelTxt, PartnerCfg cfg, UpPet pet, UIClickEvent clickBtn)
        {
            for (int i = 0; i < parentTf.childCount; i++)
            {
                Destroy(parentTf.GetChild(i).gameObject);
            }

            if (spineGo != null)
            {
                ReleaseGameObject(spineGo);
                spineGo = null;
            }

            levelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, pet.Lv);
            string uipath = string.Format(GameConst.PartnerUISpinesPath, cfg.Model);
            InstantiateGameObjectAsync(string.Format(GameConst.PartnerUISpinesPath, cfg.Model), parentTf, (go) =>
            {
                if (go == null)
                {
                    //RELog.LogWarning($"--->>>>>  model = {cfg.Model}   uipath = {uipath}");
                    return;
                }

                if (spineGo != null)
                {
                    ReleaseGameObject(spineGo);
                    spineGo = null;
                }

                spineGo = go;
                spineGo.name = cfg.Model;
                clickBtn.enabled = true;
            });
        }

        private void RefreshNodePosition()
        {
            float fightOffset = isSelf ? -60f : 0;
            float attrOffset = isSelf ? -90f : 0;
            float equipOffset = isSelf ? -110f : 0;
            float skillOffset = isSelf ? -140f : 0;
            e_fightNodeRtf.localPosition = new Vector3(fightNodeLocalPosition.x, fightNodeLocalPosition.y + fightOffset, fightNodeLocalPosition.z);
            e_baseAttrNodeRtf.localPosition = new Vector3(attrNodeLocalPosition.x, attrNodeLocalPosition.y + attrOffset, attrNodeLocalPosition.z);
            e_equipNodeRtf.localPosition = new Vector3(equipNodeLocalPosition.x, equipNodeLocalPosition.y + equipOffset, equipNodeLocalPosition.z);
            e_skillNodeRtf.localPosition = new Vector3(skillNodeLocalPosition.x, skillNodeLocalPosition.y + skillOffset, skillNodeLocalPosition.z);
        }

        private void ClearPetsObject()
        {
            for (int i = 0; i < e_petOneSpineRtf.childCount; i++)
            {
                Destroy(e_petOneSpineRtf.GetChild(i).gameObject);
            }

            for (int i = 0; i < e_petTwoSpineRtf.childCount; i++)
            {
                Destroy(e_petTwoSpineRtf.GetChild(i).gameObject);
            }

            if (pet1SpineGo != null)
            {
                ReleaseGameObject(pet1SpineGo);
                pet1SpineGo = null;
            }

            if (pet2SpineGo != null)
            {
                ReleaseGameObject(pet2SpineGo);
                pet2SpineGo = null;
            }
        }

        private void ClearEquipInfo()
        {
            //for (int i = 0; i < EquipObjs.Count; i++)
            //{
            //    var equipObj = EquipObjs[i];
            //    equipObj.gameObject.SetActive(false);
            //}
        }

        protected override void OnCopyIdBtn()
        {
#if BEEWORD_DH_ONLINE
            DeviceUtility.CopyToClipboard(roleId.ToString());
#else
            UnityEngine.GUIUtility.systemCopyBuffer = roleId.ToString();
#endif
            GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfChat10));
        }

        protected override void OnAttrBtn()
        {
            RoleInfoController.Instance.OpenPlayerAttrDetailUI(campDigestDetail.Leader.Attrs, power);
        }

        protected override void OnPetOneClickBtn()
        {
            if (petOne == null)
                return;
            RoleInfoController.Instance.OpenPlayerPetDetailUI(new PetEntity(petOne), 0);
        }

        protected override void OnPetTwoClickBtn()
        {
            if (petTwo == null)
                return;
            RoleInfoController.Instance.OpenPlayerPetDetailUI(new PetEntity(petTwo), 1);
        }

        protected override void OnShieldBtn()
        {
#if BEEWORD_DH_ONLINE
            var isBlocked = DH.UChat.UChat.Instance.IsPlayerBlocked(roleId);
            if (isBlocked)
            {
                DH.UChat.UChat.Instance.UnBlockPlayer(roleId, (code, errStr) =>
                {
                    if (code == 0)
                    {
                        RefreshBottomBtnState();
                    }
                });
            }
            else
            {
                DH.UChat.UChat.Instance.BlockPlayer(roleId, (code, errStr) =>
                {
                    if (code == 0)
                    {
                        RefreshBottomBtnState();
                    }
                });
            }
#endif
        }

        protected override void OnChatBtn()
        {
#if BEEWORD_DH_ONLINE
            DH.UChat.UChat.Instance.OpenPrivate(roleId);
#endif
            CloseUI();
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        public override void OnClose()
        {
            ClearPetsObject();
            ClearEquipInfo();
        }

    }
}

#endif  // [disabled]
