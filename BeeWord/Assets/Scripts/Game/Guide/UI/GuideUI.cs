#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using BGame.Battle;
using DG.Tweening;
#if BEEWORD_DH_ONLINE
using DH.Launch;
#endif
using Slot.Config;
using Slot.Game;
using SP.Base;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace SP.Framework
{
    public interface IGuideDragReceiver
    {
        bool TryBeginGuideDrag(Transform expectedSource, Vector2 pressPosition);
        void UpdateGuideDrag(Vector2 screenPosition);
        void EndGuideDrag(Transform expectedDestination, Vector2 screenPosition);
        void CancelGuideDrag();
        void SetGuideDestination(Transform expectedDestination);
        bool TryShowGuideSource(Transform expectedSource, RectTransform overlayRoot);
        void HideGuideSource();
    }

    public class GuideUI : MonoBehaviour
    {
        private enum GuideTxtAnchorType
        {
            StretchAll = 0,//全拉伸
            Center = 1,//居中
            BottomCenter = 2//底部居中
        }

        public GuideUI Instance { get; private set; }
        public GuideMask guideMask;
        public RectTransform GuideFingerRef;
        public GameObject GuideFingerClickGo;
        public RectTransform GuideFingerMoveGo;
        public RectTransform GuideDescRtf;
        public Canvas GuideCanves;
        public GameObject BigContentGo; // 大文本框节点
        public GameObject ContentGo; // 普通文本框节点
        public TextMeshProUGUI ContentTxt;
        public TextMeshProUGUI BigContentTxt;
        public TextMeshProUGUI GuiderNameTxt; // 小引导左侧引导员名称
        public TextMeshProUGUI BigGuiderNameTxt; // 大引导左侧引导员名称
        public Transform guideLeftRoot; // 小引导左侧Spine挂载节点
        public Transform guideRightRoot; // 小引导右侧Spine挂载节点
        public Transform guideBigLeftRoot; // 大引导左侧Spine挂载节点
        public Transform guideBigRightRoot; // 大引导右侧Spine挂载节点
        public RectTransform selectTempPoint; // 选中物体临时挂点

        [SerializeField] private RectTransform _contentBg; // 小引导内容背景
        [SerializeField] private RectTransform _bigContentBg; // 大引导内容背景
        [SerializeField] private TextMeshProUGUI _rightGuiderNameTxt; // 小引导右侧引导员名称
        [SerializeField] private TextMeshProUGUI _rightBigGuiderNameTxt; // 大引导右侧引导员名称

        [SerializeField] private RectTransform _clickFingerPoint; // circle1下的点击光圈锚点
        [SerializeField] private RectTransform _moveFingerPoint; // circle2下的移动光圈锚点
        [SerializeField] private RectTransform _moveFingerHand; // circle2下的手指图像

        private Animator moveFingerAnimator;
        private Vector2 _moveFingerHandInitialPosition; // 手指未播放Animator时的锚点位置
        private Vector3 _moveFingerHandInitialScale; // 手指未播放Animator时的缩放
        private Graphic _moveFingerHandGraphic; // 移动手指图像的透明度由DOTween演示独占
        private float _moveFingerHandInitialAlpha; // 移动手指图像的初始透明度

        private const int SuspendConfirmCount = 10;
        private const string GuiderSpinePrefabPath = "prefabs/ui/match/match_hero_spine.prefab"; // 引导员UI Spine模板地址
        private const float DotweenFingerMoveSpeed = 900f; // 每秒移动的父节点局部坐标距离
        private const float DotweenFingerMaxArcOffset = 20f; // 弧线中点偏移的局部坐标上限
        private UISpineRoleObject guiderSpineRoleObject; // 引导员Spine实例 左右换位时复用
        private int guiderSpineGeneration; // 实例化代际 用于丢弃过期回调
        private Sequence fingerSequence; // 类型999的手指滑动序列
        private RectTransform fingerStartTarget;
        private RectTransform fingerEndTarget;
        private Vector3 fingerStartCenter;
        private Vector3 fingerEndCenter;
        private GuideStepData guideStepData;
        private int guideDelayStartTimerId;
        private int compentTimeId;
        private int delayFinishTimeId;
        private int findBaseUITimeId;
        private bool battlePausedByGuide; // 当前暂停是否由引导申请 非引导申请的暂停不负责恢复

        private RectTransform targetRectTransform;
        private RectTransform _guideKuangTarget;
        private Transform targetTransform;
        private Transform drageTargetTransform;
        private Transform _guideDragDestination; // 本次拖拽的实际终点 不随双向动画和目标刷新改变

        private bool targetIsSceneObject;
        private bool guideInteractionReady;
        private IGuideDragReceiver activeGuideDragReceiver; // 当前由遮罩代理的业务拖拽接收器
        private UnityEngine.Object activeGuideDragReceiverOwner; // 接收器对应的Unity对象生命周期所有者
        private IGuideDragReceiver guideSourceReceiver; // 当前引导目标的表现所有者
        private UnityEngine.Object guideSourceReceiverOwner; // 表现所有者对应的Unity对象
        private Transform guideSourceTransform; // 当前被抬到引导层的业务目标

        private GuideFingerType CurrentFingerType => guideStepData?.Cfg == null ? GuideFingerType.None : (GuideFingerType)guideStepData.Cfg.GuideFinger;

        // 仅类型999由DOTween控制手指位移
        private bool UsesDotweenFinger => CurrentFingerType == GuideFingerType.DotweenSwipe;

        void Awake()
        {
            Instance = this;
            guideMask.ClickCall = OnGuideClick;
            guideMask.BeginDragCall = OnGuideBeginDrag;
            guideMask.DragCall = OnGuideDrag;
            guideMask.EndDragCall = OnGuideEndDrag;
            guideMask.CancelDragCall = CancelActiveGuideDrag;
            GuideController.Instance.SetGuideUI(this);
            moveFingerAnimator = GuideFingerMoveGo != null ? GuideFingerMoveGo.GetComponent<Animator>() : null;
            if (moveFingerAnimator == null)
                Debug.LogError("GuideUI缺少移动手指Animator组件", this);
            if (_clickFingerPoint == null || _moveFingerPoint == null)
                Debug.LogError("GuideUI缺少点击或移动手指光圈节点绑定", this);
            if (selectTempPoint == null)
                Debug.LogError("GuideUI缺少选中物体临时挂点selectTempPoint绑定", this);
            if (_moveFingerHand == null)
                Debug.LogError("GuideUI缺少移动手指图像节点绑定", this);
            else
            {
                _moveFingerHandInitialPosition = _moveFingerHand.anchoredPosition;
                _moveFingerHandInitialScale = _moveFingerHand.localScale;
                _moveFingerHandGraphic = _moveFingerHand.GetComponent<Graphic>();
                if (_moveFingerHandGraphic != null)
                    _moveFingerHandInitialAlpha = _moveFingerHandGraphic.color.a;
                else
                    Debug.LogError("GuideUI移动手指节点缺少Graphic组件 999演示无法淡入淡出", this);
            }
            if (_contentBg == null || _bigContentBg == null || GuiderNameTxt == null || BigGuiderNameTxt == null
                || _rightGuiderNameTxt == null || _rightBigGuiderNameTxt == null)
            {
                Debug.LogError("GuideUI缺少内容背景或引导员名称节点绑定", this);
            }
        }

        // 开始引导
        public void StartGuide(GuideStepData guideData, bool isWaitGuide, bool isFirstGuide)
        {
            CancelActiveGuideDrag();
            ClearGuideSource();
            // 连续遮罩步骤保留当前颜色 避免等待下一步展示和目标就绪时背景闪亮
            Color transitionMaskColor = GuideCanves != null && GuideCanves.enabled
                && guideMask != null && guideMask.isActiveAndEnabled
                && guideData?.Cfg != null && guideData.Cfg.GuideMask > 0
                ? guideMask.color : Color.clear;
            guideStepData = guideData;
            if (guideData.Cfg.GuideKuangType > 0)
            {
                var kuangParam = guideData.Cfg.GuideKuangParam;
                if (kuangParam == null || kuangParam.Count < 2 || kuangParam[0] <= 0 || kuangParam[1] <= 0)
                    Debug.LogError($"引导ID={guideData.Cfg.Id} GuideKuangParam需要两个正数宽高", this);
            }
            var maskParam = guideData.Cfg.GuideMaskParam;
            if (maskParam != null && maskParam.Count > 0
                && (maskParam.Count < 2 || maskParam[0] <= 0 || maskParam[1] <= 0))
                Debug.LogError($"引导ID={guideData.Cfg.Id} GuideMaskParam需要两个正数宽高", this);

            targetRectTransform = null;
            _guideKuangTarget = null;
            drageTargetTransform = null;
            targetTransform = null;
            frameNow = 0;
            guideInteractionReady = false;

            GuideFingerRef.SetActive(false);
            GuideDescRtf.SetActive(false);
            GuideCanves.enabled = true;
            // UIDelayTime只延迟引导内容展示，玩家操作需要从引导开始时立即拦截。
            guideMask.gameObject.SetActive(true);

            targetIsSceneObject = guideData.Cfg.CompentPath?.StartsWith("scene_root") ?? false;

            RemoveDelayStartTime();
            RemoveDelayFinishTime();
            RemoveFindBaseUITime();
            RemoveFindComponentTime();
            KillFingerSequence();

            guideMask.ClearMask();
            // 旧洞口与交互仍正常清理 过渡期间使用完整遮罩 新目标就绪后再开洞
            guideMask.color = transitionMaskColor;

            //EntityWorld world = BattleDataManager.Instance.GetWorld();
            //RELog.LogError($"开始引导  id = {guideData.Cfg.Id}    world.IsStart：{world?.IsStart}    guideData.UIDelayTime:{guideData.UIDelayTime}");

            // 引导延迟开始
            guideDelayStartTimerId = RETime.Instance.CreateSchedule(() =>
            {
                if (!ReferenceEquals(guideStepData, guideData))
                    return;
                StartBattlePauseCheck(guideData);
                SetData(guideData, isFirstGuide);
            }, guideData.UIDelayTime);

            // 引导自动完成计时
            float delayFinishTime = guideData.DelayFinishTime;
            if (delayFinishTime > 0 && !isWaitGuide)
            {
                delayFinishTimeId = RETime.Instance.CreateSchedule(() =>
                {
                    //RELog.LogError($"引导时间到了，进入下一步  id = {guideData.Cfg.Id}");
                    GuideController.Instance.CompleteStep();
                }, delayFinishTime);
            }
        }

        // 按引导配置刷新引导员Spine guider 0不显示 1小引导 2大引导 guiderLocation 0左 1右
        private void RefreshGuiderSpine(TutorialCfg cfg)
        {
            if (guideLeftRoot == null || guideRightRoot == null
                || guideBigLeftRoot == null || guideBigRightRoot == null)
            {
                Debug.LogError("GuideUI缺少引导员Spine节点绑定 guideLeftRoot/guideRightRoot/guideBigLeftRoot/guideBigRightRoot", this);
                return;
            }

            int generation = ++guiderSpineGeneration;
            string spineName = cfg.GuiderSpine ?? string.Empty;
            bool showSpine = !string.IsNullOrEmpty(spineName) && cfg.Guider > 0;
            bool showRight = cfg.GuiderLocation == 1;
            bool showBig = cfg.Guider == 2;
            // 四个节点每步都重置 防止上一步的引导员残留
            guideLeftRoot.gameObject.SetActive(showSpine && !showBig && !showRight);
            guideRightRoot.gameObject.SetActive(showSpine && !showBig && showRight);
            guideBigLeftRoot.gameObject.SetActive(showSpine && showBig && !showRight);
            guideBigRightRoot.gameObject.SetActive(showSpine && showBig && showRight);
            if (!showSpine)
                return;

            string skeletonPath = GetGuiderSpineDataPath(spineName);
            Transform targetRoot = showBig
                ? (showRight ? guideBigRightRoot : guideBigLeftRoot)
                : (showRight ? guideRightRoot : guideLeftRoot);
            if (guiderSpineRoleObject != null)
            {
                // 复用实例 只切换挂载节点
                guiderSpineRoleObject.transform.SetParent(targetRoot, false);
                guiderSpineRoleObject.transform.localPosition = Vector3.zero;
                guiderSpineRoleObject.transform.localScale = Vector3.one;
                guiderSpineRoleObject.SetSpine(skeletonPath, cfg.GuiderSkin);
                return;
            }

            LoadGuiderSpine(skeletonPath, cfg.GuiderSkin, targetRoot, generation);
        }

        private void LoadGuiderSpine(string skeletonPath, string skinName, Transform parent, int generation)
        {
            ManagerCenter.ResMgr.InstantiateAsync(GuiderSpinePrefabPath, parent, false, (spineObject) =>
            {
                if (spineObject == null)
                {
                    Debug.LogError($"引导员Spine模板加载失败 Path={GuiderSpinePrefabPath}", this);
                    return;
                }

                if (generation != guiderSpineGeneration)
                {
                    ManagerCenter.ResMgr.ReleaseInstance(spineObject);
                    return;
                }

                UISpineRoleObject roleObject = spineObject.GetComponent<UISpineRoleObject>();
                if (roleObject == null)
                {
                    ManagerCenter.ResMgr.ReleaseInstance(spineObject);
                    Debug.LogError($"引导员Spine模板缺少UISpineRoleObject Path={GuiderSpinePrefabPath}", this);
                    return;
                }

                guiderSpineRoleObject = roleObject;
                spineObject.transform.localPosition = Vector3.zero;
                spineObject.transform.localScale = Vector3.one;
                roleObject.SetSpine(skeletonPath, skinName);
            });
        }

        
        private static string GetGuiderSpineDataPath(string guiderSpine)
        {
            int separatorIndex = guiderSpine.LastIndexOf('/');
            string modelName = separatorIndex >= 0 ? guiderSpine.Substring(separatorIndex + 1) : guiderSpine;
            return $"Assets/GameRes/spines/{guiderSpine}/{modelName}_SkeletonData.asset";
        }

        // 实例销毁时组件会释放其Spine数据
        private void ClearGuiderSpine()
        {
            guiderSpineGeneration++;
            if (guiderSpineRoleObject == null)
                return;

            ManagerCenter.ResMgr.ReleaseInstance(guiderSpineRoleObject.gameObject);
            guiderSpineRoleObject = null;
        }

        private void HideGuiderSpine()
        {
            if (guideLeftRoot != null)
                guideLeftRoot.gameObject.SetActive(false);
            if (guideRightRoot != null)
                guideRightRoot.gameObject.SetActive(false);
            if (guideBigLeftRoot != null)
                guideBigLeftRoot.gameObject.SetActive(false);
            if (guideBigRightRoot != null)
                guideBigRightRoot.gameObject.SetActive(false);
        }

        private void SetData(GuideStepData guideData, bool isFirstGuide)
        {
            // 延迟展示只能刷新仍属于当前步骤的数据
            if (!ReferenceEquals(guideStepData, guideData))
                return;
            if (isFirstGuide)
            {
                //上报引导事件
#if BEEWORD_DH_ONLINE
                StartupEntry.Instance.SendGuideEvent(guideData.Cfg.Id, 1);
#endif
            }

            //设置遮罩
            int guideMaskType = guideData.Cfg.GuideMask;
            GetCompenRtf((Transform tran) =>
            {
                if (!ReferenceEquals(guideStepData, guideData))
                    return;
                OnFindComponent(tran);
                guideMask.gameObject.SetActive(guideMaskType >= 0);
                guideMask.color = guideMaskType > 0 ? new Color(0, 0, 0, 180.0f / 255.0f) : Color.clear;
                guideInteractionReady = true;

                // 手指和文本框显示放在查找组件之后，是为了防止没找到的时候导致手指和文本框位置没有重置

                //设置手指相关的
                if (GuideFingerRef == null)
                    return;
                GuideFingerType finger = (GuideFingerType)guideData.Cfg.GuideFinger;
                bool dotweenFinger = UsesDotweenFinger;
                GuideFingerRef.gameObject.SetActive((int)finger > (int)GuideFingerType.None);
                GuideFingerClickGo.SetActive(finger == GuideFingerType.Click);
                if (GuideFingerMoveGo != null)
                    GuideFingerMoveGo.SetActive((int)finger > (int)GuideFingerType.Click);
                if (_moveFingerPoint != null)
                    _moveFingerPoint.gameObject.SetActive(!dotweenFinger);
                // 类型999关掉clip内部位移 位置交给DOTween避免两套位移叠加
                if (moveFingerAnimator != null)
                    moveFingerAnimator.enabled = !dotweenFinger;
                if (dotweenFinger)
                {
                    PlayDotweenFinger();
                }
                else if ((int)finger > (int)GuideFingerType.Click && moveFingerAnimator != null)
                {
                    // 类型6复用类型3的动画 双向交互仍按类型6处理
                    GuideFingerType animationType = finger == GuideFingerType.VerticalSwipe
                        ? GuideFingerType.VerticalSwipeToFirstSlot : finger;
                    moveFingerAnimator.Play($"circle_{(int)animationType}");
                }

                //设置文本数据
                bool showGuider = guideData.Cfg.Guider > 0;
                bool showContentTxt = guideData.Cfg.GuideTxt > 0;
                bool showGuideDesc = showGuider || showContentTxt;
                GuideDescRtf.SetActive(showGuideDesc);
                ContentGo.SetActive(guideData.Cfg.GuideTxt == 1); // 显示小文本框
                BigContentGo.SetActive(guideData.Cfg.GuideTxt == 2); // 显示大文本框

                RefreshGuiderSpine(guideData.Cfg);
                RefreshGuideDescLocation(guideData.Cfg.GuiderLocation);
                RefreshGuideDescAnchor(guideData.Cfg);
                var cfgTxtPos = guideData.Cfg.GuideTxtPos.GetPosition();
                GuideDescRtf.anchoredPosition = cfgTxtPos;

                if (showContentTxt)
                {
                    var languageCfg = ConfigCenter.TutorialLanguageCfgColl.GetDataById(guideData.Cfg.Id);
                    string content = languageCfg?.Name ?? string.Empty;
                    string guiderName = languageCfg?.GuideName ?? string.Empty;
                    ContentTxt.text = content;
                    BigContentTxt.text = content;
                    GuiderNameTxt.text = guiderName;
                    BigGuiderNameTxt.text = guiderName;
                    if (_rightGuiderNameTxt != null)
                        _rightGuiderNameTxt.text = guiderName;
                    if (_rightBigGuiderNameTxt != null)
                        _rightBigGuiderNameTxt.text = guiderName;
                }
            });
        }

        // guideTxtAnchor 0全拉伸 1居中 2底部居中
        private void RefreshGuideDescAnchor(TutorialCfg cfg)
        {
            if (GuideDescRtf == null)
            {
                Debug.LogError("GuideUI缺少GuideDescRtf绑定", this);
                return;
            }

            GuideTxtAnchorType anchorType = (GuideTxtAnchorType)cfg.GuideTxtAnchor;
            switch (anchorType)
            {
                case GuideTxtAnchorType.StretchAll:
                    GuideDescRtf.anchorMin = Vector2.zero;
                    GuideDescRtf.anchorMax = Vector2.one;
                    break;
                case GuideTxtAnchorType.Center:
                    GuideDescRtf.anchorMin = new Vector2(0.5f, 0.5f);
                    GuideDescRtf.anchorMax = new Vector2(0.5f, 0.5f);
                    break;
                case GuideTxtAnchorType.BottomCenter:
                    GuideDescRtf.anchorMin = new Vector2(0.5f, 0f);
                    GuideDescRtf.anchorMax = new Vector2(0.5f, 0f);
                    break;
                default:
                    GuideDescRtf.anchorMin = Vector2.zero;
                    GuideDescRtf.anchorMax = Vector2.one;
                    RELog.LogWarning($"GuideTxtAnchor配置无效 GuideId={cfg.Id} AnchorType={cfg.GuideTxtAnchor} 已回退为全拉伸");
                    break;
            }
        }

        // guiderLocation 0左 1右
        private void RefreshGuideDescLocation(int guiderLocation)
        {
            bool showRight = guiderLocation == 1;
            SetBackgroundDirection(_contentBg, showRight);
            SetBackgroundDirection(_bigContentBg, showRight);
            GuiderNameTxt.gameObject.SetActive(!showRight);
            _rightGuiderNameTxt.gameObject.SetActive(showRight);
            BigGuiderNameTxt.gameObject.SetActive(!showRight);
            _rightBigGuiderNameTxt.gameObject.SetActive(showRight);
        }

        private static void SetBackgroundDirection(RectTransform background, bool showRight)
        {
            if (background == null)
                return;

            Vector3 localScale = background.localScale;
            localScale.x = showRight ? -Mathf.Abs(localScale.x) : Mathf.Abs(localScale.x);
            background.localScale = localScale;
        }

        // 按配置申请战斗暂停 暂停在步骤终态释放 完成时下发的业务动作由随后的恢复帧执行
        private void StartBattlePauseCheck(GuideStepData guideData)
        {
            if (guideData.Cfg.PauseBattle <= 0)
                return;

            ApplyBattlePauseState(true);
        }

        // 引导只负责自己申请的暂停 进入时已被其他界面暂停则不接管 也不在退出时误恢复
        private bool ApplyBattlePauseState(bool battlePause)
        {
            EntityWorld world = BattleDataManager.Instance.GetWorld();
            if (world == null)
            {
                return false;
            }

            if (battlePause)
            {
                if (!world.IsStart)
                    return false;

                battlePausedByGuide = true;
                // 走战斗暂停事件 逻辑帧与战斗表现一起冻结 只改IsStart会留下动画继续播放
                GameEvent.BattleContainer.TriggerEvent(BattleEventType.StopGame);
                return true;
            }

            if (!battlePausedByGuide)
                return false;

            battlePausedByGuide = false;
            GameEvent.BattleContainer.TriggerEvent(BattleEventType.PlayGame);
            return true;
        }

        private void OnFindComponent(Transform tran)
        {
            GuideFingerRef.position = Vector3.zero;
            GuideFingerRef.localPosition = Vector3.zero;
            targetTransform = tran;
            if (targetIsSceneObject)
            {
                //场景中的物体，默认使用固定的ui节点
                BaseUI baseUI = ManagerCenter.UiMgr.GetUI(guideStepData.Cfg.UiPath);
                var guideTr = baseUI?.transform.Find("content/home_building_obj/content/e_building_guide_rtf");
                targetRectTransform = guideTr?.GetComponent<RectTransform>();
            }
            else
            {
                targetRectTransform = tran?.GetComponent<RectTransform>();
            }
            UpdateMaskAndFingerPosition();
        }

        private void UpdateMaskAndFingerPosition()
        {
            // DOTween手指由序列驱动 这里只更新遮罩
            if (targetRectTransform != null && !UsesDotweenFinger)
            {
                AlignFingerTo(targetRectTransform);
                /* UIClickEvent uIClick = targetRectTransform.GetComponent<UIClickEvent>(); // 如果后续需要对目标按钮增加引导点击事件，再启用
                 if (uIClick != null)
                 {
                     if (guideData.Cfg.GuideMaskShield == 1)
                     {
                         uIClick.AddGuideClickListener(OnGuideClick);
                     }
                 }*/
            }

            //设置点击范围  targetRectTransform可能为空
            GuideMaskShape maskShape = guideStepData.Cfg.GuideMask == 2
                ? GuideMaskShape.Circle : GuideMaskShape.Rectangle;
            guideMask.SetTarget(targetRectTransform, drageTargetTransform as RectTransform,
                guideStepData.Cfg.GuideMaskParam, guideStepData.Cfg.GuideClickAll == 1, maskShape,
                CurrentFingerType == GuideFingerType.VerticalSwipe);
            if (!ReferenceEquals(_guideKuangTarget, targetRectTransform))
            {
                // 同一步仅在目标实例变化时更新边框位置和配置尺寸
                _guideKuangTarget = targetRectTransform;
                guideMask.SetGuideKuang(targetRectTransform, guideStepData.Cfg.GuideKuangType,
                    guideStepData.Cfg.GuideKuangParam);
            }
            RefreshGuideSource();
        }

        // 引导提供选中物体临时挂点 目标界面负责英雄表现
        private void RefreshGuideSource()
        {
            TutorialCfg cfg = guideStepData?.Cfg;
            RectTransform overlayRoot = selectTempPoint;
            if (cfg == null || (CurrentFingerType != GuideFingerType.DotweenSwipe
                                && CurrentFingerType != GuideFingerType.VerticalSwipe)
                || targetTransform == null || drageTargetTransform == null
                || string.IsNullOrEmpty(cfg.DragTargetCompentPath))
            {
                // 松手后的终点快照留到业务结算结束 目标暂时缺失只取消仍在进行的拖拽
                if ((targetTransform == null || drageTargetTransform == null) && activeGuideDragReceiver != null)
                    CancelActiveGuideDrag();
                ClearGuideSource();
                return;
            }

            BaseUI targetUI = ManagerCenter.UiMgr.GetUI(cfg.UiPath);
            if (!(targetUI is IGuideDragReceiver receiver)
                || ManagerCenter.UiMgr.GetTopUI() != targetUI)
            {
                if (activeGuideDragReceiver != null)
                    CancelActiveGuideDrag();
                ClearGuideSource();
                return;
            }

            if (activeGuideDragReceiverOwner != null
                && !ReferenceEquals(guideSourceTransform, targetTransform))
                CancelActiveGuideDrag();
            if (guideSourceReceiverOwner != targetUI)
                ClearGuideSource();
            guideSourceReceiver = receiver;
            guideSourceReceiverOwner = targetUI;
            guideSourceTransform = targetTransform;
            // 终点提示独立于源英雄覆盖表现 避免源对象不支持覆盖时丢失占位提示
            receiver.SetGuideDestination(drageTargetTransform);
            if (CurrentFingerType != GuideFingerType.DotweenSwipe || overlayRoot == null
                || !receiver.TryShowGuideSource(targetTransform, overlayRoot))
                receiver.HideGuideSource();
        }

        private void ClearGuideSource()
        {
            IGuideDragReceiver receiver = guideSourceReceiver;
            UnityEngine.Object receiverOwner = guideSourceReceiverOwner;
            guideSourceReceiver = null;
            guideSourceReceiverOwner = null;
            guideSourceTransform = null;
            if (receiverOwner != null && receiver != null)
            {
                receiver.SetGuideDestination(null);
                receiver.HideGuideSource();
            }
        }

        // 手指光圈中心对齐目标中心 并叠加配置偏移
        private void AlignFingerTo(RectTransform target)
        {
            RectTransform fingerPoint = CurrentFingerType == GuideFingerType.Click ? _clickFingerPoint : _moveFingerPoint;
            if (fingerPoint == null)
            {
                Debug.LogError($"引导ID={guideStepData.Cfg.Id} 缺少手指光圈节点绑定", this);
                return;
            }
            GuideFingerRef.position += target.TransformPoint(target.rect.center) - fingerPoint.position;
            Vector3 fingerPos = GuideFingerRef.localPosition;
            fingerPos.z = 0;
            GuideFingerRef.localPosition = fingerPos;
            GuideFingerRef.anchoredPosition += guideStepData.Cfg.GuideFingerPos.GetPosition();
        }

        // 类型999滑到终点淡出后隐藏回位
        private void PlayDotweenFinger()
        {
            KillFingerSequence();
            if (GuideFingerRef == null)
                return;
            GuideFingerRef.gameObject.SetActive(false);

            TutorialCfg cfg = guideStepData?.Cfg;
            if (cfg == null || _moveFingerPoint == null || _moveFingerHand == null || _moveFingerHandGraphic == null)
                return;

            RectTransform endRect = drageTargetTransform as RectTransform;
            if (targetRectTransform == null || endRect == null)
            {
                Debug.LogError($"引导ID={cfg.Id} guideFinger={cfg.GuideFinger}缺少拖拽起点或终点", this);
                return;
            }

            try
            {
                fingerStartTarget = targetRectTransform;
                fingerEndTarget = endRect;
                // Animator停用后保留上一帧姿态 必须恢复后再计算指尖对应的根节点坐标
                ResetDotweenFingerHand(0f);
                fingerStartCenter = targetRectTransform.TransformPoint(targetRectTransform.rect.center);
                fingerEndCenter = endRect.TransformPoint(endRect.rect.center);
                AlignFingerTo(targetRectTransform);
                Vector3 startLocal = GuideFingerRef.localPosition;
                AlignFingerTo(endRect);
                Vector3 endLocal = GuideFingerRef.localPosition;
                Vector3 direction = endLocal - startLocal;
                float distance = direction.magnitude;
                // Sequence中的Tween不能用SetSpeedBased 按两端距离显式计算时长
                float moveDuration = Mathf.Clamp(distance / DotweenFingerMoveSpeed, 0.4f, 1f);

                GuideFingerRef.localPosition = startLocal;
                fingerSequence = DOTween.Sequence();
                Tween moveTween;
                if (distance > 250f)
                {
                    Vector3 perpendicular = new Vector3(-direction.y, direction.x, 0f) / distance;
                    float arcOffset = Mathf.Min(distance * 0.03f, DotweenFingerMaxArcOffset);
                    Vector3 middleLocal = (startLocal + endLocal) * 0.5f + perpendicular * arcOffset;
                    // 路径只在构建序列时创建 浅弧线使用低分辨率避免每轮演示分配
                    moveTween = GuideFingerRef.DOLocalPath(new[] { middleLocal, endLocal }, moveDuration, PathType.CatmullRom, PathMode.Full3D, 5);
                }
                else
                {
                    moveTween = GuideFingerRef.DOLocalMove(endLocal, moveDuration);
                }
                // 固定演示节奏集中在时间线中 便于直接查看各阶段的先后和时长
                fingerSequence.Append(_moveFingerHandGraphic.DOFade(_moveFingerHandInitialAlpha, 0.1f).SetEase(Ease.OutSine)) // 淡入
                    .AppendInterval(0.15f) // 起点停顿
                    .Append(moveTween.SetEase(Ease.InOutSine))
                    .AppendInterval(0.18f) // 终点停顿
                    .Append(_moveFingerHandGraphic.DOFade(0f, 0.12f).SetEase(Ease.InSine)) // 淡出
                    .AppendCallback(() =>
                    {
                        // 淡出完成后才回到起点 避免循环重启时出现可见跳跃
                        if (GuideFingerRef != null)
                            GuideFingerRef.localPosition = startLocal;
                    })
                    .AppendInterval(0.3f) // 隐藏等待下一轮
                    .SetLoops(-1, LoopType.Restart)
                    .SetUpdate(true)
                    .SetLink(GuideFingerRef.gameObject, LinkBehaviour.KillOnDestroy);
                GuideFingerRef.gameObject.SetActive(true);
            }
            catch (Exception exception)
            {
                KillFingerSequence();
                Debug.LogException(exception, this);
            }
        }

        private void KillFingerSequence()
        {
            bool hadDotweenFinger = fingerSequence != null || fingerStartTarget != null || fingerEndTarget != null;
            fingerSequence?.Kill(false);
            fingerSequence = null;
            // Kill不会恢复透明度和姿态 只恢复DOTween演示持有的表现避免污染普通Animator
            if (hadDotweenFinger)
            {
                if (GuideFingerRef != null)
                    GuideFingerRef.gameObject.SetActive(false);
                ResetDotweenFingerHand(_moveFingerHandInitialAlpha);
            }
            fingerStartTarget = null;
            fingerEndTarget = null;
            fingerStartCenter = Vector3.zero;
            fingerEndCenter = Vector3.zero;
        }

        private void ResetDotweenFingerHand(float alpha)
        {
            if (_moveFingerHand != null)
            {
                _moveFingerHand.anchoredPosition = _moveFingerHandInitialPosition;
                _moveFingerHand.localScale = _moveFingerHandInitialScale;
            }
            if (_moveFingerHandGraphic != null)
            {
                Color handColor = _moveFingerHandGraphic.color;
                handColor.a = alpha;
                _moveFingerHandGraphic.color = handColor;
            }
        }

        // 类型6和999共用动态格子解析 动画分别由Animator和DOTween驱动
        private void RefreshSwipeFingerTargets()
        {
            if (GuideFingerRef == null || guideMask == null || guideStepData == null)
                return;
            if (UsesDotweenFinger && (_moveFingerPoint == null || _moveFingerHand == null || _moveFingerHandGraphic == null))
            {
                KillFingerSequence();
                GuideFingerRef.gameObject.SetActive(false);
                return;
            }

            TutorialCfg cfg = guideStepData.Cfg;
            if (cfg == null)
                return;
            BaseUI targetUI = string.IsNullOrEmpty(cfg.UiPath) || string.IsNullOrEmpty(cfg.CompentPath) || string.IsNullOrEmpty(cfg.DragTargetCompentPath)
                ? null
                : ManagerCenter.UiMgr.GetUI(cfg.UiPath);
            RectTransform currentStart = targetUI != null
                ? targetUI.transform.Find(cfg.CompentPath) as RectTransform
                : null;
            RectTransform currentEnd = targetUI != null
                ? targetUI.transform.Find(cfg.DragTargetCompentPath) as RectTransform
                : null;

            if (currentStart == null || currentEnd == null)
            {
                targetTransform = null;
                targetRectTransform = null;
                drageTargetTransform = null;
                KillFingerSequence();
                GuideFingerRef.gameObject.SetActive(false);
                UpdateMaskAndFingerPosition();
                return;
            }

            targetTransform = currentStart;
            targetRectTransform = currentStart;
            drageTargetTransform = currentEnd;
            UpdateMaskAndFingerPosition();

            if (!UsesDotweenFinger)
            {
                GuideFingerRef.gameObject.SetActive(true);
                return;
            }

            Vector3 startCenter = currentStart.TransformPoint(currentStart.rect.center);
            Vector3 endCenter = currentEnd.TransformPoint(currentEnd.rect.center);
            if (fingerSequence != null
                && fingerStartTarget == currentStart
                && fingerEndTarget == currentEnd
                && (fingerStartCenter - startCenter).sqrMagnitude <= 0.25f
                && (fingerEndCenter - endCenter).sqrMagnitude <= 0.25f)
                return;

            PlayDotweenFinger();
        }


        public void CompleteGuide()
        {
            guideInteractionReady = false;
            CancelActiveGuideDrag();
            ClearGuideSource();
            if (guideStepData == null || guideStepData.Cfg.GuideMaskShield == 0) // 引导结束是否隐藏Guide Canvas, 防止下一步引导开始前存在玩家误点到正常界面按钮
            {
                GuideCanves.enabled = false;
            }

            targetTransform = null;
            targetRectTransform = null;
            drageTargetTransform = null;

            RemoveDelayStartTime();
            RemoveDelayFinishTime();
            RemoveFindBaseUITime();
            RemoveFindComponentTime();
            KillFingerSequence();

            // 终态兜底释放暂停租约 业务动作已释放过时这里是空操作
            ApplyBattlePauseState(false);
            guideMask.ClearMask();

            //引导组结束 释放引导员Spine实例与数据
            HideGuiderSpine();
            ClearGuiderSpine();
        }

        public void SuspendGuide()
        {
            guideInteractionReady = false;
            CancelActiveGuideDrag();
            ClearGuideSource();
            RemoveDelayStartTime();
            RemoveDelayFinishTime();
            RemoveFindBaseUITime();
            RemoveFindComponentTime();
            KillFingerSequence();

            targetTransform = null;
            targetRectTransform = null;
            drageTargetTransform = null;

            GuideFingerRef.SetActive(false);
            GuideDescRtf.SetActive(false);
            GuideCanves.enabled = false;
            guideMask.ClearMask();

            //软挂起会重新执行当前步骤 只隐藏引导员节点保留实例供恢复时复用
            HideGuiderSpine();

            // 软挂起时释放引导的暂停租约 恢复展示时由StartGuide重新申请
            ApplyBattlePauseState(false);
        }

        // 强制完成引导，只有在一直找不到组件的时候才会进行这一步
        private void ForceComplete()
        {
            guideInteractionReady = false;
            CancelActiveGuideDrag();
            ClearGuideSource();
            RemoveDelayStartTime();
            RemoveDelayFinishTime();
            RemoveFindBaseUITime();
            RemoveFindComponentTime();
            KillFingerSequence();

            targetTransform = null;
            targetRectTransform = null;
            drageTargetTransform = null;

            guideMask.ClearMask();
            GuideController.Instance.ForceComplete(guideStepData);
            GuideCanves.enabled = false;
            // 恢复战斗
            ApplyBattlePauseState(false);
        
            HideGuiderSpine();
            ClearGuiderSpine();
        }

        private void RemoveDelayFinishTime()
        {
            if (delayFinishTimeId > 0)
            {
                RETime.Instance.UnSchedule(delayFinishTimeId);
                delayFinishTimeId = 0;
            }
        }

        private void RemoveDelayStartTime()
        {
            if (guideDelayStartTimerId > 0)
            {
                RETime.Instance.UnSchedule(guideDelayStartTimerId);
                guideDelayStartTimerId = 0;
            }
        }

        private void RemoveFindBaseUITime()
        {
            if (findBaseUITimeId > 0)
            {
                RETime.Instance.UnSchedule(findBaseUITimeId);
                findBaseUITimeId = 0;
            }
        }

        private void RemoveFindComponentTime()
        {
            if (compentTimeId > 0)
            {
                RETime.Instance.UnSchedule(compentTimeId);
                compentTimeId = 0;
            }
        }

        private void OnDestroy()
        {
            CancelActiveGuideDrag();
            ClearGuideSource();
            RemoveDelayStartTime();
            RemoveDelayFinishTime();
            RemoveFindBaseUITime();
            RemoveFindComponentTime();
            // 界面销毁时必须释放暂停租约 否则战斗会永久停在被销毁的引导上
            ApplyBattlePauseState(false);
            KillFingerSequence();
            ClearGuiderSpine();
        }

        private void GetCompenRtf(Action<Transform> call)
        {
            FindBaseUI((ui) =>
            {
                drageTargetTransform = null;
                var dragTargetPath = guideStepData.Cfg.DragTargetCompentPath;
                if (ui != null && !string.IsNullOrEmpty(dragTargetPath))
                {
                    drageTargetTransform = ui.transform.Find(dragTargetPath);
                }
                FindComponent(ui, call);
            });
        }

        private void FindBaseUI(Action<BaseUI> callback)
        {
            string uiPath = guideStepData.Cfg.UiPath;
            if (string.IsNullOrEmpty(uiPath))
            {
                callback.Invoke(null);
                return;
            }

            var topUI = ManagerCenter.UiMgr.GetTopUI();
            string topUiPath = topUI?.UiPath ?? string.Empty;
            var targetUI = ManagerCenter.UiMgr.GetUI(uiPath);
            if (topUiPath == uiPath || (targetUI != null && topUI == targetUI))
            {
                callback?.Invoke(targetUI ?? topUI);
                return;
            }

            RELog.LogWarning($" ---引导 ID  = {guideStepData.Cfg.Id}, 目标界面尚未位于顶层，准备继续等待查询  cfgUIPath = {uiPath}   curTopUIPath= {topUiPath}");
            int findIndex = 0;
            int targetNotTopCount = 0;
            findBaseUITimeId = RETime.Instance.CreateSchedule(() =>
            {
                RELog.LogWarning("---引导 ID:" + guideStepData.Cfg.Id + $" 等待焦点界面{uiPath}进入顶层 第:{findIndex}次");
                var ui = ManagerCenter.UiMgr.GetTopUI();
                targetUI = ManagerCenter.UiMgr.GetUI(uiPath);
                if (ui?.UiPath == uiPath || (targetUI != null && ui == targetUI))
                {
                    RemoveFindBaseUITime();
                    callback?.Invoke(targetUI ?? ui);
                    return;
                }

                if (targetUI != null)
                {
                    targetNotTopCount++;
                    if (targetNotTopCount >= SuspendConfirmCount)
                    {
                        GuideController.Instance.SuspendCurrentGuide(guideStepData);
                        SuspendGuide();
                        return;
                    }
                }
                else
                {
                    targetNotTopCount = 0;
                }

                if (findIndex > 50)
                {
                    ForceComplete();
                    return;
                }

                findIndex++;
            }, 0.1f, true);
        }

        private void FindComponent(BaseUI baseUI, Action<Transform> call)
        {
            if (baseUI == null)
            {
                call.Invoke(null);
                return;
            }

            string componentPath = guideStepData.Cfg.CompentPath;
            if (string.IsNullOrEmpty(componentPath))
            {
                RELog.LogWarning("=== guide not find Component. id = " + guideStepData.Cfg.Id + " path = " + componentPath);
                call.Invoke(null);
                return;
            }

            Transform tr = null;
            if (targetIsSceneObject)
            {
                var obj = GameObject.Find(componentPath);
                tr = obj?.transform;
            }
            else
            {
                tr = baseUI.transform.Find(componentPath);
            }

            if (tr != null)
            {
                call.Invoke(tr);
                return;
            }

            RELog.LogWarning("---引导:获取路径失败:" + guideStepData.Cfg.Id);
            int findIndex = 0;
            compentTimeId = RETime.Instance.CreateSchedule(() =>
            {
                RELog.LogWarning("---引导 ID:" + guideStepData.Cfg.Id + $" 找不到路径组件{componentPath} 第:{findIndex}次");

                if (targetIsSceneObject)
                {
                    var obj = GameObject.Find(componentPath);
                    tr = obj?.transform;
                }
                else
                {
                    tr = baseUI.transform.Find(componentPath);
                }

                if (tr != null)
                {
                    RemoveFindComponentTime();
                    call.Invoke(tr);
                    return;
                }

                if (findIndex > 50)
                {
                    ForceComplete();
                    return;
                }

                findIndex++;
            }, 0.05f, true);
        }

        private void OnGuideClick()
        {
            if (!guideInteractionReady) return;
            if (guideStepData.Cfg.GuideMaskShield > 0) return; // GuideMaskShield：字段含义 1：可以点击任意区域   0：不可以点击任何区域
            if (guideStepData.Cfg.GuideClickAll == 1)
            {
                GuideController.Instance.CompleteStep();
                return;
            }

            bool canClickComplete = string.IsNullOrEmpty(guideStepData.Cfg.UiPath) || string.IsNullOrEmpty(guideStepData.Cfg.CompentPath);
            if (canClickComplete)
            {
                GuideController.Instance.CompleteStep();
                return;
            }

            bool isDragGuide = !string.IsNullOrEmpty(guideStepData.Cfg.DragTargetCompentPath);
            if (isDragGuide) return;

            if (targetIsSceneObject)
            {
                if (!targetTransform) return; // 配置了场景路径，但是没有找到场景目标，则不允许走到下一步

                //HomeBuildingItem uIClick = targetTransform.GetComponent<HomeBuildingItem>();
                //uIClick?.OnGuideClickBuild();
            }
            else
            {
                if (!targetRectTransform) return;

                UIClickEvent uIClick = targetRectTransform.GetComponent<UIClickEvent>();
                uIClick?.Click();
            }

            GuideController.Instance.CompleteStep();
        }

        private bool OnGuideBeginDrag(PointerEventData eventData)
        {
            int guideId = guideStepData?.CfgId ?? 0;
            if (eventData == null)
            {
                RELog.LogWarning($"[引导拖拽] 拒绝开始 引导ID={guideId} 原因=事件数据为空");
                return false;
            }

            RELog.Log($"[引导拖拽] 请求开始 引导ID={guideId} 交互就绪={guideInteractionReady} 按下坐标={eventData.pressPosition} 当前坐标={eventData.position}");
            if (!guideInteractionReady)
            {
                RELog.LogWarning($"[引导拖拽] 拒绝开始 引导ID={guideId} 原因=引导交互未就绪");
                return false;
            }
            if (guideStepData?.Cfg == null)
            {
                RELog.LogWarning($"[引导拖拽] 拒绝开始 引导ID={guideId} 原因=引导步骤数据为空");
                return false;
            }
            if (guideStepData.Cfg.GuideMaskShield > 0)
            {
                RELog.LogWarning($"[引导拖拽] 拒绝开始 引导ID={guideId} 原因=遮罩配置禁止拖拽 遮罩值={guideStepData.Cfg.GuideMaskShield}");
                return false;
            } // GuideMaskShield：字段含义 1：可以点击任意区域   0：不可以点击任何区域

            bool canClickComplete = string.IsNullOrEmpty(guideStepData.Cfg.UiPath) || string.IsNullOrEmpty(guideStepData.Cfg.CompentPath);
            if (canClickComplete)
            {
                RELog.LogWarning($"[引导拖拽] 转为点击完成 引导ID={guideId} 界面路径={guideStepData.Cfg.UiPath} 起点路径={guideStepData.Cfg.CompentPath}");
                GuideController.Instance.CompleteStep();
                return false;
            }

            if (string.IsNullOrEmpty(guideStepData.Cfg.DragTargetCompentPath))
            {
                RELog.LogWarning($"[引导拖拽] 拒绝开始 引导ID={guideId} 原因=拖拽终点路径为空");
                return false;
            }

            if (targetIsSceneObject)
            {
                RELog.LogWarning($"[引导拖拽] 拒绝开始 引导ID={guideId} 原因=暂不支持场景对象拖拽");
                return false;
            }

            BaseUI targetUI = ManagerCenter.UiMgr.GetUI(guideStepData.Cfg.UiPath);
            if (!TryRefreshGuideDragTargets(targetUI))
            {
                RELog.LogWarning($"[引导拖拽] 拒绝开始 引导ID={guideId} 原因=刷新拖拽目标失败 界面路径={guideStepData.Cfg.UiPath}");
                return false;
            }

            if (!TryResolveGuideDragDirection(eventData, out Transform dragSource, out Transform dragDestination))
            {
                RELog.LogWarning($"[引导拖拽] 拒绝开始 引导ID={guideId} 原因=按下位置不在双向引导的两个目标格内");
                return false;
            }

            UITouchEvent touchEvent = dragSource.GetComponentInChildren<UITouchEvent>();
            if (touchEvent == null) touchEvent = dragSource.GetComponent<UITouchEvent>();
            if (touchEvent != null && touchEvent.TryInvokeDrag(eventData.pressPosition, eventData.position))
            {
                RELog.Log($"[引导拖拽] 由触摸事件直接处理 引导ID={guideId} 起点={dragSource.name} 起点实例ID={dragSource.GetInstanceID()} 终点={dragDestination.name} 终点实例ID={dragDestination.GetInstanceID()}");
                _guideDragDestination = CurrentFingerType == GuideFingerType.VerticalSwipe ? dragDestination : null;
                GuideController.Instance.RecordWaitServerGuideId(guideStepData.Cfg.Id);
                return false;
            }

            if (!(targetUI is IGuideDragReceiver receiver))
            {
                RELog.LogWarning($"[引导拖拽] 拒绝开始 引导ID={guideId} 原因=目标界面未实现拖拽接收器 界面={targetUI.name}");
                return false;
            }
            if (!receiver.TryBeginGuideDrag(dragSource, eventData.pressPosition))
            {
                RELog.LogWarning($"[引导拖拽] 拒绝开始 引导ID={guideId} 原因=业务接收器拒绝 起点={dragSource.name} 起点实例ID={dragSource.GetInstanceID()} 按下坐标={eventData.pressPosition}");
                return false;
            }

            _guideDragDestination = CurrentFingerType == GuideFingerType.VerticalSwipe ? dragDestination : null;
            activeGuideDragReceiver = receiver;
            activeGuideDragReceiverOwner = targetUI;
            GuideController.Instance.RecordWaitServerGuideId(guideStepData.Cfg.Id);
            RELog.Log($"[引导拖拽] 开始成功 引导ID={guideId} 起点={dragSource.name} 起点实例ID={dragSource.GetInstanceID()} 终点={dragDestination.name} 终点实例ID={dragDestination.GetInstanceID()}");
            return true;
        }

        // 类型6按实际按下的格子决定方向 配置目标仍用于动画和遮罩刷新
        private bool TryResolveGuideDragDirection(PointerEventData eventData, out Transform source, out Transform destination)
        {
            source = targetTransform;
            destination = drageTargetTransform;
            if (eventData == null || source == null || destination == null)
                return false;
            if (CurrentFingerType != GuideFingerType.VerticalSwipe)
                return true;

            if (RectTransformUtility.RectangleContainsScreenPoint(targetRectTransform,
                    eventData.pressPosition, eventData.pressEventCamera))
                return true;
            RectTransform destinationRect = destination as RectTransform;
            if (destinationRect == null || !RectTransformUtility.RectangleContainsScreenPoint(destinationRect,
                    eventData.pressPosition, eventData.pressEventCamera))
                return false;

            source = drageTargetTransform;
            destination = targetTransform;
            return true;
        }

        // 拖拽开始前重新解析当前UI中的源目标 避免界面刷新后继续使用旧实例
        private bool TryRefreshGuideDragTargets(BaseUI targetUI)
        {
            if (targetUI == null || guideStepData == null)
                return false;

            string sourcePath = guideStepData.Cfg.CompentPath;
            string destinationPath = guideStepData.Cfg.DragTargetCompentPath;
            if (string.IsNullOrEmpty(sourcePath) || string.IsNullOrEmpty(destinationPath))
                return false;

            Transform currentSource = targetUI.transform.Find(sourcePath);
            Transform currentDestination = targetUI.transform.Find(destinationPath);
            RectTransform currentSourceRect = currentSource as RectTransform;
            if (currentSourceRect == null || currentDestination == null)
            {
                RELog.LogWarning($"[引导拖拽] 目标刷新失败 引导ID={guideStepData.Cfg.Id} 起点路径={sourcePath} 终点路径={destinationPath}");
                return false;
            }

            bool targetChanged = targetTransform != currentSource
                                 || targetRectTransform != currentSourceRect
                                 || drageTargetTransform != currentDestination;
            targetTransform = currentSource;
            targetRectTransform = currentSourceRect;
            drageTargetTransform = currentDestination;
            if (targetChanged)
            {
                if (UsesDotweenFinger)
                    RefreshSwipeFingerTargets();
                else
                    UpdateMaskAndFingerPosition();
            }
            RELog.Log($"[引导拖拽] 目标解析成功 引导ID={guideStepData.Cfg.Id} 目标已变化={targetChanged} 起点={currentSource.name} 起点实例ID={currentSource.GetInstanceID()} 终点={currentDestination.name} 终点实例ID={currentDestination.GetInstanceID()}");
            return true;
        }

        private void OnGuideDrag(PointerEventData eventData)
        {
            if (activeGuideDragReceiver == null || activeGuideDragReceiverOwner == null)
            {
                RELog.LogWarning($"[引导拖拽] 拖动取消 引导ID={guideStepData?.CfgId ?? 0} 原因=业务接收器已失效 当前坐标={eventData?.position}");
                CancelActiveGuideDrag();
                return;
            }

            activeGuideDragReceiver.UpdateGuideDrag(eventData.position);
        }

        private void OnGuideEndDrag(PointerEventData eventData)
        {
            int guideId = guideStepData?.CfgId ?? 0;
            IGuideDragReceiver receiver = activeGuideDragReceiver;
            UnityEngine.Object receiverOwner = activeGuideDragReceiverOwner;
            activeGuideDragReceiver = null;
            activeGuideDragReceiverOwner = null;
            if (receiver == null || receiverOwner == null)
            {
                RELog.LogWarning($"[引导拖拽] 拒绝结束 引导ID={guideId} 原因=业务接收器已失效 松手坐标={eventData?.position}");
                return;
            }
            if (eventData == null)
            {
                RELog.LogWarning($"[引导拖拽] 拒绝结束 引导ID={guideId} 原因=事件数据为空");
                receiver.CancelGuideDrag();
                return;
            }

            Transform dragDestination = CurrentFingerType == GuideFingerType.VerticalSwipe
                ? _guideDragDestination : drageTargetTransform;
            RELog.Log($"[引导拖拽] 转发结束 引导ID={guideId} 终点={dragDestination?.name ?? "空"} 终点实例ID={(dragDestination != null ? dragDestination.GetInstanceID() : 0)} 松手坐标={eventData.position}");
            receiver.EndGuideDrag(dragDestination, eventData.position);
        }

        private void CancelActiveGuideDrag()
        {
            _guideDragDestination = null;
            IGuideDragReceiver receiver = activeGuideDragReceiver;
            UnityEngine.Object receiverOwner = activeGuideDragReceiverOwner;
            activeGuideDragReceiver = null;
            activeGuideDragReceiverOwner = null;
            if (receiver == null || receiverOwner == null)
                return;

            RELog.LogWarning($"[引导拖拽] 转发取消 引导ID={guideStepData?.CfgId ?? 0}");
            receiver.CancelGuideDrag();
        }

        public Transform GetDragTarget()
        {
            // 类型6保留已销毁终点的Unity空值语义 999沿用配置终点的刷新契约
            return CurrentFingerType == GuideFingerType.VerticalSwipe && !ReferenceEquals(_guideDragDestination, null)
                ? _guideDragDestination : drageTargetTransform;
        }

        private int frameNext = 5;
        private int frameNow = 0;
        void Update()
        {
            if (guideStepData == null)
                return;
            //实现更新
            ReFreshTarget();
        }

        private void ReFreshTarget()
        {
            if (UsesDotweenFinger || CurrentFingerType == GuideFingerType.VerticalSwipe)
            {
                if (guideInteractionReady && frameNow % frameNext == 0)
                {
                    RefreshSwipeFingerTargets();
                    frameNow = 0;
                }
            }
            else if (targetRectTransform != null && frameNow % frameNext == 0 && frameNow < 200)
            {
                UpdateMaskAndFingerPosition();
                frameNow = 0;
            }
            frameNow++;
        }
    }
}

#endif  // [disabled]
