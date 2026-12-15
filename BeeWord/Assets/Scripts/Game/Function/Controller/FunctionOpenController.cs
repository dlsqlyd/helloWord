using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BGame.Battle;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Base;
using SP.Framework;
using UnityEngine;
using UnityEngine.Scripting;

namespace Slot.Game
{
    public class FunctionOpenController : BaseController<FunctionOpenController>
    {
        [Preserve]
        public FunctionOpenController() { }
        public const string FunctionPreviewUIPath = "prefabs/ui/function/function_preview_ui.prefab";
        private const string uiPath = "prefabs/ui/function/function_open_ui.prefab";
        private string functionKey = "function_open_id_key";
        private List<FunctionOpenCfg> showFunctionUICfgs;

        public bool HaveHandleOpenFunctionUI { get; private set; }

        public override void InitController()
        {
            showFunctionUICfgs = new List<FunctionOpenCfg>();
            HaveHandleOpenFunctionUI = false;
        }

        public bool IsUnlock(int type, bool showTips = true)
        {
            FunctionOpenCfg cfg = ConfigCenter.FunctionOpenCfgColl.GetDataById(type);
            return IsUnLock(cfg, showTips);
        }

        private bool IsUnLock(FunctionOpenCfg cfg, bool showTips)
        {
            if (cfg == null) return true;

            bool isUnlock = true;
            int stageCondition = cfg.Stage;
            if (stageCondition > 0)
            {
                isUnlock = DataCenter.AdventureData.PassLevel >= stageCondition;
                if (!isUnlock && showTips)
                {
                    string str = $"{stageCondition / 100}-{stageCondition % 100}";
                    GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText4, str));
                }
                if (!isUnlock)
                    return false;
            }

            int playerLevelCondition = cfg.Level;
            if (playerLevelCondition > 0)
            {
                isUnlock = DataCenter.RoleData.RoleLv >= playerLevelCondition;
                // if (!isUnlock && showTips)
                    // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkill7, playerLevelCondition));
                if (!isUnlock)
                    return false;
            }

            int forgeLevelCondition = cfg.ForgeLevel;
            if (forgeLevelCondition > 0)
            {
                isUnlock = DataCenter.RoleData.SlotLv >= forgeLevelCondition;
                if (!isUnlock && showTips)
                    GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipmentText13, forgeLevelCondition));
                if (!isUnlock)
                    return false;
            }
            
            var mainTask = cfg.MainTask;
            if (mainTask > 0)
            {
                isUnlock = DataCenter.MainTaskData.TaskComplete >= mainTask;
                if (!isUnlock && showTips)
                    GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips49, mainTask));
                if (!isUnlock)
                    return false;
            }

            return isUnlock;
        }

        public void OpenUI(int functionId)
        {
            ManagerCenter.UiMgr.OpenUI<FunctionOpenUI>(uiPath, functionId);
        }

        private void SaveFunctionId(int functionId)
        {
            DataUtils.SetLocalPrivateIntData(functionKey + functionId, 1);
            DataEvent.FunctionOpenContainer.TriggerEvent(FunctionOpenType.NewFunctionUnLock, functionId);
        }

        private bool GetFunctionId(int id)
        {
            return DataUtils.GetLocalPrivateIntData(functionKey + id, 0) == 1;
        }

        public void CheckBattleTriggerFunctionUI()
        {
            if (!HaveHandleOpenFunctionUI) return;
            HaveHandleOpenFunctionUI = false;
            CheckAndShowFunctionUI();
        }

        public bool CheckAndShowFunctionUI()
        {
            // 如果当前在战斗中，也不弹出提示
            bool bInBattle = ManagerCenter.SceneMgr.CurrentScene is BattleScene;
            if (bInBattle)
            {
                HaveHandleOpenFunctionUI = true;
                return false;
            }

            var ui = ManagerCenter.UiMgr.GetUI(uiPath);
            if (ui != null) return true;  // 如果当前有功能弹窗界面打开，则暂时不处理

            showFunctionUICfgs.Clear();
            var cfgs = ConfigCenter.FunctionOpenCfgColl.DataItems;
            for (int i = 0; i < cfgs.Count; i++)
            {
                var cfg = cfgs[i];

                bool isShown = GetFunctionId(cfg.Id);
                if (isShown) continue;

                bool isUnlock = IsUnLock(cfg, false);
                if (!isUnlock) continue;

                if (cfg.Page == 0)
                {
                    SaveFunctionId(cfg.Id);
                    continue;
                }

                showFunctionUICfgs.Add(cfg);
            }

            int showCount = showFunctionUICfgs.Count;
            if (showCount == 0) return false;

            showFunctionUICfgs.Sort((a, b) =>
            {
                if (a.Stage != b.Stage) return a.Stage.CompareTo(b.Stage);
                if (a.Level != b.Level) return a.Level.CompareTo(b.Level);
                return a.Id.CompareTo(b.Id);
            });

            var showCfg = showFunctionUICfgs[0];
            int cfgId = showCfg.Id;

            SaveFunctionId(cfgId);

            if (showCfg.Page == 1 && HaveHandleOpenFunctionUI)
            {
                HaveHandleOpenFunctionUI = false;
                OpenUI(cfgId);
                DataEvent.GuideContainer.TriggerEvent(GuideEventType.NewFunctionUnLock, cfgId);
                return true;
            }
            return false;
        }


        public override void InitEventListener()
        {
            DataEvent.MainContainer.AddListener<int>(MainDataType.PlayerUP, HandleRoleLvUp);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSettleMainLevel, HandleSettleMainLevel);
        }

        public override void RemoveEventListener()
        {
            DataEvent.MainContainer.RemoveListener<int>(MainDataType.PlayerUP, HandleRoleLvUp);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSettleMainLevel, HandleSettleMainLevel);
        }

        private void HandleRoleLvUp(int roleLevel)
        {
            //// 玩家升级
            //HaveHandleOpenFunctionUI = true;
            //CheckAndShowFunctionUI();
        }


        // 主线关卡结算
        private void HandleSettleMainLevel(IMessage message)
        {
            var data = message as RspSettleMainLevel;
            if (data.Status != 0) return;
            HaveHandleOpenFunctionUI = true;
        }

        public void MainTaskRewardCb()
        {
            HaveHandleOpenFunctionUI = true;
            CheckAndShowFunctionUI();
        }
    }
}
