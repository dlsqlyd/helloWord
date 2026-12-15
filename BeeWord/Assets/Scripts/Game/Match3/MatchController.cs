using SP.Framework;
using UnityEngine.Scripting;
using System.Collections.Generic;
using System.Text;
using BGame.Battle;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using UnityEngine;

namespace Slot.Game.Match3
{
    public class MatchController : BaseController<MatchController>
    {
        // 最大星级配置缺失时使用的安全回退值
        private const int DefaultMaxStar = 10;
        private const int FirstLevelId = 101; // 写死初始棋盘的主线关卡ID 第一章第一关
        private static readonly int[,] FirstLevelBoard = 
        {
            { 201, 201, 301, 101, 201 },
            { 101, 101, 201, 201, 101 },
            { 101, 101, 301, 301, 101 },
            { 301, 301, 101, 301, 201 },
            { 201, 301, 201, 101, 101 },
        };

        // 当前三消战前布阵数据
        private readonly AdventureFormationHeroData[] _formationHeroes = new AdventureFormationHeroData[BattleConst.AdventureFormationSlotCount];
        private bool _stopMatchTips; // 当前三消界面停止交换提示

        public bool ShouldStopMatchTips => _stopMatchTips;

        [Preserve]
        public MatchController() { }
  
        public const string MatchMainUIPath = "prefabs/ui/match/main_match_ui.prefab";    

        public override void InitController()
        {

        }

        public override void ClearController()
        {
            _stopMatchTips = false;
            ClearAdventureFormation();
        }

        public void ResetStopMatchTips()
        {
            _stopMatchTips = false;
        }

        private void HandleStopMatchTips()
        {
            _stopMatchTips = true;
        }

        public void AfterLogin()
        { 
        
        }

        public void OpenMatchMainUI()
        {
            ClearAdventureFormation();
            ManagerCenter.UiMgr.OpenUI<MainMatchUI>(MatchMainUIPath);
        }

        public void CloseMatchMainUI(bool playAni = true)
        {
            ManagerCenter.UiMgr.CloseUI(MatchMainUIPath, playAni);
        }

        // 从配置初始化棋盘规则并构建基础英雄池
        public bool TryPrepareBoardRules(List<int> initialHeroIds, out int maxStar, out int maxMatchQuality)
        {
            maxStar = DefaultMaxStar;
            maxMatchQuality = 5;
            if (initialHeroIds == null)
            {
                Debug.LogError("Match3基础英雄池容器为空");
                return false;
            }

            ConstCfg maxStarCfg = ConfigCenter.ConstCfgColl?.GetDataById((int)ConstCfgId.maxStar);
            if (maxStarCfg == null || maxStarCfg.Value <= 0)
                Debug.LogError($"Match3最大星级配置无效 已回退为{DefaultMaxStar}");
            else
                maxStar = maxStarCfg.Value;

            ConstCfg maxMatchQualityCfg = ConfigCenter.ConstCfgColl?.GetDataById((int)ConstCfgId.maxMatchQuality);
            if (maxMatchQualityCfg == null || maxMatchQualityCfg.Value <= 0)
                Debug.LogError("Match3最大合成品质配置无效 已回退为HeroMerge可用的最高品质");
            else
                maxMatchQuality = maxMatchQualityCfg.Value;

            initialHeroIds.Clear();
            IReadOnlyList<HeroMergeCfg> configs = ConfigCenter.HeroMergeCfgColl?.DataItems;
            if (configs == null || configs.Count == 0)
            {
                Debug.LogError("Match3的HeroMerge配置为空");
                return false;
            }

            for (int i = 0; i < configs.Count; i++)
            {
                HeroMergeCfg cfg = configs[i];
                if (cfg != null && cfg.Quality == 1)
                    initialHeroIds.Add(cfg.Id);
            }

            initialHeroIds.Sort();
            if (initialHeroIds.Count < 2)
            {
                Debug.LogError($"Match3至少需要2个Quality=1的HeroMerge配置 当前数量={initialHeroIds.Count}");
                return false;
            }

            return true;
        }

        // 读取当前主线关卡允许的三消最大步数
        public bool TryGetCurrentLevelMatchSteps(out int matchSteps)
        {
            matchSteps = 0;
            MainChapterCfg currentLevelCfg = DataCenter.AdventureData?.GetCurLevelCfg();
            if (currentLevelCfg == null)
            {
                Debug.LogError($"Match3当前主线关卡配置不存在 LevelId={DataCenter.AdventureData?.CurLevel ?? 0}");
                return false;
            }
            if (currentLevelCfg.MatchStep <= 0)
            {
                Debug.LogError($"Match3关卡最大步数配置无效 LevelId={currentLevelCfg.Id} MatchStep={currentLevelCfg.MatchStep}");
                return false;
            }

            matchSteps = currentLevelCfg.MatchStep;
            return true;
        }
        
        public bool TryBuildFixedLevelBoard(int columns, int rows, int[,] heroIds, int[,] stars)
        {
            if (columns <= 0
                || rows <= 0
                || heroIds == null
                || stars == null
                || heroIds.GetLength(0) != columns
                || heroIds.GetLength(1) != rows
                || stars.GetLength(0) != columns
                || stars.GetLength(1) != rows)
            {
                Debug.LogError("Match3写入固定棋盘参数非法");
                return false;
            }

            MainChapterCfg currentLevelCfg = DataCenter.AdventureData?.GetCurLevelCfg();
            if (currentLevelCfg == null || currentLevelCfg.Id != FirstLevelId)
                return false;
            if (columns != FirstLevelBoard.GetLength(0) || rows != FirstLevelBoard.GetLength(1))
            {
                Debug.LogError($"Match3固定棋盘不支持的棋盘尺寸 LevelId={currentLevelCfg.Id} columns={columns} rows={rows}");
                return false;
            }

            // 示意图自上而下描述 棋盘快照的y轴以最底行为0 因此写入时按行翻转
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < columns; col++)
                {
                    heroIds[col, rows - 1 - row] = FirstLevelBoard[row, col];
                    stars[col, rows - 1 - row] = 0;
                }
            }

            return true;
        }

        // 按row*cols+col规则恢复当前章节最近一次通关棋盘
        public bool TryRestoreBoardSnapshot(int columns, int rows, int[,] heroIds, int[,] stars, int currentMaxStar)
        {
            if (columns <= 0
                || rows <= 0
                || heroIds == null
                || stars == null
                || heroIds.GetLength(0) != columns
                || heroIds.GetLength(1) != rows
                || stars.GetLength(0) != columns
                || stars.GetLength(1) != rows)
            {
                Debug.LogError("Match3恢复棋盘参数非法");
                return false;
            }

            Dictionary<int, MatchCell> savedBoard = new Dictionary<int, MatchCell>(columns * rows);
            if (DataCenter.AdventureData == null
                || !DataCenter.AdventureData.TryCopyBoard(DataCenter.AdventureData.CurLevel, savedBoard))
                return false;
            if (savedBoard.Count != columns * rows)
            {
                Debug.LogError($"Match3服务端棋盘格数量错误 Count={savedBoard.Count} Expected={columns * rows}");
                return false;
            }

            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < columns; col++)
                {
                    int key = row * columns + col;
                    if (!savedBoard.TryGetValue(key, out MatchCell cell)
                        || cell == null
                        || cell.HeroId <= 0
                        || cell.Star < 0
                        || cell.Star > currentMaxStar
                        || ConfigCenter.HeroMergeCfgColl?.GetDataById(cell.HeroId) == null)
                    {
                        Debug.LogError($"Match3服务端棋盘格非法 Key={key}");
                        return false;
                    }

                    heroIds[col, row] = cell.HeroId;
                    stars[col, row] = cell.Star;
                }
            }

            return true;
        }

        // 保存指定城墙站位的英雄数据
        public bool SetAdventureFormationHero(int positionIndex, int heroMergeId, int star)
        {
            if (!IsValidFormationPosition(positionIndex)
                || heroMergeId <= 0
                || _formationHeroes[positionIndex] != null)
                return false;

            _formationHeroes[positionIndex] = new AdventureFormationHeroData(positionIndex, heroMergeId, star);
            GameEvent.AdventruenContainer.TriggerEvent(AdventureEventType.FormationChanged);
            return true;
        }

        // GM强制写入指定城墙站位的战前布阵数据 忽略站位解锁条件与已有英雄
        public bool GmSetAdventureFormationHero(int positionIndex, int heroMergeId, int star)
        {
            if (!IsValidFormationPosition(positionIndex) || heroMergeId <= 0)
            {
                Debug.LogError($"GM布阵参数非法 Position={positionIndex} HeroMergeId={heroMergeId}");
                return false;
            }

            _formationHeroes[positionIndex] = new AdventureFormationHeroData(positionIndex, heroMergeId, star);
            GameEvent.AdventruenContainer.TriggerEvent(AdventureEventType.FormationChanged);
            return true;
        }

        // 棋盘英雄并提交到指定冒险站位
        public bool TryDeployAdventureFormationHero(int positionIndex, GameSweet sweet)
        {
            if (!IsValidFormationPosition(positionIndex) || sweet == null || sweet.SweetHeroComponent == null)
                return false;
            if (!FormationUtils.IsFormationPositionUnlocked(positionIndex))
                return false;

            int heroMergeId = sweet.SweetHeroComponent.HeroId;
            int star = sweet.SweetHeroComponent.Star;
            GameManager gameManager = GameManager.GetInstance;
            if (_formationHeroes[positionIndex] != null
                || heroMergeId <= 0
                || gameManager == null
                || !gameManager.TryConsumeSweetForFormation(sweet))
                return false;

            return SetAdventureFormationHero(positionIndex, heroMergeId, star);
        }

        // 判断指定城墙站位是否已有英雄数据
        public bool HasAdventureFormationHero(int positionIndex)
        {
            return IsValidFormationPosition(positionIndex) && _formationHeroes[positionIndex] != null;
        }

        // 获取指定站位的布阵英雄数据
        public bool TryGetAdventureFormationHero(int positionIndex, out AdventureFormationHeroData heroData)
        {
            heroData = IsValidFormationPosition(positionIndex) ? _formationHeroes[positionIndex] : null;
            return heroData != null;
        }

        // 获取当前三消布阵的关卡战力
        public long GetAdventureFormationLevelPower()
        {
            return BattleController.Instance.GetAdventureFormationLevelPower(_formationHeroes);
        }

        // 将布阵英雄移动到空位或与目标站位英雄交换
        public bool TryMoveAdventureFormationHero(int sourcePositionIndex, int targetPositionIndex)
        {
            if (!IsValidFormationPosition(sourcePositionIndex)
                || !IsValidFormationPosition(targetPositionIndex))
                return false;
            // 未解锁的站位既不能放入英雄也不能作为交换目标
            if (!FormationUtils.IsFormationPositionUnlocked(targetPositionIndex))
                return false;

            AdventureFormationHeroData sourceHero = _formationHeroes[sourcePositionIndex];
            if (sourceHero == null)
                return false;
            if (sourcePositionIndex == targetPositionIndex)
                return true;

            AdventureFormationHeroData targetHero = _formationHeroes[targetPositionIndex];
            _formationHeroes[targetPositionIndex] = new AdventureFormationHeroData(
                targetPositionIndex,
                sourceHero.HeroMergeId,
                sourceHero.Star);
            _formationHeroes[sourcePositionIndex] = targetHero == null
                ? null
                : new AdventureFormationHeroData(
                    sourcePositionIndex,
                    targetHero.HeroMergeId,
                    targetHero.Star);
            return true;
        }

        // 清理指定城墙站位的英雄数据
        public void ClearAdventureFormationHero(int positionIndex)
        {
            if (!IsValidFormationPosition(positionIndex) || _formationHeroes[positionIndex] == null)
                return;
            _formationHeroes[positionIndex] = null;
            GameEvent.AdventruenContainer.TriggerEvent(AdventureEventType.FormationChanged);
        }

        // 清理当前三消战前布阵
        public void ClearAdventureFormation()
        {
            bool changed = false;
            for (int i = 0; i < _formationHeroes.Length; i++)
            {
                if (_formationHeroes[i] != null)
                {
                    _formationHeroes[i] = null;
                    changed = true;
                }
            }
            if (changed)
                GameEvent.AdventruenContainer.TriggerEvent(AdventureEventType.FormationChanged);
        }

        // 清理未解锁站位上残留的布阵数据 避免功能条件回退后仍向战斗中带入英雄
        public void ClearLockedFormationHeroes()
        {
            for (int i = 0; i < _formationHeroes.Length; i++)
            {
                if (_formationHeroes[i] != null && !FormationUtils.IsFormationPositionUnlocked(i))
                    ClearAdventureFormationHero(i);
            }
        }

        // 使用当前客户端布阵快照发起主线挑战
        public void SendAdventureChallenge()
        {
            IReadOnlyList<AdventureFormationHeroData> formation = BuildAdventureFormationSnapshot();
            if (formation.Count == 0)
            {
                //挑战前至少需要布置一名英雄
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMatch3CodeText12));
                return;
            }
            if (!TryBuildBoardSnapshot(out Dictionary<int, MatchCell> board))
            {
                Debug.LogError("Match3挑战前棋盘快照创建失败");
                return;
            }
            if (!AdventureController.Instance.StartPreparedMainLevelBattle(formation, board))
                Debug.LogError("Match3缺少有效的主线挑战响应 无法开始战斗");
        }

        // 输出棋盘调试快照并保持GameManager只负责提供棋盘数据
        public void LogBoardState(GameManager gameManager, string reason)
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (gameManager == null || gameManager.sweets == null)
            {
                Debug.LogWarning($"[Match3Board] 棋盘尚未初始化 Reason={reason}");
                return;
            }

            StringBuilder builder = new StringBuilder(2048);
            builder.Append("[Match3Board] Reason=")
                .Append(reason)
                .Append(" State=")
                .Append(gameManager.CurrentBoardStateName)
                .Append(" Size=")
                .Append(gameManager.xColumn)
                .Append('x')
                .Append(gameManager.yRow)
                .AppendLine();

            for (int y = gameManager.yRow - 1; y >= 0; y--)
            {
                builder.Append("y=").Append(y).Append(" | ");
                for (int x = 0; x < gameManager.xColumn; x++)
                {
                    AppendBoardSweet(builder, gameManager, x, y);
                    if (x < gameManager.xColumn - 1)
                        builder.Append(" || ");
                }

                builder.AppendLine();
            }

            Debug.Log(builder.ToString(), gameManager);
#endif
        }

        // 创建不依赖UI对象的布阵快照
        private IReadOnlyList<AdventureFormationHeroData> BuildAdventureFormationSnapshot()
        {
            List<AdventureFormationHeroData> result = new List<AdventureFormationHeroData>(BattleConst.AdventureFormationSlotCount);
            for (int i = 0; i < _formationHeroes.Length; i++)
            {
                if (_formationHeroes[i] != null)
                    result.Add(_formationHeroes[i]);
            }

            return result;
        }

        // 按row*cols+col规则冻结本次挑战完成后的棋盘
        private bool TryBuildBoardSnapshot(out Dictionary<int, MatchCell> board)
        {
            board = null;
            GameManager gameManager = GameManager.GetInstance;
            if (gameManager == null
                || !gameManager.CanAcceptInput
                || gameManager.sweets == null
                || gameManager.xColumn <= 0
                || gameManager.yRow <= 0)
                return false;

            int columns = gameManager.xColumn;
            int rows = gameManager.yRow;
            Dictionary<int, MatchCell> result = new Dictionary<int, MatchCell>(columns * rows);
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < columns; col++)
                {
                    GameSweet sweet = gameManager.sweets[col, row];
                    SweetHero hero = sweet?.SweetHeroComponent;
                    if (sweet == null
                        || sweet.GetSweetsType != GameManager.SweetsType.Normal
                        || hero == null
                        || hero.HeroId <= 0)
                        return false;

                    int key = row * columns + col;
                    result.Add(key, new MatchCell
                    {
                        HeroId = hero.HeroId,
                        Star = hero.Star
                    });
                }
            }

            board = result;
            return true;
        }

        // 判断城墙站位索引是否合法
        private static bool IsValidFormationPosition(int positionIndex)
        {
            return positionIndex >= 0 && positionIndex < BattleConst.AdventureFormationSlotCount;
        }

        // 追加单个棋盘格的调试数据
        private static void AppendBoardSweet(StringBuilder builder, GameManager gameManager, int x, int y)
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            GameSweet sweet = gameManager.sweets[x, y];
            builder.Append('[').Append(x).Append(',').Append(y).Append("] ");
            if (sweet == null)
            {
                builder.Append("Null");
                return;
            }

            Vector3 localPosition = sweet.transform.localPosition;
            builder.Append("Type=").Append(sweet.GetSweetsType)
                .Append(" ObjXY=").Append(sweet.X).Append(',').Append(sweet.Y)
                .Append(" Active=").Append(sweet.gameObject.activeInHierarchy ? 1 : 0)
                .Append(" Local=").Append(localPosition.x.ToString("0.##"))
                .Append(',').Append(localPosition.y.ToString("0.##"));

            SweetHero hero = sweet.SweetHeroComponent;
            if (hero != null)
            {
                HeroMergeCfg cfg = ConfigCenter.HeroMergeCfgColl?.GetDataById(hero.HeroId);
                builder.Append(" MergeId=").Append(hero.HeroId)
                    .Append(" Star=").Append(hero.Star)
                    .Append(" HeroId=").Append(cfg != null ? cfg.HeroId : 0)
                    .Append(" Quality=").Append(cfg != null ? cfg.Quality : 0)
                    .Append(" Model=").Append(cfg != null ? cfg.Model : "Null");

                UISpineRoleObject spineObject = sweet.GetComponentInChildren<UISpineRoleObject>(true);
                string viewAssetName = spineObject != null
                                       && spineObject.skeletonGraphic != null
                                       && spineObject.skeletonGraphic.skeletonDataAsset != null
                    ? spineObject.skeletonGraphic.skeletonDataAsset.name
                    : "Null";
                builder.Append(" ViewAsset=").Append(viewAssetName);
            }

            builder.Append(" GridSprite=").Append(gameManager.GetGridQualitySpriteName(x, y));
#endif
        }


        public override void InitEventListener()
        {
            DataEvent.GuideContainer.AddListener(GuideEventType.StopMatchTips, HandleStopMatchTips);
            DataEvent.GuideContainer.AddListener(GuideEventType.ResumeMatchTips, ResetStopMatchTips);
        }

        public override void RemoveEventListener()
        {
            DataEvent.GuideContainer.RemoveListener(GuideEventType.StopMatchTips, HandleStopMatchTips);
            DataEvent.GuideContainer.RemoveListener(GuideEventType.ResumeMatchTips, ResetStopMatchTips);
        }

    }
}
