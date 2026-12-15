using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using SP.Framework;
using Slot.Config;
using UnityEngine;

namespace Slot.Game.Match3
{
    public class GameManager : MonoBehaviour
    {
        //单例
        private static GameManager _instance;

        public static GameManager GetInstance
        {
            get => _instance;
            set => _instance = value;
        }

        // 参与合成的英雄汇入升级落点所需时间
        private const float MergeGatherDuration = 0.1f;
        // 新英雄从放大状态回缩的时间
        private const float UpgradePopCompressDuration = 0.15f;
        // 新英雄弹回正常尺寸的时间
        private const float UpgradePopSettleDuration = 0.1f;
        // Spine加载失败时停止等待生成表现的最长时间
        private const float UpgradePopReadyTimeout = 5f;
        // 吸入完成时落点英雄的峰值缩放
        private const float UpgradePopPeakScale = 1.6f;
        // 升级英雄回缩时的最低缩放
        private const float UpgradePopCompressScale = 0.9f;
        // 单次操作允许的最大连锁次数
        private const int MaxCascadeCount = 64;
        // 死局洗牌的最大候选次数
        private const int MaxShuffleAttempts = 100;
        // 可解棋盘回溯搜索的最大节点数
        private const int MaxSolvableSearchNodes = 100000;
        // 多合星级奖励的基础合成数量
        private const int BaseMergeStarCount = 3;
        // HeroMerge中品质为1的基础英雄配置ID
        private readonly List<int> InitialHeroIds = new List<int>();

        // 甜品类型
        public enum SweetsType
        {
            Empty,//空甜品
            Normal,//普通甜品 可以移动
            barrier,//障碍甜品 不可移动
            any,//任意甜品 可整行列匹配
            Same,//同色甜点 可消除同一种颜色所有甜点
            Count
        }

        [System.Serializable]
        public struct SweetPrefab
        {
            // 甜品类型
            public SweetsType type;

            // 甜品预设体
            public GameObject prefab;
        }

        public struct SwapSuggestion
        {
            // 第一个格子的列坐标
            public int x1;

            // 第一个格子的行坐标
            public int y1;

            // 第二个格子的列坐标
            public int x2;

            // 第二个格子的行坐标
            public int y2;

            // 交换后的消除数量
            public int eliminateCount;

            // 是否为有效交换建议
            public bool IsValid => eliminateCount > 0;

            // 输出便于调试的交换信息
            public override string ToString()
            {
                return IsValid
                    ? $"最优交换: ({x1},{y1})<->({x2},{y2}), 可消除{eliminateCount}个"
                    : "当前无可消除的交换";
            }
        }

        private sealed class MatchRun
        {
            // 是否为横向直线
            public bool Horizontal;

            // 固定轴坐标
            public int FixedIndex;

            // 变化轴起点
            public int StartIndex;

            // 变化轴终点
            public int EndIndex;
        }

        private sealed class MatchGroup
        {
            // 当前形状包含的甜品
            public readonly List<GameSweet> Sweets = new List<GameSweet>();

            // 合成甜品的列坐标
            public int AnchorX;

            // 合成甜品的行坐标
            public int AnchorY;
        }

        private struct UpgradeSpawn
        {
            // 产生本次升级的匹配组
            public MatchGroup Group;
            // 吸入动画保留在落点的原英雄
            public GameSweet AnchorSweet;
            // 生成列坐标
            public int X;

            // 生成行坐标
            public int Y;

            // 生成英雄配置ID
            public int HeroId;

            // 生成英雄的目标品质 用于选择升级烟雾
            public int Quality;

            // 生成英雄附加星级
            public int Star;
        }

        private struct BoardHeroData
        {
            // 当前棋盘英雄配置ID
            public int HeroId;

            // 当前棋盘英雄附加星级
            public int Star;
        }

        // 甜品字典 通过甜品类型获取甜品预设体
        public Dictionary<SweetsType, GameObject> sweetPrefabDict;
        // 甜品结构体配置 用于赋值给甜品字典
        public SweetPrefab[] sweetPrefabs;
        // 甜品实例数组 用于保存棋盘逻辑位置
        public GameSweet[,] sweets = { };
        // 甜品实例的父节点
        public Transform sweetsContainer;
        // 大网格的列数
        public int xColumn;
        // 大网格的行数
        public int yRow;
        // 网格列中心距
        public int grideWidth = 100;
        // 网格行中心距
        public int grideHeight = 100;
        // 网格底层预设体
        public GameObject gridPrefab;
        // 网格底层父节点
        public Transform gridPrefabContainer;
        // 填充等待时间和甜品下落速度
        public float fillTime = 1.2f;
        // 网格与甜品容器的共同父节点
        public GameObject allContainer;
        // 甜品匹配成功的最少个数
        public int matchCount = 3;
        // 死局刷新棋子向中心聚拢的动画时间
        [SerializeField, Min(0.05f)] private float deadlockGatherDuration = 0.28f;
        // 死局刷新棋子聚拢后的缩放比例
        [SerializeField, Range(0.05f, 1f)] private float deadlockGatherScale = 0.3f;
        // 死局刷新棋子飞散回位的动画时间
        [SerializeField, Min(0.05f)] private float deadlockScatterDuration = 0.48f;
        // 死局刷新棋子飞散回位的弧线高度
        [SerializeField, Min(0f)] private float deadlockScatterArcHeight = 80f;
        // 死局刷新棋子聚拢和飞散过程的旋转角度
        [SerializeField, Min(0f)] private float deadlockScatterRotation = 360f;
        // 死局确认后开始刷新前的停顿时间
        [SerializeField, Min(0f)] private float deadlockRefreshDelay = 1.2f;

        // 鼠标按下的甜品对象
        private GameSweet pressedSweet;
        // 鼠标进入的甜品对象
        private GameSweet enterdSweet;
        // 当前棋盘状态机
        private Match3BoardStateMachine _boardStateMachine;
        // 外部系统是否允许玩家操作
        private bool externalInputEnabled = true;
        // AI提示和死局检测使用的英雄快照
        private int[,] heroSnapshot;
        // 死局洗牌应用时使用的星级快照
        private int[,] starSnapshot;
        // 交换模拟使用的匹配标记
        private bool[,] matchScratch;
        // 死局刷新动画使用的甜品快照
        private GameSweet[] deadlockAnimatedSweets;
        // 死局刷新动画使用的原始位置
        private Vector3[] deadlockOriginalPositions;
        // 死局刷新动画使用的原始缩放
        private Vector3[] deadlockOriginalScales;
        // 死局刷新动画使用的原始欧拉角
        private Vector3[] deadlockOriginalEulerAngles;
        // 死局刷新动画使用的棋盘聚拢中心
        private Vector3 deadlockGatherCenter;
        // 每个逻辑坐标对应的Grid表现组件
        private GridObj[,] gridObjs;
        // 当前棋盘所属的Match3界面资源所有者
        private MainMatchUI mainMatchUI;
        // 当前是否正在播放死局刷新表现
        private bool deadlockRefreshPresentationActive;
        // 合成位移期间缓存原位置 以便界面关闭或重开时恢复
        private readonly List<Transform> mergeAnimatedTransforms = new List<Transform>();
        private readonly List<Vector3> mergeOriginalPositions = new List<Vector3>();
        // 合成吸入被中断时需要恢复的原始缩放
        private readonly List<Vector3> mergeOriginalScales = new List<Vector3>();
        // 当前一轮吸入与落点放大的同步动画
        private Sequence mergeGatherSequence;
        // 已预载但尚未交给棋盘的升级英雄
        private readonly List<GameSweet> stagedUpgradeSweets = new List<GameSweet>();
        // 正在播放生成回弹的升级英雄
        private readonly Dictionary<Transform, Sequence> upgradePopTweens = new Dictionary<Transform, Sequence>();
        // 当前合成规则允许的最大星级
        private int maxStar;
        // 当前棋盘允许参与合成的最大品质
        private int maxMatchQuality = 5;
        // 当前关卡剩余的有效交换步数
        private int remainingMatchSteps;
        private int sweetSpawnIndex;
        private bool randomDropMergeSuppressed; // 当前引导步骤是否抑制随机掉落参与合成
        private readonly HashSet<GameSweet> randomDropSweets = new HashSet<GameSweet>(); // 抑制期间本轮掉落生成的棋子

        // 当前棋盘状态名只供三消Controller诊断使用
        internal string CurrentBoardStateName => _boardStateMachine != null
            ? _boardStateMachine.Current.ToString()
            : "None";

        // 死局刷新表现状态变化事件
        public event System.Action<bool> DeadlockRefreshStateChanged;
        // 棋盘输入可用状态变化事件
        public event System.Action<bool> BoardInputAvailabilityChanged;
        // 当前关卡剩余步数变化事件
        public event System.Action<int> RemainingMatchStepsChanged;
        // 剩余步数耗尽后再次尝试交换事件
        public event System.Action MatchStepsExhausted;
        // 单次玩家操作累计合成多组英雄事件
        public event System.Action<int> MergeComboTriggered;

        // 当前关卡剩余的有效交换步数
        public int RemainingMatchSteps => remainingMatchSteps;

        // 兼容旧界面的玩家操作开关
        public bool SetGetUserMoveSweet
        {
            set
            {
                bool wasAvailable = CanAcceptInput;
                externalInputEnabled = value;
                NotifyBoardInputAvailabilityChanged(wasAvailable);
            }
            get => CanAcceptInput;
        }

        // 只有稳定状态才允许接收玩家输入
        public bool CanAcceptInput => externalInputEnabled && _boardStateMachine != null && _boardStateMachine.IsIn(Match3BoardState.Stable);

        // 当前是否处于不可继续运行的棋盘终态
        private bool IsBoardFlowTerminal => _boardStateMachine.IsTerminal;

        // 判断当前是否处于指定棋盘状态
        private bool IsBoardState(Match3BoardState state)
        {
            return _boardStateMachine.IsIn(state);
        }

        // 注册当前棋盘实例
        private void Awake()
        {
            _boardStateMachine = new Match3BoardStateMachine(Match3BoardState.Initializing, OnBoardStateChanged);
            _instance = this;
        }

        // 校验配置后启动棋盘初始化
        private void Start()
        {
            if (!ValidateSetup())
            {
                ChangeBoardState(Match3BoardState.Invalid);
                return;
            }

            Init();
            if (IsBoardState(Match3BoardState.Invalid))
            {
                return;
            }

            StartCoroutine(InitializeBoardRoutine());
            ChangePosAndScaleForAndroid();
        }

        // 销毁棋盘时终止协程并清理单例
        private void OnDestroy()
        {
            EndDeadlockRefreshPresentation();
            StopAllCoroutines();
            ResetMergeGather();
            ResetStagedUpgrades();
            ResetUpgradePops();
            gridObjs = null;
            if (_instance == this)
            {
                _instance = null;
            }
            _boardStateMachine = null;
        }

        // 界面进入缓存时协程会停下 同时清掉尚未完成的格子特效
        private void OnDisable()
        {
            ResetMergeGather();
            ResetStagedUpgrades();
            ResetUpgradePops();
            ResetGridMergeEffects();
        }

        // 通过状态机切换棋盘状态
        private bool ChangeBoardState(Match3BoardState nextState)
        {
            if (nextState == Match3BoardState.Stable)
                SynchronizeSweetNamesWithBoard();

            return _boardStateMachine.ChangeTo(nextState);
        }

        // 集中处理状态切换后的输入可用性变化
        private void OnBoardStateChanged(Match3BoardState previousState, Match3BoardState currentState)
        {
            bool wasAvailable = externalInputEnabled && previousState == Match3BoardState.Stable;
            bool isAvailable = externalInputEnabled && currentState == Match3BoardState.Stable;
            if (wasAvailable != isAvailable)
                BoardInputAvailabilityChanged?.Invoke(isAvailable);

#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (currentState == Match3BoardState.Stable)
                MatchController.Instance.LogBoardState(this, $"{previousState}->{currentState}");
#endif
        }

        // 从Inspector上下文菜单手动输出当前棋盘快照
        [ContextMenu("输出当前Match3棋盘状态")]
        private void LogCurrentBoardState()
        {
            MatchController.Instance.LogBoardState(this, "Manual");
        }

        // 比较棋盘输入状态并只在变化时发送事件
        private void NotifyBoardInputAvailabilityChanged(bool wasAvailable)
        {
            bool isAvailable = CanAcceptInput;
            if (wasAvailable != isAvailable)
                BoardInputAvailabilityChanged?.Invoke(isAvailable);
        }

        // 校验棋盘尺寸和必要预设体引用
        private bool ValidateSetup()
        {
            if (xColumn <= 0 || yRow <= 0)
            {
                Debug.LogError($"Match3棋盘尺寸非法 xColumn={xColumn} yRow={yRow}");
                return false;
            }

            if (matchCount < 3)
            {
                Debug.LogError($"Match3最小匹配数量非法 matchCount={matchCount}");
                return false;
            }

            if (sweetsContainer == null || gridPrefabContainer == null || gridPrefab == null)
            {
                Debug.LogError("Match3棋盘缺少容器或Grid预设体");
                return false;
            }

            if (sweetPrefabs == null || sweetPrefabs.Length == 0)
            {
                Debug.LogError("Match3棋盘没有配置甜品预设体");
                return false;
            }

            return true;
        }

        // 初始化甜品字典和棋盘数组
        public void Init()
        {
            ChangeBoardState(Match3BoardState.Initializing);
            if (!MatchController.Instance.TryPrepareBoardRules(InitialHeroIds, out maxStar, out maxMatchQuality))
            {
                ChangeBoardState(Match3BoardState.Invalid);
                return;
            }
            if (!ResetRemainingMatchSteps())
            {
                ChangeBoardState(Match3BoardState.Invalid);
                return;
            }

            sweetPrefabDict = new Dictionary<SweetsType, GameObject>(sweetPrefabs.Length);
            sweetSpawnIndex = 0;
            sweets = new GameSweet[xColumn, yRow];
            EnsureSnapshotCapacity();

            for (int i = 0; i < sweetPrefabs.Length; i++)
            {
                SweetPrefab sweetPrefab = sweetPrefabs[i];
                if (sweetPrefab.prefab == null)
                {
                    Debug.LogError($"Match3甜品预设体为空 type={sweetPrefab.type}");
                    continue;
                }

                if (!sweetPrefabDict.ContainsKey(sweetPrefab.type))
                {
                    sweetPrefabDict.Add(sweetPrefab.type, sweetPrefab.prefab);
                }
            }

            if (!sweetPrefabDict.ContainsKey(SweetsType.Normal))
            {
                Debug.LogError("Match3缺少Normal甜品预设体");
                ChangeBoardState(Match3BoardState.Invalid);
                return;
            }

            CreateGridBackground();
        }

        // 初始化底层网格
        private void CreateGridBackground()
        {
            gridObjs = new GridObj[xColumn, yRow];
            mainMatchUI = GetComponentInParent<MainMatchUI>();
            if (mainMatchUI == null)
                Debug.LogError("Match3棋盘缺少MainMatchUI资源所有者", this);

            for (int x = 0; x < xColumn; x++)
            {
                for (int y = 0; y < yRow; y++)
                {
                    GameObject clone = Instantiate(gridPrefab);
                    // 网格序号按列优先的棋盘坐标计算 从1开始
                    clone.name = $"grid_obj{x + y * xColumn + 1}";
                    clone.transform.SetParent(gridPrefabContainer, false);
                    clone.transform.localPosition = ChangePosVirtualToReal(x, y);
                    clone.transform.localScale = Vector3.one;

                    // grid_obj预设体上的组件负责自身的品质底图与合成特效
                    GridObj grid = clone.GetComponent<GridObj>();
                    if (grid == null)
                    {
                        Debug.LogError($"Match3 Grid预设体缺少GridObj组件 x={x} y={y}", clone);
                        continue;
                    }
                    grid.Initialize(x, y);
                    gridObjs[x, y] = grid;
                }
            }
        }

        // 按当前棋盘占用状态刷新全部Grid品质底图
        private void RefreshGridQualities()
        {
            if (gridObjs == null)
                return;

            for (int x = 0; x < xColumn; x++)
            {
                for (int y = 0; y < yRow; y++)
                {
                    RefreshGridQuality(x, y);
                }
            }
        }

        // 刷新指定逻辑坐标的Grid品质底图并拒绝迟到回调
        private void RefreshGridQuality(int x, int y)
        {
            if (gridObjs == null)
                return;

            GridObj grid = gridObjs[x, y];
            if (grid == null)
                return;

            GameSweet sweet = sweets[x, y];
            if (!IsNormalSweet(sweet))
            {
                if (sweet == null || sweet.GetSweetsType == SweetsType.Empty)
                    grid.KeepCurrentImage();
                else
                    grid.RestoreDefault();
                return;
            }

            int requestedHeroId = sweet.SweetHeroComponent.HeroId;
            HeroMergeCfg cfg = ConfigCenter.HeroMergeCfgColl.GetDataById(requestedHeroId);
            if (cfg == null)
            {
                grid.KeepCurrentImage();
                Debug.LogError($"Match3 Grid品质配置不存在 HeroId={requestedHeroId} x={x} y={y}", this);
                return;
            }
            if (mainMatchUI == null)
                mainMatchUI = GetComponentInParent<MainMatchUI>();
            if (mainMatchUI == null)
            {
                grid.KeepCurrentImage();
                Debug.LogError($"Match3 Grid品质底图缺少MainMatchUI资源所有者 x={x} y={y}", this);
                return;
            }

            grid.RefreshQuality(sweet, cfg.Quality, mainMatchUI);
        }

        // 生成可操作的初始棋盘
        private IEnumerator InitializeBoardRoutine()
        {
            if (!GenerateInitialBoard())
            {
                ChangeBoardState(Match3BoardState.Invalid);
                yield break;
            }
            yield return null;

            if (!IsBoardFlowTerminal)
            {
                ChangeBoardState(Match3BoardState.Stable);
            }
        }

        // 使用统一可操作快照初始化甜品实例
        private bool GenerateInitialBoard()
        {
            for (int y = 0; y < yRow; y++)
            {
                for (int x = 0; x < xColumn; x++)
                {
                    if (CreateNormalSweet(x, y, InitialHeroIds[0]) == null)
                    {
                        Debug.LogError($"Match3初始棋盘甜品创建失败 x={x} y={y}");
                        return false;
                    }
                }
            }

            RefreshSweetSiblingOrder();

            EnsureSnapshotCapacity();            
            bool restoredPresetBoard = MatchController.Instance.TryBuildFixedLevelBoard(xColumn, yRow, heroSnapshot, starSnapshot)
                || MatchController.Instance.TryRestoreBoardSnapshot(xColumn, yRow, heroSnapshot, starSnapshot, maxStar);
            if (restoredPresetBoard && !IsSnapshotReadyForInput())
            {
                Debug.LogError("Match3固定或服务端棋盘不可操作 已回退为当前章节随机棋盘");
                restoredPresetBoard = false;
            }
            if (!restoredPresetBoard && !TryBuildSolvableBaseSnapshot())
            {
                Debug.LogError("Match3无法生成无现成合成且存在合法交换的初始棋盘");
                return false;
            }

            ApplyHeroSnapshot();
            return IsCurrentBoardReadyForInput();
        }

        // 更改容器位置和缩放以适配目标平台
        private void ChangePosAndScaleForAndroid()
        {
        }

        // 把棋盘坐标转换为UI局部坐标
        public Vector3 ChangePosVirtualToReal(int oldX, int oldY)
        {
            return new Vector3(
                (oldX - xColumn / 2.0f + 0.5f) * grideWidth,
                (oldY - yRow / 2.0f + 0.5f) * grideHeight - 0.79f,
                0);
        }

        // 创建指定数量的障碍
        private void CreateBarrier(int barrierCount)
        {
            if (!sweetPrefabDict.ContainsKey(SweetsType.barrier))
            {
                Debug.LogWarning("Match3未配置barrier预设体 已跳过障碍生成");
                return;
            }

            for (int i = 0; i < barrierCount; i++)
            {
                int x = Random.Range(0, xColumn);
                int y = Random.Range(0, yRow);
                DestroySweetImmediately(sweets[x, y]);
                sweets[x, y] = null;
                CreateNewSweet(x, y, SweetsType.barrier);
            }

            RefreshGridQualities();
        }

        // 创建新的甜品
        public GameSweet CreateNewSweet(int x, int y, SweetsType type)
        {
            if (!IsInsideBoard(x, y))
            {
                Debug.LogError($"Match3创建坐标越界 x={x} y={y}");
                return null;
            }

            if (type == SweetsType.Empty)
            {
                sweets[x, y] = null;
                return null;
            }

            if (!sweetPrefabDict.TryGetValue(type, out GameObject prefab) || prefab == null)
            {
                Debug.LogError($"Match3缺少甜品预设体 type={type}");
                return null;
            }

            GameObject newSweetObject = Instantiate(prefab);
            newSweetObject.name = $"gem_obj{x + y * xColumn + 1}";
            newSweetObject.transform.SetParent(sweetsContainer, false);
            newSweetObject.transform.localPosition = ChangePosVirtualToReal(x, y);
            newSweetObject.transform.localScale = Vector3.one;

            GameSweet newSweet = newSweetObject.GetComponent<GameSweet>();
            if (newSweet == null)
            {
                Debug.LogError($"Match3甜品预设体缺少GameSweet type={type}");
                Destroy(newSweetObject);
                return null;
            }

            newSweet.Init(x, y, type);
            sweets[x, y] = newSweet;
            return newSweet;
        }

        // 创建普通甜品并绑定英雄配置ID
        private GameSweet CreateNormalSweet(int x, int y, int heroId, int star = 0)
        {
            GameSweet sweet = CreateNewSweet(x, y, SweetsType.Normal);
            if (sweet == null)
            {
                return null;
            }

            if (sweet.SweetHeroComponent == null)
            {
                Debug.LogError($"Match3 Normal预设体缺少SweetHero x={x} y={y}");
                sweets[x, y] = null;

                DestroySweetImmediately(sweet);
                return null;
            }

            sweet.SweetHeroComponent.SetHeroData(heroId, Mathf.Clamp(star, 0, maxStar));
            return sweet;
        }

        // 持续填充棋盘直到不存在可移动空位
        public IEnumerator AllFill()
        {
            if (!ChangeBoardState(Match3BoardState.Filling))
                yield break;
            // 每次填充重新判定 引导期间掉落不能形成新合成 否则写死棋盘会被连锁打乱
            randomDropMergeSuppressed = GuideController.Instance.IsRandomDropMergeSuppressed();
            randomDropSweets.Clear();
            while (Fill())
            {
                if (fillTime > 0f)
                {
                    yield return new WaitForSeconds(fillTime);
                }
                else
                {
                    yield return null;
                }
            }

            if (randomDropMergeSuppressed)
                StabilizeRandomDropSweets();
        }

        // 单次自动填充
        public bool Fill()
        {
            bool moved = false;
            for (int y = 1; y < yRow; y++)
            {
                for (int x = 0; x < xColumn; x++)
                {
                    GameSweet sweet = sweets[x, y];
                    if (!IsMovableSweet(sweet))
                    {
                        continue;
                    }

                    if (sweets[x, y - 1] == null)
                    {
                        MoveSweetTo(sweet, x, y, x, y - 1);
                        moved = true;
                        continue;
                    }

                    if (x + 1 < xColumn
                        && sweets[x + 1, y - 1] == null
                        && IsBarrier(sweets[x + 1, y]))
                    {
                        MoveSweetTo(sweet, x, y, x + 1, y - 1);
                        moved = true;
                        continue;
                    }

                    if (x - 1 >= 0
                        && sweets[x - 1, y - 1] == null
                        && IsBarrier(sweets[x - 1, y]))
                    {
                        MoveSweetTo(sweet, x, y, x - 1, y - 1);
                        moved = true;
                    }
                }
            }

            int topY = yRow - 1;
            for (int x = 0; x < xColumn; x++)
            {
                if (sweets[x, topY] != null)
                {
                    continue;
                }

                int heroId = randomDropMergeSuppressed
                    ? PickRandomDropHeroId(x, topY)
                    : InitialHeroIds[Random.Range(0, InitialHeroIds.Count)];
                GameSweet newSweet = CreateNormalSweet(x, topY, heroId);
                if (newSweet == null)
                {
                    continue;
                }

                if (randomDropMergeSuppressed)
                    randomDropSweets.Add(newSweet);

                newSweet.transform.localPosition = ChangePosVirtualToReal(x, yRow);
                newSweet.MoveComponent.Move(x, topY, fillTime);
                moved = true;
            }

            RefreshSweetSiblingOrder();
            RefreshGridQualities();

            return moved;
        }

        // 更新甜品数组位置并播放移动表现
        private void MoveSweetTo(GameSweet sweet, int sourceX, int sourceY, int targetX, int targetY)
        {
            sweets[targetX, targetY] = sweet;
            sweets[sourceX, sourceY] = null;
            sweet.MoveComponent.Move(targetX, targetY, fillTime);
            SynchronizeSweetName(sweet, targetX, targetY);
        }

        // 挑选落在该格不会立即形成合成的英雄 无候选时保持随机
        private int PickRandomDropHeroId(int x, int y)
        {
            return TryPickMergeFreeHeroId(x, y, 0, out int heroId)
                ? heroId
                : InitialHeroIds[Random.Range(0, InitialHeroIds.Count)];
        }

        private bool TryPickMergeFreeHeroId(int x, int y, int excludedHeroId, out int heroId)
        {
            int firstIndex = Random.Range(0, InitialHeroIds.Count);
            for (int offset = 0; offset < InitialHeroIds.Count; offset++)
            {
                int candidate = InitialHeroIds[(firstIndex + offset) % InitialHeroIds.Count];
                if (candidate == excludedHeroId || FormsMergeAt(x, y, candidate))
                    continue;

                heroId = candidate;
                return true;
            }

            heroId = 0;
            return false;
        }

        // 判定口径与CollectHorizontalRuns一致
        private bool FormsMergeAt(int x, int y, int heroId)
        {
            if (heroId <= 0 || !CanMergeHero(heroId))
                return false;

            int horizontalCount = 1 + CountSameHeroOnBoard(x, y, -1, 0, heroId)
                                    + CountSameHeroOnBoard(x, y, 1, 0, heroId);
            if (horizontalCount >= matchCount)
                return true;

            int verticalCount = 1 + CountSameHeroOnBoard(x, y, 0, -1, heroId)
                                  + CountSameHeroOnBoard(x, y, 0, 1, heroId);
            return verticalCount >= matchCount;
        }

        // 沿指定方向统计棋盘上连续的相同英雄
        private int CountSameHeroOnBoard(int x, int y, int stepX, int stepY, int heroId)
        {
            int count = 0;
            int currentX = x + stepX;
            int currentY = y + stepY;
            while (IsInsideBoard(currentX, currentY) && HasHeroId(sweets[currentX, currentY], heroId))
            {
                count++;
                currentX += stepX;
                currentY += stepY;
            }

            return count;
        }

        // 落定后只修正本轮随机棋子 不动写死棋盘上的原有棋子
        private void StabilizeRandomDropSweets()
        {
            if (randomDropSweets.Count == 0)
                return;

            int fixedCount = 0;
            int maxIteration = xColumn * yRow;
            for (int iteration = 0; iteration < maxIteration; iteration++)
            {
                if (!TryFindRandomDropMerge(out GameSweet mergedSweet))
                    break;

                int currentHeroId = mergedSweet.SweetHeroComponent.HeroId;
                if (!TryPickMergeFreeHeroId(mergedSweet.X, mergedSweet.Y, currentHeroId, out int heroId))
                {
                    Debug.LogError($"Match3引导抑制随机掉落合成无可用英雄 X={mergedSweet.X} Y={mergedSweet.Y} HeroId={currentHeroId}");
                    randomDropSweets.Remove(mergedSweet);
                    continue;
                }

                mergedSweet.SweetHeroComponent.SetHeroData(heroId, mergedSweet.SweetHeroComponent.Star);
                fixedCount++;
            }

            if (TryFindRandomDropMerge(out GameSweet remainingSweet))
                Debug.LogError($"Match3引导抑制随机掉落合成修正次数超限 X={remainingSweet.X} Y={remainingSweet.Y}");

            randomDropSweets.Clear();
            if (fixedCount > 0)
            {
                RefreshGridQualities();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                Debug.LogWarning($"Match3引导期间已抑制随机掉落造成的合成 修正棋子数={fixedCount}");
#endif
            }
        }

        private bool TryFindRandomDropMerge(out GameSweet mergedSweet)
        {
            foreach (GameSweet sweet in randomDropSweets)
            {
                // 已被消除或已被顶替的棋子跳过
                if (!IsNormalSweet(sweet) || sweets[sweet.X, sweet.Y] != sweet)
                    continue;
                if (FormsMergeAt(sweet.X, sweet.Y, sweet.SweetHeroComponent.HeroId))
                {
                    mergedSweet = sweet;
                    return true;
                }
            }

            mergedSweet = null;
            return false;
        }

        // 按上排到下排刷新绘制顺序让下排英雄显示在上排英雄前方
        private void RefreshSweetSiblingOrder()
        {
            if (sweets == null || sweetsContainer == null)
                return;

            for (int y = yRow - 1; y >= 0; y--)
            {
                for (int x = 0; x < xColumn; x++)
                {
                    GameSweet sweet = sweets[x, y];
                    if (sweet != null)
                        sweet.transform.SetAsLastSibling();
                }
            }
        }

        // 按当前棋盘数组同步甜品格子名
        private void SynchronizeSweetNamesWithBoard()
        {
            if (sweets == null || sweetsContainer == null)
                return;

            for (int y = 0; y < yRow; y++)
            {
                for (int x = 0; x < xColumn; x++)
                {
                    SynchronizeSweetName(sweets[x, y], x, y);
                }
            }
        }

        // 按当前逻辑坐标同步单个甜品格子名
        private void SynchronizeSweetName(GameSweet sweet, int x, int y)
        {
            if (sweet == null)
                return;

            string expectedName = $"gem_obj{x + y * xColumn + 1}";
            if (sweet.name != expectedName)
                sweet.name = expectedName;
        }

        // 判断两个甜品是否相邻
        public bool JudgeAround(GameSweet sweet1, GameSweet sweet2)
        {
            if (!IsSelectableSweet(sweet1) || !IsSelectableSweet(sweet2))
            {
                return false;
            }

            return Mathf.Abs(sweet1.X - sweet2.X) + Mathf.Abs(sweet1.Y - sweet2.Y) == 1;
        }

        // 交换两个相邻甜品
        public void ExchangeSweets(GameSweet sweet1, GameSweet sweet2)
        {
            if (JudgeAround(sweet1, sweet2))
            {
                SwapBoardEntries(sweet1, sweet2);
            }
        }

        // 同步交换数组位置和甜品逻辑坐标
        private void SwapBoardEntries(GameSweet sweet1, GameSweet sweet2)
        {
            int sweet1X = sweet1.X;
            int sweet1Y = sweet1.Y;
            int sweet2X = sweet2.X;
            int sweet2Y = sweet2.Y;

            sweets[sweet1X, sweet1Y] = sweet2;
            sweets[sweet2X, sweet2Y] = sweet1;
            sweet1.MoveComponent.Move(sweet2X, sweet2Y, fillTime);
            sweet2.MoveComponent.Move(sweet1X, sweet1Y, fillTime);
            SynchronizeSweetNamesWithBoard();
            RefreshSweetSiblingOrder();
            RefreshGridQualities();
        }

        // 鼠标按下选中甜品
        public void PressedSweet(GameSweet sweet)
        {
            if (CanAcceptInput)
            {
                pressedSweet = sweet;
            }
        }

        // 鼠标按下选中后进入新的甜品
        public void EnterdSweet(GameSweet sweet)
        {
            if (CanAcceptInput)
            {
                enterdSweet = sweet;
            }
        }

        // 释放甜品并尝试执行交换
        public void ReleaseSweet(GameSweet selectedSweet, GameSweet enteredSweet)
        {
            if (!CanAcceptInput || !JudgeAround(selectedSweet, enteredSweet))
            {
                return;
            }
            if (remainingMatchSteps <= 0)
            {
                MatchStepsExhausted?.Invoke();
                return;
            }

            if (!ChangeBoardState(Match3BoardState.Swapping))
                return;
            StartCoroutine(SwapAndResolveRoutine(selectedSweet, enteredSweet));
        }

        // 从棋盘消耗一个布阵英雄并启动补位生成
        public bool TryConsumeSweetForFormation(GameSweet sweet)
        {
            if (!CanAcceptInput || !IsSelectableSweet(sweet))
                return false;

            int x = sweet.X;
            int y = sweet.Y;
            if (!IsInsideBoard(x, y) || sweets[x, y] != sweet)
                return false;
            if (!ChangeBoardState(Match3BoardState.Filling))
                return false;

            sweets[x, y] = null;
            RefreshGridQuality(x, y);
            sweet.Init(x, y, SweetsType.Empty);
            DestroySweetImmediately(sweet);
            StartCoroutine(FillAfterFormationRoutine());
            return true;
        }

        // 布阵移除后复用下落生成连锁和死局检查
        private IEnumerator FillAfterFormationRoutine()
        {
            yield return AllFill();
            if (IsBoardFlowTerminal)
                yield break;

            List<MatchGroup> groups = CollectValidMatchGroups();
            if (groups.Count > 0)
            {
                yield return ResolveAndStabilizeRoutine(groups, null, null, true);
                yield break;
            }

            if (!TryFindBestSwapInternal(out _))
                yield return ShuffleBoardRoutine();
            if (!IsBoardFlowTerminal)
                ChangeBoardState(Match3BoardState.Stable);
        }

        // 播放交换动画并处理交换结果
        private IEnumerator SwapAndResolveRoutine(GameSweet selectedSweet, GameSweet enteredSweet)
        {
            SwapBoardEntries(selectedSweet, enteredSweet);
            yield return WaitForBoardAnimation();

            List<MatchGroup> allGroups = CollectValidMatchGroups();
            List<MatchGroup> triggeredGroups = new List<MatchGroup>(2);
            for (int i = 0; i < allGroups.Count; i++)
            {
                MatchGroup group = allGroups[i];
                if (group.Sweets.Contains(selectedSweet) || group.Sweets.Contains(enteredSweet))
                {
                    triggeredGroups.Add(group);
                }
            }

            if (triggeredGroups.Count == 0)
            {
                SwapBoardEntries(selectedSweet, enteredSweet);
                yield return WaitForBoardAnimation();
                ChangeBoardState(Match3BoardState.Stable);
                yield break;
            }

            SetRemainingMatchSteps(remainingMatchSteps - 1);
            yield return ResolveAndStabilizeRoutine(triggeredGroups, selectedSweet, enteredSweet, true);
        }

        // 从当前关卡配置重置剩余交换步数
        public bool ResetRemainingMatchSteps()
        {
            if (!MatchController.Instance.TryGetCurrentLevelMatchSteps(out int matchSteps))
            {
                SetRemainingMatchSteps(0);
                return false;
            }

            SetRemainingMatchSteps(matchSteps);
            return true;
        }

        // GM只修改可操作的当前棋盘 避免初始化或重开覆盖新增步数
        public bool GmAddRemainingMatchSteps(int additionalSteps)
        {
            if (!isActiveAndEnabled || !CanAcceptInput)
            {
                Debug.LogError("GM增加三消步数时当前棋盘不可操作", this);
                return false;
            }
            if (additionalSteps <= 0 || additionalSteps > int.MaxValue - remainingMatchSteps)
            {
                Debug.LogError($"GM增加三消步数参数非法 AdditionalSteps={additionalSteps} RemainingSteps={remainingMatchSteps}", this);
                return false;
            }

            SetRemainingMatchSteps(remainingMatchSteps + additionalSteps);
            return true;
        }

        // 更新剩余步数并通知界面刷新
        private void SetRemainingMatchSteps(int value)
        {
            int newValue = Mathf.Max(0, value);
            if (remainingMatchSteps == newValue)
                return;

            remainingMatchSteps = newValue;
            RemainingMatchStepsChanged?.Invoke(remainingMatchSteps);
        }

        // 返回当前棋盘动画的等待对象
        private object WaitForBoardAnimation()
        {
            return fillTime > 0f ? new WaitForSeconds(fillTime) : null;
        }

        // 匹配目标甜品并启动消除流程
        public bool MatchSweets(GameSweet targetSweet, bool canXMatch = true, bool canYMatch = true, bool isQuick = false)
        {
            if (!IsNormalSweet(targetSweet))
            {
                return false;
            }

            List<MatchGroup> groups = CollectValidMatchGroups();
            for (int i = 0; i < groups.Count; i++)
            {
                if (!groups[i].Sweets.Contains(targetSweet))
                {
                    continue;
                }

                if (IsBoardState(Match3BoardState.Stable) && ChangeBoardState(Match3BoardState.Resolving))
                {
                    StartCoroutine(ResolveAndStabilizeRoutine(groups, targetSweet, null, false));
                }

                return true;
            }

            return false;
        }

        // 串行处理消除升级填充和后续连锁
        private IEnumerator ResolveAndStabilizeRoutine(
            List<MatchGroup> groups,
            GameSweet preferredFirst,
            GameSweet preferredSecond,
            bool notifyCombo)
        {
            // 参与交换的落点棋子会在结算中被销毁 先缓存实例名供引导回报使用
            string swapTargetName = preferredSecond != null ? preferredSecond.name : null;
            int cascadeCount = 0;
            int resolvedGroupCount = 0;
            while (groups.Count > 0 && cascadeCount < MaxCascadeCount)
            {
                if (!ChangeBoardState(Match3BoardState.Resolving))
                    yield break;
                List<UpgradeSpawn> upgrades = PlanUpgrades(groups, preferredFirst, preferredSecond);
                List<GameSweet> stagedSweets = StageUpgrades(upgrades);
                // 预载新英雄与旧格高亮并行 完成后同步吸入和放大落点
                yield return PlayGridMergeEffects(groups);
                yield return WaitForStagedUpgrades(stagedSweets);
                yield return PlayMergeGather(upgrades);
                ResolveGroups(upgrades);
                ResetMergeGather();
                ShowGridMergeSmokes(upgrades);
                CreateUpgrades(upgrades, stagedSweets);
                resolvedGroupCount += upgrades.Count;
                if (notifyCombo && resolvedGroupCount > 1)
                    MergeComboTriggered?.Invoke(resolvedGroupCount);
                preferredFirst = null;
                preferredSecond = null;
                cascadeCount++;

                yield return AllFill();
                groups = CollectValidMatchGroups();
            }

            if (cascadeCount >= MaxCascadeCount)
            {
                Debug.LogError("Match3连锁次数超过安全上限 已执行棋盘洗牌");
                yield return ShuffleBoardRoutine();
            }
            else if (!TryFindBestSwapInternal(out _))
            {
                yield return ShuffleBoardRoutine();
            }

            if (!IsBoardFlowTerminal)
            {
                ChangeBoardState(Match3BoardState.Stable);
            }

            // 一次玩家交换的连锁结算完成后 落在引导指定落点上时回报业务完成
            if (notifyCombo && resolvedGroupCount > 0)
            {
                Transform guideDragTarget = GuideController.Instance.GetDragTargetTrasnform();
                if (guideDragTarget == null || guideDragTarget.name == swapTargetName)
                    GuideController.Instance.NotifyBusinessStepDone();
            }
        }

        // 等待所有匹配格完成同一轮高亮动画
        private IEnumerator PlayGridMergeEffects(List<MatchGroup> groups)
        {
            if (gridObjs == null)
                yield break;

            if (mainMatchUI == null)
                mainMatchUI = GetComponentInParent<MainMatchUI>();
            if (mainMatchUI == null || mainMatchUI.BaseCanvas == null)
            {
                Debug.LogError("Match3合成高亮缺少MainMatchUI Canvas排序依据", this);
                yield break;
            }

            int uiSortingOrder = mainMatchUI.BaseCanvas.sortingOrder;
            List<GridObj> grids = new List<GridObj>();
            HashSet<GridObj> seen = new HashSet<GridObj>();
            for (int groupIndex = 0; groupIndex < groups.Count; groupIndex++)
            {
                List<GameSweet> groupSweets = groups[groupIndex].Sweets;
                for (int sweetIndex = 0; sweetIndex < groupSweets.Count; sweetIndex++)
                {
                    GameSweet sweet = groupSweets[sweetIndex];
                    GridObj grid = gridObjs[sweet.X, sweet.Y];
                    if (grid == null || !seen.Add(grid))
                        continue;

                    grid.PlayHighlight(uiSortingOrder);
                    grids.Add(grid);
                }
            }

            bool playing;
            do
            {
                playing = false;
                for (int i = 0; i < grids.Count; i++)
                {
                    if (grids[i] != null && !grids[i].IsHighlightComplete)
                    {
                        playing = true;
                        break;
                    }
                }
                if (playing)
                    yield return null;
            } while (playing);
        }

        // 材料加速吸入时同步放大落点英雄 逻辑格坐标直到结算才清除
        private IEnumerator PlayMergeGather(List<UpgradeSpawn> upgrades)
        {
            ResetMergeGather();
            if (upgrades.Count == 0)
                yield break;

            mergeGatherSequence = DOTween.Sequence();
            for (int groupIndex = 0; groupIndex < upgrades.Count; groupIndex++)
            {
                UpgradeSpawn upgrade = upgrades[groupIndex];
                GameSweet anchor = upgrade.AnchorSweet;
                if (anchor == null)
                    continue;

                Transform anchorTransform = anchor.transform;
                mergeAnimatedTransforms.Add(anchorTransform);
                mergeOriginalPositions.Add(anchorTransform.localPosition);
                mergeOriginalScales.Add(anchorTransform.localScale);
                mergeGatherSequence.Insert(0f, anchorTransform.DOScale(Vector3.one * UpgradePopPeakScale, MergeGatherDuration)
                    .SetEase(Ease.OutCubic));

                Vector3 targetPosition = ChangePosVirtualToReal(upgrade.X, upgrade.Y);
                List<GameSweet> groupSweets = upgrade.Group.Sweets;
                for (int sweetIndex = 0; sweetIndex < groupSweets.Count; sweetIndex++)
                {
                    GameSweet sweet = groupSweets[sweetIndex];
                    if (sweet == null || sweet == anchor)
                        continue;

                    Transform sweetTransform = sweet.transform;
                    mergeAnimatedTransforms.Add(sweetTransform);
                    mergeOriginalPositions.Add(sweetTransform.localPosition);
                    mergeOriginalScales.Add(sweetTransform.localScale);
                    mergeGatherSequence.Insert(0f, sweetTransform.DOLocalMove(targetPosition, MergeGatherDuration)
                        .SetEase(Ease.InCubic));
                    mergeGatherSequence.Insert(0f, sweetTransform.DOScale(Vector3.one * 0.35f, MergeGatherDuration)
                        .SetEase(Ease.InCubic));
                }
            }

            bool complete = false;
            mergeGatherSequence.SetLink(gameObject, LinkBehaviour.KillOnDestroy);
            mergeGatherSequence.OnComplete(() => complete = true);
            while (!complete && mergeGatherSequence != null && mergeGatherSequence.IsActive())
                yield return null;

            // 保留快照直到结算提交 中途打断仍可恢复棋盘表现
        }

        // 中断合成表现时恢复仍在棋盘上的英雄
        private void ResetMergeGather()
        {
            if (mergeGatherSequence != null)
            {
                mergeGatherSequence.Kill(false);
                mergeGatherSequence = null;
            }

            for (int i = 0; i < mergeAnimatedTransforms.Count; i++)
            {
                Transform sweetTransform = mergeAnimatedTransforms[i];
                if (sweetTransform != null)
                {
                    sweetTransform.localPosition = mergeOriginalPositions[i];
                    sweetTransform.localScale = mergeOriginalScales[i];
                }
            }
            mergeAnimatedTransforms.Clear();
            mergeOriginalPositions.Clear();
            mergeOriginalScales.Clear();
        }

        // 清除棋子后仅在实际升级生成的格子显示非循环烟雾
        private void ShowGridMergeSmokes(List<UpgradeSpawn> upgrades)
        {
            if (gridObjs == null)
                return;

            if (mainMatchUI == null)
                mainMatchUI = GetComponentInParent<MainMatchUI>();
            if (mainMatchUI == null || mainMatchUI.BaseCanvas == null)
            {
                Debug.LogError("Match3烟雾缺少MainMatchUI Canvas排序依据", this);
                return;
            }

            int uiSortingOrder = mainMatchUI.BaseCanvas.sortingOrder;

            for (int i = 0; i < upgrades.Count; i++)
            {
                UpgradeSpawn upgrade = upgrades[i];
                GridObj grid = gridObjs[upgrade.X, upgrade.Y];
                if (grid != null)
                    grid.ShowSmoke(uiSortingOrder, upgrade.Quality);
            }
        }

        // 重开会停止全部协程 因此同步恢复Grid特效的初始状态
        private void ResetGridMergeEffects()
        {
            if (gridObjs == null)
                return;

            for (int x = 0; x < xColumn; x++)
            {
                for (int y = 0; y < yRow; y++)
                {
                    if (gridObjs[x, y] != null)
                        gridObjs[x, y].ResetEffects();
                }
            }
        }

        // 先确定每组的最终落点与升级数据 供预载和吸入共用
        private List<UpgradeSpawn> PlanUpgrades(
            List<MatchGroup> groups,
            GameSweet preferredFirst,
            GameSweet preferredSecond)
        {
            List<UpgradeSpawn> upgrades = new List<UpgradeSpawn>(groups.Count);

            for (int i = 0; i < groups.Count; i++)
            {
                MatchGroup group = groups[i];
                GameSweet anchorSweet = GetAnchorSweet(group, preferredFirst, preferredSecond);
                if (!TryGetNextHeroMergeCfg(anchorSweet.SweetHeroComponent.HeroId, out HeroMergeCfg nextCfg))
                {
                    continue;
                }

                // 匹配组由扫描阶段保证只含普通棋子
                int inheritedStar = 0;
                for (int sweetIndex = 0; sweetIndex < group.Sweets.Count; sweetIndex++)
                {
                    GameSweet materialSweet = group.Sweets[sweetIndex];
                    inheritedStar += materialSweet.SweetHeroComponent.Star;
                }

                int mergeBonusStar = Mathf.Max(0, group.Sweets.Count - BaseMergeStarCount);
                int resultStar = Mathf.Min(maxStar, inheritedStar + mergeBonusStar);
                upgrades.Add(new UpgradeSpawn
                {
                    Group = group,
                    AnchorSweet = anchorSweet,
                    X = anchorSweet.X,
                    Y = anchorSweet.Y,
                    HeroId = nextCfg.Id,
                    Quality = nextCfg.Quality,
                    Star = resultStar
                });

            }

            return upgrades;
        }

        // 吸入完成后统一清除本轮参与合成的棋子与相邻障碍
        private void ResolveGroups(List<UpgradeSpawn> upgrades)
        {
            HashSet<GameSweet> clearSet = new HashSet<GameSweet>();
            for (int i = 0; i < upgrades.Count; i++)
            {
                List<GameSweet> groupSweets = upgrades[i].Group.Sweets;
                for (int sweetIndex = 0; sweetIndex < groupSweets.Count; sweetIndex++)
                {
                    GameSweet sweet = groupSweets[sweetIndex];
                    clearSet.Add(sweet);
                    AddAdjacentBarriers(clearSet, sweet.X, sweet.Y);
                }
            }

            foreach (GameSweet sweet in clearSet)
            {
                ClearSweet(sweet);
            }
        }

        // 选择交换落点或形状中心作为升级锚点
        private GameSweet GetAnchorSweet(
            MatchGroup group,
            GameSweet preferredFirst,
            GameSweet preferredSecond)
        {
            if (preferredFirst != null && group.Sweets.Contains(preferredFirst))
            {
                return preferredFirst;
            }

            if (preferredSecond != null && group.Sweets.Contains(preferredSecond))
            {
                return preferredSecond;
            }

            for (int i = 0; i < group.Sweets.Count; i++)
            {
                GameSweet sweet = group.Sweets[i];
                if (sweet.X == group.AnchorX && sweet.Y == group.AnchorY)
                {
                    return sweet;
                }
            }

            return group.Sweets[0];
        }

        // 高亮期间预载新英雄 防止吸入结束后等待Spine资源
        private List<GameSweet> StageUpgrades(List<UpgradeSpawn> upgrades)
        {
            List<GameSweet> stagedSweets = new List<GameSweet>(upgrades.Count);
            if (!sweetPrefabDict.TryGetValue(SweetsType.Normal, out GameObject prefab) || prefab == null)
            {
                Debug.LogError("Match3缺少Normal英雄预设体", this);
                for (int i = 0; i < upgrades.Count; i++)
                    stagedSweets.Add(null);
                return stagedSweets;
            }

            for (int i = 0; i < upgrades.Count; i++)
            {
                UpgradeSpawn upgrade = upgrades[i];
                GameObject clone = Instantiate(prefab);
                clone.name = $"gem_obj{upgrade.X + upgrade.Y * xColumn + 1}_upgrade_preview";
                clone.transform.SetParent(sweetsContainer, false);
                clone.transform.localPosition = ChangePosVirtualToReal(upgrade.X, upgrade.Y);
                GameSweet stagedSweet = clone.GetComponent<GameSweet>();
                if (stagedSweet == null || stagedSweet.SweetHeroComponent == null)
                {
                    Debug.LogError("Match3升级预载缺少GameSweet或SweetHero组件", clone);
                    Destroy(clone);
                    stagedSweets.Add(null);
                    continue;
                }

                stagedSweet.Init(upgrade.X, upgrade.Y, SweetsType.Normal);
                clone.transform.localScale = Vector3.zero;
                stagedSweet.SweetHeroComponent.SetHeroData(upgrade.HeroId, upgrade.Star);
                stagedUpgradeSweets.Add(stagedSweet);
                stagedSweets.Add(stagedSweet);
            }

            return stagedSweets;
        }

        // 等待已预载英雄可见 最长等待由资源加载上限控制
        private IEnumerator WaitForStagedUpgrades(List<GameSweet> stagedSweets)
        {
            float waited = 0f;
            while (waited < UpgradePopReadyTimeout)
            {
                bool allReady = true;
                for (int i = 0; i < stagedSweets.Count; i++)
                {
                    GameSweet sweet = stagedSweets[i];
                    if (sweet != null && !sweet.SweetHeroComponent.IsSpineReady)
                    {
                        allReady = false;
                        break;
                    }
                }

                if (allReady)
                    yield break;
                waited += Time.unscaledDeltaTime;
                yield return null;
            }
        }

        // 中断本轮结算时释放尚未交给棋盘的预载英雄
        private void ResetStagedUpgrades()
        {
            for (int i = 0; i < stagedUpgradeSweets.Count; i++)
            {
                GameSweet sweet = stagedUpgradeSweets[i];
                if (sweet != null)
                {
                    sweet.gameObject.SetActive(false);
                    Destroy(sweet.gameObject);
                }
            }
            stagedUpgradeSweets.Clear();
        }

        // 吸入结束后直接用已预载英雄替换落点英雄
        private void CreateUpgrades(List<UpgradeSpawn> upgrades, List<GameSweet> stagedSweets)
        {
            for (int i = 0; i < upgrades.Count; i++)
            {
                UpgradeSpawn upgrade = upgrades[i];
                if (sweets[upgrade.X, upgrade.Y] == null)
                {
                    GameSweet upgradedSweet = stagedSweets[i];
                    if (upgradedSweet != null)
                    {
                        stagedUpgradeSweets.Remove(upgradedSweet);
                        sweets[upgrade.X, upgrade.Y] = upgradedSweet;
                        upgradedSweet.name = $"gem_obj{upgrade.X + upgrade.Y * xColumn + 1}";
                    }
                    else
                        upgradedSweet = CreateNormalSweet(upgrade.X, upgrade.Y, upgrade.HeroId, upgrade.Star);

                    if (upgradedSweet != null)
                    {
                        ManagerCenter.SoundMgr.PlayEffect(SoundEffectConst.Match3);
                        if (upgradedSweet.SweetHeroComponent != null && upgradedSweet.SweetHeroComponent.IsSpineReady)
                            PlayUpgradePop(upgradedSweet.transform);
                        else
                            StartCoroutine(PlayUpgradePopWhenReady(upgradedSweet));
                    }
                }
                else if (stagedSweets[i] != null)
                {
                    GameSweet unusedSweet = stagedSweets[i];
                    stagedUpgradeSweets.Remove(unusedSweet);
                    unusedSweet.gameObject.SetActive(false);
                    Destroy(unusedSweet.gameObject);
                }
            }

            RefreshSweetSiblingOrder();
            RefreshGridQualities();
        }

        // Spine异步加载完成后再播放 防止缩放发生在英雄不可见时
        private IEnumerator PlayUpgradePopWhenReady(GameSweet sweet)
        {
            float waited = 0f;
            while (isActiveAndEnabled && sweet != null && sweet.GetSweetsType == SweetsType.Normal
                   && sweet.SweetHeroComponent != null && !sweet.SweetHeroComponent.IsSpineReady
                   && waited < UpgradePopReadyTimeout)
            {
                waited += Time.unscaledDeltaTime;
                yield return null;
            }

            if (isActiveAndEnabled && sweet != null && sweet.GetSweetsType == SweetsType.Normal
                && sweet.SweetHeroComponent != null && sweet.SweetHeroComponent.IsSpineReady)
                PlayUpgradePop(sweet.transform);
            else if (sweet != null && sweet.GetSweetsType == SweetsType.Normal)
                sweet.transform.localScale = Vector3.one;
        }

        // 新英雄承接落点峰值缩放 再回缩和弹回正常尺寸
        private void PlayUpgradePop(Transform sweetTransform)
        {
            if (sweetTransform == null)
                return;

            if (upgradePopTweens.TryGetValue(sweetTransform, out Sequence previousTween))
                previousTween.Kill(false);

            sweetTransform.localScale = Vector3.one * UpgradePopPeakScale;
            Sequence sequence = DOTween.Sequence();
            sequence.Append(sweetTransform.DOScale(Vector3.one * UpgradePopCompressScale, UpgradePopCompressDuration)
                .SetEase(Ease.InCubic));
            sequence.Append(sweetTransform.DOScale(Vector3.one, UpgradePopSettleDuration)
                .SetEase(Ease.OutBack));
            sequence.SetLink(sweetTransform.gameObject, LinkBehaviour.KillOnDestroy);
            sequence.OnComplete(() =>
            {
                if (sweetTransform != null)
                    sweetTransform.localScale = Vector3.one;
            });
            sequence.OnKill(() =>
            {
                // Tween可能被重开或生命周期中断 主动恢复棋子根节点标准缩放
                if (sweetTransform != null)
                    sweetTransform.localScale = Vector3.one;
                upgradePopTweens.Remove(sweetTransform);
            });
            upgradePopTweens[sweetTransform] = sequence;
        }

        // 棋盘流程中断时恢复所有未完成回弹的英雄尺寸
        private void ResetUpgradePops()
        {
            if (upgradePopTweens.Count == 0)
                return;

            List<KeyValuePair<Transform, Sequence>> activeTweens = new List<KeyValuePair<Transform, Sequence>>(upgradePopTweens);
            for (int i = 0; i < activeTweens.Count; i++)
            {
                KeyValuePair<Transform, Sequence> pair = activeTweens[i];
                pair.Value.Kill(false);
                Transform sweetTransform = pair.Key;
                if (sweetTransform != null)
                    sweetTransform.localScale = Vector3.one;
            }
            upgradePopTweens.Clear();
        }

        // 把匹配甜品相邻的障碍加入消除集合
        private void AddAdjacentBarriers(HashSet<GameSweet> clearSet, int x, int y)
        {
            AddBarrier(clearSet, x - 1, y);
            AddBarrier(clearSet, x + 1, y);
            AddBarrier(clearSet, x, y - 1);
            AddBarrier(clearSet, x, y + 1);
        }

        // 检查指定坐标并加入障碍甜品
        private void AddBarrier(HashSet<GameSweet> clearSet, int x, int y)
        {
            if (!IsInsideBoard(x, y))
            {
                return;
            }

            GameSweet sweet = sweets[x, y];
            if (IsBarrier(sweet))
            {
                clearSet.Add(sweet);
            }
        }

        // 吸入完成后立即隐藏旧英雄并清空棋盘引用
        private void ClearSweet(GameSweet sweet)
        {
            int x = sweet.X;
            int y = sweet.Y;
            sweets[x, y] = null;
            RefreshGridQuality(x, y);

            sweet.Init(x, y, SweetsType.Empty);
            sweet.gameObject.SetActive(false);
            DestroySweetImmediately(sweet);
        }

        // 收集当前棋盘支持的直线L形T形和十字匹配组
        private List<MatchGroup> CollectValidMatchGroups()
        {
            int[,] horizontalRunIds = new int[xColumn, yRow];
            int[,] verticalRunIds = new int[xColumn, yRow];
            for (int x = 0; x < xColumn; x++)
            {
                for (int y = 0; y < yRow; y++)
                {
                    horizontalRunIds[x, y] = -1;
                    verticalRunIds[x, y] = -1;
                }
            }

            List<MatchRun> runs = new List<MatchRun>();
            CollectHorizontalRuns(runs, horizontalRunIds);
            CollectVerticalRuns(runs, verticalRunIds);
            if (runs.Count == 0)
            {
                return new List<MatchGroup>(0);
            }

            int[] parents = new int[runs.Count];
            for (int i = 0; i < parents.Length; i++)
            {
                parents[i] = i;
            }

            for (int x = 0; x < xColumn; x++)
            {
                for (int y = 0; y < yRow; y++)
                {
                    int horizontalId = horizontalRunIds[x, y];
                    int verticalId = verticalRunIds[x, y];
                    if (horizontalId >= 0 && verticalId >= 0)
                    {
                        Union(parents, horizontalId, verticalId);
                    }
                }
            }

            Dictionary<int, List<int>> componentRunIds = new Dictionary<int, List<int>>();
            for (int i = 0; i < runs.Count; i++)
            {
                int root = FindRoot(parents, i);
                if (!componentRunIds.TryGetValue(root, out List<int> ids))
                {
                    ids = new List<int>(2);
                    componentRunIds.Add(root, ids);
                }

                ids.Add(i);
            }

            List<MatchGroup> groups = new List<MatchGroup>(componentRunIds.Count);
            foreach (List<int> runIds in componentRunIds.Values)
            {
                if (TryCreateSupportedGroup(runs, runIds, out MatchGroup group))
                {
                    groups.Add(group);
                }
            }

            return groups;
        }

        // 收集所有达到匹配数量的横向直线
        private void CollectHorizontalRuns(List<MatchRun> runs, int[,] runIds)
        {
            for (int y = 0; y < yRow; y++)
            {
                int x = 0;
                while (x < xColumn)
                {
                    GameSweet startSweet = sweets[x, y];
                    if (!IsNormalSweet(startSweet)
                        || !CanMergeHero(startSweet.SweetHeroComponent.HeroId))
                    {
                        x++;
                        continue;
                    }

                    int heroId = startSweet.SweetHeroComponent.HeroId;
                    int start = x;
                    x++;
                    while (x < xColumn && HasHeroId(sweets[x, y], heroId))
                    {
                        x++;
                    }

                    int end = x - 1;
                    if (end - start + 1 < matchCount)
                    {
                        continue;
                    }

                    int runId = runs.Count;
                    runs.Add(new MatchRun
                    {
                        Horizontal = true,
                        FixedIndex = y,
                        StartIndex = start,
                        EndIndex = end
                    });

                    for (int runX = start; runX <= end; runX++)
                    {
                        runIds[runX, y] = runId;
                    }
                }
            }
        }

        // 收集所有达到匹配数量的纵向直线
        private void CollectVerticalRuns(List<MatchRun> runs, int[,] runIds)
        {
            for (int x = 0; x < xColumn; x++)
            {
                int y = 0;
                while (y < yRow)
                {
                    GameSweet startSweet = sweets[x, y];
                    if (!IsNormalSweet(startSweet)
                        || !CanMergeHero(startSweet.SweetHeroComponent.HeroId))
                    {
                        y++;
                        continue;
                    }

                    int heroId = startSweet.SweetHeroComponent.HeroId;
                    int start = y;
                    y++;
                    while (y < yRow && HasHeroId(sweets[x, y], heroId))
                    {
                        y++;
                    }

                    int end = y - 1;
                    if (end - start + 1 < matchCount)
                    {
                        continue;
                    }

                    int runId = runs.Count;
                    runs.Add(new MatchRun
                    {
                        Horizontal = false,
                        FixedIndex = x,
                        StartIndex = start,
                        EndIndex = end
                    });

                    for (int runY = start; runY <= end; runY++)
                    {
                        runIds[x, runY] = runId;
                    }
                }
            }
        }

        // 把相交的有效直线合并为一个匹配组
        private bool TryCreateSupportedGroup(
            List<MatchRun> runs,
            List<int> runIds,
            out MatchGroup group)
        {
            group = null;
            if (runs == null || runIds == null || runIds.Count == 0)
                return false;

            MatchRun first = runs[runIds[0]];
            int midpoint = (first.StartIndex + first.EndIndex) / 2;
            group = new MatchGroup
            {
                AnchorX = first.Horizontal ? midpoint : first.FixedIndex,
                AnchorY = first.Horizontal ? first.FixedIndex : midpoint
            };

            // 并查集已保证组内连通 多线不能整组丢弃 交点复用现有去重
            for (int i = 0; i < runIds.Count; i++)
                AddRunSweets(group, runs[runIds[i]]);

            // 选择真实交点 保留双线落点规则并支持多线形状
            for (int i = 1; i < runIds.Count; i++)
            {
                MatchRun other = runs[runIds[i]];
                if (first.Horizontal == other.Horizontal)
                    continue;

                MatchRun horizontal = first.Horizontal ? first : other;
                MatchRun vertical = first.Horizontal ? other : first;
                int x = vertical.FixedIndex;
                int y = horizontal.FixedIndex;
                if (x < horizontal.StartIndex || x > horizontal.EndIndex
                    || y < vertical.StartIndex || y > vertical.EndIndex)
                    continue;

                group.AnchorX = x;
                group.AnchorY = y;
                break;
            }

            return true;
        }

        // 把直线中的甜品去重加入匹配组
        private void AddRunSweets(MatchGroup group, MatchRun run)
        {
            for (int index = run.StartIndex; index <= run.EndIndex; index++)
            {
                int x = run.Horizontal ? index : run.FixedIndex;
                int y = run.Horizontal ? run.FixedIndex : index;
                GameSweet sweet = sweets[x, y];
                if (!group.Sweets.Contains(sweet))
                {
                    group.Sweets.Add(sweet);
                }
            }
        }

        // 查找直线集合的并查集根节点
        private static int FindRoot(int[] parents, int index)
        {
            while (parents[index] != index)
            {
                parents[index] = parents[parents[index]];
                index = parents[index];
            }

            return index;
        }

        // 合并两条在同一坐标相交的直线
        private static void Union(int[] parents, int first, int second)
        {
            int firstRoot = FindRoot(parents, first);
            int secondRoot = FindRoot(parents, second);
            if (firstRoot != secondRoot)
            {
                parents[secondRoot] = firstRoot;
            }
        }

        // 查找当前棋盘上的最优交换消除方案
        public SwapSuggestion FindBestSwap()
        {
            if (!IsBoardState(Match3BoardState.Stable) || !TryFindBestSwapInternal(out SwapSuggestion suggestion))
            {
                return default;
            }

            return suggestion;
        }

        // 获取当前可形成三消的两个建议交换对象
        public bool TryGetSuggestedSwapSweets(out GameSweet firstSweet, out GameSweet secondSweet)
        {
            firstSweet = null;
            secondSweet = null;
            SwapSuggestion suggestion = FindBestSwap();
            if (!suggestion.IsValid)
                return false;

            firstSweet = sweets[suggestion.x1, suggestion.y1];
            secondSweet = sweets[suggestion.x2, suggestion.y2];
            return IsSelectableSweet(firstSweet) && IsSelectableSweet(secondSweet);
        }

        // 创建当前英雄快照后查找最优交换
        private bool TryFindBestSwapInternal(out SwapSuggestion best)
        {
            best = default;
            if (!TryBuildHeroSnapshot())
            {
                return false;
            }

            return TryFindBestSwapOnSnapshot(out best);
        }

        // 遍历快照中的横向和纵向相邻交换
        private bool TryFindBestSwapOnSnapshot(out SwapSuggestion best)
        {
            return CountAvailableSwapsOnSnapshot(out best) > 0;
        }

        // 统计快照中能够形成三消的相邻交换数量
        private int CountAvailableSwapsOnSnapshot(out SwapSuggestion best)
        {
            best = default;
            int availableSwapCount = 0;
            for (int x = 0; x < xColumn; x++)
            {
                for (int y = 0; y < yRow; y++)
                {
                    if (heroSnapshot[x, y] <= 0)
                    {
                        continue;
                    }

                    if (TryEvaluateSwap(x, y, x + 1, y, ref best))
                        availableSwapCount++;
                    if (TryEvaluateSwap(x, y, x, y + 1, ref best))
                        availableSwapCount++;
                }
            }

            return availableSwapCount;
        }

        // 模拟一次交换并更新最优结果
        private bool TryEvaluateSwap(int x1, int y1, int x2, int y2, ref SwapSuggestion best)
        {
            if (!IsInsideBoard(x2, y2)
                || heroSnapshot[x2, y2] <= 0
                || heroSnapshot[x1, y1] == heroSnapshot[x2, y2])
            {
                return false;
            }

            Swap(heroSnapshot, x1, y1, x2, y2);
            int count = CountValidSwapMatches(heroSnapshot, x1, y1, x2, y2);
            if (count > best.eliminateCount)
            {
                best = new SwapSuggestion
                {
                    x1 = x1,
                    y1 = y1,
                    x2 = x2,
                    y2 = y2,
                    eliminateCount = count
                };
            }

            Swap(heroSnapshot, x1, y1, x2, y2);
            return count > 0;
        }

        // 统计交换位置能够形成的有效消除数量
        private int CountValidSwapMatches(int[,] heroIds, int x1, int y1, int x2, int y2)
        {
            ClearMatchScratch();
            MarkSupportedShapeAt(heroIds, x1, y1, matchScratch);
            MarkSupportedShapeAt(heroIds, x2, y2, matchScratch);

            // 从交换触发的直线扩展到所有相交直线 与实际连通组结算保持一致
            bool expanded;
            do
            {
                expanded = false;
                for (int x = 0; x < xColumn; x++)
                {
                    for (int y = 0; y < yRow; y++)
                    {
                        if (matchScratch[x, y]
                            && MarkSupportedShapeAt(heroIds, x, y, matchScratch))
                            expanded = true;
                    }
                }
            } while (expanded);

            int count = 0;
            for (int x = 0; x < xColumn; x++)
            {
                for (int y = 0; y < yRow; y++)
                {
                    if (matchScratch[x, y])
                    {
                        count++;
                    }
                }
            }

            return count;
        }

        // 标记经过指定位置的有效直线 返回是否新增标记以控制连通扩展终止
        private bool MarkSupportedShapeAt(int[,] heroIds, int x, int y, bool[,] marked)
        {
            int heroId = heroIds[x, y];
            if (heroId <= 0 || !CanMergeHero(heroId))
            {
                return false;
            }

            int left = CountSameHero(heroIds, x, y, -1, 0, heroId);
            int right = CountSameHero(heroIds, x, y, 1, 0, heroId);
            int down = CountSameHero(heroIds, x, y, 0, -1, heroId);
            int up = CountSameHero(heroIds, x, y, 0, 1, heroId);
            bool horizontalMatch = left + right + 1 >= matchCount;
            bool verticalMatch = down + up + 1 >= matchCount;
            if (!horizontalMatch && !verticalMatch)
            {
                return false;
            }

            bool changed = false;
            if (horizontalMatch)
            {
                for (int currentX = x - left; currentX <= x + right; currentX++)
                {
                    if (!marked[currentX, y])
                        changed = true;
                    marked[currentX, y] = true;
                }
            }

            if (verticalMatch)
            {
                for (int currentY = y - down; currentY <= y + up; currentY++)
                {
                    if (!marked[x, currentY])
                        changed = true;
                    marked[x, currentY] = true;
                }
            }

            return changed;
        }

        // 沿指定方向统计连续的相同英雄
        private int CountSameHero(int[,] heroIds, int x, int y, int stepX, int stepY, int heroId)
        {
            int count = 0;
            int currentX = x + stepX;
            int currentY = y + stepY;
            while (IsInsideBoard(currentX, currentY) && heroIds[currentX, currentY] == heroId)
            {
                count++;
                currentX += stepX;
                currentY += stepY;
            }

            return count;
        }

        // 把当前棋盘英雄ID写入复用快照
        private bool TryBuildHeroSnapshot()
        {
            EnsureSnapshotCapacity();
            bool hasSweet = false;
            for (int x = 0; x < xColumn; x++)
            {
                for (int y = 0; y < yRow; y++)
                {
                    GameSweet sweet = sweets[x, y];
                    if (IsNormalSweet(sweet))
                    {
                        heroSnapshot[x, y] = sweet.SweetHeroComponent.HeroId;
                        starSnapshot[x, y] = sweet.SweetHeroComponent.Star;
                        hasSweet = true;
                    }
                    else
                    {
                        heroSnapshot[x, y] = -1;
                        starSnapshot[x, y] = 0;
                    }
                }
            }

            return hasSweet;
        }

        // 保证快照尺寸和当前棋盘一致
        private void EnsureSnapshotCapacity()
        {
            if (heroSnapshot == null
                || heroSnapshot.GetLength(0) != xColumn
                || heroSnapshot.GetLength(1) != yRow)
            {
                heroSnapshot = new int[xColumn, yRow];
                starSnapshot = new int[xColumn, yRow];
                matchScratch = new bool[xColumn, yRow];
            }
        }

        // 清空交换模拟使用的匹配标记
        private void ClearMatchScratch()
        {
            for (int x = 0; x < xColumn; x++)
            {
                for (int y = 0; y < yRow; y++)
                {
                    matchScratch[x, y] = false;
                }
            }
        }

        // 交换快照中的两个英雄ID
        private static void Swap(int[,] grid, int x1, int y1, int x2, int y2)
        {
            int temp = grid[x1, y1];
            grid[x1, y1] = grid[x2, y2];
            grid[x2, y2] = temp;
        }

        // 仅重排当前棋子并选择三消机会最多且不会自动合成的候选
        private IEnumerator ShuffleBoardRoutine()
        {
            if (!ChangeBoardState(Match3BoardState.Shuffling))
                yield break;
            EnsureSnapshotCapacity();
            BoardHeroData[] heroData = CollectCurrentHeroData();
            if (heroData.Length == 0)
            {
                Debug.LogError("Match3洗牌时没有可移动甜品");
                ChangeBoardState(Match3BoardState.Invalid);
                yield break;
            }

            BoardHeroData[] bestHeroData = new BoardHeroData[heroData.Length];
            int bestAvailableSwapCount = 0;
            int bestEliminateCount = 0;
            for (int attempt = 0; attempt < MaxShuffleAttempts; attempt++)
            {
                ShuffleHeroData(heroData);
                WriteHeroDataToSnapshot(heroData);
                if (SnapshotContainsStraightMatch())
                    continue;

                int availableSwapCount = CountAvailableSwapsOnSnapshot(out SwapSuggestion bestSwap);
                if (availableSwapCount == 0
                    || availableSwapCount < bestAvailableSwapCount
                    || (availableSwapCount == bestAvailableSwapCount
                        && bestSwap.eliminateCount <= bestEliminateCount))
                    continue;

                System.Array.Copy(heroData, bestHeroData, heroData.Length);
                bestAvailableSwapCount = availableSwapCount;
                bestEliminateCount = bestSwap.eliminateCount;
            }

            if (bestAvailableSwapCount == 0)
            {
                Debug.LogError("Match3当前英雄组合无法在保持棋子不变时重排出可解棋盘");
                ChangeBoardState(Match3BoardState.Invalid);
                yield break;
            }

            WriteHeroDataToSnapshot(bestHeroData);            
            ResetUpgradePops();
            BeginDeadlockRefreshPresentation();
            yield return WaitForDeadlockRefreshDelay();
            yield return AnimateDeadlockGatherRoutine();
            ApplyHeroSnapshot();
            if (!IsCurrentBoardReadyForInput())
            {
                Debug.LogError("Match3死局刷新结果不满足可操作棋盘约束");
                EndDeadlockRefreshPresentation();
                ChangeBoardState(Match3BoardState.Invalid);
                yield break;
            }
            yield return AnimateDeadlockScatterRoutine();
            EndDeadlockRefreshPresentation();
        }

        // 等待玩家看清死局提示后再开始刷新表现
        private IEnumerator WaitForDeadlockRefreshDelay()
        {
            float duration = Mathf.Max(0f, deadlockRefreshDelay);
            float endTime = Time.realtimeSinceStartup + duration;
            while (Time.realtimeSinceStartup < endTime)
                yield return null;
        }

        // 使用基础英雄回溯搜索无现成三连且存在有效交换的棋盘
        private bool TryBuildSolvableBaseSnapshot()
        {
            for (int x = 0; x < xColumn; x++)
            {
                for (int y = 0; y < yRow; y++)
                {
                    heroSnapshot[x, y] = IsNormalSweet(sweets[x, y]) ? 0 : -1;
                    starSnapshot[x, y] = 0;
                }
            }

            int visitedNodes = 0;
            return TryFillSolvableBaseSnapshot(0, ref visitedNodes);
        }

        // 检查当前棋盘没有现成合成且至少存在一次合法交换
        private bool IsCurrentBoardReadyForInput()
        {
            return TryBuildHeroSnapshot() && IsSnapshotReadyForInput();
        }

        // 检查快照没有现成合成且至少存在一次合法交换
        private bool IsSnapshotReadyForInput()
        {
            return !SnapshotContainsStraightMatch() && TryFindBestSwapOnSnapshot(out _);
        }

        // 按行逐格填充并在形成直线前提前剪枝
        private bool TryFillSolvableBaseSnapshot(int cellIndex, ref int visitedNodes)
        {
            if (visitedNodes++ >= MaxSolvableSearchNodes)
                return false;
            if (cellIndex >= xColumn * yRow)
                return IsSnapshotReadyForInput();

            int x = cellIndex % xColumn;
            int y = cellIndex / xColumn;
            if (!IsNormalSweet(sweets[x, y]))
                return TryFillSolvableBaseSnapshot(cellIndex + 1, ref visitedNodes);

            int firstHeroIndex = Random.Range(0, InitialHeroIds.Count);
            for (int offset = 0; offset < InitialHeroIds.Count; offset++)
            {
                int heroId = InitialHeroIds[(firstHeroIndex + offset) % InitialHeroIds.Count];
                heroSnapshot[x, y] = heroId;
                starSnapshot[x, y] = 0;
                if (CanPlaceSnapshotHero(x, y, heroId)
                    && TryFillSolvableBaseSnapshot(cellIndex + 1, ref visitedNodes))
                    return true;
            }

            heroSnapshot[x, y] = 0;
            return false;
        }

        // 检查当前格向左和向下是否会形成不允许的直线
        private bool CanPlaceSnapshotHero(int x, int y, int heroId)
        {
            bool horizontalMatch = x >= matchCount - 1;
            for (int offset = 1; horizontalMatch && offset < matchCount; offset++)
                horizontalMatch = heroSnapshot[x - offset, y] == heroId;
            if (horizontalMatch)
                return false;

            bool verticalMatch = y >= matchCount - 1;
            for (int offset = 1; verticalMatch && offset < matchCount; offset++)
                verticalMatch = heroSnapshot[x, y - offset] == heroId;
            return !verticalMatch;
        }

        // 缓存死局刷新对象并通知界面显示提示
        private void BeginDeadlockRefreshPresentation()
        {
            int sweetCount = 0;
            for (int x = 0; x < xColumn; x++)
            {
                for (int y = 0; y < yRow; y++)
                {
                    if (sweets[x, y] != null && sweets[x, y].gameObject.activeInHierarchy)
                        sweetCount++;
                }
            }

            deadlockAnimatedSweets = new GameSweet[sweetCount];
            deadlockOriginalPositions = new Vector3[sweetCount];
            deadlockOriginalScales = new Vector3[sweetCount];
            deadlockOriginalEulerAngles = new Vector3[sweetCount];
            deadlockGatherCenter = Vector3.zero;
            int index = 0;
            for (int x = 0; x < xColumn; x++)
            {
                for (int y = 0; y < yRow; y++)
                {
                    GameSweet sweet = sweets[x, y];
                    if (sweet == null || !sweet.gameObject.activeInHierarchy)
                        continue;
                    deadlockAnimatedSweets[index] = sweet;
                    deadlockOriginalPositions[index] = sweet.transform.localPosition;
                    deadlockOriginalScales[index] = sweet.transform.localScale;
                    deadlockOriginalEulerAngles[index] = sweet.transform.localEulerAngles;
                    deadlockGatherCenter += deadlockOriginalPositions[index];
                    index++;
                }
            }
            if (sweetCount > 0)
                deadlockGatherCenter /= sweetCount;

            deadlockRefreshPresentationActive = true;
            DeadlockRefreshStateChanged?.Invoke(true);
        }

        // 播放全部棋子向棋盘中心聚拢并缩小的动画
        private IEnumerator AnimateDeadlockGatherRoutine()
        {
            if (!deadlockRefreshPresentationActive)
                yield break;

            float duration = Mathf.Max(0.05f, deadlockGatherDuration);
            float gatherScale = Mathf.Clamp(deadlockGatherScale, 0.05f, 1f);
            float gatherRotation = Mathf.Max(0f, deadlockScatterRotation) * 0.25f;
            for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                float normalizedTime = Mathf.Clamp01(elapsed / duration);
                float easedTime = normalizedTime * normalizedTime * (3f - 2f * normalizedTime);
                for (int i = 0; i < deadlockAnimatedSweets.Length; i++)
                {
                    GameSweet sweet = deadlockAnimatedSweets[i];
                    if (sweet == null)
                        continue;

                    float rotationDirection = (i & 1) == 0 ? 1f : -1f;
                    Vector3 gatheredScale = deadlockOriginalScales[i] * gatherScale;
                    sweet.transform.localPosition = Vector3.LerpUnclamped(
                        deadlockOriginalPositions[i],
                        deadlockGatherCenter,
                        easedTime);
                    sweet.transform.localScale = Vector3.LerpUnclamped(
                        deadlockOriginalScales[i],
                        gatheredScale,
                        easedTime);
                    sweet.transform.localEulerAngles = deadlockOriginalEulerAngles[i]
                                                         + Vector3.forward * (rotationDirection * gatherRotation * easedTime);
                }
                yield return null;
            }

            for (int i = 0; i < deadlockAnimatedSweets.Length; i++)
            {
                GameSweet sweet = deadlockAnimatedSweets[i];
                if (sweet == null)
                    continue;

                float rotationDirection = (i & 1) == 0 ? 1f : -1f;
                sweet.transform.localPosition = deadlockGatherCenter;
                sweet.transform.localScale = deadlockOriginalScales[i] * gatherScale;
                sweet.transform.localEulerAngles = deadlockOriginalEulerAngles[i]
                                                     + Vector3.forward * (rotationDirection * gatherRotation);
            }
        }

        // 播放聚拢棋子沿交错弧线旋转飞散并回到逻辑格的动画
        private IEnumerator AnimateDeadlockScatterRoutine()
        {
            if (!deadlockRefreshPresentationActive)
                yield break;

            float duration = Mathf.Max(0.05f, deadlockScatterDuration);
            float gatherScale = Mathf.Clamp(deadlockGatherScale, 0.05f, 1f);
            float arcHeight = Mathf.Max(0f, deadlockScatterArcHeight);
            float totalRotation = Mathf.Max(0f, deadlockScatterRotation);
            float gatherRotation = totalRotation * 0.25f;
            for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                float normalizedTime = Mathf.Clamp01(elapsed / duration);
                float easedTime = 1f - Mathf.Pow(1f - normalizedTime, 3f);
                float arcTime = Mathf.Sin(normalizedTime * Mathf.PI);
                float scaleTime = easedTime + arcTime * 0.12f;
                for (int i = 0; i < deadlockAnimatedSweets.Length; i++)
                {
                    GameSweet sweet = deadlockAnimatedSweets[i];
                    if (sweet == null)
                        continue;

                    float rotationDirection = (i & 1) == 0 ? 1f : -1f;
                    Vector3 targetPosition = deadlockOriginalPositions[i];
                    Vector3 travelDirection = targetPosition - deadlockGatherCenter;
                    Vector3 arcDirection = new Vector3(-travelDirection.y, travelDirection.x, 0f);
                    if (arcDirection.sqrMagnitude > 0.001f)
                        arcDirection.Normalize();
                    else
                        arcDirection = Vector3.right;

                    Vector3 arcOffset = arcDirection * (rotationDirection * arcHeight * arcTime);
                    Vector3 gatheredScale = deadlockOriginalScales[i] * gatherScale;
                    float rotation = Mathf.LerpUnclamped(gatherRotation, totalRotation, easedTime);
                    sweet.transform.localPosition = Vector3.LerpUnclamped(deadlockGatherCenter, targetPosition, easedTime) + arcOffset;
                    sweet.transform.localScale = Vector3.LerpUnclamped(gatheredScale, deadlockOriginalScales[i], scaleTime);
                    sweet.transform.localEulerAngles = deadlockOriginalEulerAngles[i] + Vector3.forward * (rotationDirection * rotation);
                }
                yield return null;
            }

            for (int i = 0; i < deadlockAnimatedSweets.Length; i++)
            {
                GameSweet sweet = deadlockAnimatedSweets[i];
                if (sweet == null)
                    continue;

                sweet.transform.localPosition = deadlockOriginalPositions[i];
                sweet.transform.localScale = deadlockOriginalScales[i];
                sweet.transform.localEulerAngles = deadlockOriginalEulerAngles[i];
            }
        }

        // 结束死局刷新表现并恢复所有对象到逻辑格位置
        private void EndDeadlockRefreshPresentation()
        {
            if (!deadlockRefreshPresentationActive)
                return;

            for (int i = 0; i < deadlockAnimatedSweets.Length; i++)
            {
                GameSweet sweet = deadlockAnimatedSweets[i];
                if (sweet != null)
                {
                    sweet.transform.localPosition = deadlockOriginalPositions[i];
                    sweet.transform.localScale = deadlockOriginalScales[i];
                    sweet.transform.localEulerAngles = deadlockOriginalEulerAngles[i];
                }
            }

            deadlockRefreshPresentationActive = false;
            deadlockAnimatedSweets = null;
            deadlockOriginalPositions = null;
            deadlockOriginalScales = null;
            deadlockOriginalEulerAngles = null;
            deadlockGatherCenter = Vector3.zero;
            DeadlockRefreshStateChanged?.Invoke(false);
        }

        // 收集当前普通甜品的英雄配置和星级
        private BoardHeroData[] CollectCurrentHeroData()
        {
            List<BoardHeroData> data = new List<BoardHeroData>(xColumn * yRow);
            for (int y = 0; y < yRow; y++)
            {
                for (int x = 0; x < xColumn; x++)
                {
                    GameSweet sweet = sweets[x, y];
                    if (IsNormalSweet(sweet))
                    {
                        data.Add(new BoardHeroData
                        {
                            HeroId = sweet.SweetHeroComponent.HeroId,
                            Star = sweet.SweetHeroComponent.Star
                        });
                    }
                }
            }

            return data.ToArray();
        }

        // 使用Fisher-Yates算法整体打乱英雄配置和星级
        private static void ShuffleHeroData(BoardHeroData[] data)
        {
            for (int i = data.Length - 1; i > 0; i--)
            {
                int swapIndex = Random.Range(0, i + 1);
                BoardHeroData temp = data[i];
                data[i] = data[swapIndex];
                data[swapIndex] = temp;
            }
        }

        // 按棋盘顺序把英雄配置和星级写入快照
        private void WriteHeroDataToSnapshot(BoardHeroData[] data)
        {
            int index = 0;
            for (int y = 0; y < yRow; y++)
            {
                for (int x = 0; x < xColumn; x++)
                {
                    if (IsNormalSweet(sweets[x, y]))
                    {
                        BoardHeroData heroData = data[index++];
                        heroSnapshot[x, y] = heroData.HeroId;
                        starSnapshot[x, y] = heroData.Star;
                    }
                    else
                    {
                        heroSnapshot[x, y] = -1;
                        starSnapshot[x, y] = 0;
                    }
                }
            }
        }

        // 检查快照是否包含初始化时不允许保留的直线
        private bool SnapshotContainsStraightMatch()
        {
            for (int x = 0; x < xColumn; x++)
            {
                for (int y = 0; y < yRow; y++)
                {
                    int heroId = heroSnapshot[x, y];
                    if (heroId <= 0 || !CanMergeHero(heroId))
                    {
                        continue;
                    }

                    int horizontalCount = 1 + CountSameHero(heroSnapshot, x, y, -1, 0, heroId)
                                                + CountSameHero(heroSnapshot, x, y, 1, 0, heroId);
                    int verticalCount = 1 + CountSameHero(heroSnapshot, x, y, 0, -1, heroId)
                                              + CountSameHero(heroSnapshot, x, y, 0, 1, heroId);
                    if (horizontalCount >= matchCount || verticalCount >= matchCount)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // 把洗牌后的英雄配置和星级应用到当前甜品
        private void ApplyHeroSnapshot()
        {
            for (int x = 0; x < xColumn; x++)
            {
                for (int y = 0; y < yRow; y++)
                {
                    GameSweet sweet = sweets[x, y];
                    if (IsNormalSweet(sweet) && heroSnapshot[x, y] > 0)
                    {
                        sweet.SweetHeroComponent.SetHeroData(heroSnapshot[x, y], starSnapshot[x, y]);
                    }
                }
            }

            RefreshGridQualities();
        }

        // 停止棋盘协程并关闭玩家操作
        public void GameOver()
        {
            SetGetUserMoveSweet = false;
            ChangeBoardState(Match3BoardState.GameOver);
            EndDeadlockRefreshPresentation();
            StopAllCoroutines();
            ResetMergeGather();
            ResetStagedUpgrades();
            ResetUpgradePops();
            ResetGridMergeEffects();
        }

        // 缓存界面再次打开时按最新挑战响应重建棋盘
        public void PrepareChallengeBoard()
        {
            if (sweetPrefabDict == null || sweetPrefabDict.Count == 0)
                return;

            RestartGame();
        }

        // 清理旧甜品并启动棋盘重建
        public void RestartGame()
        {
            EndDeadlockRefreshPresentation();
            StopAllCoroutines();
            ResetMergeGather();
            ResetStagedUpgrades();
            ResetUpgradePops();
            ResetGridMergeEffects();
            if (!ChangeBoardState(Match3BoardState.Initializing))
                return;
            if (!ResetRemainingMatchSteps())
            {
                ChangeBoardState(Match3BoardState.Invalid);
                return;
            }
            SetGetUserMoveSweet = true;
            ClearSweetContainer();
            sweetSpawnIndex = 0;
            sweets = new GameSweet[xColumn, yRow];
            // 重开棋盘没有旧棋子需要过渡 先恢复Prefab底图
            if (gridObjs != null)
            {
                for (int x = 0; x < xColumn; x++)
                {
                    for (int y = 0; y < yRow; y++)
                    {
                        if (gridObjs[x, y] != null)
                            gridObjs[x, y].RestoreDefault();
                    }
                }
            }
            StartCoroutine(RestartBoardRoutine());
        }

        // 生成可操作的重开棋盘
        private IEnumerator RestartBoardRoutine()
        {
            yield return null;
            if (!GenerateInitialBoard())
            {
                ChangeBoardState(Match3BoardState.Invalid);
                yield break;
            }
            yield return null;

            if (!IsBoardFlowTerminal)
            {
                ChangeBoardState(Match3BoardState.Stable);
            }
        }

        // 清除甜品父节点下的历史实例
        private void ClearSweetContainer()
        {
            if (sweetsContainer == null)
            {
                return;
            }

            for (int i = sweetsContainer.childCount - 1; i >= 0; i--)
            {
                GameObject sweetObject = sweetsContainer.GetChild(i).gameObject;
                sweetObject.name = $"gem_retired_{sweetObject.GetInstanceID()}";
                Destroy(sweetObject);
            }
        }

        // 立即提交甜品销毁请求
        private void DestroySweetImmediately(GameSweet sweet)
        {
            if (sweet != null)
            {
                sweet.gameObject.name = $"gem_retired_{sweet.GetInstanceID()}";
                Destroy(sweet.gameObject);
            }
        }

        // 判断坐标是否处于棋盘范围内
        private bool IsInsideBoard(int x, int y)
        {
            return x >= 0 && x < xColumn && y >= 0 && y < yRow;
        }

        // 判断甜品是否支持下落移动
        private static bool IsMovableSweet(GameSweet sweet)
        {
            return sweet != null
                   && sweet.MoveComponent != null
                   && sweet.GetSweetsType != SweetsType.Empty;
        }

        // 判断甜品是否允许玩家选中
        private static bool IsSelectableSweet(GameSweet sweet)
        {
            return IsNormalSweet(sweet)
                   && sweet.DestroySweetComponent != null
                   && !sweet.DestroySweetComponent.IsClearing;
        }

        // 判断甜品是否为组件完整的普通甜品
        private static bool IsNormalSweet(GameSweet sweet)
        {
            return sweet != null
                   && sweet.GetSweetsType == SweetsType.Normal
                   && sweet.MoveComponent != null
                   && sweet.SweetHeroComponent != null;
        }

        // 判断普通甜品是否使用指定英雄ID
        private static bool HasHeroId(GameSweet sweet, int heroId)
        {
            return IsNormalSweet(sweet) && sweet.SweetHeroComponent.HeroId == heroId;
        }

        // 判断英雄是否存在同名的下一品质配置
        private bool CanMergeHero(int heroMergeId)
        {
            return TryGetNextHeroMergeCfg(heroMergeId, out _);
        }

        // 获取同名英雄的下一品质配置
        private bool TryGetNextHeroMergeCfg(int heroMergeId, out HeroMergeCfg nextCfg)
        {
            nextCfg = null;
            HeroMergeCfgCollection cfgCollection = ConfigCenter.HeroMergeCfgColl;
            HeroMergeCfg currentCfg = cfgCollection?.GetDataById(heroMergeId);
            if (currentCfg == null || currentCfg.Quality >= maxMatchQuality)
                return false;

            int nextCfgId = currentCfg.HeroId * 100 + currentCfg.Quality + 1;
            nextCfg = cfgCollection.GetDataById(nextCfgId);
            return nextCfg != null
                   && nextCfg.HeroId == currentCfg.HeroId
                   && nextCfg.Quality == currentCfg.Quality + 1;
        }

        // 判断甜品是否为障碍
        private static bool IsBarrier(GameSweet sweet)
        {
            return sweet != null && sweet.GetSweetsType == SweetsType.barrier;
        }

        // 获取指定棋盘格的品质底图名用于开发环境诊断
        internal string GetGridQualitySpriteName(int x, int y)
        {
            if (gridObjs == null
                || x < 0 || x >= gridObjs.GetLength(0)
                || y < 0 || y >= gridObjs.GetLength(1))
                return "Null";

            GridObj grid = gridObjs[x, y];
            return grid != null ? grid.QualitySpriteName : "Null";
        }
    }
}
