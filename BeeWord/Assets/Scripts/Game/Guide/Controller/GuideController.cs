#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using System.Collections;
using System.Collections.Generic;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Base;
using SP.Framework;
using UnityEngine;
using UnityEngine.Scripting;
using BGame.Battle;
using Google.Protobuf;

namespace Slot.Game
{
    public class GuideController : BaseController<GuideController>
    {
        [Preserve]
        public GuideController() { }
        public const string EnableGuideKey = "GuideEnableGuideKey";
        public const string GuideNotForcedCompletedKey = "Guide_NotForced_Completed_key";

#if UNITY_EDITOR
        public bool IsEnableGuide => DataUtils.GetLocalPublicIntData(GuideController.EnableGuideKey, 0) == 1; // 编辑器下默认关闭
#else
        public bool IsEnableGuide => DataUtils.GetLocalPublicIntData(GuideController.EnableGuideKey, 1) == 1; // 真机模式下默认打开
#endif
        public bool InGuide => isInGuide; // 是否正在引导中

        public GuideUI GuideUI { get; private set; }

        public List<GuideGroupData> guideGroupList; // 引导组数据列表
        private Dictionary<int, GuideGroupData> guideGroupDict; // 引导组数据字典
        private List<TutorialCfg> notForcedGuideCfgs; // 非强制引导配置
        private GuideGroupData currentGroup;   // 当前活跃的引导组
        private int curStepIdx; // 当前引导步骤索引
        private readonly int saveServerGroupIdFactor = 1000; // 保存到后端组id因素
        private int BattleGuideGroupId = 10001;
        private int BattleGuideOverGroupId = 10003;
        private static readonly int[] SuppressRandomDropMergeGuideIds = { 30001003, 30001004 }; // 掉落不参与合成的引导步骤

        private string guideInfo; // 所有已完成的引导Id，中间使用"-"作为连接符号

        private bool isInGuide; // 是否在引导中
        private bool isGuideSuspended; // 目标界面被其他界面盖住时软挂起
        private List<int> guidedGroupIds; // 本次登录期间已经执行完成的引导组Id

        private string serverGuideVersion; // 当前服务器引导版本
        private string clientGuideVersion; // 当前客户端引导版本
        public bool isGuideToMainScene; // 是否从第一场战斗返回主城

        private GuideGroupData waitGuide; // 等待引导

        private bool afterLoginIsAllGuideSkip; // 登录之后是否所有引导都跳过


        private int bossCastSkillCount;  // boss释放技能次数

        private int waitServerMsgGuideId; // 等待服务器消息回来的引导


        public override void InitController()
        {
            base.InitController();
            isGuideToMainScene = false;
            guideGroupList = new List<GuideGroupData>();
            guideGroupDict = new Dictionary<int, GuideGroupData>();
            notForcedGuideCfgs = new List<TutorialCfg>();
            guidedGroupIds = new List<int>();
            guideInfo = string.Empty;
            isInGuide = false;
            isGuideSuspended = false;
            waitGuide = null;
            afterLoginIsAllGuideSkip = false;
            bossCastSkillCount = 0;
            InitGuideDatas();
        }

        public override void ClearController()
        {
            waitGuide = null;
            isGuideSuspended = false;
        }

        public void SetGuideUI(GuideUI guideUI)
        {
            GuideUI = guideUI;
        }

        public bool IsBattleGuide()
        {
            if (!IsEnableGuide)
                return false;
            bool isSameVersion = CompareIsSameGuideVersion();
            if (!isSameVersion)
                return false;
            // if (!guideGroupDict.ContainsKey(BattleGuideGroupId))
            //     return true;
            // GuideGroupData data = guideGroupDict[BattleGuideGroupId];
            // return data.State == GuideGroupState.NotStarted;
            return !guideInfo.Contains((BattleGuideGroupId * saveServerGroupIdFactor).ToString());
        }
        /// <summary>
        /// 初始化引导系统
        /// </summary>
        private void InitGuideDatas()
        {
            guideGroupList.Clear();
            guideGroupDict.Clear();
            var cfgs = ConfigCenter.TutorialCfgColl.DataItems;
            for (int i = 0; i < cfgs.Count; i++)
            {
                var cfg = cfgs[i];
                int id = cfg.Id;
                if (cfg.GuideType == (int)GuideType.None)
                {
                    clientGuideVersion = id.ToString(); // 记录当前前端引导版本
                    continue;
                }

                if (cfg.GuideType == (int)GuideType.NotForced)
                {
                    notForcedGuideCfgs.Add(cfg);
                    continue;
                }

                int groupId = id / 1000;
                if (!guideGroupDict.TryGetValue(groupId, out var group))
                {
                    int guideType = cfg.GuideType;
                    group = new GuideGroupData(groupId, guideType);
                    guideGroupDict.Add(groupId, group);
                    guideGroupList.Add(group);
                }
                var step = new GuideStepData(cfg);
                group.Steps.Add(step);
            }

            //// 按优先级排序引导组
            //guideGroupList.Sort((a, b) => a.priority.CompareTo(b.priority)); // 先进行优先级排序
        }

        // 重新上线，继续上次引导
        public void ReloadGuideData()
        {
            guideInfo = DataCenter.RoleData.GuideInfo;
            serverGuideVersion = GetGuideVersion(guideInfo);
            bool isSameVersion = CompareIsSameGuideVersion();
            if (!isSameVersion) return;
            var guides = guideInfo.Split('+');

            int guideLen = guides.Length;
            if (guideLen > 1)
            {
                // afterLoginIsAllGuideSkip = true;
                return;
            }

            List<int> parsedGroupIds = new List<int>();
            for (int i = 0; i < guides.Length; i++)
            {
                string val = guides[i];
                var vals = val.Split('-');
                if (vals.Length <= 1) continue;

                bool bGroupIdPassed = int.TryParse(vals[0], out int groupId);
                if (!bGroupIdPassed) continue;

                bool bStepIdxPassed = int.TryParse(vals[1], out int stepIdx);
                if (!bStepIdxPassed) continue;

                int nextStepIdx = stepIdx + 1;
                groupId = groupId / saveServerGroupIdFactor;
                if (parsedGroupIds.Contains(groupId)) continue;
                parsedGroupIds.Add(groupId);
                guideGroupDict.TryGetValue(groupId, out var groupData);
                if (groupData != null && groupData.GuideType == GuideType.Forced && nextStepIdx < groupData.Steps.Count)
                {
                    currentGroup = groupData;
                    curStepIdx = nextStepIdx;
                    break;
                }
            }
        }

        public bool CheckAndContinueGuide()
        {
            if (!IsEnableGuide) return false;

            if (currentGroup != null)
            {
                StartGroup(currentGroup, curStepIdx);
                return true;
            }
            return false;
        }

        public bool GetNotForcedHaveGuided(GuideTriggerType triggerType, int param)
        {
            var cfg = notForcedGuideCfgs.Find(c => c.TriggerType == (int)triggerType && c.TriggerParam1 == param.ToString());
            if (cfg == null) return true;
            var cacheData = DataUtils.GetLocalPrivateStrData(GuideNotForcedCompletedKey, string.Empty);
            bool guided = cacheData.Contains(cfg.Id.ToString());
            return guided;
        }

        public void SaveNotForcedGuide(GuideTriggerType triggerType, int param)
        {
            var cfg = notForcedGuideCfgs.Find(c => c.TriggerType == (int)triggerType && c.TriggerParam1 == param.ToString());
            if (cfg == null) return;

            var cacheData = DataUtils.GetLocalPrivateStrData(GuideNotForcedCompletedKey, string.Empty);
            bool guided = cacheData.Contains(cfg.Id.ToString());
            if (!guided)
            {
                cacheData += $"-{cfg.Id}";
                DataUtils.SetLocalPrivateStrData(GuideNotForcedCompletedKey, cacheData);
            }
        }

        /// <summary>
        /// 开始引导组
        /// </summary>
        private void StartGroup(GuideGroupData group, int startIndex)
        {
            if (afterLoginIsAllGuideSkip) return; // 如果登录之后已经有过新手引导，就不再引导了

            isInGuide = true;
            FirstTopUpController.Instance.NeedCheckLoginPopUp = false;
            isGuideSuspended = false;
            currentGroup = group;
            guidedGroupIds.Add(group.GroupId);
            group.StartGroup(startIndex);
            var currentStepData = group.GetCurrentStep();
            bool isSave = currentStepData.Cfg.IsSave == 1;
            if (isSave)
            {
                RecordGuideInfo(group); // 保存进度
            }

            if (string.IsNullOrEmpty(guideInfo)) // 如果还没走过引导版本，则需要上传保存版本数据
            {
                guideInfo = WriteGuideVersion(guideInfo);
                SendSetGuideSteps(guideInfo);
            }

            bool waitBuildingUpgradeComplete = currentStepData.Cfg.GuideMaskShield == 1 && currentStepData.Cfg.DelayFinishTime > 0;
            if (waitBuildingUpgradeComplete)
            {
                waitGuide = group;
            }
            
            GuideUI.StartGuide(currentStepData, waitBuildingUpgradeComplete, true);
            if (currentStepData.ActionType == GuideActionType.StopMatchTips
                || currentStepData.ActionType == GuideActionType.MatchTipIndex)
                ExecuteStepAction(currentStepData);

            RELog.Log($"开始引导组 groupId: {group.GroupId}   guideCfgId = {currentStepData.Cfg.Id}");
        }

        public void RecordWaitServerGuideId(int guideId)
        {
            waitServerMsgGuideId = guideId;
        }

        // 业务动作完成回报
        public void NotifyBusinessStepDone()
        {
            if (IsWaitingCurrentStep())
                CompleteStep();
        }

        // 判断等待标记是否仍属于当前步骤
        private bool IsWaitingCurrentStep()
        {
            if (waitServerMsgGuideId <= 0 || currentGroup == null)
                return false;

            GuideStepData currentStepData = currentGroup.GetCurrentStep();
            return currentStepData != null && currentStepData.Cfg.Id == waitServerMsgGuideId;
        }

        /// <summary>
        /// 完成步骤引导
        /// </summary>
        public void CompleteStep()
        {
            waitServerMsgGuideId = 0;
            var currentStepData = currentGroup.GetCurrentStep();
            if (currentStepData != null)
            {
#if BEEWORD_DH_ONLINE
                DH.Launch.StartupEntry.Instance.SendGuideEvent(currentStepData.Cfg.Id, 2);
#endif
                // 即时提示动作已在步骤开始时执行
                if (currentStepData.ActionType == GuideActionType.StopMatchTips
                    || currentStepData.ActionType == GuideActionType.MatchTipIndex)
                    DataEvent.GuideContainer.TriggerEvent(GuideEventType.ResumeMatchTips);
                else
                    ExecuteStepAction(currentStepData);
            }

            bool haveNextStep = currentGroup.CompleteCurrentStep();
            if (haveNextStep)
            {
                RELog.Log($"引导步骤完成，进入下一步:  groupId = {currentGroup.GroupId}  stepIndex = {currentGroup.CurrentStepIndex}");
                StartGroup(currentGroup, currentGroup.CurrentStepIndex); // 继续执行下一步引导
            }
            else
            {
                RELog.Log($"引导组完成: {currentGroup.GroupId}");
                int groupId = currentGroup.GroupId;
                currentGroup.CompleteGuide();
                GuideUI.CompleteGuide();
                currentGroup = null;
                isInGuide = false;
                isGuideSuspended = false;
                if (BattleGuideOverGroupId == groupId)
                {
                    isGuideToMainScene = true;
                  /*  BattleController.Instance.GoMainFromBattle(() =>
                    {
                        isGuideToMainScene = false;
                        MainScene mainScene = ManagerCenter.SceneMgr.CurrentScene as MainScene;
                        mainScene.PlayerGharryAction();
                    });*/
                }
            }
        }

        public void ForceComplete(GuideStepData guideStepData)
        {            
            GuideActionType actionType = currentGroup?.GetCurrentStep()?.ActionType ?? GuideActionType.None;
            if (actionType == GuideActionType.StopMatchTips || actionType == GuideActionType.MatchTipIndex)
                DataEvent.GuideContainer.TriggerEvent(GuideEventType.ResumeMatchTips);
            int failedGroupId = currentGroup == null ? 0 : currentGroup.GroupId;
            currentGroup?.CompleteGuide();
            waitGuide = null;
            currentGroup = null;
            isInGuide = false;
            isGuideSuspended = false;
            waitServerMsgGuideId = 0;
            RELog.LogWarning($"【guide】引导目标解析失败 只结束当前组 其他引导组不受影响 GuideId={guideStepData?.CfgId} GroupId={failedGroupId} UiPath={guideStepData?.Cfg.UiPath} CompentPath={guideStepData?.Cfg.CompentPath} GuideInfo={guideInfo}");
        }

        public void SuspendCurrentGuide(GuideStepData guideStepData)
        {
            if (currentGroup == null) return;

            var currentStepData = currentGroup.GetCurrentStep();
            if (currentStepData == null) return;
            if (guideStepData != null && guideStepData.CfgId != currentStepData.CfgId) return;

            isInGuide = true;
            isGuideSuspended = true;
            RELog.LogWarning($"引导软挂起，等待目标界面回到顶层  guideCfgId = {currentStepData.Cfg.Id}  uiPath = {currentStepData.Cfg.UiPath}");
        }

        private bool TryResumeSuspendedGuide()
        {
            if (!isGuideSuspended) return false;
            if (currentGroup == null)
            {
                isGuideSuspended = false;
                isInGuide = false;
                return false;
            }

            var currentStepData = currentGroup.GetCurrentStep();
            if (currentStepData == null)
            {
                isGuideSuspended = false;
                isInGuide = false;
                return false;
            }

            string uiPath = currentStepData.Cfg.UiPath;
            var topUI = ManagerCenter.UiMgr.GetTopUI();
            var targetUI = ManagerCenter.UiMgr.GetUI(uiPath);
            string topUiPath = topUI?.UiPath ?? string.Empty;
            if (!string.IsNullOrEmpty(uiPath) && topUiPath != uiPath &&
                (targetUI == null || topUI != targetUI))
            {
                return false;
            }

            isGuideSuspended = false;
            bool waitBuildingUpgradeComplete = currentStepData.Cfg.GuideMaskShield == 1 && currentStepData.Cfg.DelayFinishTime > 0;
            if (waitBuildingUpgradeComplete)
            {
                waitGuide = currentGroup;
            }

            GuideUI.StartGuide(currentStepData, waitBuildingUpgradeComplete, false);
            if (currentStepData.ActionType == GuideActionType.StopMatchTips
                || currentStepData.ActionType == GuideActionType.MatchTipIndex)
                ExecuteStepAction(currentStepData);
            RELog.Log($"恢复挂起引导  groupId: {currentGroup.GroupId}   guideCfgId = {currentStepData.Cfg.Id}");
            return true;
        }

        private bool CheckAndContinueWaitGuide()
        {
            if (waitGuide != null)
            {
                CompleteStep();
                waitGuide = null;
                return true;
            }
            return false;
        }

        private void RecordGuideInfo(GuideGroupData group)
        {
            int groupId = group.GroupId * saveServerGroupIdFactor;
            int stepIdx = group.CurrentStepIndex;
            string saveKey = $"{groupId}-{stepIdx}";
            guideInfo = $"{saveKey}+{guideInfo}";
            guideInfo = WriteGuideVersion(guideInfo); // 写入引导版本

            SendSetGuideSteps(guideInfo);
        }

        private string GetGuideVersion(string guideInfo)
        {
            var startIndex = guideInfo.IndexOf("[");
            var endIndex = guideInfo.IndexOf("]");
            if (startIndex < 0 || endIndex < 0) return string.Empty;
            string version = guideInfo.Substring(startIndex + 1, endIndex - startIndex - 1);
            return version;
        }

        private string WriteGuideVersion(string guideInfo)
        {
            var startIndex = guideInfo.IndexOf("[");
            var endIndex = guideInfo.IndexOf("]");
            if (startIndex >= 0 && endIndex >= 0)
            {
                guideInfo = guideInfo.Remove(startIndex, endIndex - startIndex + 1);
            }
            string guideVersion = $"[{clientGuideVersion}]";
            guideInfo = guideVersion + guideInfo;
            return guideInfo;
        }

        // 检测是否为同一版本引导
        private bool CompareIsSameGuideVersion()
        {
            if (!IsEnableGuide) return false;

            bool isFirstCreate = DataCenter.RoleData.TotalLoginDay == 1 && DataCenter.RoleData.FirstLogin; // 新注册玩家
            if (isFirstCreate) return true;

            if (serverGuideVersion != clientGuideVersion)
            {
                RELog.LogWarning($"【Guide】引导版本不一致，引导不再执行   serverGuideVersion：{serverGuideVersion}   clientGuideVersion：{clientGuideVersion}");
                return false;
            }

            return true;
        }

        /// <summary>
        /// 检查所有引导组的触发条件
        /// </summary>
        public void CheckAllGroupsForTrigger(GuideTriggerType conditionType, string param1, string param2 = "")
        {
            CheckCanStartGuide(conditionType, param1, param2, (group, startIndex) =>
            {
                RELog.Log($"【guide】==>>引导条件被触发，检测通过，开始执行引导   conditionType = {conditionType}  param1 = {param1}   param2 = {param2}");
                StartGroup(group, startIndex);
            });
        }

        public bool CheckCanStartGuide(GuideTriggerType conditionType, string param1, string param2, Action<GuideGroupData, int> callback = null)
        {
            if (!IsEnableGuide) return false;
            if (afterLoginIsAllGuideSkip) return false;
            if (currentGroup != null) return false; // 当前还有引导未完成时不检查
            bool isSameVersion = CompareIsSameGuideVersion(); // 如果当前版本引导和服务器引导版本不同，也不再进行引导
            if (!isSameVersion) return false;
            bool passed = false;
            for (int i = 0; i < guideGroupList.Count; i++)
            {
                var group = guideGroupList[i];
                if (group.State != GuideGroupState.NotStarted) continue;

                var firstStep = group.GetFirstStep();
                if (firstStep == null) continue;
                if (firstStep.TriggerCondition != conditionType) continue;

                int key = group.GroupId * saveServerGroupIdFactor;
                if (guideInfo.Contains(key.ToString())) continue; // 当前组引导已经完成

                // 检查关联组引导是否已经完成
                int linkGroupId = firstStep.Cfg.FirsId / 1000;
                int linkGroupIdKey = linkGroupId * saveServerGroupIdFactor;

                if (linkGroupId > 0 && !guidedGroupIds.Contains(linkGroupId) && guideInfo.Contains(linkGroupIdKey.ToString())) continue; // 如果关联组引导在本次登录之前已经完成，则不再执行此引导

                bool conditionPassed = firstStep.CheckCondition(conditionType, param1, param2);
                if (!conditionPassed) continue;
                if (!firstStep.CheckStartConditions()) continue;

                passed = true;
                callback?.Invoke(group, 0);
                break;
            }

            return passed;
        }

        /// <summary>
        /// 跳过所有引导并上报全量完成 只应由显式的跳过引导入口调用
        /// 目标解析失败等异常路径不要调用 否则会把其他还没触发的引导一起标记完成
        /// </summary>
        public void SkipAllGuides()
        {
            guideInfo = "";
            foreach (var group in guideGroupList)
            {
                int groupId = group.GroupId * saveServerGroupIdFactor;
                var steps = group.Steps;
                for (int j = 0; j < steps.Count; j++)
                {
                    var step = steps[j];
                    if (step.Cfg.IsSave == 1)
                    {
                        string saveKey = $"{groupId}-{j}";
                        guideInfo = $"{saveKey}+{guideInfo}";
                    }
                }
            }

            guideInfo = WriteGuideVersion(guideInfo);

            SkipAllNotForceGuide();

            SendSetGuideSteps(guideInfo);
        }

        // 拖拽的目标物体
        public Transform GetDragTargetTrasnform()
        {
            return GuideUI.GetDragTarget();
        }

        // 当前引导步骤是否抑制随机掉落参与合成
        public bool IsRandomDropMergeSuppressed()
        {
            if (!isInGuide || currentGroup == null)
                return false;

            GuideStepData currentStepData = currentGroup.GetCurrentStep();
            if (currentStepData == null)
                return false;

            for (int i = 0; i < SuppressRandomDropMergeGuideIds.Length; i++)
            {
                if (SuppressRandomDropMergeGuideIds[i] == currentStepData.CfgId)
                    return true;
            }

            return false;
        }

        private void SkipAllNotForceGuide(int condition = 0)
        {
            // 非强制引导也跳过
            string notForcedSaveStr = string.Empty;
            for (int i = 0; i < notForcedGuideCfgs.Count; i++)
            {
                var cfg = notForcedGuideCfgs[i];
                int cfgId = cfg.Id;

                bool save = condition == 0;
                if (condition > 0)
                {
                    string param1 = cfg.TriggerParam1;
                    save = int.TryParse(param1, out int p) && condition >= p;
                }

                if(!save) continue;
                notForcedSaveStr += $"-{cfgId}";
            }
            DataUtils.SetLocalPrivateStrData(GuideNotForcedCompletedKey, notForcedSaveStr);
        }

        private void SendSetGuideSteps(string guideInfo)
        {
            RELog.LogWarning($"发送guideInfo消息:====>>>>>    {guideInfo}");
            var data = new ReqSetGuideSteps();
            data.Steps = guideInfo;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSetGuideSteps, data);
        }

        public override void InitEventListener()
        {
            ManagerCenter.UiMgr.openUICall += HandleOnUIOpened;
            ManagerCenter.UiMgr.closeUICall += HandleOnUIClosed;
            //DataEvent.GuideContainer.AddListener(GuideEventType.BattleLevelPassed, HandleBattleLevelPassed);
            DataEvent.GuideContainer.AddListener(GuideEventType.BattleStart, HandleBattleStart);
            DataEvent.GuideContainer.AddListener<int, bool>(GuideEventType.BattleExit, HandleBattleExit);
            GameEvent.BattleContainer.AddListener(BattleEventType.BeginGame, HandleBattleBeginGame);
            //DataEvent.GuideContainer.AddListener<int>(GuideEventType.NewFunctionUnLock, HandleNewFunctionUnLock);
            //GameEvent.BattleContainer.AddListener(BattleEventType.BossUseSkill, HandleBossUseSkill);
            DataEvent.BattleContainer.AddListener<int>(BattleHubEventType.BeHurt, HandleBattleEntityBeHurt);


        }

        public override void RemoveEventListener()
        {
            ManagerCenter.UiMgr.openUICall -= HandleOnUIOpened;
            ManagerCenter.UiMgr.closeUICall -= HandleOnUIClosed;
            //DataEvent.GuideContainer.RemoveListener(GuideEventType.BattleLevelPassed, HandleBattleLevelPassed);
            DataEvent.GuideContainer.RemoveListener(GuideEventType.BattleStart, HandleBattleStart);
            DataEvent.GuideContainer.RemoveListener<int, bool>(GuideEventType.BattleExit, HandleBattleExit);
            GameEvent.BattleContainer.RemoveListener(BattleEventType.BeginGame, HandleBattleBeginGame);
            //DataEvent.GuideContainer.RemoveListener<int>(GuideEventType.NewFunctionUnLock, HandleNewFunctionUnLock);
            //GameEvent.BattleContainer.RemoveListener(BattleEventType.BossUseSkill, HandleBossUseSkill);
            DataEvent.BattleContainer.RemoveListener<int>(BattleHubEventType.BeHurt, HandleBattleEntityBeHurt);


        }

        // 打开界面事件
        private void HandleOnUIOpened(string uiPath)
        {
             CheckAllGroupsForTrigger(GuideTriggerType.UIOpened, uiPath);
        }

        private void HandleOnUIClosed()
        {
            TryResumeSuspendedGuide();
        }

        private void HandleBattleLevelPassed()
        {
            int passedLevel = DataCenter.AdventureData.PassLevel;
            CheckAllGroupsForTrigger(GuideTriggerType.LevelPassed, passedLevel.ToString());
        }
        
        private void HandleBattleBeginGame()
        {
            DataEvent.GuideContainer.TriggerEvent(GuideEventType.BattleStart);
        }

        private void HandleBattleStart()
        {
            int curLevel = DataCenter.AdventureData.BattleLevel;
            CheckAllGroupsForTrigger(GuideTriggerType.BattleStart, curLevel.ToString());

            // if (curLevel > 201) return; // TODO:
            StartCheckFirstMonster();
        }

        // 退出战斗界面(还在战斗场景)
        private void HandleBattleExit(int levelId, bool isWin)
        {
            // if (!isWin) return;
            CheckAllGroupsForTrigger(GuideTriggerType.CloseBattleWinFailUI, levelId.ToString(), isWin ? "1" : "2");
            ResetCompletedGuideGroupsAfterBattleExit();
        }

        // 战斗结算触发检查之后重置标记组 避免同一次结算事件立即重播
        private void ResetCompletedGuideGroupsAfterBattleExit()
        {
            for (int i = 0; i < guideGroupList.Count; i++)
            {
                GuideGroupData group = guideGroupList[i];
                if (group == null || group.State != GuideGroupState.Completed)
                    continue;

                List<GuideStepData> steps = group.Steps;
                for (int stepIndex = 0; stepIndex < steps.Count; stepIndex++)
                {
                    GuideStepData step = steps[stepIndex];
                    if (step == null || step.Cfg == null || step.Cfg.ResetGroup != 1)
                        continue;

                    group.ResetGroup();
                    RELog.Log($"战斗结束重置引导组 groupId={group.GroupId}");
                    break;
                }
            }
        }

        private void HandleNewFunctionUnLock(int functionId)
        {
            CheckAllGroupsForTrigger(GuideTriggerType.FunctionUnLock, functionId.ToString());
        }

        private void HandleBossUseSkill()
        {
            // 判断是否为首次
            bossCastSkillCount++;
            if (bossCastSkillCount > 1) return;
            int curLevel = DataCenter.AdventureData.BattleLevel;
            CheckAllGroupsForTrigger(GuideTriggerType.BossFirstCastSkill, curLevel.ToString());
        }

        private int checkSid;

        private void StartCheckFirstMonster()
        {
            RemoveCheckFirstMonster();
            checkSid = RETime.Instance.CreateSchedule(CheckShowFirstMonsterGuide, 0.3f, true);
        }

        private void RemoveCheckFirstMonster()
        {
            if (checkSid > 0)
            {
                RETime.Instance.UnSchedule(checkSid);
                checkSid = 0;
            }
        }

        // 检测每一关怪物首次出现的引导
        private void CheckShowFirstMonsterGuide()
        {
            bool bInBattle = ManagerCenter.SceneMgr.CurrentScene is BattleScene;
            if (!bInBattle)
            {
                RemoveCheckFirstMonster();
                return;
            }

            var world = BattleDataManager.Instance.GetWorld();
            bool isStart = world.IsStart;
            if (!isStart) return;

            bool isShowFirstMonster = BattleDataManager.Instance.IsNearMonster();
            if (!isShowFirstMonster) return;

            var monsterGenerateComp = world.GetSingletonComp<MonsterGenerateSingletonComponent>();
            MonsterGenerateData defGenerate = monsterGenerateComp.DefGenerate;
            int curLevel = defGenerate.ChapterId;
            CheckAllGroupsForTrigger(GuideTriggerType.BattelFirstMonsterShow, curLevel.ToString());
        }

        // 战斗内实体受击 城墙掉血时按当前血量百分比触发引导
        private void HandleBattleEntityBeHurt(int entityId)
        {
            EntityWorld world = BattleDataManager.Instance.GetWorld();
            if (world?.Sim == null || world.Sim.SimBattleMode != BattleMode.PVELineMain)
                return;

            EntityBase wall = world.DefHeroEntity;
            LifeComponent lifeComp = wall?.LifeComponent;
            if (lifeComp == null || wall.ID != entityId || lifeComp.LifeMaxHP <= 0)
                return;

            int wallHpPercent = (int)(lifeComp.LifeHP * 100 / lifeComp.LifeMaxHP);
            CheckAllGroupsForTrigger(GuideTriggerType.WallHpBelow, wallHpPercent.ToString());
        }

        // 执行步骤业务动作 三消提示动作在步骤开始时执行 其余动作在步骤完成后执行
        private void ExecuteStepAction(GuideStepData stepData)
        {
            if (stepData == null || stepData.ActionType == GuideActionType.None)
                return;

            switch (stepData.ActionType)
            {
                case GuideActionType.AddFormationHero:
                    ExecuteAddFormationHero(stepData);
                    break;
                case GuideActionType.StopMatchTips:
                    DataEvent.GuideContainer.TriggerEvent(GuideEventType.StopMatchTips);
                    break;
                case GuideActionType.MatchTipIndex:
                    int firstIndex = stepData.GetActionParam(0);
                    int secondIndex = stepData.GetActionParam(1);
                    if (firstIndex <= 0 || secondIndex <= 0 || firstIndex == secondIndex)
                    {
                        RELog.LogError($"三消交换提示参数无效 GuideId={stepData.CfgId} index1={firstIndex} index2={secondIndex}");
                        break;
                    }
                    DataEvent.GuideContainer.TriggerEvent(GuideEventType.MatchTipIndex, firstIndex, secondIndex);
                    break;
                default:
                    RELog.LogError($"未实现的引导业务动作 ActionType={stepData.ActionType} GuideId={stepData.CfgId}");
                    break;
            }
        }

        // 在指定城墙站位上阵助战英雄 命令会随战斗校验数据上报并由服务端按帧重放
        private void ExecuteAddFormationHero(GuideStepData stepData)
        {
            EntityWorld world = BattleDataManager.Instance.GetWorld();
            if (world?.Sim == null || world.Sim.SimBattleMode != BattleMode.PVELineMain)
            {
                RELog.LogError($"引导上阵英雄失败 当前不在主线生存战 GuideId={stepData.CfgId}");
                return;
            }

            int heroMergeId = stepData.GetActionParam(0);
            int positionIndex = stepData.GetActionParam(1);
            int star = stepData.GetActionParam(2);

            // 上阵命令没有发起实体 EntityId承载站位下标 与InputData参数最大化约定一致
            MsgCommandBehaviour behaviour = world.Sim.GetBehaviour<MsgCommandBehaviour>();
            InputData data = new InputData(INPUT_TYPE.ADDFORMATIONHERO, positionIndex, world.FrameCount, behaviour.GetAutoIdx());
            data.SkillId = heroMergeId;
            data.JoyDirX = star;
            behaviour.AddMsgCommand(data);
            RELog.Log($"引导上阵英雄 HeroMergeId={heroMergeId} Position={positionIndex} Star={star} GuideId={stepData.CfgId}");
        }

    }


    /// <summary>
    /// 引导步骤数据结构
    /// </summary>
    public class GuideStepData
    {
        public TutorialCfg Cfg { get; private set; }
        public int CfgId { get; private set; }
        public float UIDelayTime { get; private set; } // ui界面延迟时间，主要为了高亮区域能够准确找到目标点
        public float DelayFinishTime { get; private set; } // 延迟完成引导

        // 触发条件
        public GuideTriggerType TriggerCondition { get; private set; }  // 触发条件类型
        public string ConditionParam1 { get; private set; }          // 条件参数1
        public string ConditionParam2 { get; private set; }           // 条件参数2
        public string ExtraParam { get; private set; }  // 额外参数

        // 业务动作
        public GuideActionType ActionType { get; private set; }  // 步骤业务动作类型
        private int[] actionParams;  // 业务动作参数 按ActionType解释 未配置为空数组

        // 状态
        public GuideStepState State { get; private set; }
        public float ElapsedTime { get; private set; }      // 已等待时间


        public GuideStepData(TutorialCfg cfg)
        {
            Cfg = cfg;
            CfgId = cfg.Id;
            State = GuideStepState.NotStarted;
            UIDelayTime = (float)cfg.Delay;
            DelayFinishTime = (float)cfg.DelayFinishTime;
            TriggerCondition = (GuideTriggerType)cfg.TriggerType;
            ConditionParam1 = cfg.TriggerParam1;
            ConditionParam2 = cfg.TriggerParam2;
            ExtraParam = cfg.ExtraParam;
            ParseActionParam(cfg.ExtraParam);
        }

        // extraParam格式 ActionType,参数1,参数2... 解析失败按无动作处理
        // 只在步骤构造期解析一次 运行期通过GetActionParam读取 避免高频字符串处理
        private void ParseActionParam(string extraParam)
        {
            ActionType = GuideActionType.None;
            actionParams = Array.Empty<int>();
            if (string.IsNullOrEmpty(extraParam))
                return;

            string[] segments = extraParam.Split(',');
            if (segments.Length == 0 || !int.TryParse(segments[0], out int actionType))
            {
                RELog.LogError($"引导业务动作类型无法解析 ExtraParam={extraParam} GuideId={CfgId}");
                return;
            }

            ActionType = (GuideActionType)actionType;
            if (ActionType == GuideActionType.None)
                return;

            // 按实际段数建数组 缺失段位保持0 由具体动作在执行时校验
            actionParams = new int[segments.Length - 1];
            for (int i = 1; i < segments.Length; i++)
            {
                if (!int.TryParse(segments[i], out actionParams[i - 1]))
                    RELog.LogError($"引导业务动作参数无法解析 ExtraParam={extraParam} Index={i} GuideId={CfgId}");
            }
        }

        // 读取业务动作参数 越界返回0
        public int GetActionParam(int index)
        {
            if (actionParams == null || index < 0 || index >= actionParams.Length)
                return 0;
            return actionParams[index];
        }

        /// <summary>
        /// 开始步骤
        /// </summary>
        public void StartStep()
        {
            State = GuideStepState.InProgress;
            ElapsedTime = 0f;
        }

        /// <summary>
        /// 完成步骤
        /// </summary>
        public void CompleteStep()
        {
            State = GuideStepState.Completed;
        }

        /// <summary>
        /// 重置步骤
        /// </summary>
        public void ResetStep()
        {
            State = GuideStepState.NotStarted;
            ElapsedTime = 0f;
        }

        public bool CheckCondition(GuideTriggerType conditionType, string param1, string param2)
        {
            switch (conditionType)
            {
                case GuideTriggerType.None:
                    return true;
                case GuideTriggerType.UIOpened:
                    return CheckUIOpened(param1, param2);
                case GuideTriggerType.BattelFirstMonsterShow:
                    return CheckBattelFirstMonsterShow(param1);
                case GuideTriggerType.LevelPassed:
                    return CheckLevelPassed(param1);
                case GuideTriggerType.BattleStart:
                    return CheckBattleStart(param1);
                case GuideTriggerType.FunctionUnLock:
                    return CheckFunctionUnLock(param1);
                case GuideTriggerType.BossFirstCastSkill:
                    return CheckBossFirstCastSkill(param1);
                case GuideTriggerType.CloseBattleWinFailUI:
                    return CheckCloseBattleWinFailUI(param1, param2);
                case GuideTriggerType.CloseTaskRewardUI:
                    return ConditionParam1 == param1;
                case GuideTriggerType.WallHpBelow:
                    return CheckWallHpBelow(param1);
                default:
                    return false;
            }
        }

        /// <summary>
        /// 检查引导启动条件
        /// </summary>
        public bool CheckStartConditions()
        {
            List<List<int>> conditions = Cfg.Condition;
            if (conditions == null || conditions.Count == 0)
                return true;

            bool isConditionAll = Cfg.IsConditionAll == 1;
            for (int i = 0; i < conditions.Count; i++)
            {
                bool conditionPassed = CheckStartCondition(conditions[i], i);
                if (isConditionAll && !conditionPassed)
                    return false;
                if (!isConditionAll && conditionPassed)
                    return true;
            }

            return isConditionAll;
        }

        private bool CheckStartCondition(List<int> condition, int conditionIndex)
        {
            if (condition == null || condition.Count == 0)
            {
                RELog.LogError($"引导启动条件配置为空 GuideId={CfgId} ConditionIndex={conditionIndex}");
                return false;
            }

            GuideStartConditionType conditionType = (GuideStartConditionType)condition[0];
            switch (conditionType)
            {
                case GuideStartConditionType.None:
                    return true;
                case GuideStartConditionType.CurrentLevel:
                    if (condition.Count < 2)
                    {
                        RELog.LogError($"引导当前关卡条件缺少参数 GuideId={CfgId} ConditionIndex={conditionIndex}");
                        return false;
                    }

                    AdventureDataHub adventureData = DataCenter.AdventureData;
                    return adventureData.CurLevel == condition[1];
                default:
                    return true;
            }
        }

        /// <summary>
        /// 检查界面打开条件
        /// </summary>
        private bool CheckUIOpened(string uiPath, string param1)
        {
            if (string.IsNullOrEmpty(ConditionParam1))
            { 
                return Cfg.UiPath == uiPath;
            }

            return Cfg.UiPath == uiPath && ConditionParam1 == param1;
        }

        private bool CheckBattleStart(string levelId)
        {
            return ConditionParam1 == levelId;
        }

        private bool CheckFunctionUnLock(string functionId)
        {
            return ConditionParam1 == functionId;
        }

        private bool CheckBossFirstCastSkill(string functionId)
        {
            return ConditionParam1 == functionId;
        }

        private bool CheckCloseBattleWinFailUI(string levelId, string winRes)
        {
            return ConditionParam1 == levelId && ConditionParam2 == winRes;
        }

        private bool CheckBattelFirstMonsterShow(string levelId)
        {
            return ConditionParam1 == levelId;
        }

        // 关卡通关
        private bool CheckLevelPassed(string levelId)
        {
            return ConditionParam1 == levelId;
        }

        // 城墙血量跌破阈值 阈值取自配置 传入的是城墙当前血量百分比
        private bool CheckWallHpBelow(string wallHpPercent)
        {
            if (!int.TryParse(ConditionParam1, out int threshold) || !int.TryParse(wallHpPercent, out int hpPercent))
                return false;

            return hpPercent <= threshold;
        }

    }


    /// <summary>
    /// 引导组数据结构
    /// </summary>
    public class GuideGroupData
    {
        public int GroupId { get; private set; }                  // 组ID
        public string GroupName { get; private set; }               // 组名称
        public GuideType GuideType { get; private set; }      // 引导类型
        public int priority;                   // 优先级
        public List<GuideStepData> Steps { get; private set; }
        public GuideGroupState State { get; private set; }
        public int CurrentStepIndex { get; private set; } // 当前步骤索引


        public GuideGroupData(int groupId, int guideType)
        {
            GroupId = groupId;
            GuideType = (GuideType)guideType;
            Steps = new List<GuideStepData>();
            State = GuideGroupState.NotStarted;
            CurrentStepIndex = -1;
        }

        // 获取第一步(也是条件触发取值的第一步)
        public GuideStepData GetFirstStep()
        {
            if (Steps.Count == 0) return null;
            return Steps[0];
        }

        /// <summary>
        /// 获取当前步骤
        /// </summary>
        public GuideStepData GetCurrentStep()
        {
            if (CurrentStepIndex >= 0 && CurrentStepIndex < Steps.Count)
            {
                return Steps[CurrentStepIndex];
            }
            return null;
        }

        /// <summary>
        /// 检查是否可以开始引导组
        /// </summary>
        public bool CanStart()
        {
            return State == GuideGroupState.NotStarted && Steps.Count > 0;
        }

        public void SetCurStepIndex(int stepIdx)
        {
            CurrentStepIndex = stepIdx;
        }

        /// <summary>
        /// 开始引导组
        /// </summary>
        public void StartGroup(int startIndex)
        {
            State = GuideGroupState.InProgress;
            CurrentStepIndex = startIndex;
            if (Steps.Count > 0)
            {
                Steps[CurrentStepIndex].StartStep();
            }
        }

        /// <summary>
        /// 完成当前步骤并进入下一步
        /// </summary>
        public bool CompleteCurrentStep()
        {
            var currentStep = GetCurrentStep();
            if (currentStep != null)
            {
                currentStep.CompleteStep();
                CurrentStepIndex++;

                if (CurrentStepIndex < Steps.Count)
                {
                    Steps[CurrentStepIndex].StartStep();
                    return true;
                }
                else
                {
                    State = GuideGroupState.Completed;
                    return false;
                }
            }
            return false;
        }

        public void CompleteGuide()
        {
            State = GuideGroupState.Completed;
        }

        /// <summary>
        /// 重置引导组
        /// </summary>
        public void ResetGroup()
        {
            State = GuideGroupState.NotStarted;
            CurrentStepIndex = -1;
            foreach (var step in Steps)
            {
                step.ResetStep();
            }
        }

        /// <summary>
        /// 检查是否强制引导
        /// </summary>
        public bool IsMandatory()
        {
            return GuideType == GuideType.Forced;
        }
    }


    /// <summary>
    /// 引导步骤状态
    /// </summary>
    public enum GuideStepState
    {
        NotStarted,     // 未开始
        InProgress,     // 进行中
        Completed,      // 已完成
    }

    /// <summary>
    /// 引导组状态
    /// </summary>
    public enum GuideGroupState
    {
        NotStarted,     // 未开始
        InProgress,     // 进行中
        Completed,      // 已完成
    }

    /// <summary>
    /// 触发条件类型
    /// </summary>
    public enum GuideTriggerType
    {
        None,                   // 无条件

        UIOpened = 1,               // 界面打开时
        BattelFirstMonsterShow = 2, // 每一关第一个怪物出现在战斗场景内
        LevelPassed = 3, // 关卡通关
        BattleStart = 4, // 战斗正式开始(进入战斗界面有3秒准备时间后开始执行)
        FunctionUnLock = 5, // 新功能解锁
        BossFirstCastSkill = 6, // boss第一次释放技能




        // FN
        CloseBattleWinFailUI = 7, // 关闭结算界面  param1:胜利/失败(1, 2)  param2:当前挑战的关卡id
        CloseTaskRewardUI = 8, // 关闭奖励界面






        BattleSpeed = 11, // 指引点击倍速(弱引导)
        BattleAutoTips = 12, // 指引点击自动战斗(弱引导)
        WallHpBelow = 13, // 城墙血量跌破阈值 param1:血量百分比阈值
    }

    /// <summary>
    /// 引导启动条件类型
    /// </summary>
    public enum GuideStartConditionType
    {
        None = 0,
        CurrentLevel = 1, // 当前挑战关卡 参数1:关卡ID
    }

    /// <summary>
    /// 引导步骤业务动作类型 对应 Tutorial.extraParam 首段
    /// </summary>
    public enum GuideActionType
    {
        None = 0,               // 无业务动作 仅走界面交互
        AddFormationHero = 1,   // 在指定城墙站位上阵英雄 参数:HeroMergeId,PositionIndex,Star
        StopMatchTips = 2,      //取消三消提示
        MatchTipIndex = 3,      //三消交换提示 参数：index1，index2
    }

    /// <summary>
    /// 等待类型
    /// </summary>
    public enum GuideWaitType
    {
        None,           // 不等待
        Time,           // 等待时间
        Condition,      // 等待条件满足
        Both            // 时间和条件都要满足
    }

    /// <summary>
    /// 引导类型
    /// </summary>
    public enum GuideType
    {
        None = 0,
        Forced = 1,      // 强制引导，重新上线断开之后，需要重新走第一步
        FunctionGuide = 2, // 功能型引导，这种引导走完第一步之后如果断线就不再继续执行
        NotForced = 3,        // 非强制引导，做在界面上的数据
    }


}

#endif  // [disabled]
