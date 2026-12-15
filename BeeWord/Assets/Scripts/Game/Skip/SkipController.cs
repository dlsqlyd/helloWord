using SP.Framework;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using System.Collections.Generic;
using BGame.Battle;
using UnityEngine.Scripting;

namespace Slot.Game
{
    public enum SkipFromType
    {
        Normal,
        FunctionOpen,  // 来源于功能开启弹窗界面
        MainTask, // 来源于主线任务跳转
    }

    public class SkipController : BaseController<SkipController>
    {
        [Preserve]
        public SkipController() { }

        public override void InitController()
        {
        }

        public override void ClearController()
        {
        }

        public void SkipByGetWayCfgId(int getWayCfgId, bool showLockTips = true, System.Action callback = null)
        {
            bool isIOSExamine = PayController.Instance.IsIOSExamine;
            if (isIOSExamine && getWayCfgId == 1) // 审核模式下不跳转到商店界面
            {
                return;
            }

            GetWaysCfg getWaysCfg = ConfigCenter.GetWaysCfgColl.GetDataById(getWayCfgId);
            if (getWaysCfg == null) return;
            int functionId = getWaysCfg.FunctionID;
            FunctionType functionType = (FunctionType)functionId;
            SkipByFunctionType(functionType, getWaysCfg.FunctionParam, showLockTips, callback);
        }

        public void SkipByFunctionType(FunctionType functionType, List<string> uiParams = null, bool showLockTips = true, System.Action callback = null)
        {
            bool isUnlock = GameUtils.CheckModuleIsOpen(functionType, showLockTips);
            if (!isUnlock)
            {
                callback?.Invoke();
                return;
            }

            int paramsCount = uiParams?.Count ?? 0;
            int subTag1 = 0;
            int subTag2 = 0;
            if (paramsCount > 0) int.TryParse(uiParams[0], out subTag1);
            if (paramsCount > 1) int.TryParse(uiParams[1], out subTag2);

            if (functionType == FunctionType.Shop)
            {
                if (subTag2 == 1)
                {
                    if (!GameUtils.CheckModuleIsOpen(FunctionType.Guild, showLockTips))
                    {
                        callback?.Invoke();
                        return;
                    }

                    if (!DataCenter.GuildData.HaveGuild)
                    {
                        GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild114));
                        callback?.Invoke();
                        return;
                    }
                }

                if (subTag2 == 2)
                {
                    if (!GameUtils.CheckModuleIsOpen(FunctionType.Arena, showLockTips))
                    {
                        callback?.Invoke();
                        return;
                    }
                }
            }

            var functionCfg = ConfigCenter.FunctionOpenCfgColl.GetDataById((int)functionType);
            Skip(functionType, functionCfg, subTag1, subTag2, callback);
        }

        private void Skip(FunctionType functionType, FunctionOpenCfg functionCfg, int subTag1 = 0, int subTag2 = 0, System.Action callback = null)
        {
            //只保留主页
            BaseUI baseUI = ManagerCenter.UiMgr.GetTopUI();
            if (baseUI != null && !(baseUI is MainUI))
                ManagerCenter.UiMgr.CloseAllUIFilterOther(MainController.Instance.uiPath);

            switch (functionType)
            {
                case FunctionType.Chat:
                    GameEvent.MainUIContainer.TriggerEvent(MainUIType.SwitchTag, MainUITagType.Role, 0, 0);
#if BEEWORD_DH_ONLINE
                    DH.UChat.UChat.Instance.Open();
#endif
                    break;
                case FunctionType.Arena:
                    GameEvent.MainUIContainer.TriggerEvent(MainUIType.SwitchTag, MainUITagType.Instance, (int)InstacneType.Arena, 0);
                    break;
                case FunctionType.Weapon:
                    GameEvent.MainUIContainer.TriggerEvent(MainUIType.SwitchTag, MainUITagType.Role, 0, 0);
                    WeaponController.Instance.OpenWeaponMainUI();
                    break;
                case FunctionType.Equip:
                    GameEvent.MainUIContainer.TriggerEvent(MainUIType.SwitchTag, MainUITagType.Role, 0, 0);
                    break;
                case FunctionType.WorldBoss:
                    GameEvent.MainUIContainer.TriggerEvent(MainUIType.SwitchTag, MainUITagType.Instance, (int)InstacneType.WorldBoss, 0);
                    break;
                case FunctionType.Title:
                    GameEvent.MainUIContainer.TriggerEvent(MainUIType.SwitchTag, MainUITagType.Role, 0, 0);
                    if (subTag1 == 2)
                    {
                        TitleController.Instance.OpenTitleTaskUI();
                    }
                    else
                    {
                        TitleController.Instance.OpenTitleMainUI();
                    }
                    break;
                case FunctionType.Talent:
                    GameEvent.MainUIContainer.TriggerEvent(MainUIType.SwitchTag, MainUITagType.Role, 0, 0);
                    TalentController.Instance.OpenTalentMainUI();
                    break;
                case FunctionType.Guild:
                    GuildController.Instance.SendGuildSync(true, () =>
                    {
                        if (subTag1 == 2)
                        {
                            GuildController.Instance.OpenGuildBossUI();
                        }
                    });
                    break;
                case FunctionType.Tower:
                    GameEvent.MainUIContainer.TriggerEvent(MainUIType.SwitchTag, MainUITagType.Instance, (int)InstacneType.Tower, 0);
                    break;
                case FunctionType.Shop:
                    {
                        BottomPageTag tag = BottomPageTag.ShopMain;
                        if (subTag1 > 0) tag = (BottomPageTag)subTag1;
                        GameEvent.MainUIContainer.TriggerEvent(MainUIType.SwitchTag, MainUITagType.Shop, (int)tag, subTag2);
                    }
                    break;
                case FunctionType.Task:
                    {
                        // 任务跳转
                    }
                    break;
                case FunctionType.Battle:
                    break;
                case FunctionType.HangUp:
                    break;
                case FunctionType.Skill:
                    GameEvent.MainUIContainer.TriggerEvent(MainUIType.SwitchTag, MainUITagType.Role, 0, 0);
                    BottomPageTag skillTag = BottomPageTag.SkillMain;
                    if (subTag1 > 0) skillTag = (BottomPageTag)subTag1;
                    SkillController.Instance.OpenSkillMainUI(skillTag);
                    break;
                case FunctionType.Adventure:
                    GameEvent.MainUIContainer.TriggerEvent(MainUIType.SwitchTag, MainUITagType.Adventure, 0, 0);
                    break;
                default:
                    GameUtils.ShowToast(ConfigCenter.GetGlobalString("Coming Soon..."));
                    break;
            }
            callback?.Invoke();

        }
    }
}