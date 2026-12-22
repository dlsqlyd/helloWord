#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using SP.Framework;
using System;
using System.Collections.Generic;
using TMPro;
using Slot.Config;
using Slot.Data;
using Google.Protobuf;
using Qd.Proto;
using SP.Base;
using DG.Tweening;
using Spine.Unity;
using BGame.Battle;
using Cysharp.Threading.Tasks;

namespace Slot.Game.Match3
{
    public class MainMatchUI : MainMatchUIBase, IGuideDragReceiver
    {
        // 城墙和英雄预览使用的场景资源地址
        private const string PreviewWallPath = "prefabs/model/environment/wall.prefab";
        // 怪物预览使用的UI Spine模板地址
        private const string PreviewMonsterSpinePrefabPath = "prefabs/ui/match/match_hero_spine.prefab";
        // 界面支持的怪物预览数量
        private const int PreviewMonsterCount = 3;
        // 拖放到布阵点时允许的世界坐标半径
        private static readonly float FormationDropRadius = BattleConst.GRID_WORLD_SIZE.AsFloat();
        // 点击与拖动的屏幕距离判定阈值
        private const float TapMoveThreshold = 18f;
        private const float GuideDropToleranceRate = 0.1f; // 引导目标格四边按自身尺寸扩展的容错比例
        // Combo入场前的缩放比例
        private const float ComboStartScale = 0.35f;
        // Combo入场的冲击放大比例
        private const float ComboImpactScale = 1.35f;
        // Combo入场上移距离
        private const float ComboEnterMoveDistance = 18f;
        // Combo退场上移距离
        private const float ComboExitMoveDistance = 50f;
        // Combo淡入时间
        private const float ComboFadeInDuration = 0.1f;
        // Combo冲击动画时间
        private const float ComboImpactDuration = 0.18f;
        // Combo回弹动画时间
        private const float ComboSettleDuration = 0.1f;
        // Combo停留时间
        private const float ComboHoldDuration = 0.45f;
        // Combo退场时间
        private const float ComboExitDuration = 0.22f;

        // 拖动时显示的覆盖甜品
        public GameSweet ExtraMaterialObj;

        // 当前是否处于拖动状态
        private bool beginDrag = false;
        // 当前指针按下的屏幕位置
        private Vector2 _pointerDownPosition;
        // 当前指针是否超过点击移动阈值
        private bool _pointerDragged;
        // 长按调度句柄
        private int timeId;

        #region 引导特殊拖动
        // 当前选中的甜品
        private GameSweet selectMaterialObj;
        // 引导期间被投影到引导Canvas的棋盘英雄
        private GameSweet _guideSourceSweet;
        // 原英雄上的透明控制组件
        private CanvasGroup _guideSourceCanvasGroup;
        // 原英雄进入引导前的透明度
        private float _guideSourceOriginalAlpha;
        // 引导覆盖对象当前的父节点
        private RectTransform _guideOverlayRoot;
        // 拖动覆盖对象进入引导前的父节点
        private Transform _guidePreviewOriginalParent;
        // 拖动覆盖对象进入引导前的同级序号
        private int _guidePreviewOriginalSiblingIndex;
        // 拖动覆盖对象进入引导前的局部位置
        private Vector3 _guidePreviewOriginalLocalPosition;
        // 拖动覆盖对象进入引导前的局部缩放
        private Vector3 _guidePreviewOriginalLocalScale;

        #endregion
        
        // 未操作交换提示调度句柄
        private int idleHintScheduleId;
        // 等待棋盘补位完成后显示的引导交换对象编号
        private int pendingGuideHintFirstIndex;
        private int pendingGuideHintSecondIndex;
        // 当前界面打开代际
        private int openGeneration;
        // 当前城墙预览对象
        private GameObject previewWallObject;
        // 每个站位当前显示的英雄预览对象
        private readonly GameObject[] previewHeroObjects = new GameObject[BattleConst.AdventureFormationSlotCount];
        // 每个站位的英雄预览加载代际
        private readonly int[] previewHeroGenerations = new int[BattleConst.AdventureFormationSlotCount];
        // 当前三个怪物预览槽位持有的UI Spine实例
        private readonly GameObject[] _previewMonsterObjects = new GameObject[PreviewMonsterCount];
        // 城墙预制体中的五个固定布阵站位
        private readonly AdventureFormationSlotView[] previewFormationSlots =
            new AdventureFormationSlotView[BattleConst.AdventureFormationSlotCount];
        // 五个固定布阵站位当前的解锁状态
        private readonly bool[] formationSlotUnlocked = new bool[BattleConst.AdventureFormationSlotCount];
        private bool formationGuideAnchorWarned; // 上阵引导代理锚点缺失是否已提示
        private Vector2 formationGuideAnchorScreenSize; // 上次同步代理锚点时的屏幕尺寸
        // 当前拖动的布阵英雄站位
        private int _dragFormationSourcePosition = -1;
        private int _guideFormationSlotPosition = -1; // 当前引导配置指定的目标站位
        // 当前布阵拖动使用的英雄层
        private Transform _dragFormationHeroLayer;
        // 拖拽输入层原始同级索引
        private int _dragInputOriginalSiblingIndex = -1;
        // 拖拽输入层是否已临时置顶
        private bool _dragInputRaised;
        // 交换双箭头提示节点
        public Transform aitip;
        // 章节文本对象
        public ChapterTxtObj chapterTxt;
        // 未操作多久后开始交换提示
        [SerializeField, Min(0.1f)] private float idleHintDelay = 3f;
        // 交换提示的放大比例
        [SerializeField, Min(1.01f)] private float idleHintScale = 1.15f;
        // 交换提示单次放大或缩小时间
        [SerializeField, Min(0.05f)] private float idleHintScaleDuration = 0.3f;
        // 交换箭头单次往返移动距离
        [SerializeField, Min(0f)] private float idleHintArrowMoveDistance = 24f;
        // 当前交换提示动画
        private Sequence idleHintSequence;
        // 第一个交换提示对象
        private Transform firstHintTransform;
        // 第二个交换提示对象
        private Transform secondHintTransform;
        // 第一个交换提示对象的原始缩放
        private Vector3 firstHintOriginalScale;
        // 第二个交换提示对象的原始缩放
        private Vector3 secondHintOriginalScale;
        // 正向交换箭头的原始位置
        private Vector3 _forwardArrowOriginalPosition;
        // 反向交换箭头的原始位置
        private Vector3 _backwardArrowOriginalPosition;
        // Combo文本原始锚点位置
        private Vector2 _comboOriginalPosition;
        // Combo文本原始缩放
        private Vector3 _comboOriginalScale;
        // Combo组合节点原始透明度
        private float _comboOriginalAlpha;
        // 图片和文字共用的透明度控制组件
        private CanvasGroup _comboCanvasGroup;
        // 当前内容适应容器宽度后的显示缩放
        private Vector3 _comboDisplayScale;
        // 当前Combo文本动效
        private Sequence _comboSequence;
        private Canvas _deadlockTipCanvas;
        [SerializeField] private UIEffect _deadlockSmokeEffect;

        // 初始化拖动输入监听
        public override void Init()
        {
            base.Init();
            InitCfg();
            if (chapterTxt == null)
            {
                Debug.LogError("Match3界面缺少ChapterTxtObj", this);
            }
            else
            {
                chapterTxt.SetBaseUI(this);
                chapterTxt.Init();
                chapterTxt.SetClickAction(OnChapterTextClick);
            }
            e_selectBtn.SetShowClickAnimation(false);
            DisableDragPreviewRaycast();
            InitDeadlockSorting();
            InitializeComboPresentation();
            if (e_swapHintForwardImg != null)
                _forwardArrowOriginalPosition = e_swapHintForwardImg.rectTransform.localPosition;
            if (e_swapHintBackwardImg != null)
                _backwardArrowOriginalPosition = e_swapHintBackwardImg.rectTransform.localPosition;
            e_selectBtn.AddTouchEventListener((UITouchEventType a, float b, float c) =>
            {
                GameManager gameManager = GameManager.GetInstance;
                bool terminalTouch = IsTerminalTouch(a);
                if (gameManager == null)
                {
                    if (terminalTouch)
                        ResetDragState();
                    return;
                }
                if (!gameManager.CanAcceptInput && !terminalTouch)
                    return;

                StopIdleSwapHint();
                CancelIdleHintSchedule();
                OnMoveCallback(a, b, c);
                if (terminalTouch)
                    ScheduleIdleSwapHint();
            });
        }

        private void InitCfg()
        {
            e_challengeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMatch3PrefabText1);
            e_deadlockTipTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMatch3PrefabText2);
        }

        // 禁止拖动覆盖对象拦截当前指针
        private void DisableDragPreviewRaycast()
        {
            if (ExtraMaterialObj == null)
            {
                Debug.LogError("Match3界面缺少拖动覆盖对象select_gem_obj", this);
                return;
            }

            CanvasGroup canvasGroup = ExtraMaterialObj.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = ExtraMaterialObj.gameObject.AddComponent<CanvasGroup>();
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }

        // 判断是否为一次拖动的结束事件
        private bool IsTerminalTouch(UITouchEventType touchType)
        {
            return touchType == UITouchEventType.UpInside
                   || touchType == UITouchEventType.UpOutside
                   || touchType == UITouchEventType.DragCancelUp
                   || touchType == UITouchEventType.DragUp
                   || touchType == UITouchEventType.Cancel;
        }

        // 临时提升拖拽输入层避免兄弟UI抢占射线
        private void RaiseDragInputLayer()
        {
            if (_dragInputRaised)
                return;

            _dragInputOriginalSiblingIndex = e_selectBtn.transform.GetSiblingIndex();
            e_selectBtn.transform.SetAsLastSibling();
            _dragInputRaised = true;
        }

        // 恢复拖拽输入层原始同级顺序
        private void RestoreDragInputLayer()
        {
            if (!_dragInputRaised)
                return;

            _dragInputRaised = false;
            if (e_selectBtn != null && e_selectBtn.transform.parent != null)
            {
                int maxSiblingIndex = e_selectBtn.transform.parent.childCount - 1;
                e_selectBtn.transform.SetSiblingIndex(
                    Mathf.Clamp(_dragInputOriginalSiblingIndex, 0, maxSiblingIndex));
            }
            _dragInputOriginalSiblingIndex = -1;
        }

        // 重新启动未操作交换提示计时
        private void ScheduleIdleSwapHint()
        {
            CancelIdleHintSchedule();
            StopIdleSwapHint();
            if (MatchController.Instance.ShouldStopMatchTips)
                return;
            GameManager gameManager = GameManager.GetInstance;
            if (gameManager == null
                || !gameManager.CanAcceptInput
                || gameManager.RemainingMatchSteps <= 0)
                return;

            int generation = openGeneration;
            float delay = Mathf.Max(0.1f, idleHintDelay);
            idleHintScheduleId = RETime.Instance.CreateSchedule(() =>
            {
                idleHintScheduleId = 0;
                GameManager currentGameManager = GameManager.GetInstance;
                if (generation != openGeneration
                    || closed
                    || MatchController.Instance.ShouldStopMatchTips
                    || currentGameManager == null
                    || !currentGameManager.CanAcceptInput
                    || currentGameManager.RemainingMatchSteps <= 0)
                    return;
                StartIdleSwapHint(currentGameManager);
            }, delay);
        }
        
        private void InitDeadlockSorting()
        {
            
            _deadlockTipCanvas = e_deadlockTipGo.GetComponent<Canvas>();            
            _deadlockTipCanvas.overrideSorting = true;                                  
            _deadlockSmokeEffect.orderLevel = OrderLevel.Level1;
        }
        
        private void RefreshDeadlockSorting()
        {        
            _deadlockTipCanvas.sortingOrder = BaseCanvas.sortingOrder + (int)OrderLevel.Level2;
            _deadlockSmokeEffect.SetEffectSortingOrder(BaseCanvas.sortingOrder);
        }

        // 显示或隐藏死局刷新提示
        private void SetDeadlockTipVisible(bool visible)
        {
            e_deadlockTipGo.SetActive(visible);
        }

        /// <summary>
        /// 响应死局刷新状态变化
        /// </summary>
        /// <param name="refreshing"></param>
        private void OnDeadlockRefreshStateChanged(bool refreshing)
        {
            CancelIdleHintSchedule();
            StopIdleSwapHint();
            SetDeadlockTipVisible(refreshing);
        }

        /// <summary>
        /// 棋盘输入状态变化时启停未操作提示
        /// </summary>
        /// <param name="canAcceptInput"></param>
        private void OnBoardInputAvailabilityChanged(bool canAcceptInput)
        {
            if (canAcceptInput)
            {
                if (pendingGuideHintFirstIndex > 0)
                {
                    ShowPendingGuideMatchTip();
                    return;
                }
                ScheduleIdleSwapHint();
                return;
            }

            CancelIdleHintSchedule();
            StopIdleSwapHint();
        }
        
        // 关闭当前三消界面
        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        protected override void OnHelpBtn()
        {
            InformController.Instance.OpenInformUI(HelpInfoType.Equip);
        }

        // 刷新界面打开代际和拖动状态
        public override void Refresh()
        {
            HideGuideSource();
            StopComboAnimation();
            RefreshChapterText();
            GameManager gameManager = GameManager.GetInstance;
            if (gameManager != null)
                gameManager.PrepareChallengeBoard();
            RefreshMatchRemain(gameManager != null ? gameManager.RemainingMatchSteps : 0);
            openGeneration++;
            ClearFormationPreview();            
            MatchController.Instance.ClearLockedFormationHeroes();
            RefreshFormationPower();
            RefreshLevelPreview(openGeneration);
            LoadPreviewWallAsync(openGeneration).Forget();
            SyncFormationGuideAnchors();
            ResetDragState();
            SetDeadlockTipVisible(false);
            ScheduleIdleSwapHint();
            InitCfg();
            RefreshDeadlockSorting();
        }

        public override void LanguageChange()
        {
            base.LanguageChange();
            RefreshChapterText();
            InitCfg();
        }

        // 首次打开 缓存重开和语言刷新统一显示当前待挑战关卡
        private void RefreshChapterText()
        {
            if (chapterTxt == null)
                return;

            chapterTxt.SetChapterText(DataCenter.AdventureData.CurLevel);
        }

        // 打开当前三消关卡详情
        private void OnChapterTextClick()
        {
            AdventureController.Instance.OpenAdventureLevelDetailUI(DataCenter.AdventureData.CurLevel);
        }

        // 刷新当前三消布阵的关卡战力
        private void RefreshFormationPower()
        {
            long power = MatchController.Instance.GetAdventureFormationLevelPower();
            e_powerTxt.text = GameUtils.Num2Str(power);
        }

        // 刷新当前关卡怪物战力和怪物Spine预览
        private void RefreshLevelPreview(int generation)
        {
            int levelId = DataCenter.AdventureData.CurLevel;
            MainChapterCfg chapterCfg = ConfigCenter.MainChapterCfgColl?.GetDataById(levelId);
            if (chapterCfg == null)
            {
                e_levelPowerTxt.text = string.Empty;
                ClearPreviewMonsterSlots();
                Debug.LogError($"Match3怪物预览关卡配置不存在 LevelId={levelId}", this);
                return;
            }

            e_levelPowerTxt.text = GameUtils.Num2Str(chapterCfg.StagePower);
            RefreshPreviewMonsters(levelId, generation);
        }

        // 按冒险主界面相同的优先级刷新当前关卡怪物预览
        private void RefreshPreviewMonsters(int levelId, int generation)
        {
            ClearPreviewMonsterSlots();
            if (!GameUtils.GetMainChapterLevelPreviewMonsterIds(levelId, PreviewMonsterCount, out List<int> previewMonsterIds, out _))
            {
                Debug.LogError($"Match3怪物预览关卡配置无效 LevelId={levelId}", this);
                return;
            }

            for (int i = 0; i < PreviewMonsterCount; i++)
            {
                RectTransform parent = GetPreviewMonsterParent(i);
                if (parent == null)
                {
                    Debug.LogError($"Match3怪物预览节点缺失 Index={i}", this);
                    continue;
                }

                if (i >= previewMonsterIds.Count)
                {
                    parent.gameObject.SetActive(false);
                    continue;
                }

                int monsterId = previewMonsterIds[i];
                MonsterCfg monsterCfg = ConfigCenter.MonsterCfgColl.GetDataById(monsterId);
                if (monsterCfg == null || string.IsNullOrEmpty(monsterCfg.Model))
                {
                    Debug.LogError($"Match3怪物预览配置无效 MonsterId={monsterId}", this);
                    parent.gameObject.SetActive(false);
                    continue;
                }

                parent.gameObject.SetActive(true);
                LoadPreviewMonster(i, monsterCfg.Model, parent, generation, levelId);
            }
        }

        // 返回指定怪物预览槽位的父节点 第一个槽位位于中间
        private RectTransform GetPreviewMonsterParent(int index)
        {
            switch (index)
            {
                case 0:
                    return e_previewMonster1Rtf;
                case 1:
                    return e_previewMonster2Rtf;
                case 2:
                    return e_previewMonster3Rtf;
                default:
                    return null;
            }
        }

        // 异步加载并初始化当前关卡怪物Spine预览
        private void LoadPreviewMonster(int index, string model, RectTransform parent, int generation, int levelId)
        {
            InstantiateGameObjectAsync(PreviewMonsterSpinePrefabPath, parent, previewObject =>
            {
                if (previewObject == null)
                {
                    if (IsCurrentMonsterPreview(generation, levelId))
                        Debug.LogError($"Match3怪物预览模板加载失败 Path={PreviewMonsterSpinePrefabPath}", this);
                    return;
                }

                if (!IsCurrentMonsterPreview(generation, levelId))
                {
                    ReleaseGameObject(previewObject);
                    return;
                }

                UISpineRoleObject spineObject = previewObject.GetComponent<UISpineRoleObject>();
                if (spineObject == null)
                {
                    ReleaseGameObject(previewObject);
                    Debug.LogError($"Match3怪物预览模板缺少UISpineRoleObject Index={index}", this);
                    return;
                }

                previewObject.transform.localScale = Vector3.one;
                _previewMonsterObjects[index] = previewObject;
                spineObject.SetSpine($"Assets/GameRes/spines/monster/{model}/{model}_SkeletonData.asset", null, showShadow: true);
            });
        }

        // 判断异步回调是否仍属于当前打开关卡
        private bool IsCurrentMonsterPreview(int generation, int levelId)
        {
            return !closed
                   && generation == openGeneration
                   && levelId == DataCenter.AdventureData.CurLevel;
        }

        // 清理指定怪物预览槽位
        private void ClearPreviewMonster(int index)
        {
            if (index < 0 || index >= _previewMonsterObjects.Length)
                return;

            GameObject previewObject = _previewMonsterObjects[index];
            _previewMonsterObjects[index] = null;
            if (previewObject != null)
                ReleaseGameObject(previewObject);
        }

        // 清理全部怪物预览槽位
        private void ClearPreviewMonsterSlots()
        {
            for (int i = 0; i < _previewMonsterObjects.Length; i++)
                ClearPreviewMonster(i);
        }

        // 刷新当前关卡剩余三消步数
        private void RefreshMatchRemain(int remainingMatchSteps)
        {
            if (e_matchRemainTxt == null)
            {
                Debug.LogError("Match3界面缺少e_match_remain_txt绑定", this);
                return;
            }
            
            e_matchRemainTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMatch3CodeText1), Mathf.Max(0, remainingMatchSteps));;
            if (remainingMatchSteps <= 0)
            {
                CancelIdleHintSchedule();
                StopIdleSwapHint();
            }
            else if (!closed && isActiveAndEnabled)
            {
                // GM加步数不改变Stable状态 复用调度恢复步数耗尽时停止的提示
                ScheduleIdleSwapHint();
            }
        }

        // 提示当前关卡三消步数已经耗尽
        private void OnMatchStepsExhausted()
        {
            GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfServerCode41));
        }

        // 初始化图片与美术文字的组合并缓存父节点基础状态
        private void InitializeComboPresentation()
        {            
            _comboCanvasGroup = e_comboRtf.GetComponent<CanvasGroup>();
            _comboOriginalPosition = e_comboRtf.anchoredPosition;
            _comboOriginalScale = e_comboRtf.localScale;
            _comboOriginalAlpha = _comboCanvasGroup.alpha;
            e_comboImg.raycastTarget = false;
            e_comboText.raycastTarget = false;
            _comboCanvasGroup.interactable = false;
            _comboCanvasGroup.blocksRaycasts = false;
            ResetComboPresentation();
        }

        // 播放一次玩家操作累计多组合成动效
        private void OnMergeComboTriggered(int comboCount)
        {
            if (comboCount < 2 || e_comboRtf == null || e_comboImg == null || e_comboText == null || _comboCanvasGroup == null)
                return;

            StopComboAnimation();
            RectTransform comboTransform = e_comboRtf;
            SetComboText(comboCount);
            e_comboRtf.gameObject.SetActive(true);
            comboTransform.anchoredPosition = _comboOriginalPosition - Vector2.up * ComboEnterMoveDistance;
            comboTransform.localScale = _comboDisplayScale * ComboStartScale;
            comboTransform.localEulerAngles = new Vector3(0f, 0f, -8f);
            _comboCanvasGroup.alpha = 0f;

            _comboSequence = DOTween.Sequence();
            _comboSequence.Append(_comboCanvasGroup.DOFade(_comboOriginalAlpha, ComboFadeInDuration)
                .SetEase(Ease.OutQuad));
            _comboSequence.Join(comboTransform.DOAnchorPos(
                    _comboOriginalPosition + Vector2.up * ComboEnterMoveDistance,
                    ComboImpactDuration)
                .SetEase(Ease.OutCubic));
            _comboSequence.Join(comboTransform.DOScale(
                    _comboDisplayScale * ComboImpactScale,
                    ComboImpactDuration)
                .SetEase(Ease.OutBack));
            _comboSequence.Join(comboTransform.DOLocalRotate(
                    new Vector3(0f, 0f, 4f),
                    ComboImpactDuration)
                .SetEase(Ease.OutBack));
            _comboSequence.Append(comboTransform.DOScale(_comboDisplayScale, ComboSettleDuration)
                .SetEase(Ease.InOutSine));
            _comboSequence.Join(comboTransform.DOAnchorPos(_comboOriginalPosition, ComboSettleDuration)
                .SetEase(Ease.InOutSine));
            _comboSequence.Join(comboTransform.DOLocalRotate(Vector3.zero, ComboSettleDuration)
                .SetEase(Ease.InOutSine));
            _comboSequence.AppendInterval(ComboHoldDuration);
            _comboSequence.Append(comboTransform.DOAnchorPos(
                    _comboOriginalPosition + Vector2.up * ComboExitMoveDistance,
                    ComboExitDuration)
                .SetEase(Ease.InCubic));
            _comboSequence.Join(_comboCanvasGroup.DOFade(0f, ComboExitDuration).SetEase(Ease.InQuad));
            _comboSequence.SetUpdate(true);
            _comboSequence.SetLink(gameObject, LinkBehaviour.KillOnDestroy);
            _comboSequence.OnComplete(ResetComboPresentation);
        }

        // 普通文本直接使用美术字体 动态居中图片与文字 避免多位数字偏向一侧
        private void SetComboText(int comboCount)
        {
            e_comboText.text = $"x{comboCount}";
            _comboDisplayScale = _comboOriginalScale;
        }

        // 停止Combo动效并恢复初始隐藏状态
        private void StopComboAnimation()
        {
            if (_comboSequence != null)
            {
                _comboSequence.Kill(false);
                _comboSequence = null;
            }

            ResetComboPresentation();
        }

        // 恢复组合节点状态 关闭和重复触发时一起隐藏图片与文字
        private void ResetComboPresentation()
        {
            if (e_comboRtf == null || _comboCanvasGroup == null)
                return;

            RectTransform comboTransform = e_comboRtf;
            comboTransform.anchoredPosition = _comboOriginalPosition;
            comboTransform.localScale = _comboOriginalScale;
            comboTransform.localEulerAngles = Vector3.zero;
            _comboCanvasGroup.alpha = _comboOriginalAlpha;
            e_comboRtf.gameObject.SetActive(false);
            _comboSequence = null;
        }

        protected override void OnChallengeBtn()
        {
            MatchController.Instance.SendAdventureChallenge();
        }

        // 按品质加载并复用当前界面持有的Match3格子底图
        public void LoadMatchQualitySprite(int quality, Action<Sprite> callback)
        {
            if (callback == null)
                return;
            string spriteName = GameUtils.GetMatchQualityName(quality);
            if (string.IsNullOrEmpty(spriteName))
            {
                Debug.LogError($"Match3英雄品质非法 Quality={quality}", this);
                callback.Invoke(null);
                return;
            }

            string spritePath = string.Format(GameConst.ImageAdventurePath, spriteName);
            LoadAssetAsync<Sprite>(spritePath, sprite =>
            {
                if (sprite == null)
                    Debug.LogError($"Match3品质底图加载失败 Path={spritePath}", this);

                try
                {
                    callback.Invoke(sprite);
                }
                catch (Exception exception)
                {
                    Debug.LogError($"Match3品质底图回调异常 Path={spritePath}\n{exception}", this);
                }
            });
        }
        
        // 注册当前界面事件
        public override void InitEventListener()
        {
            base.InitEventListener();
            DataEvent.EquipContainer.AddListener(EquipEventType.EquipBagDataChanged, RefreshFormationPower);
            DataEvent.GuideContainer.AddListener(GuideEventType.StopMatchTips, StopMatchTips);
            DataEvent.GuideContainer.AddListener(GuideEventType.ResumeMatchTips, ResumeMatchTips);
            DataEvent.GuideContainer.AddListener<int, int>(GuideEventType.MatchTipIndex, ShowGuideMatchTip);
            if (MatchController.Instance.ShouldStopMatchTips)
                StopMatchTips();
            GameManager gameManager = GameManager.GetInstance;
            if (gameManager == null)
                return;
            gameManager.DeadlockRefreshStateChanged += OnDeadlockRefreshStateChanged;
            gameManager.BoardInputAvailabilityChanged += OnBoardInputAvailabilityChanged;
            gameManager.RemainingMatchStepsChanged += RefreshMatchRemain;
            gameManager.MatchStepsExhausted += OnMatchStepsExhausted;
            gameManager.MergeComboTriggered += OnMergeComboTriggered;
        }

        // 移除调度并恢复拖动状态
        public override void RemoveEventListener()
        {
            openGeneration++;
            _guideFormationSlotPosition = -1;
            HideGuideSource();
            DataEvent.EquipContainer.RemoveListener(EquipEventType.EquipBagDataChanged, RefreshFormationPower);
            DataEvent.GuideContainer.RemoveListener(GuideEventType.StopMatchTips, StopMatchTips);
            DataEvent.GuideContainer.RemoveListener(GuideEventType.ResumeMatchTips, ResumeMatchTips);
            DataEvent.GuideContainer.RemoveListener<int, int>(GuideEventType.MatchTipIndex, ShowGuideMatchTip);
            MatchController.Instance.ResetStopMatchTips();
            pendingGuideHintFirstIndex = 0;
            pendingGuideHintSecondIndex = 0;
            GameManager gameManager = GameManager.GetInstance;
            if (gameManager != null)
            {
                gameManager.DeadlockRefreshStateChanged -= OnDeadlockRefreshStateChanged;
                gameManager.BoardInputAvailabilityChanged -= OnBoardInputAvailabilityChanged;
                gameManager.RemainingMatchStepsChanged -= RefreshMatchRemain;
                gameManager.MatchStepsExhausted -= OnMatchStepsExhausted;
                gameManager.MergeComboTriggered -= OnMergeComboTriggered;
            }
            CancelIdleHintSchedule();
            StopIdleSwapHint();
            StopComboAnimation();
            ClearLongClickSId();
            ResetDragState();
            ClearFormationPreview();
            ClearPreviewMonsterSlots();
            SetDeadlockTipVisible(false);
            base.RemoveEventListener();
        }

        private void OnDestroy()
        {
            HideGuideSource();
        }

        // 选中屏幕坐标下的甜品并显示拖动覆盖对象
        protected bool OnSelectCallback(float posx, float posy)
        {
            GameSweet obj = FindSweeByPos(posx, posy);
            if (obj == null || ExtraMaterialObj == null)
                return false;

            // ExtraMaterialObj初始为inactive 激活后才会执行GameSweet.Awake并缓存子组件
            ExtraMaterialObj.gameObject.SetActive(true);
            SweetHero extraSweetHero = ExtraMaterialObj.SweetHeroComponent;
            if (extraSweetHero == null)
            {
                ExtraMaterialObj.gameObject.SetActive(false);
                Debug.LogError("Match3拖动覆盖对象缺少SweetHero组件");
                return false;
            }

            selectMaterialObj = obj;
            extraSweetHero.SetHeroData(
                obj.SweetHeroComponent.HeroId,
                obj.SweetHeroComponent.Star);
            RectTransform previewParent = ExtraMaterialObj.transform.parent as RectTransform;
            if (previewParent == null)
            {
                ExtraMaterialObj.gameObject.SetActive(false);
                Debug.LogError("Match3拖动覆盖对象缺少RectTransform父节点", this);
                return false;
            }

            Vector2 screenPoint = new Vector2(posx, posy);
            Vector3 sourceLocalPosition = previewParent.InverseTransformPoint(obj.transform.position);
            if (_guideOverlayRoot != null)
            {
                Camera uiCamera = ManagerCenter.UiMgr != null ? ManagerCenter.UiMgr.uiCamera : null;
                if (uiCamera == null)
                {
                    ExtraMaterialObj.gameObject.SetActive(false);
                    selectMaterialObj = null;
                    Debug.LogError("Match3引导英雄覆盖对象缺少UI相机", this);
                    return false;
                }
                Vector2 sourceScreenPosition = RectTransformUtility.WorldToScreenPoint(
                    uiCamera, obj.transform.position);
                if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                        previewParent, sourceScreenPosition, uiCamera, out Vector2 guideLocalPoint))
                {
                    ExtraMaterialObj.gameObject.SetActive(false);
                    selectMaterialObj = null;
                    Debug.LogError("Match3引导英雄覆盖对象无法换算源格屏幕坐标", this);
                    return false;
                }
                sourceLocalPosition = new Vector3(guideLocalPoint.x, guideLocalPoint.y, sourceLocalPosition.z);
            }
            ExtraMaterialObj.RefreshPos(sourceLocalPosition, screenPoint);
            obj.SetContentActive(false);
            return true;
        }

        // 预留首次匹配入口
        protected void FindFirstMatch(float posx, float posy)
        {
        }

        // 查找屏幕坐标下可选择的甜品
        protected GameSweet FindSweeByPos(float posx, float posy)
        {
            GameManager gameManager = GameManager.GetInstance;
            if (gameManager == null || gameManager.sweets == null)
                return null;

            GameSweet[,] sweets = gameManager.sweets;
            int xColumn = gameManager.xColumn;
            int yRow = gameManager.yRow;
            Vector2 screenPoint = new Vector2(posx, posy);
            for (int i = 0; i < xColumn; i++)
            {
                for (int j = 0; j < yRow; j++)
                {
                    GameSweet obj = sweets[i, j];
                    if (obj == null
                        || obj.GetSweetsType != GameManager.SweetsType.Normal
                        || obj.MoveComponent == null
                        || obj.SweetHeroComponent == null
                        || !obj.gameObject.activeInHierarchy)
                        continue;
                    if (IsPointInUIObject(obj, screenPoint))
                    {
                        return obj;
                    }
                }
            }
            return null;
        }

        // 手动检测方法
        public bool IsPointInUIObject(GameSweet obj, Vector2 screenPoint)
        {
            if (obj == null)
                return false;
            RectTransform rectTransform = obj.transform as RectTransform;
            if (rectTransform == null)
                return false;
            return RectTransformUtility.RectangleContainsScreenPoint(
                rectTransform,
                screenPoint,
                ManagerCenter.UiMgr.uiCamera);
        }

        // 处理拖动按下移动和松手事件
        protected void OnMoveCallback(UITouchEventType touchType, float posx, float posy)
        {
            if (touchType == UITouchEventType.Down)
            {
                ClearLongClickSId();
                SetFormationSlotTipsVisible(false);
                _pointerDownPosition = new Vector2(posx, posy);
                _pointerDragged = false;
                if (TryBeginFormationDrag(posx, posy))
                {
                    beginDrag = true;
                    RaiseDragInputLayer();
                    return;
                }
                beginDrag = OnSelectCallback(posx, posy);
                if (beginDrag)
                    RaiseDragInputLayer();
            }
            else if (touchType == UITouchEventType.UpInside
                     || touchType == UITouchEventType.UpOutside
                     || touchType == UITouchEventType.DragCancelUp
                     || touchType == UITouchEventType.DragUp
                     || touchType == UITouchEventType.Cancel)
            {
                ClearLongClickSId();
                beginDrag = false;
                SetFormationSlotTipsVisible(false);
                RestoreDragInputLayer();
                if (_dragFormationSourcePosition >= 0)
                {
                    int positionIndex = _dragFormationSourcePosition;
                    _dragFormationSourcePosition = -1;
                    _dragFormationHeroLayer = null;
                    if (IsTapRelease(touchType, posx, posy))
                    {
                        SetFormationPreviewPosition(positionIndex);
                        OpenFormationHeroDetail(positionIndex);
                        return;
                    }

                    CompleteFormationDrag(positionIndex, touchType, posx, posy);
                    return;
                }

                GameSweet selectedSweet = selectMaterialObj;
                selectMaterialObj = null;
                if (ExtraMaterialObj != null)
                    ExtraMaterialObj.gameObject.SetActive(false);
                if (selectedSweet == null)
                    return;

                if (IsTapRelease(touchType, posx, posy))
                {
                    selectedSweet.SetContentActive(true);
                    SweetHero sweetHero = selectedSweet.SweetHeroComponent;
                    if (sweetHero != null)
                        BattleUIController.Instance.OpenBattleHeroDetailUI(sweetHero.HeroId, sweetHero.Star);
                    return;
                }

                bool droppedOnFormationSlot = TryGetFormationSlot(posx, posy, out int formationPositionIndex,
                    out Transform heroLayer);
                if (droppedOnFormationSlot && !formationSlotUnlocked[formationPositionIndex])
                {
                    // 拖到未解锁站位时原地返回并给出解锁条件提示
                    FormationUtils.ShowPositionLockTips(formationPositionIndex);
                    selectedSweet.SetContentActive(true);
                    return;
                }

                bool placedOnWall = droppedOnFormationSlot
                                    && TryPlaceHeroOnWall(selectedSweet, formationPositionIndex, heroLayer);
                if (!placedOnWall)
                {
                    selectedSweet.SetContentActive(true);
                    if (!droppedOnFormationSlot)
                    {
                        GameSweet obj = FindSweeByPos(posx, posy);
                        GameManager gameManager = GameManager.GetInstance;
                        if (obj != null && gameManager != null)
                            gameManager.ReleaseSweet(selectedSweet, obj);
                    }
                }
            }
            else if (touchType == UITouchEventType.Drag)
            {
                if (!beginDrag)
                    return;
                Vector2 screenPoint = new Vector2(posx, posy);
                if (!_pointerDragged &&
                    (screenPoint - _pointerDownPosition).sqrMagnitude > TapMoveThreshold * TapMoveThreshold)
                {
                    _pointerDragged = true;
                    SetFormationSlotTipsVisible(true);
                }
                if (_dragFormationSourcePosition >= 0)
                {
                    UpdateDraggedFormationPreview(posx, posy);
                    return;
                }
                if (selectMaterialObj == null)
                    return;
                ExtraMaterialObj.RefreshPos(screenPoint);
            }
        }

        // 仅在按下点实际选中引导指定棋盘英雄时接管拖拽
        public bool TryBeginGuideDrag(Transform expectedSource, Vector2 pressPosition)
        {
            GameManager gameManager = GameManager.GetInstance;
            if (expectedSource == null || gameManager == null || !gameManager.CanAcceptInput)
            {
                RELog.LogWarning($"[引导拖拽] 三消拒绝开始 原因=前置条件不满足 起点={expectedSource?.name ?? "空"} 起点实例ID={(expectedSource != null ? expectedSource.GetInstanceID() : 0)} 游戏管理器存在={gameManager != null} 可接收输入={gameManager != null && gameManager.CanAcceptInput} 棋盘状态={gameManager?.CurrentBoardStateName ?? "无"} 按下坐标={pressPosition}");
                return false;
            }

            ResetDragState();
            OnMoveCallback(UITouchEventType.Down, pressPosition.x, pressPosition.y);
            if (selectMaterialObj != null && selectMaterialObj.transform == expectedSource)
            {
                RELog.Log($"[引导拖拽] 三消开始成功 起点={selectMaterialObj.name} 起点实例ID={selectMaterialObj.GetInstanceID()} 起点格子=({selectMaterialObj.X},{selectMaterialObj.Y}) 按下坐标={pressPosition} 棋盘状态={gameManager.CurrentBoardStateName}");
                return true;
            }

            RELog.LogWarning($"[引导拖拽] 三消拒绝开始 原因=实际选中棋子与引导起点不一致 预期起点={expectedSource.name} 预期实例ID={expectedSource.GetInstanceID()} 实际选中={selectMaterialObj?.name ?? "空"} 实际实例ID={(selectMaterialObj != null ? selectMaterialObj.GetInstanceID() : 0)} 按下坐标={pressPosition} 棋盘状态={gameManager.CurrentBoardStateName}");
            ResetDragState();
            return false;
        }

        public void UpdateGuideDrag(Vector2 screenPosition)
        {
            OnMoveCallback(UITouchEventType.Drag, screenPosition.x, screenPosition.y);
        }

        // 先校验引导目标再进入通用拖拽终态逻辑 避免错误目标推进引导
        public void EndGuideDrag(Transform expectedDestination, Vector2 screenPosition)
        {
            GameManager gameManager = GameManager.GetInstance;
            RELog.Log($"[引导拖拽] 三消请求结束 起点={selectMaterialObj?.name ?? "空"} 起点实例ID={(selectMaterialObj != null ? selectMaterialObj.GetInstanceID() : 0)} 终点={expectedDestination?.name ?? "空"} 终点实例ID={(expectedDestination != null ? expectedDestination.GetInstanceID() : 0)} 松手坐标={screenPosition} 棋盘状态={gameManager?.CurrentBoardStateName ?? "无"}");
            OnMoveCallback(UITouchEventType.Drag, screenPosition.x, screenPosition.y);
            if (selectMaterialObj == null || expectedDestination == null)
            {
                RELog.LogWarning($"[引导拖拽] 三消拒绝结束 原因=起点或终点为空 起点存在={selectMaterialObj != null} 终点存在={expectedDestination != null}");
                ResetDragState();
                return;
            }

            GameSweet targetSweet = expectedDestination.GetComponent<GameSweet>();
            if (targetSweet != null)
            {
                if (!TryGetGuideSweetDropPosition(targetSweet, screenPosition, out Vector2 targetScreenPosition))
                {
                    RELog.LogWarning($"[引导拖拽] 三消拒绝结束 原因=松手位置不在目标格容错范围内 终点={targetSweet.name} 终点实例ID={targetSweet.GetInstanceID()} 终点格子=({targetSweet.X},{targetSweet.Y}) 松手坐标={screenPosition}");
                    ResetDragState();
                    return;
                }

                GameSweet sourceSweet = selectMaterialObj;
                GameSweet resolvedTargetSweet = FindSweeByPos(targetScreenPosition.x, targetScreenPosition.y);
                string boardStateBefore = gameManager?.CurrentBoardStateName ?? "None";
                int remainingStepsBefore = gameManager?.RemainingMatchSteps ?? -1;
                bool resolvedTargetAdjacent = resolvedTargetSweet != null
                                              && Mathf.Abs(sourceSweet.X - resolvedTargetSweet.X)
                                              + Mathf.Abs(sourceSweet.Y - resolvedTargetSweet.Y) == 1;
                RELog.Log($"[引导拖拽] 准备触发三消交换 起点={sourceSweet.name} 起点实例ID={sourceSweet.GetInstanceID()} 起点格子=({sourceSweet.X},{sourceSweet.Y}) 预期终点={targetSweet.name} 预期终点实例ID={targetSweet.GetInstanceID()} 预期终点格子=({targetSweet.X},{targetSweet.Y}) 实际终点={resolvedTargetSweet?.name ?? "空"} 实际终点实例ID={(resolvedTargetSweet != null ? resolvedTargetSweet.GetInstanceID() : 0)} 实际终点格子={(resolvedTargetSweet != null ? $"({resolvedTargetSweet.X},{resolvedTargetSweet.Y})" : "空")} 是否相邻={resolvedTargetAdjacent} 归一化坐标={targetScreenPosition} 棋盘状态={boardStateBefore} 可接收输入={gameManager != null && gameManager.CanAcceptInput} 剩余步数={remainingStepsBefore}");
                OnMoveCallback(UITouchEventType.DragCancelUp, targetScreenPosition.x, targetScreenPosition.y);
                RELog.Log($"[引导拖拽] 三消交换调用返回 起点格子=({sourceSweet.X},{sourceSweet.Y}) 终点格子=({targetSweet.X},{targetSweet.Y}) 棋盘状态={boardStateBefore}->{gameManager?.CurrentBoardStateName ?? "无"} 可接收输入={gameManager != null && gameManager.CanAcceptInput} 剩余步数={remainingStepsBefore}->{gameManager?.RemainingMatchSteps ?? -1}");
                return;
            }

            if (!TryGetFormationSlot(screenPosition.x, screenPosition.y, out int positionIndex, out _)
                || GetFormationGuideAnchor(positionIndex) != expectedDestination)
            {
                RELog.LogWarning($"[引导拖拽] 三消拒绝结束 原因=布阵终点不匹配 松手坐标={screenPosition} 预期终点={expectedDestination.name} 站位下标={positionIndex}");
                ResetDragState();
                return;
            }

            RELog.Log($"[引导拖拽] 准备触发布阵放置 松手坐标={screenPosition} 站位下标={positionIndex} 预期终点={expectedDestination.name}");
            OnMoveCallback(UITouchEventType.DragCancelUp, screenPosition.x, screenPosition.y);
        }

        // 校验引导目标格容错范围并把有效落点归一到目标中心
        private bool TryGetGuideSweetDropPosition(
            GameSweet targetSweet,
            Vector2 releaseScreenPosition,
            out Vector2 targetScreenPosition)
        {
            targetScreenPosition = Vector2.zero;
            if (targetSweet == null || !targetSweet.gameObject.activeInHierarchy)
            {
                RELog.LogWarning($"[引导拖拽] 落点校验失败 原因=目标格为空或未激活 目标格={targetSweet?.name ?? "空"} 松手坐标={releaseScreenPosition}");
                return false;
            }

            RectTransform targetRectTransform = targetSweet.transform as RectTransform;
            if (targetRectTransform == null)
            {
                RELog.LogWarning($"[引导拖拽] 落点校验失败 原因=目标格缺少RectTransform 目标格={targetSweet.name} 目标实例ID={targetSweet.GetInstanceID()}");
                return false;
            }

            Camera uiCamera = ManagerCenter.UiMgr.uiCamera;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    targetRectTransform,
                    releaseScreenPosition,
                    uiCamera,
                    out Vector2 localPoint))
            {
                RELog.LogWarning($"[引导拖拽] 落点校验失败 原因=屏幕坐标转换失败 目标格={targetSweet.name} 目标实例ID={targetSweet.GetInstanceID()} 松手坐标={releaseScreenPosition} 相机={uiCamera?.name ?? "空"}");
                return false;
            }

            Rect validRect = targetRectTransform.rect;
            float horizontalTolerance = validRect.width * GuideDropToleranceRate;
            float verticalTolerance = validRect.height * GuideDropToleranceRate;
            validRect.xMin -= horizontalTolerance;
            validRect.xMax += horizontalTolerance;
            validRect.yMin -= verticalTolerance;
            validRect.yMax += verticalTolerance;
            if (!validRect.Contains(localPoint))
            {
                RELog.LogWarning($"[引导拖拽] 落点校验失败 原因=超出目标格容错范围 目标格={targetSweet.name} 目标实例ID={targetSweet.GetInstanceID()} 目标格坐标=({targetSweet.X},{targetSweet.Y}) 松手坐标={releaseScreenPosition} 局部坐标={localPoint} 有效范围={validRect} 原始范围={targetRectTransform.rect} 容错比例={GuideDropToleranceRate}");
                return false;
            }

            Vector3 targetWorldPosition = targetRectTransform.TransformPoint(targetRectTransform.rect.center);
            targetScreenPosition = RectTransformUtility.WorldToScreenPoint(uiCamera, targetWorldPosition);
            RELog.Log($"[引导拖拽] 落点校验成功 目标格={targetSweet.name} 目标实例ID={targetSweet.GetInstanceID()} 目标格坐标=({targetSweet.X},{targetSweet.Y}) 松手坐标={releaseScreenPosition} 局部坐标={localPoint} 有效范围={validRect} 归一化坐标={targetScreenPosition}");
            return true;
        }

        public void CancelGuideDrag()
        {
            ResetDragState();
        }

        // 复用引导已解析的终点锚点 不另行解析配置路径
        public void SetGuideDestination(Transform expectedDestination)
        {
            _guideFormationSlotPosition = -1;
            if (!closed && isActiveAndEnabled && expectedDestination != null)
            {
                for (int i = 0; i < previewFormationSlots.Length; i++)
                {
                    if (GetFormationGuideAnchor(i) != expectedDestination)
                        continue;
                    _guideFormationSlotPosition = i;
                    break;
                }
            }
            SetFormationSlotTipsVisible(beginDrag && _pointerDragged);
        }

        // 复用已有拖动覆盖对象展示引导英雄 原棋盘对象保持原位供路径和业务判断
        public bool TryShowGuideSource(Transform expectedSource, RectTransform overlayRoot)
        {
            if (closed || !isActiveAndEnabled || expectedSource == null || overlayRoot == null
                || ExtraMaterialObj == null)
                return false;

            GameSweet source = expectedSource.GetComponent<GameSweet>();
            if (source == null || source.GetSweetsType != GameManager.SweetsType.Normal
                || source.SweetHeroComponent == null || source.SweetHeroComponent.HeroId <= 0)
                return false;

            if (_guideSourceSweet != source || _guideOverlayRoot != overlayRoot)
            {
                if (selectMaterialObj != null)
                    return false;
                HideGuideSource();
                if (!TryBeginGuideSource(source, overlayRoot))
                    return false;
            }

            if (selectMaterialObj != null)
                return true;
            if (RefreshGuideSourceVisual())
                return true;
            HideGuideSource();
            return false;
        }

        private bool TryBeginGuideSource(GameSweet source, RectTransform overlayRoot)
        {
            RectTransform preview = ExtraMaterialObj.transform as RectTransform;
            RectTransform sourceRect = source.transform as RectTransform;
            if (preview == null || sourceRect == null || preview.parent == null
                || !source.gameObject.activeInHierarchy || source.SweetHeroComponent == null)
            {
                Debug.LogError("Match3引导英雄缺少有效的源格或拖动覆盖对象", this);
                return false;
            }
            if (!TryGetGuideSourceGeometry(sourceRect, overlayRoot, preview,
                    out Vector3 localPosition, out Vector3 localScale))
            {
                Debug.LogError("Match3引导英雄无法换算到引导Canvas", this);
                return false;
            }

            _guidePreviewOriginalParent = preview.parent;
            _guidePreviewOriginalSiblingIndex = preview.GetSiblingIndex();
            _guidePreviewOriginalLocalPosition = preview.localPosition;
            _guidePreviewOriginalLocalScale = preview.localScale;
            _guideSourceSweet = source;
            _guideOverlayRoot = overlayRoot;
            _guideSourceCanvasGroup = source.GetComponent<CanvasGroup>();
            if (_guideSourceCanvasGroup == null)
                _guideSourceCanvasGroup = source.gameObject.AddComponent<CanvasGroup>();
            if (_guideSourceCanvasGroup == null)
            {
                Debug.LogError("Match3引导英雄无法创建透明控制组件", this);
                HideGuideSource();
                return false;
            }
            _guideSourceOriginalAlpha = _guideSourceCanvasGroup.alpha;

            // 只隐藏源格的图形 不关闭GameSweet以免棋盘选中和引导路径失效
            _guideSourceCanvasGroup.alpha = 0f;
            preview.SetParent(overlayRoot, false);
            preview.SetAsLastSibling();
            preview.localPosition = localPosition;
            preview.localScale = localScale;
            ExtraMaterialObj.gameObject.SetActive(true);
            if (ExtraMaterialObj.SweetHeroComponent == null)
            {
                Debug.LogError("Match3引导覆盖对象缺少SweetHero组件", this);
                HideGuideSource();
                return false;
            }
            ExtraMaterialObj.SweetHeroComponent.SetHeroData(
                source.SweetHeroComponent.HeroId, source.SweetHeroComponent.Star);
            return true;
        }

        private bool RefreshGuideSourceVisual()
        {
            if (_guideSourceSweet == null || _guideOverlayRoot == null || ExtraMaterialObj == null
                || !_guideSourceSweet.gameObject.activeInHierarchy)
                return false;
            RectTransform sourceRect = _guideSourceSweet.transform as RectTransform;
            RectTransform preview = ExtraMaterialObj.transform as RectTransform;
            if (!TryGetGuideSourceGeometry(sourceRect, _guideOverlayRoot, preview,
                    out Vector3 localPosition, out Vector3 localScale))
                return false;

            preview.localPosition = localPosition;
            preview.localScale = localScale;
            ExtraMaterialObj.gameObject.SetActive(true);
            SweetHero previewHero = ExtraMaterialObj.SweetHeroComponent;
            SweetHero sourceHero = _guideSourceSweet.SweetHeroComponent;
            if (previewHero == null || sourceHero == null)
                return false;
            if (previewHero.HeroId != sourceHero.HeroId || previewHero.Star != sourceHero.Star)
                previewHero.SetHeroData(sourceHero.HeroId, sourceHero.Star);
            return true;
        }

        // 按同一摄像机的屏幕坐标映射两个Canvas 避免World Space与Screen Space直接比较局部坐标
        private bool TryGetGuideSourceGeometry(RectTransform source, RectTransform overlayRoot,
            RectTransform preview, out Vector3 localPosition, out Vector3 localScale)
        {
            localPosition = Vector3.zero;
            localScale = Vector3.one;
            Camera uiCamera = ManagerCenter.UiMgr != null ? ManagerCenter.UiMgr.uiCamera : null;
            if (source == null || overlayRoot == null || preview == null || uiCamera == null
                || source.rect.width <= 0f || source.rect.height <= 0f)
                return false;

            Rect sourceBounds = source.rect;
            Vector2 screenBottomLeft = RectTransformUtility.WorldToScreenPoint(uiCamera,
                source.TransformPoint(new Vector3(sourceBounds.xMin, sourceBounds.yMin, 0f)));
            Vector2 screenTopRight = RectTransformUtility.WorldToScreenPoint(uiCamera,
                source.TransformPoint(new Vector3(sourceBounds.xMax, sourceBounds.yMax, 0f)));
            Vector2 screenCenter = RectTransformUtility.WorldToScreenPoint(
                uiCamera, source.TransformPoint(sourceBounds.center));
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    overlayRoot, screenBottomLeft, uiCamera, out Vector2 bottomLeft)
                || !RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    overlayRoot, screenTopRight, uiCamera, out Vector2 topRight)
                || !RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    overlayRoot, screenCenter, uiCamera, out Vector2 center))
                return false;

            float width = Mathf.Abs(topRight.x - bottomLeft.x);
            float height = Mathf.Abs(topRight.y - bottomLeft.y);
            if (width <= Mathf.Epsilon || height <= Mathf.Epsilon)
                return false;
            localPosition = new Vector3(center.x, center.y, preview.localPosition.z);
            // 源格与拖动预览的英雄子节点尺寸相同 根节点Rect尺寸不同不能作为缩放分母
            localScale = new Vector3(width / source.rect.width, height / source.rect.height,
                preview.localScale.z);
            return true;
        }

        public void HideGuideSource()
        {
            bool hadGuideOverlay = _guideOverlayRoot != null;
            if (_guideSourceCanvasGroup != null)
                _guideSourceCanvasGroup.alpha = _guideSourceOriginalAlpha;
            _guideSourceCanvasGroup = null;
            _guideSourceSweet = null;
            _guideOverlayRoot = null;

            if (ExtraMaterialObj == null)
            {
                _guidePreviewOriginalParent = null;
                return;
            }

            RectTransform preview = ExtraMaterialObj.transform as RectTransform;
            if (preview != null && _guidePreviewOriginalParent != null)
            {
                ExtraMaterialObj.gameObject.SetActive(false);
                preview.SetParent(_guidePreviewOriginalParent, false);
                preview.localPosition = _guidePreviewOriginalLocalPosition;
                preview.localScale = _guidePreviewOriginalLocalScale;
                preview.SetSiblingIndex(Mathf.Clamp(_guidePreviewOriginalSiblingIndex, 0,
                    _guidePreviewOriginalParent.childCount - 1));
            }
            else if (hadGuideOverlay && preview != null && preview.parent != transform)
            {
                // 原父节点意外销毁时仍把资源归还当前UI 防止留在常驻引导Canvas
                ExtraMaterialObj.gameObject.SetActive(false);
                preview.SetParent(transform, false);
                Debug.LogError("Match3引导覆盖对象原父节点已销毁，已归还界面根节点", this);
            }
            _guidePreviewOriginalParent = null;
        }

        // 判断本次抬起是否仍属于点击
        private bool IsTapRelease(UITouchEventType touchType, float screenX, float screenY)
        {
            if (touchType != UITouchEventType.UpInside || _pointerDragged)
                return false;
            Vector2 releasePosition = new Vector2(screenX, screenY);
            return (releasePosition - _pointerDownPosition).sqrMagnitude <= TapMoveThreshold * TapMoveThreshold;
        }

        // 打开指定战前三消布阵英雄详情
        private void OpenFormationHeroDetail(int positionIndex)
        {
            if (!MatchController.Instance.TryGetAdventureFormationHero(
                    positionIndex,
                    out AdventureFormationHeroData heroData))
                return;
            BattleUIController.Instance.OpenBattleHeroDetailUI(heroData.HeroMergeId, heroData.Star);
        }
        
  
        // 预留拖动排序入口
        private void ReSortMaterialList(Vector3 localPoint, int itemId)
        {
            if (selectMaterialObj == null)
                return;
        }

        // 清理长按调度
        private void ClearLongClickSId()
        {
            if (timeId > 0)
            {
                RETime.Instance.UnSchedule(timeId);
                timeId = 0;
            }
        }

        // 取消当前未操作交换提示调度
        private void CancelIdleHintSchedule()
        {
            if (idleHintScheduleId <= 0)
                return;
            RETime.Instance.UnSchedule(idleHintScheduleId);
            idleHintScheduleId = 0;
        }

        // 立即取消引导期间的普通三消交换提示
        private void StopMatchTips()
        {
            pendingGuideHintFirstIndex = 0;
            pendingGuideHintSecondIndex = 0;
            CancelIdleHintSchedule();
            StopIdleSwapHint();
        }

        // 引导步骤结束后重新启动普通交换提示计时
        private void ResumeMatchTips()
        {
            pendingGuideHintFirstIndex = 0;
            pendingGuideHintSecondIndex = 0;
            MatchController.Instance.ResetStopMatchTips();
            ScheduleIdleSwapHint();
        }

        // 引导事件可能早于布阵补位完成 到稳定状态再解析当前棋子
        private void ShowGuideMatchTip(int firstIndex, int secondIndex)
        {
            CancelIdleHintSchedule();
            StopIdleSwapHint();
            pendingGuideHintFirstIndex = firstIndex;
            pendingGuideHintSecondIndex = secondIndex;
            ShowPendingGuideMatchTip();
        }

        // 按引导配置的gem_obj编号显示指定交换提示
        private void ShowPendingGuideMatchTip()
        {
            int firstIndex = pendingGuideHintFirstIndex;
            int secondIndex = pendingGuideHintSecondIndex;
            GameManager gameManager = GameManager.GetInstance;
            if (closed || gameManager == null || gameManager.RemainingMatchSteps <= 0 || gameManager.sweets == null
                || gameManager.sweetsContainer == null)
            {
                pendingGuideHintFirstIndex = 0;
                pendingGuideHintSecondIndex = 0;
                Debug.LogError($"Match3引导交换提示时棋盘不可用 index1={firstIndex} index2={secondIndex} 已关闭={closed} 棋盘状态={gameManager?.CurrentBoardStateName ?? "None"} 剩余步数={gameManager?.RemainingMatchSteps ?? -1} 棋子数组存在={gameManager != null && gameManager.sweets != null} 容器存在={gameManager != null && gameManager.sweetsContainer != null}", this);
                return;
            }
            if (!gameManager.CanAcceptInput)
                return;

            pendingGuideHintFirstIndex = 0;
            pendingGuideHintSecondIndex = 0;

            Transform firstTransform = gameManager.sweetsContainer.Find($"gem_obj{firstIndex}");
            Transform secondTransform = gameManager.sweetsContainer.Find($"gem_obj{secondIndex}");
            GameSweet firstSweet = firstTransform != null ? firstTransform.GetComponent<GameSweet>() : null;
            GameSweet secondSweet = secondTransform != null ? secondTransform.GetComponent<GameSweet>() : null;
            if (!IsCurrentHintSweet(gameManager, firstSweet) || !IsCurrentHintSweet(gameManager, secondSweet)
                || Mathf.Abs(firstSweet.X - secondSweet.X) + Mathf.Abs(firstSweet.Y - secondSweet.Y) != 1)
            {
                Debug.LogError($"Match3引导交换提示目标无效 index1={firstIndex} index2={secondIndex}", this);
                return;
            }

            ShowSwapHint(firstSweet, secondSweet);
        }

        private bool IsCurrentHintSweet(GameManager gameManager, GameSweet sweet)
        {
            return sweet != null && sweet.gameObject.activeInHierarchy
                && sweet.GetSweetsType == GameManager.SweetsType.Normal
                && sweet.MoveComponent != null && sweet.SweetHeroComponent != null
                && sweet.X >= 0 && sweet.X < gameManager.xColumn
                && sweet.Y >= 0 && sweet.Y < gameManager.yRow
                && gameManager.sweets[sweet.X, sweet.Y] == sweet;
        }

        // 对可形成三消的两个交换对象播放循环缩放提示
        private void StartIdleSwapHint(GameManager gameManager)
        {
            if (!gameManager.TryGetSuggestedSwapSweets(out GameSweet firstSweet, out GameSweet secondSweet))
                return;
            ShowSwapHint(firstSweet, secondSweet);
        }

        // 自动提示与引导指定提示共用同一套箭头和缩放表现
        private void ShowSwapHint(GameSweet firstSweet, GameSweet secondSweet)
        {
            StopIdleSwapHint();
            if (aitip == null
                || e_swapHintForwardImg == null
                || e_swapHintBackwardImg == null)
            {
                Debug.LogError("Match3交换提示缺少aitip双箭头绑定");
                return;
            }

            firstHintTransform = firstSweet.transform;
            secondHintTransform = secondSweet.transform;
            firstHintOriginalScale = firstHintTransform.localScale;
            secondHintOriginalScale = secondHintTransform.localScale;
            float scale = Mathf.Max(1.01f, idleHintScale);
            float duration = Mathf.Max(0.05f, idleHintScaleDuration);
            RectTransform hintTransform = aitip as RectTransform;
            if (hintTransform == null)
            {
                Debug.LogError("Match3交换提示aitip缺少RectTransform");
                return;
            }

            hintTransform.position = (firstHintTransform.position + secondHintTransform.position) * 0.5f;
            Vector3 localDirection = hintTransform.parent.InverseTransformVector(secondHintTransform.position - firstHintTransform.position).normalized;
            float arrowAngle = Mathf.Atan2(localDirection.y, localDirection.x) * Mathf.Rad2Deg - 90f;
            hintTransform.localEulerAngles = new Vector3(0f, 0f, arrowAngle);
            hintTransform.localScale = Vector3.one;
            RectTransform forwardArrow = e_swapHintForwardImg.rectTransform;
            RectTransform backwardArrow = e_swapHintBackwardImg.rectTransform;
            _forwardArrowOriginalPosition = forwardArrow.localPosition;
            _backwardArrowOriginalPosition = backwardArrow.localPosition;
            float arrowMoveDistance = Mathf.Max(0f, idleHintArrowMoveDistance);
            Vector3 forwardArrowEndPosition = _forwardArrowOriginalPosition + Vector3.up * arrowMoveDistance;
            Vector3 backwardArrowEndPosition = _backwardArrowOriginalPosition + Vector3.down * arrowMoveDistance;
            aitip.gameObject.SetActive(true);

            //
            idleHintSequence = DOTween.Sequence();
            idleHintSequence.Append(firstHintTransform.DOScale(firstHintOriginalScale * scale, duration).SetEase(Ease.OutBack));
            idleHintSequence.Join(secondHintTransform.DOScale(secondHintOriginalScale * scale, duration).SetEase(Ease.OutBack));
            idleHintSequence.Join(forwardArrow.DOLocalMove(forwardArrowEndPosition, duration).SetEase(Ease.InOutSine));
            idleHintSequence.Join(backwardArrow.DOLocalMove(backwardArrowEndPosition, duration).SetEase(Ease.InOutSine));
            idleHintSequence.Append(firstHintTransform.DOScale(firstHintOriginalScale, duration).SetEase(Ease.InOutSine));
            idleHintSequence.Join(secondHintTransform.DOScale(secondHintOriginalScale, duration).SetEase(Ease.InOutSine));
            idleHintSequence.Join(forwardArrow.DOLocalMove(_forwardArrowOriginalPosition, duration).SetEase(Ease.InOutSine));
            idleHintSequence.Join(backwardArrow.DOLocalMove(_backwardArrowOriginalPosition, duration).SetEase(Ease.InOutSine));
            idleHintSequence.SetLoops(-1, LoopType.Restart);
            idleHintSequence.SetLink(gameObject, LinkBehaviour.KillOnDestroy);
        }

        // 停止交换提示并恢复两个对象的原始缩放
        private void StopIdleSwapHint()
        {
            if (idleHintSequence != null)
            {
                idleHintSequence.Kill(false);
                idleHintSequence = null;
            }

            if (firstHintTransform != null)
                firstHintTransform.localScale = firstHintOriginalScale;
            if (secondHintTransform != null)
                secondHintTransform.localScale = secondHintOriginalScale;
            if (e_swapHintForwardImg != null)
            {
                e_swapHintForwardImg.rectTransform.localPosition = _forwardArrowOriginalPosition;
                e_swapHintForwardImg.rectTransform.localScale = Vector3.one;
            }
            if (e_swapHintBackwardImg != null)
            {
                e_swapHintBackwardImg.rectTransform.localPosition = _backwardArrowOriginalPosition;
                e_swapHintBackwardImg.rectTransform.localScale = Vector3.one;
            }
            if (aitip != null)
                aitip.gameObject.SetActive(false);
            firstHintTransform = null;
            secondHintTransform = null;
        }

        // 恢复原甜品并隐藏拖动覆盖对象
        private void RestoreSelectedSweet()
        {
            if (selectMaterialObj != null)
            {
                selectMaterialObj.SetContentActive(true);
            }
            selectMaterialObj = null;
            if (ExtraMaterialObj != null)
                ExtraMaterialObj.gameObject.SetActive(false);
        }

        // 重置当前拖动状态
        private void ResetDragState()
        {
            beginDrag = false;
            SetFormationSlotTipsVisible(false);
            _pointerDragged = false;
            _pointerDownPosition = Vector2.zero;
            RestoreDragInputLayer();
            RestoreDraggedFormationPreview();
            _dragFormationSourcePosition = -1;
            _dragFormationHeroLayer = null;
            RestoreSelectedSweet();
            if (_guideSourceSweet != null && !RefreshGuideSourceVisual())
                HideGuideSource();
        }

        // 尝试从已有布阵英雄开始拖动
        private bool TryBeginFormationDrag(float screenX, float screenY)
        {
            if (!TryGetFormationSlot(screenX, screenY, out int positionIndex, out Transform heroLayer)
                || !IsFormationSlotInteractable(positionIndex)
                || !MatchController.Instance.HasAdventureFormationHero(positionIndex)
                || previewHeroObjects[positionIndex] == null)
                return false;

            _dragFormationSourcePosition = positionIndex;
            _dragFormationHeroLayer = heroLayer;
            return true;
        }

        // 更新拖动中的布阵英雄预览位置
        private void UpdateDraggedFormationPreview(float screenX, float screenY)
        {
            if (!TryGetFormationLocalPoint(
                    screenX,
                    screenY,
                    _dragFormationHeroLayer,
                    out Vector3 localPoint))
                return;

            GameObject previewObject = previewHeroObjects[_dragFormationSourcePosition];
            if (previewObject == null || previewObject.transform.parent != _dragFormationHeroLayer)
                return;

            Vector3 currentPosition = previewObject.transform.localPosition;
            previewObject.transform.localPosition = new Vector3(localPoint.x, localPoint.y, currentPosition.z);
        }

        // 完成布阵英雄移动或交换
        // 源站位必须由调用方传入 抬起分支已经清空_dragFormationSourcePosition 再从字段读取会得到-1并导致数组越界
        private void CompleteFormationDrag(int sourcePositionIndex, UITouchEventType touchType, float screenX, float screenY)
        {
            _dragFormationSourcePosition = -1;
            _dragFormationHeroLayer = null;

            int targetPositionIndex = -1;
            Transform heroLayer = null;
            bool hasTargetSlot = touchType != UITouchEventType.Cancel
                                 && TryGetFormationSlot(screenX, screenY, out targetPositionIndex,
                                     out heroLayer);
            if (hasTargetSlot && !formationSlotUnlocked[targetPositionIndex])
            {
                // 未解锁站位不能作为移动或交换目标 恢复原位并提示解锁条件
                FormationUtils.ShowPositionLockTips(targetPositionIndex);
                SetFormationPreviewPosition(sourcePositionIndex);
                return;
            }

            if (!hasTargetSlot
                || !MatchController.Instance.TryMoveAdventureFormationHero(
                    sourcePositionIndex,
                    targetPositionIndex))
            {
                SetFormationPreviewPosition(sourcePositionIndex);
                return;
            }

            if (sourcePositionIndex == targetPositionIndex)
            {
                SetFormationPreviewPosition(sourcePositionIndex);
                PlayFormationSlotTimeEffect(targetPositionIndex);
                return;
            }

            previewHeroGenerations[sourcePositionIndex]++;
            previewHeroGenerations[targetPositionIndex]++;
            GameObject sourcePreviewObject = previewHeroObjects[sourcePositionIndex];
            previewHeroObjects[sourcePositionIndex] = previewHeroObjects[targetPositionIndex];
            previewHeroObjects[targetPositionIndex] = sourcePreviewObject;
            RefreshFormationPreview(sourcePositionIndex, heroLayer);
            RefreshFormationPreview(targetPositionIndex, heroLayer);
            PlayFormationSlotTimeEffect(targetPositionIndex);
            // 交换后源站位也有英雄 同步播放其落位特效 移动到空位时不触发
            if (MatchController.Instance.HasAdventureFormationHero(sourcePositionIndex))
                PlayFormationSlotTimeEffect(sourcePositionIndex);
        }

        // 恢复被取消拖动的布阵英雄位置
        private void RestoreDraggedFormationPreview()
        {
            if (_dragFormationSourcePosition >= 0)
                SetFormationPreviewPosition(_dragFormationSourcePosition);
        }

        // 刷新指定站位的英雄预览
        private void RefreshFormationPreview(int positionIndex, Transform heroLayer)
        {
            RefreshFormationSlot(positionIndex);
            if (previewHeroObjects[positionIndex] != null)
            {
                SetFormationPreviewPosition(positionIndex);
                return;
            }

            if (!MatchController.Instance.TryGetAdventureFormationHero(
                    positionIndex,
                    out AdventureFormationHeroData heroData))
                return;

            HeroMergeCfg heroMergeCfg = ConfigCenter.HeroMergeCfgColl?.GetDataById(heroData.HeroMergeId);
            if (heroMergeCfg == null || string.IsNullOrEmpty(heroMergeCfg.Model))
            {
                Debug.LogError($"Match3布阵英雄配置无效 HeroMergeId={heroData.HeroMergeId}", this);
                return;
            }

            LoadPreviewHeroAsync(openGeneration, positionIndex, heroMergeCfg.Model, heroLayer).Forget();
        }

        // 将英雄预览恢复到指定布阵站位
        private void SetFormationPreviewPosition(int positionIndex)
        {
            GameObject previewObject = previewHeroObjects[positionIndex];
            if (previewObject == null)
                return;

            previewObject.name = $"match_preview_hero_{positionIndex}";
            previewObject.transform.localPosition = new Vector3(
                BattleConst.ADVENTURE_HERO_POS_X[positionIndex].AsFloat(),
                BattleConst.ADVENTURE_HERO_POS_Y[positionIndex].AsFloat(),
                -positionIndex * 0.01f);
        }

        // 将棋盘英雄保存到指定城墙站位
        private bool TryPlaceHeroOnWall(GameSweet selectedSweet, int positionIndex, Transform heroLayer)
        {
            SweetHero sweetHero = selectedSweet.SweetHeroComponent;
            HeroMergeCfg heroMergeCfg = ConfigCenter.HeroMergeCfgColl?.GetDataById(sweetHero.HeroId);
            if (heroMergeCfg == null || string.IsNullOrEmpty(heroMergeCfg.Model))
            {
                Debug.LogError($"Match3布阵英雄配置无效 HeroMergeId={sweetHero.HeroId}", this);
                return false;
            }

            if (!MatchController.Instance.TryDeployAdventureFormationHero(positionIndex, selectedSweet))
                return false;

            ClearFormationPreviewObject(positionIndex);
            RefreshFormationSlot(positionIndex);
            LoadPreviewHeroAsync(openGeneration, positionIndex, heroMergeCfg.Model, heroLayer).Forget();
            PlayFormationSlotTimeEffect(positionIndex);
            RefreshFormationPower();
            GuideController.Instance.NotifyBusinessStepDone();
            return true;
        }

        // 沿用落位规则 棋盘英雄仅提示空位 城墙英雄还可交换已有英雄
        private void SetFormationSlotTipsVisible(bool visible)
        {
            bool inGuide = GuideController.Instance.InGuide;
            for (int i = 0; i < previewFormationSlots.Length; i++)
            {
                AdventureFormationSlotView slotView = previewFormationSlots[i];
                if (slotView == null)
                    continue;

                // 引导提示由配置终点持有 普通拖动仍排除英雄自身的源站位
                bool canPlace = formationSlotUnlocked[i]
                                && (inGuide
                                    ? i == _guideFormationSlotPosition
                                    : visible && i != _dragFormationSourcePosition
                                      && (_dragFormationSourcePosition >= 0
                                          || !MatchController.Instance.HasAdventureFormationHero(i)));
                slotView.SetSlotTipsVisible(canPlace);
            }
        }

        // 仅由拖放成功入口触发 统一覆盖棋盘上阵和城墙英雄移动
        private void PlayFormationSlotTimeEffect(int positionIndex)
        {
            AdventureFormationSlotView slotView = previewFormationSlots[positionIndex];
            if (slotView == null)
            {
                Debug.LogError($"Match3城墙缺少布阵站位 Position={positionIndex}", this);
                return;
            }

            slotView.PlaySlotTimeEffect();
        }

        // 将当前布阵数据同步到城墙中的固定站位
        private void RefreshFormationSlot(int positionIndex)
        {
            AdventureFormationSlotView slotView = previewFormationSlots[positionIndex];
            if (slotView == null)
                return;
            // 已经站了英雄的站位不再显示锁定 GM可以把英雄强上到未解锁站位
            if (!IsFormationSlotInteractable(positionIndex))
            {
                FormationUtils.GetPositionLockState(positionIndex, out string lockTips);
                slotView.SetEmpty();
                slotView.SetLocked(true, lockTips);
                return;
            }

            slotView.SetLocked(false);
            if (!MatchController.Instance.TryGetAdventureFormationHero(
                    positionIndex,
                    out AdventureFormationHeroData heroData))
            {
                slotView.SetEmpty();
                return;
            }

            HeroMergeCfg heroMergeCfg = ConfigCenter.HeroMergeCfgColl?.GetDataById(heroData.HeroMergeId);
            if (heroMergeCfg == null)
            {
                slotView.SetEmpty();
                Debug.LogError($"Match3布阵站位配置无效 HeroMergeId={heroData.HeroMergeId}", this);
                return;
            }

            slotView.SetData(heroMergeCfg.Quality, heroData.Star);
        }

        // 判断指定站位当前是否可用 未解锁但已经站了英雄时同样视为可用 站位本身不会因此变成已解锁
        private bool IsFormationSlotInteractable(int positionIndex)
        {
            return formationSlotUnlocked[positionIndex]
                   || MatchController.Instance.HasAdventureFormationHero(positionIndex);
        }

        // GM写入布阵后刷新指定站位显示与预览
        public void RefreshFormationSlotByGm(int positionIndex)
        {
            if (positionIndex < 0 || positionIndex >= previewFormationSlots.Length)
            {
                Debug.LogError($"Match3 GM刷新布阵站位下标非法 Position={positionIndex}", this);
                return;
            }

            ClearFormationPreviewObject(positionIndex);
            RefreshFormationSlot(positionIndex);
            RefreshFormationPower();

            if (!MatchController.Instance.TryGetAdventureFormationHero(
                    positionIndex,
                    out AdventureFormationHeroData heroData))
                return;

            HeroMergeCfg heroMergeCfg = ConfigCenter.HeroMergeCfgColl?.GetDataById(heroData.HeroMergeId);
            if (heroMergeCfg == null || string.IsNullOrEmpty(heroMergeCfg.Model))
            {
                Debug.LogError($"Match3布阵英雄配置无效 HeroMergeId={heroData.HeroMergeId}", this);
                return;
            }

            MainScene mainScene = ManagerCenter.SceneMgr.CurrentScene as MainScene;
            Transform heroLayer = mainScene?.battleRoot?.Find("hero_layer");
            if (heroLayer != null)
                LoadPreviewHeroAsync(openGeneration, positionIndex, heroMergeCfg.Model, heroLayer).Forget();
        }

        // 根据拖动结束坐标查找一个格子范围内最近的城墙站位
        private bool TryGetFormationSlot(float screenX, float screenY, out int positionIndex,
            out Transform heroLayer)
        {
            positionIndex = -1;
            if (!TryGetFormationLocalPoint(screenX, screenY, out heroLayer, out Vector3 localPoint))
                return false;
            float nearestDistance = FormationDropRadius * FormationDropRadius;
            for (int i = 0; i < BattleConst.AdventureFormationSlotCount; i++)
            {
                float deltaX = localPoint.x - BattleConst.ADVENTURE_HERO_POS_X[i].AsFloat();
                float deltaY = localPoint.y - BattleConst.ADVENTURE_HERO_POS_Y[i].AsFloat();
                float distance = deltaX * deltaX + deltaY * deltaY;
                if (distance > nearestDistance || (positionIndex >= 0 && distance >= nearestDistance))
                    continue;
                nearestDistance = distance;
                positionIndex = i;
            }

            return positionIndex >= 0;
        }

        // 将屏幕坐标转换到英雄层局部坐标
        private bool TryGetFormationLocalPoint(float screenX, float screenY, out Transform heroLayer,
            out Vector3 localPoint)
        {
            heroLayer = null;
            localPoint = Vector3.zero;
            MainScene mainScene = ManagerCenter.SceneMgr.CurrentScene as MainScene;
            if (mainScene == null || mainScene.mainCamera == null)
                return false;
            heroLayer = mainScene.heroLayer;
            Vector3 worldPoint = mainScene.mainCamera.ScreenToWorldPoint(new Vector3(screenX, screenY, 0f));
            worldPoint.z = heroLayer.position.z;
            localPoint = heroLayer.InverseTransformPoint(worldPoint);
            return true;
        }

        // 使用已缓存的英雄层转换拖动坐标
        private bool TryGetFormationLocalPoint(float screenX, float screenY, Transform heroLayer,
            out Vector3 localPoint)
        {
            localPoint = Vector3.zero;
            MainScene mainScene = ManagerCenter.SceneMgr.CurrentScene as MainScene;
            if (heroLayer == null || mainScene == null || mainScene.mainCamera == null)
                return false;

            Vector3 worldPoint = mainScene.mainCamera.ScreenToWorldPoint(new Vector3(screenX, screenY, 0f));
            worldPoint.z = heroLayer.position.z;
            localPoint = heroLayer.InverseTransformPoint(worldPoint);
            return true;
        }

        // 加载不依赖Simulation的预览城墙
        private async UniTask LoadPreviewWallAsync(int generation)
        {
            GameObject loadedObject = null;
            try
            {
                MainScene mainScene = ManagerCenter.SceneMgr.CurrentScene as MainScene;
                Transform heroLayer = mainScene != null ? mainScene.heroLayer : null;
                if (heroLayer == null)
                {
                    Debug.LogError("Match3预览城墙缺少MainScene hero_layer", this);
                    return;
                }

                loadedObject = await ManagerCenter.ResMgr.UniTaskInstantiateAsync(
                    PreviewWallPath,
                    heroLayer,
                    false);
                if (loadedObject == null)
                {
                    Debug.LogError($"Match3预览城墙加载失败 Path={PreviewWallPath}", this);
                    return;
                }
                if (this == null || generation != openGeneration || closed
                    || ManagerCenter.SceneMgr.CurrentScene != mainScene)
                    return;

                loadedObject.name = "match_preview_wall";
                loadedObject.transform.localPosition = new Vector3(
                    BattleConst.ADVENTURE_WALL_POS_X.AsFloat(),
                    BattleConst.ADVENTURE_WALL_POS_Y.AsFloat(),
                    0f);
                loadedObject.transform.localEulerAngles = Vector3.zero;
                loadedObject.transform.localScale = Vector3.one;
                previewWallObject = loadedObject;
                BindFormationSlots(loadedObject);
                loadedObject = null;
            }
            catch (Exception exception)
            {
                Debug.LogError($"Match3预览城墙加载异常 Path={PreviewWallPath}\n{exception}", this);
            }
            finally
            {
                if (loadedObject != null)
                    ManagerCenter.ResMgr.ReleaseInstance(loadedObject);
            }
        }

        // 绑定城墙预制体中的五个固定站位
        private void BindFormationSlots(GameObject wallObject)
        {
            for (int i = 0; i < previewFormationSlots.Length; i++)
                previewFormationSlots[i] = null;

            // 按当前通关进度重新判定五个站位的解锁状态
            FormationUtils.FillPositionUnlockStates(formationSlotUnlocked);

            AdventureFormationSlotView[] slotViews =
                wallObject.GetComponentsInChildren<AdventureFormationSlotView>(true);
            for (int i = 0; i < slotViews.Length; i++)
            {
                AdventureFormationSlotView slotView = slotViews[i];
                int positionIndex = slotView.PositionIndex;
                if (positionIndex < 0 || positionIndex >= previewFormationSlots.Length)
                {
                    Debug.LogError($"Match3城墙布阵站位下标非法 Position={positionIndex}", slotView);
                    continue;
                }
                if (previewFormationSlots[positionIndex] != null)
                {
                    Debug.LogError($"Match3城墙布阵站位重复 Position={positionIndex}", slotView);
                    continue;
                }

                previewFormationSlots[positionIndex] = slotView;
                slotView.SetEmpty();
            }

            for (int i = 0; i < previewFormationSlots.Length; i++)
            {
                if (previewFormationSlots[i] == null)
                {
                    Debug.LogError($"Match3城墙缺少布阵站位 Position={i}", wallObject);
                    continue;
                }

                RefreshFormationSlot(i);
            }

            // 城墙加载完成时同步当前拖动提示 避免异步加载期间漏掉显示
            SetFormationSlotTipsVisible(beginDrag && _pointerDragged);
            SyncFormationGuideAnchors();
        }

        // 获取指定城墙站位的上阵引导代理锚点
        private RectTransform GetFormationGuideAnchor(int positionIndex)
        {
            switch (positionIndex)
            {
                case 0: return e_formationGuide1Rtf;
                case 1: return e_formationGuide2Rtf;
                case 2: return e_formationGuide3Rtf;
                case 3: return e_formationGuide4Rtf;
                case 4: return e_formationGuide5Rtf;
                default: return null;
            }
        }

        // 缺少上阵引导锚点时提示一次 避免高频同步刷屏
        private void WarnMissingFormationGuideAnchor(int positionIndex)
        {
            if (formationGuideAnchorWarned)
                return;

            formationGuideAnchorWarned = true;
            Debug.LogError($"Match3界面缺少上阵引导锚点 Position={positionIndex}", this);
        }

        // 把城墙站位投影到界面坐标并同步引导代理锚点
        private void SyncFormationGuideAnchors()
        {
            MainScene mainScene = ManagerCenter.SceneMgr.CurrentScene as MainScene;
            Transform heroLayer = mainScene != null ? mainScene.heroLayer : null;
            RectTransform uiRoot = transform as RectTransform;
            if (mainScene == null || mainScene.mainCamera == null || heroLayer == null || uiRoot == null)
                return;

            formationGuideAnchorScreenSize = new Vector2(Screen.width, Screen.height);
            for (int i = 0; i < BattleConst.AdventureFormationSlotCount; i++)
            {
                RectTransform anchor = GetFormationGuideAnchor(i);
                if (anchor == null)
                {
                    WarnMissingFormationGuideAnchor(i);
                    continue;
                }

                // 先隐藏 投影有效时再显示 避免残留到上一帧的位置
                anchor.gameObject.SetActive(false);
                Vector3 worldPoint = heroLayer.TransformPoint(new Vector3(
                    BattleConst.ADVENTURE_HERO_POS_X[i].AsFloat(),
                    BattleConst.ADVENTURE_HERO_POS_Y[i].AsFloat(),
                    0f));
                Vector3 screenPoint = mainScene.mainCamera.WorldToScreenPoint(worldPoint);
                if (screenPoint.z <= 0f)
                    continue;
                if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                        uiRoot,
                        screenPoint,
                        ManagerCenter.UiMgr.uiCamera,
                        out Vector2 anchorPoint))
                    continue;

                anchor.anchoredPosition = anchorPoint;
                anchor.gameObject.SetActive(true);
            }
        }

        // 隐藏全部上阵引导代理锚点
        private void HideFormationGuideAnchors()
        {
            for (int i = 0; i < BattleConst.AdventureFormationSlotCount; i++)
            {
                RectTransform anchor = GetFormationGuideAnchor(i);
                if (anchor != null)
                    anchor.gameObject.SetActive(false);
            }
        }

        // 加载指定站位的英雄预览
        private async UniTask LoadPreviewHeroAsync(int generation, int positionIndex, string model,
            Transform heroLayer)
        {
            int heroGeneration = ++previewHeroGenerations[positionIndex];
            string path = $"prefabs/model/hero/{model}.prefab";
            GameObject loadedObject = null;
            try
            {
                loadedObject = await ManagerCenter.ResMgr.UniTaskInstantiateAsync(path, heroLayer, false);
                if (loadedObject == null)
                {
                    Debug.LogError($"Match3布阵英雄预览加载失败 Path={path}", this);
                    return;
                }
                MainScene mainScene = ManagerCenter.SceneMgr.CurrentScene as MainScene;
                if (this == null || generation != openGeneration || closed
                    || heroGeneration != previewHeroGenerations[positionIndex]
                    || !MatchController.Instance.HasAdventureFormationHero(positionIndex)
                    || mainScene == null
                    || mainScene.heroLayer != heroLayer)
                    return;

                loadedObject.name = $"match_preview_hero_{positionIndex}";
                loadedObject.transform.localPosition = new Vector3(
                    BattleConst.ADVENTURE_HERO_POS_X[positionIndex].AsFloat(),
                    BattleConst.ADVENTURE_HERO_POS_Y[positionIndex].AsFloat(),
                    -positionIndex * 0.01f);
                loadedObject.transform.localEulerAngles = Vector3.zero;
                loadedObject.transform.localScale = Vector3.one;
                PlayFormationPreviewIdle(loadedObject, positionIndex, model);
                previewHeroObjects[positionIndex] = loadedObject;
                loadedObject = null;
            }
            catch (Exception exception)
            {
                Debug.LogError($"Match3布阵英雄预览加载异常 Path={path}\n{exception}", this);
            }
            finally
            {
                if (loadedObject != null)
                    ManagerCenter.ResMgr.ReleaseInstance(loadedObject);
            }
        }

        // 播放布阵预览英雄的循环待机动画
        private void PlayFormationPreviewIdle(GameObject previewObject, int positionIndex, string model)
        {
            SkeletonAnimation skeletonAnimation = previewObject.GetComponentInChildren<SkeletonAnimation>(true);
            if (skeletonAnimation == null || skeletonAnimation.state == null)
            {
                Debug.LogError($"Match3布阵英雄预览缺少可用SkeletonAnimation Position={positionIndex} Model={model}", this);
                return;
            }

            if (skeletonAnimation.state.Data.SkeletonData.FindAnimation("idle") == null)
            {
                Debug.LogError($"Match3布阵英雄预览缺少idle动画 Position={positionIndex} Model={model}", this);
                return;
            }

            skeletonAnimation.state.SetAnimation(0, "idle", true);
            skeletonAnimation.state.TimeScale = 1f;
        }

        // 清理指定站位的数据和预览实例
        private void ClearFormationSlot(int positionIndex)
        {
            MatchController.Instance.ClearAdventureFormationHero(positionIndex);
            ClearFormationPreviewObject(positionIndex);
        }

        // 清理指定站位的英雄预览实例
        private void ClearFormationPreviewObject(int positionIndex)
        {
            previewHeroGenerations[positionIndex]++;
            GameObject previewObject = previewHeroObjects[positionIndex];
            previewHeroObjects[positionIndex] = null;
            if (previewObject != null)
                ManagerCenter.ResMgr.ReleaseInstance(previewObject);
        }

        // 清理当前打开代际持有的全部预览资源
        private void ClearFormationPreview()
        {
            GameObject wallObject = previewWallObject;
            previewWallObject = null;
            for (int i = 0; i < previewFormationSlots.Length; i++)
                previewFormationSlots[i] = null;
            if (wallObject != null)
                ManagerCenter.ResMgr.ReleaseInstance(wallObject);

            for (int i = 0; i < BattleConst.AdventureFormationSlotCount; i++)
                ClearFormationSlot(i);
            HideFormationGuideAnchors();
        }
    }
}

#endif  // [disabled]
