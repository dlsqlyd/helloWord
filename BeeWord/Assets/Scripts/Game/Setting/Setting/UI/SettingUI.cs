#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using System.Collections.Generic;
using System.Linq;
using BGame.Battle;
#if BEEWORD_DH_ONLINE
using DH.NativeCore.Platform;
#endif
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using DH.ComponentUI;
using UnityEngine.Rendering.Universal;

namespace Slot.Game
{
    public class SettingUI : SettingUIBase
    {
        public override bool FullScreen => false;

        // public AvatarObj avatarObj;
        public Slider musicSlider;
        public Slider soundSlider;
        // public Toggle noiseToggle;

        // public Image noiseBgImg;
        public RectTransform langContentRtf;

        private readonly List<string> langNameList = new List<string>()
        {
            "English", "简体中文", "繁体中文", "日本語", "한국어", //"Español", "Português", "ไทย",
        };

        private readonly List<string> langCodeList = new List<string>()
        {
            "en", "cn","zh", "ja", "ko", //"es", "pt", "th",
        };

        private SettingUILangCell lastLangCell;
        private string curLangCode;
        private FilmGrain filmGrain;

        public override void Init()
        {
            base.Init();
            musicSlider.onValueChanged.AddListener(OnMusicValueChange);
            soundSlider.onValueChanged.AddListener(OnSoundValueChange);
            // noiseToggle.onValueChanged.AddListener(OnNoiseToggleChange);
            //
            // avatarObj.Init();
            // avatarObj.SetBaseUI(this);
            // avatarObj.ClickCall = () =>
            // {
            //     SettingController.Instance.OpenSettingAvatarUI();
            //     DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.AvatarNew, 1);
            // };
            // revoketBtn.AddClickListener(OnRevokeBtn);
        }

        public override void InitEventListener()
        {
            // GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspChangeAvatar, HandleRspChangeAvatar);
            // GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspChangeName, HandleRspChangeName);
            // DataEvent.MainContainer.AddListener(MainDataType.RefreshExp, HandleRefreshExp);
            // DataEvent.MainContainer.AddListener<int>(MainDataType.PlayerUP, HandlePlayerUP);
        }

        public override void RemoveEventListener()
        {
            // DataEvent.MainContainer.RemoveListener(MainDataType.RefreshExp, HandleRefreshExp);
            // DataEvent.MainContainer.RemoveListener<int>(MainDataType.PlayerUP, HandlePlayerUP);
            // GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspChangeAvatar, HandleRspChangeAvatar);
            // GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspChangeName, HandleRspChangeName);
        }

        // private void HandleRspChangeAvatar(IMessage message)
        // {
        //     var data = message as RspChangeAvatar;
        //     if (data.Status != 0)
        //         return;
        //
        //     RefreshPlayerInfo();
        // }
        //
        // private void HandleRspChangeName(IMessage message)
        // {
        //     var data = message as RspChangeName;
        //     if (data.Status != 0)
        //         return;
        //
        //     RefreshPlayerInfo();
        // }
        //
        // private void HandleRefreshExp()
        // {
        //     RefreshExpSlider();
        // }
        //
        // private void HandlePlayerUP(int level)
        // {
        //     RefreshLevel();
        //     RefreshExpSlider();
        // }
        //
        // private void RefreshLevel()
        // {
        //     e_levelTxt.text = DataCenter.RoleData.RoleLv.ToString();
        // }

        public override void Refresh()
        {
            base.Refresh();
            var cus = CustomerController.Instance;
            // cus.CheckNews();
            // revoketBtn.gameObject.SetActive(false);

            // if (ManagerCenter.UiMgr.volume.profile.TryGet(out FilmGrain filmGrain))
            // {
            //     this.filmGrain = filmGrain;
            // }

            RefreshText();
            int value = ManagerCenter.SoundMgr.GetBgmVolume();
            e_musicTxt.text = ((int)value).ToString();
            musicSlider.value = value;
            value = ManagerCenter.SoundMgr.GetEffectVolume();
            e_soundTxt.text = ((int)value).ToString();
            soundSlider.value = value;
            e_idTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingTips2) +
                           DataCenter.RoleData.CurRole.Id;
            // 噪点开关
            // var noiseStatus = SettingController.Instance.NoiseStatus;
            // if (noiseStatus)
            // {
            //     e_noiseStatusTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingTips28);
            //     noiseToggle.isOn = true;
            //     noiseBgImg.enabled = false;
            // }
            // else
            // {
            //     e_noiseStatusTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingTips29);
            //     noiseToggle.isOn = false;
            //     noiseBgImg.enabled = true;
            // }

            RefreshCurLangName();
            // RefreshPlayerInfo();
            if (PayController.Instance.IsIOSExamine)
            {
                e_mailBtn.gameObject.SetActive(false);
                e_noticeBtn.gameObject.SetActive(false); //客服按钮
                // revoketBtn.gameObject.SetActive(true);
            }
#if UNITY_WEBGL && Mr_MiNi && !UNITY_EDITOR
            loginOutBtn.gameObject.SetActive(false);
			revoketBtn.gameObject.SetActive(false);
			e_mailBtn.gameObject.SetActive(true);
			e_noticeBtn.gameObject.SetActive(true);//客服按钮
#else
            // loginOutBtn.gameObject.SetActive(true);
#endif
            //SettingController.Instance.SendReqRoleInfo(DataCenter.RoleData.CurRole.Id);
        }

        private void RefreshText()
        {
            e_settingTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfText1);
            e_langTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingTips10);
            e_musicTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingTips8);
            e_soundTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingTips9);
            // e_mailBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingTips12);
            // e_noticeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingBtn10);
            e_policyTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingTips13);
            e_agreementTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingTips14);
            // e_btnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingTips23);
            // e_customerServiceBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingTips11);
            // e_noiseTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingTips27);
            e_loginOutTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingBtn5);
        }

        // private void RefreshExpSlider()
        // {
        //     e_expProgressImg.fillAmount = RoleController.Instance.GetPlayerUpProgress();
        //     var maxLv = ConfigCenter.PlayerLevelCfgColl.DataItems.Count;
        //     if (DataCenter.RoleData.RoleLv >= maxLv)
        //     {
        //         e_expTxt.gameObject.SetActive(false);
        //     }
        //     else
        //     {
        //         e_expTxt.gameObject.SetActive(true);
        //         int curRoleLevel = DataCenter.RoleData.RoleLv;
        //         int nextRoleLevel = curRoleLevel + 1;
        //
        //         var levelCfg = ConfigCenter.PlayerLevelCfgColl.GetDataById(curRoleLevel);
        //         var nextLevelCfg = ConfigCenter.PlayerLevelCfgColl.GetDataById(nextRoleLevel);
        //
        //         var curExp = DataCenter.BagData.GetItemNum(ItemConst.PlayerExp) - levelCfg.Allitem;
        //         var nextExp = nextLevelCfg.Allitem - levelCfg.Allitem;
        //         e_expTxt.text = $"{GameUtils.Num2Str(curExp)}/{GameUtils.Num2Str(nextExp)}";
        //     }
        // }

        private void RefreshCurLangName()
        {
            var index = langCodeList.FindIndex(c => c.Equals(ManagerCenter.I18NMgr.CurLanguageName));
            index = Mathf.Clamp(index, 0, langNameList.Count);
            e_langNameTxt.text = langNameList[index];
            curLangCode = langCodeList[index];
        }

        // private void RefreshPlayerInfo()
        // {
        //     // avatarObj.Refresh(0);
        //     e_powerTxt.text = GameUtils.Num2Str(DataCenter.RoleData.Power);
        //     e_playerNameTxt.text = DataCenter.RoleData.CurRole.Name;
        //     e_serverTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingTips3) +
        //                        DataCenter.RoleData.CurRole.Sid;
        //
        //     e_titleTxt.text = GameUtils.GetTitleName(DataCenter.TitleData.CurTitle, true, true, true);
        //     e_levelTxt.text = DataCenter.RoleData.RoleLv.ToString();
        //     e_expProgressImg.fillAmount = RoleController.Instance.GetPlayerUpProgress();
        //     var maxLv = ConfigCenter.PlayerLevelCfgColl.DataItems.Count;
        //     if (DataCenter.RoleData.RoleLv >= maxLv)
        //     {
        //         e_expTxt.gameObject.SetActive(false);
        //     }
        //     else
        //     {
        //         e_expTxt.gameObject.SetActive(true);
        //         var curExp = DataCenter.BagData.GetItemNum(ItemConst.PlayerExp) - ConfigCenter.PlayerLevelCfgColl
        //             .GetDataById(DataCenter.RoleData.RoleLv)?.Allitem ?? 0;
        //         var nextExp = ConfigCenter.PlayerLevelCfgColl.GetDataById(DataCenter.RoleData.RoleLv + 1)?.Allitem -
        //             ConfigCenter.PlayerLevelCfgColl.GetDataById(DataCenter.RoleData.RoleLv)?.Allitem ?? 0;
        //         e_expTxt.text =
        //             $"{GameUtils.Num2Str(curExp)}/" +
        //             $"{GameUtils.Num2Str(nextExp)}";
        //     }
        //
        //     if (DataCenter.GuildData.SelfGuild == null)
        //     {
        //         e_allianceTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingTips30) +
        //                              ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText25);
        //     }
        //     else
        //     {
        //         e_allianceTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingTips30) +
        //                              DataCenter.GuildData.SelfGuild.Name;
        //     }
        // }

        private void SwitchLang()
        {
            if (curLangCode == ManagerCenter.I18NMgr.CurLanguageName)
            {
                e_langArrowRtf.localScale = new Vector3(1f, 1f, 1f);
                e_lanCloseBtn.gameObject.SetActive(false);
                return;
            }

            ManagerCenter.I18NMgr.SwitchLanguage(curLangCode);
            SettingController.Instance.SendSetLang();
            e_langArrowRtf.localScale = new Vector3(1f, 1f, 1f);
            e_lanCloseBtn.gameObject.SetActive(false);
            RefreshCurLangName();
        }

        protected override void OnLangScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as SettingUILangCell;
            cell.SetParentUI(this);
            cell.e_langSelectBtn.AddClickListener(() =>
            {
                if (lastLangCell != null)
                {
                    lastLangCell.e_selectedGo.SetActive(false);
                }

                curLangCode = langCodeList[cell.dataIndex];
                cell.e_selectedGo.SetActive(true);
                lastLangCell = cell;
                SwitchLang();
            });
        }

        protected override void OnLangScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as SettingUILangCell;
            cell.Refresh(langNameList[idx], curLangCode.Equals(langCodeList[idx]));
        }

        private void OnMusicValueChange(float value)
        {
            ManagerCenter.SoundMgr.SaveBgmVolume((int)value);
            ManagerCenter.SoundMgr.RefreshBgmVolume();
            e_musicTxt.text = ((int)value).ToString();
        }

        private void OnSoundValueChange(float value)
        {
            ManagerCenter.SoundMgr.SaveEffectVolume((int)value);
            ManagerCenter.SoundMgr.RefreshEffectVolume();
            e_soundTxt.text = ((int)value).ToString();
        }

        // private void OnNoiseToggleChange(bool value)
        // {
        //     if (value)
        //     {
        //         DataUtils.SetLocalPublicIntData(SettingController.NOISE_KEY, 1);
        //         e_noiseStatusTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingTips28);
        //         noiseBgImg.enabled = false;
        //         filmGrain.intensity.value = SettingController.Instance.NoiseDefault;
        //     }
        //     else
        //     {
        //         DataUtils.SetLocalPublicIntData(SettingController.NOISE_KEY, 0);
        //         e_noiseStatusTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingTips29);
        //         noiseBgImg.enabled = true;
        //         filmGrain.intensity.value = 0;
        //     }
        // }

        protected override void OnLanguageBtn()
        {
            e_langArrowRtf.localScale = new Vector3(1f, -1f, 1f);
            e_lanCloseBtn.gameObject.SetActive(true);
            e_langScroll.RefillCells(langNameList.Count);
            var rect = e_langScroll.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(rect.sizeDelta.x,
                e_langCell.Height * langNameList.Count + 7 * 2); 
            langContentRtf.anchoredPosition=Vector2.zero;
        }

        protected override void OnLanCloseBtn()
        {
            e_langArrowRtf.localScale = new Vector3(1f, 1f, 1f);
            e_lanCloseBtn.gameObject.SetActive(false);
        }

//         protected override void OnCustomerServiceBtn()
//         {
// // #if !UNITY_WEBGL && !WECHAT_MINI
//             // UComponentUI.Instance.OpenAnnouncementDlg(false);
//             OnClickCustom();
// // #else
// //             //TODO
// // #endif
//         }
//
//         protected override void OnNoticeBtn()
//         {
//             UComponentUI.Instance.OpenAnnouncementDlg(false);
//         }
//
//         private void OnClickCustom()
//         {
// #if UNITY_WEBGL && Mr_MiNi && !UNITY_EDITOR
//             GameCenter.MrAdapter.OpenCustomer();
// #else
//             CustomerController.Instance.hasNewsStr = "False";
//             CustomerController.Instance.OpenCustomerService();
//             DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.GameServiceTriger);
// #endif
//         }
//
//         protected override void OnMailBtn()
//         {
//             MailController.Instance.OpenMailUI();
//         }

        protected override void OnPolicyBtn()
        {
#if UNITY_WEBGL && Mr_MiNi
			UComponentUI.Instance.OpenPrivacyAgreementUI();
#else
            string privacyUrl = "https://www.dhgames.cn/other/privacy-en.html";
            Application.OpenURL(privacyUrl);
#endif
        }

        protected override void OnAgreementBtn()
        {
#if UNITY_WEBGL && Mr_MiNi
			UComponentUI.Instance.OpenUserAgreementUI();
#else
            string userUrl = "https://www.dhgames.cn/other/register-en.html";
            Application.OpenURL(userUrl);
#endif
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        // protected override void OnPlayerNameBtn()
        // {
        //     SettingController.Instance.OpenSettingReNameUI();
        // }
        //
        protected override void OnIdBtn()
        {
#if BEEWORD_DH_ONLINE
            DeviceUtility.CopyToClipboard(DataCenter.RoleData.CurRole.Id.ToString());
#else
            UnityEngine.GUIUtility.systemCopyBuffer = DataCenter.RoleData.CurRole.Id.ToString();
#endif
            GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfChat10));
        }

        protected override void OnLoginOutBtn()
        {
            CommonTipsPopUI.TipsData paramData = new CommonTipsPopUI.TipsData();
            paramData.Title = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips);
            paramData.Content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingTips19);
            paramData.OkCall = () =>
            {
                LoginController.Instance.Logout(true, () =>
                {
                    GameEvent.BattleContainer.TriggerEvent(BattleEventType.StopGame);
                    GameUtils.ClearGreyText();
                    SP.Base.RETime.Instance.CreateSchedule(() =>
                    {
                        ManagerCenter.NetMgr.Close();
                        InitNetTask.ClearAndEnterRelogin();
                    }, 0.5f);
                });
            };
            CommonPopUIController.Instance.OpenTips(paramData);
        }

        // private void OnRevokeBtn()
        // {
        //     CommonTipsPopUI.TipsData paramData = new CommonTipsPopUI.TipsData();
        //     paramData.Title = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips);
        //     paramData.Content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIOS2);
        //     paramData.OkCall = () =>
        //     {
        //         LoginController.Instance.Logout(true, () =>
        //         {
        //             RoleInfoController.Instance.SendReqRevokeRole();
        //             GameEvent.BattleContainer.TriggerEvent(BattleEventType.StopGame);
        //             SP.Base.RETime.Instance.CreateSchedule(() =>
        //             {
        //                 ManagerCenter.NetMgr.Close();
        //                 InitNetTask.ClearAndEnterRelogin();
        //             }, 0.5f);
        //         });
        //     };
        //     CommonPopUIController.Instance.OpenTips(paramData);
        // }
    }
}
#endif  // [disabled]
