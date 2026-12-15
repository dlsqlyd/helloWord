using BGame.Battle;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Slot.Config;
using Slot.Data;
using SP.Base;
namespace Slot.Game
{
	public class AdventureBattleTopObj : AdventureBattleTopObjBase
    {
        public ChapterTxtObj ChapterTxtObj;

        // 按显示顺序配置的冒险战斗技能状态格
        public List<BattleSkillStatusObj> BattleSkillStatusObjs;

        [SerializeField] private Animator _autoBtnAnimator; // 自动按钮的旋转动画 自动模式播放手动模式暂停
        [SerializeField] private Animator _autoBtnEffAnimator; // eff_Image_ing的闪光动画 自动模式播放手动模式退回第一帧
        private MonsterGenerateSingletonComponent monsterGenerateSingletonComponent;
        private EntityWorld world;
        // 倍速按钮当前使用的图片组件
        private Image _speedImage;
        // 当前已经请求显示的战斗倍速
        private int _displayedBattleSpeed;
        private bool _pausedByThisUI;
        // 战斗内英雄交互UI资源地址
        private const string HeroInteractObjPath = "prefabs/ui/battle/object/battle_hero_interact_obj.prefab";
        // 实体ID到英雄交互UI的映射
        private readonly Dictionary<int, BattleHeroInteractObj> _heroInteractObjs = new Dictionary<int, BattleHeroInteractObj>();
        // 正在异步加载英雄交互UI的实体ID
        private readonly HashSet<int> _heroInteractLoadingIds = new HashSet<int>();
        // 回收英雄交互UI时复用的实体ID缓存
        private readonly List<int> _releaseEntityIdCache = new List<int>();
        // 当前是否处于战斗内
        private bool _battleRunning;
        // 已写入战斗剩余时间文本的剩余秒数 -1表示本局尚未写入
        private long _displayedRemainSeconds = -1;
        // 上次显示的城墙血量 -1表示尚未刷新
        private long _displayedWallHp = -1;
        // 上次显示的城墙最大血量 -1表示尚未刷新
        private long _displayedWallMaxHp = -1;
        // 复用的上阵位解锁状态缓存
        private readonly bool[] _statusSlotUnlocked = new bool[FormationUtils.PositionCount];
        // 本局各站位实际绑定的英雄
        private EntityBase[] _formationHeroesByPosition = new EntityBase[FormationUtils.PositionCount];

        public override void Init()
        {
            base.Init();
            e_pauseGo.SetActive(false);
            e_resultGo.SetActive(false);
            RefreshAutoModeText();
            _speedImage = e_speedBtn.GetComponent<Image>();
            RefreshSpeedIcon();
            ChapterTxtObj.SetChapterText(DataCenter.AdventureData.CurLevel);
            InitSkillStatusObjs();
        }

        public override void RefreshContent()
        {
            e_warningBossGo.SetActive(false);
            e_warningEliteGo.SetActive(false);
            e_warningChapterGo.SetActive(false);
            _pausedByThisUI = false;
            e_pauseGo.SetActive(false);
            e_resultGo.SetActive(false);
            RefreshSpeedIcon();
            RefreshAutoModeText();
            RefreshBattleInfo();
            ChapterTxtObj.SetChapterText(DataCenter.AdventureData.CurLevel);
            RefreshSkillStatusObjs();
        }
        
        public override void Refresh()
        {
            RefreshChapterInfo();
            RefreshSpeedIcon();
            RefreshAutoModeText();
            RefreshBattleInfo();
            ChapterTxtObj.SetChapterText(DataCenter.AdventureData.CurLevel);
            RefreshSkillStatusObjs();
        }

        public override void OnClose()
        {
            if (_pausedByThisUI)
                GameEvent.BattleContainer.TriggerEvent(BattleEventType.PlayGame);

            _pausedByThisUI = false;
            e_pauseGo.SetActive(false);
            StopHeroInteract();
            ClearFormationHeroBindings();
            ClearSkillStatusObjs();
            base.OnClose();
        }

        public override void OnShow()
        {
            base.OnShow();
            RefreshSkillStatusObjs();
        }

        public override void OnHide()
        {
            ClearSkillStatusObjs();
            base.OnHide();
        }

        public override void LanguageChange()
        {
            e_elitTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapterTips9);
            e_bossTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapterTips10);
        }

        // 刷新章节信息
        private void RefreshChapterInfo()
        {
            RefreshChapterName();
            RefreshMonsterNum();
            RefreshRemainTime();
        }

        private void RefreshChapterName()
        {
            var generate = GetMonsterGenerateSingletonComponent();
            int curBattleLevelId = DataCenter.AdventureData.CurLevel;
            if (generate != null && generate.World.Sim.IsBattleEnd == BattleUtils.GetBoolFalseValue())
            {
                curBattleLevelId = generate.DataLevelId;
            }
            var cfg = ConfigCenter.MainChapterCfgColl.GetDataById(curBattleLevelId);
            string chapterName = ConfigCenter.GetGlobalString(cfg.ChapterName);
            e_chapterTxt.text = $"{chapterName} {curBattleLevelId / 100}-{curBattleLevelId % 100}";
            e_stageTypeImg.gameObject.SetActive(cfg.StageType != 1);
            if (cfg.StageType == 2)
                baseUI.SetImageSprite(e_stageTypeImg, GameConst.ImageBattlePath,  "battle_chapter_elite");
            else if (cfg.StageType == 3)
                baseUI.SetImageSprite(e_stageTypeImg, GameConst.ImageBattlePath, "battle_chapter_boss");
        }

        private void RefreshMonsterNum()
        {
            int totalMonster = 0;
            var generate = GetMonsterGenerateSingletonComponent();
            MonsterGenerateData def = generate == null ? null : generate.DefGenerate;
            int curBattleLevelId = DataCenter.AdventureData.CurLevel;
            if (generate != null && generate.World.Sim.IsBattleEnd == BattleUtils.GetBoolFalseValue())
            {
                curBattleLevelId = generate.DataLevelId;
            }
            var cfg = ConfigCenter.MainChapterCfgColl.GetDataById(curBattleLevelId);
            if (cfg?.Monster != null)
            {
                for (int waveIndex = 0; waveIndex < cfg.Monster.Count; waveIndex++)
                {
                    List<int> waveMonsters = cfg.Monster[waveIndex];
                    if (waveMonsters != null)
                        totalMonster += waveMonsters.Count;
                }
            }
            if (def != null && generate.World.Sim.IsBattleEnd == BattleUtils.GetBoolFalseValue())
            {
                int remainMonster = totalMonster - def.TotallKillNum;
                e_remainMonsterNumTxt.text = $"x{(remainMonster > 0 ? remainMonster : 0)}";
            }
            else
                e_remainMonsterNumTxt.text = $"x{totalMonster}";
        }

        private EntityWorld GetWorld()
        {
            if (world == null || world.Sim == null || world.Sim.IsDisposed)
            {
                world = BattleDataManager.Instance.GetWorld();
                monsterGenerateSingletonComponent = null;
            }
            return world;
        }
        
        private MonsterGenerateSingletonComponent GetMonsterGenerateSingletonComponent()
        {
            EntityWorld currentWorld = GetWorld();
            if (currentWorld == null)
                return null;

            if (monsterGenerateSingletonComponent == null)
                monsterGenerateSingletonComponent = currentWorld.GetSingletonComp<MonsterGenerateSingletonComponent>();
            return monsterGenerateSingletonComponent;
        }

        private void RefreshRemainTime()
        {
            var generate = GetMonsterGenerateSingletonComponent();
            MonsterGenerateData def = generate == null ? null : generate.DefGenerate;
            if (def != null && generate.World.Sim.IsBattleEnd == BattleUtils.GetBoolFalseValue())
            {
                long remainTime = def.LevelEndTime - GetWorld().CurTime;
                e_remainTimeTxt.text = $"{remainTime/1000}s";
            }
            else
            {
                var cfg = ConfigCenter.MainChapterCfgColl.GetDataById( DataCenter.AdventureData.CurLevel);
                e_remainTimeTxt.text =  $"{cfg.Time}s";
            }
        }

        private void RefreshBattleInfo()
        {
            EntityWorld battleWorld = GetWorld();
            if (battleWorld == null || battleWorld.Sim == null)
                return;
            MonsterGenerateSingletonComponent generate = battleWorld.GetSingletonComp<MonsterGenerateSingletonComponent>();
            MonsterGenerateData data = generate.DefGenerate;
            if (data == null)
                return;

            // 波次文案及占位符由策划在语言表维护 代码只负责按 {0}=当前波次 {1}=总波次 传参
            MainChapterCfg chapterCfg = ConfigCenter.MainChapterCfgColl.GetDataById(data.ChapterId);
            int totalWave = chapterCfg?.Monster?.Count ?? 0;
            // data.Wave 由逻辑侧从0起算 显示按1起算 关卡结束会被置为-1或累加到末尾 统一夹取到有效区间
            int curWave = Mathf.Clamp((int)data.Wave + 1, 1, totalWave);
            e_aliveMonsterCountTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMatch3CodeText7), curWave, totalWave);
            // e_killCountTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMatch3CodeText8), data.TotallKillNum);

            RefreshBattleRemainTime(battleWorld, data);
            RefreshWall(battleWorld.DefHeroEntity);
        }

        // 城墙血量和剩余时间跟随逻辑状态刷新
        private void HandleUILateUpdate()
        {
            EntityWorld battleWorld = GetWorld();
            if (battleWorld?.Sim == null || battleWorld.Sim.IsDisposed)
                return;

            // 结束标记不能拦截最后一击后的血量显示
            RefreshWall(battleWorld.DefHeroEntity);
            if (battleWorld.Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue())
                return;

            MonsterGenerateSingletonComponent generate = GetMonsterGenerateSingletonComponent();
            MonsterGenerateData data = generate == null ? null : generate.DefGenerate;
            if (data == null)
                return;

            RefreshBattleRemainTime(battleWorld, data);
            if (BattleSkillStatusObjs != null)
            {
                for (int i = 0; i < BattleSkillStatusObjs.Count; i++)
                {
                    BattleSkillStatusObj statusObj = BattleSkillStatusObjs[i];
                    if (statusObj != null && statusObj.gameObject.activeSelf)
                        statusObj.RefreshCooldown(battleWorld);
                }
            }
        }

        // 只在剩余秒数变化时写文本 避免每帧拼字符串产生GC
        private void RefreshBattleRemainTime(EntityWorld battleWorld, MonsterGenerateData data)
        {
            long remainMilliseconds = Math.Max(0L, data.LevelEndTime - battleWorld.CurTime);
            long remainSeconds = (remainMilliseconds + 999L) / 1000L;
            if (_displayedRemainSeconds == remainSeconds)
                return;

            _displayedRemainSeconds = remainSeconds;
            e_battleRemainTimeTxt.text = string.Format("{0:00}:{1:00}", remainSeconds / 60L, remainSeconds % 60L);
        }

        // 根据当前战斗倍速刷新按钮图片
        private void RefreshSpeedIcon()
        {
            if (_speedImage == null || baseUI == null)
                return;

            int speed = Mathf.Clamp(AdventureController.Instance.MainBossBattleSpeed, 1, 3);
            if (_displayedBattleSpeed == speed)
                return;

            _displayedBattleSpeed = speed;
            string spriteName = GetSpeedIconName(speed);
            baseUI.SetImageSprite(_speedImage, GameConst.ImageCommonPath, spriteName);
        }

        // 返回指定倍速对应的按钮图片名称
        private string GetSpeedIconName(int speed)
        {
            switch (speed)
            {
                case 2:
                    return "common_icon_x2";
                case 3:
                    return "common_icon_x3";
                default:
                    return "common_icon_x1";
            }
        }
        
        private void RefreshAutoAnim()
        {
            bool isAuto = AdventureController.Instance.MainBossAutoUseSkill;
            float speed = isAuto ? 1f : 0f;
            if (_autoBtnAnimator != null)
                _autoBtnAnimator.speed = speed;

            if (_autoBtnEffAnimator == null)
                return;

            _autoBtnEffAnimator.speed = speed;
            if (isAuto)
                return;
            
            _autoBtnEffAnimator.Rebind();
            _autoBtnEffAnimator.Update(0f);
        }

        private void RefreshAutoModeText()
        {
            RefreshAutoAnim();
            if (e_autoTxt == null)
                return;

            // e_autoTxt.text = AdventureController.Instance.MainBossAutoUseSkill ? AutoModeText : ManualModeText;
            var txt = AdventureController.Instance.MainBossAutoUseSkill ? GlobalLanguageId.ConfMatch3CodeText14 : GlobalLanguageId.ConfMatch3CodeText15;
            e_autoTxt.text = ConfigCenter.GetGlobalString(txt);
        }

        private void RefreshWall(EntityBase wall)
        {
            if (wall?.LifeComponent == null)
                return;

            long hp = Math.Max(0L, wall.LifeComponent.LifeHP);
            long maxHp = Math.Max(1L, wall.LifeComponent.LifeMaxHP);
            if (_displayedWallHp == hp && _displayedWallMaxHp == maxHp)
                return;

            e_wallHpImg.fillAmount = (float)hp / maxHp;
            e_wallHpTxt.text = $"{hp:N0}";
            _displayedWallHp = hp;
            _displayedWallMaxHp = maxHp;
        }

        // boss warning
        private void ShowBossWarning()
        {
            e_warningEliteGo.SetActive(false);
            e_warningBossGo.SetActive(true);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_warningBossGo.GetComponent<RectTransform>());
            RETime.Instance.CreateSchedule(() =>
            {
                e_warningBossGo.SetActive(false);
            }, 2, false);
        }

        private void ShowElitWarning()
        {
            e_warningBossGo.SetActive(false);
            e_warningEliteGo.SetActive(true);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_warningEliteGo.GetComponent<RectTransform>());
            RETime.Instance.CreateSchedule(() =>
            {
                e_warningEliteGo.SetActive(false);
            }, 2, false);
        }
        
        protected override void OnDetailBtn()
        {
            if (DataCenter.AdventureData.IsFinishAllLevel())
            {
                return;
            }
            // 打开地图详情
            // 旧版关卡详情入口暂时停用
            // AdventureController.Instance.OpenAdventureLevelDetailUI();
        }

        protected override void OnBattleTopInfoBtn()
        {
            if (DataCenter.AdventureData.IsFinishAllLevel())
            {
                return;
            }

            // 旧版关卡详情入口暂时停用
            // AdventureController.Instance.OpenAdventureLevelDetailUI();
        }

        protected override void OnBackBtn()
        {
            PauseBattle();
        }

        protected override void OnPauseBtn()
        {
            PauseBattle();
        }

        protected override void OnContinueBtn()
        {
            ResumeBattle();
        }

        protected override void OnExitBtn()
        {
            EntityWorld battleWorld = GetWorld();
            if (battleWorld == null || battleWorld.Sim == null || battleWorld.Sim.IsDisposed ||
                battleWorld.Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue())
            {
                Debug.LogError("AdventureBattleTopObj退出战斗失败 当前战斗数据无效", this);
                return;
            }

            BattleController.Instance.CreateOverGameCommand();
            e_pauseGo.SetActive(false);
            _pausedByThisUI = false;
            GameEvent.BattleContainer.TriggerEvent(BattleEventType.BattleEnd, battleWorld.Sim.SimBattleMode, BattleUtils.GetBoolFalseValue());
        }

        protected override void OnSpeedBtn()
        {
            int speed = GetNextOpenedBattleSpeed(AdventureController.Instance.MainBossBattleSpeed);
            if (speed == 0)
            {
                GameUtils.CheckModuleIsOpen(FunctionType.BattleSpeedx2, true);
                return;
            }

            DataUtils.SetLocalPrivateIntData(AdventureController.MAIN_BOSS_BATTLE_SPEED_KEY, speed);
            GameEvent.AutoSettingContainer.TriggerEvent(AutoSettingEventType.ChangeBattleSpeed);
            RefreshSpeedIcon();
            RefreshBattleInfo();
        }
        
        private int GetNextOpenedBattleSpeed(int curSpeed)
        {
            for (int speed = curSpeed + 1; speed <= 3; speed++)
            {
                if (IsBattleSpeedOpened(speed))
                    return speed;
            }
            return curSpeed > 1 ? 1 : 0;
        }
        private bool IsBattleSpeedOpened(int speed)
        {
            if (speed == 2)
                return GameUtils.CheckModuleIsOpen(FunctionType.BattleSpeedx2);
            if (speed == 3)
                return GameUtils.CheckModuleIsOpen(FunctionType.BattleSpeedx3);
            return true;
        }

        // 切换自动/手动模式 手动模式仍然保留英雄普通攻击
        protected override void OnAutoBtn()
        {
            if (!GameUtils.CheckModuleIsOpen(FunctionType.AutoBattle, true))
                return;

            EntityWorld battleWorld = GetWorld();
            Simulation sim = battleWorld?.Sim;
            if (sim == null || sim.IsDisposed || sim.IsBattleEnd == BattleUtils.GetBoolTrueValue())
            {
                Debug.LogError($"AdventureBattleTopObj切换自动战斗失败 模式:{(sim == null ? "Sim无效" : sim.SimBattleMode.ToString())} World:{(battleWorld == null ? "无效" : "有效")}", this);
                return;
            }

            // 按钮语义是切换当前模式 先取反得到目标模式再落本地存储 存储1为自动0为手动
            bool isAuto = !AdventureController.Instance.MainBossAutoUseSkill;
            DataUtils.SetLocalPrivateIntData(AdventureController.MAIN_BOSS_AUTO_USE_SKILL_KEY, isAuto ? 1 : 0);
            RefreshAutoModeText();

            MsgCommandBehaviour behaviour = sim.GetBehaviour<MsgCommandBehaviour>();
            InputData data = new InputData(INPUT_TYPE.AUTOBATTLE, battleWorld.HeroEntity.ID, battleWorld.FrameCount, behaviour.GetAutoIdx());
            data.IsAuto = isAuto;
            behaviour.AddMsgCommand(data);
        }

        private void PauseBattle()
        {
            if (!_pausedByThisUI)
            {
                _pausedByThisUI = true;
                GameEvent.BattleContainer.TriggerEvent(BattleEventType.StopGame);
            }

            e_pauseTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMatch3CodeText2);
            e_continueTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMatch3CodeText3);
            e_exitTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMatch3CodeText4);
            e_pauseContentTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMatch3CodeText5);
            e_pauseGo.SetActive(true);
        }

        private void ResumeBattle()
        {
            e_pauseGo.SetActive(false);
            if (!_pausedByThisUI)
                return;

            _pausedByThisUI = false;
            GameEvent.BattleContainer.TriggerEvent(BattleEventType.PlayGame);
        }

        public override void InitEventListener()
        { 
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleOnTimeTick);
            GameEvent.BattleContainer.AddListener<int, int, int>(BattleEventType.RefreshChapterPro, RefreshChapterPro);
            GameEvent.BattleContainer.AddListener(BattleEventType.BeginGame, OnBeginGame);
            GameEvent.BattleContainer.AddListener(BattleEventType.UILateUpdate, HandleUILateUpdate);
            GameEvent.BattleContainer.AddListener<bool>(BattleEventType.BattleBgMove,OnBattleBgMove); 
            GameEvent.BattleContainer.AddListener<int>(BattleEventType.EntityInitObj, OnEntityInitObj);
            GameEvent.BattleContainer.AddListener<int>(BattleEventType.EntityRemoveObj, OnEntityRemoveObj);
            GameEvent.BattleContainer.AddListener<EntityWorld, int>(BattleEventType.FormationHeroAdded, OnFormationHeroAdded);
            GameEvent.BattleContainer.AddListener<BattleMode, JInt>(BattleEventType.BattleEnd, OnBattleEnd);
            GameEvent.BattleContainer.AddListener(BattleEventType.ClearBattleView, OnClearBattleView);

        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleOnTimeTick);
            GameEvent.BattleContainer.RemoveListener<int, int, int>(BattleEventType.RefreshChapterPro, RefreshChapterPro);
            GameEvent.BattleContainer.RemoveListener(BattleEventType.BeginGame, OnBeginGame);
            GameEvent.BattleContainer.RemoveListener(BattleEventType.UILateUpdate, HandleUILateUpdate);
            GameEvent.BattleContainer.RemoveListener<bool>(BattleEventType.BattleBgMove,OnBattleBgMove); 
            GameEvent.BattleContainer.RemoveListener<int>(BattleEventType.EntityInitObj, OnEntityInitObj);
            GameEvent.BattleContainer.RemoveListener<int>(BattleEventType.EntityRemoveObj, OnEntityRemoveObj);
            GameEvent.BattleContainer.RemoveListener<EntityWorld, int>(BattleEventType.FormationHeroAdded, OnFormationHeroAdded);
            GameEvent.BattleContainer.RemoveListener<BattleMode, JInt>(BattleEventType.BattleEnd, OnBattleEnd);
            GameEvent.BattleContainer.RemoveListener(BattleEventType.ClearBattleView, OnClearBattleView);
            StopHeroInteract();
            ClearFormationHeroBindings();
            ClearSkillStatusObjs();
            monsterGenerateSingletonComponent = null;
            world = null;
            _displayedWallHp = -1;
            _displayedWallMaxHp = -1;
        }

        private void OnBattleBgMove(bool isBegin)
        {
            RefreshChapterInfo();
        }

        private void OnBeginGame()
        {
            monsterGenerateSingletonComponent = null;
            world = null;
            ClearFormationHeroBindings();
            // 新一局强制重写一次剩余时间 避免复用上一局的显示缓存
            _displayedRemainSeconds = -1;
            _displayedWallHp = -1;
            _displayedWallMaxHp = -1;
            RefreshAutoModeText();
            RefreshChapterInfo();
            RefreshBattleInfo();
            StartHeroInteract();
            RefreshSkillStatusObjs();
        }

        
        private void RefreshChapterPro(int ChapterId, int levelId, int waveId)
        {
            MainChapterCfg cfg = ConfigCenter.MainChapterCfgColl.GetDataById(ChapterId);
            if (cfg?.WaveType == null || waveId < 0 || waveId >= cfg.WaveType.Count)
                return;

            MONSTER_TYPE monsterType = (MONSTER_TYPE)cfg.WaveType[waveId];
            if (monsterType == MONSTER_TYPE.Boss)
                ShowBossWarning();
            else if (monsterType == MONSTER_TYPE.Elite)
                ShowElitWarning();
        }

        private void HandleOnTimeTick()
        {
            RefreshSkillStatusObjs();
            EntityWorld battleWorld = GetWorld();
            if (battleWorld?.Sim == null || battleWorld.Sim.IsDisposed)
                return;

            // 每帧UI事件未派发时也补齐最终血量
            RefreshWall(battleWorld.DefHeroEntity);
            var generate = GetMonsterGenerateSingletonComponent();
            if (generate == null || generate.World.Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue())
            {
                return;
            }
            RefreshChapterInfo();
            RefreshBattleInfo();
        }

        // 英雄实体创建时按需补建交互UI
        private void OnEntityInitObj(int entityId)
        {
            if (!_battleRunning)
                return;

            EntityWorld battleWorld = GetWorld();
            if (battleWorld == null || !battleWorld.TryGetEntity(entityId, out EntityBase entity))
                return;
            CreateHeroInteractObj(entity);
            if (IsInteractableHero(entity))
                RefreshSkillStatusObjs();
        }

        private void OnEntityRemoveObj(int entityId)
        {
            ReleaseHeroInteractObj(entityId);
            RefreshSkillStatusObjs();
        }

        // 任意站位成功上阵后立即刷新技能状态
        private void OnFormationHeroAdded(EntityWorld battleWorld, int positionIndex)
        {
            if (battleWorld == null || !ReferenceEquals(GetWorld(), battleWorld) ||
                positionIndex < 0 || positionIndex >= FormationUtils.PositionCount)
                return;

            EntityBase hero = BattleUtils.FindFormationHero(battleWorld, positionIndex);
            if (IsInteractableHero(hero) && BattleUtils.IsLifeBodyEx(hero))
                _formationHeroesByPosition[positionIndex] = hero;
            RefreshSkillStatusObjs();
        }

        private void OnBattleEnd(BattleMode mode, JInt isWin)
        {
            StopHeroInteract();
            ClearFormationHeroBindings();
            ClearSkillStatusObjs();
        }

        // 切换战斗时战斗表现会被清理 英雄交互UI一并回收
        private void OnClearBattleView()
        {
            StopHeroInteract();
            ClearFormationHeroBindings();
            ClearSkillStatusObjs();
        }

        // 初始化Prefab内固定的技能状态Obj 它们由顶栏统一驱动刷新
        private void InitSkillStatusObjs()
        {
            if (BattleSkillStatusObjs == null || BattleSkillStatusObjs.Count != FormationUtils.PositionCount)
                Debug.LogError($"冒险战斗技能状态格数量错误 Actual={BattleSkillStatusObjs?.Count ?? 0} Expected={FormationUtils.PositionCount}", this);

            if (BattleSkillStatusObjs == null)
                return;

            for (int i = 0; i < BattleSkillStatusObjs.Count; i++)
            {
                BattleSkillStatusObj statusObj = BattleSkillStatusObjs[i];
                if (statusObj == null)
                {
                    Debug.LogError($"冒险战斗技能状态格引用缺失 Index={i}", this);
                    continue;
                }

                statusObj.SetBaseUI(baseUI);
                statusObj.Init();
                statusObj.SetObjActive(false);
            }
        }

        // 已解锁空位和实际在场的英雄站位依次映射到列表前部
        private void RefreshSkillStatusObjs()
        {
            if (!gameObject.activeInHierarchy || BattleSkillStatusObjs == null)
            {
                ClearSkillStatusObjs();
                return;
            }

            EntityWorld battleWorld = GetWorld();
            if (battleWorld?.Sim == null || battleWorld.Sim.IsDisposed ||
                battleWorld.Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue() ||
                battleWorld.Sim.SimBattleMode != BattleMode.PVELineMain)
            {
                ClearSkillStatusObjs();
                return;
            }

            FormationUtils.FillPositionUnlockStates(_statusSlotUnlocked);
            for (int positionIndex = 0; positionIndex < FormationUtils.PositionCount; positionIndex++)
            {
                EntityBase boundHero = _formationHeroesByPosition[positionIndex];
                if (boundHero != null &&
                    (!battleWorld.TryGetEntity(boundHero.ID, out EntityBase currentHero) ||
                     !ReferenceEquals(boundHero, currentHero) || !IsInteractableHero(boundHero) ||
                     !BattleUtils.IsLifeBodyEx(boundHero)))
                    _formationHeroesByPosition[positionIndex] = null;
            }

            for (int positionIndex = 0; positionIndex < FormationUtils.PositionCount; positionIndex++)
            {
                EntityBase hero = BattleUtils.FindFormationHero(battleWorld, positionIndex);
                if (!IsInteractableHero(hero) || !BattleUtils.IsLifeBodyEx(hero))
                    continue;
                
                bool boundElsewhere = false;
                for (int i = 0; i < _formationHeroesByPosition.Length; i++)
                {
                    if (i != positionIndex && ReferenceEquals(_formationHeroesByPosition[i], hero))
                    {
                        boundElsewhere = true;
                        break;
                    }
                }
                if (!boundElsewhere)
                    _formationHeroesByPosition[positionIndex] = hero;
            }

            int visibleCount = 0;
            for (int positionIndex = 0; positionIndex < FormationUtils.PositionCount; positionIndex++)
            {
                EntityBase hero = _formationHeroesByPosition[positionIndex];
                if (!_statusSlotUnlocked[positionIndex] && hero == null)
                    continue;

                if (visibleCount >= BattleSkillStatusObjs.Count)
                    break;

                BattleSkillStatusObj statusObj = BattleSkillStatusObjs[visibleCount++];
                if (statusObj == null)
                    continue;

                statusObj.SetObjActive(true);
                statusObj.SetHero(hero);
            }

            for (int i = visibleCount; i < BattleSkillStatusObjs.Count; i++)
            {
                BattleSkillStatusObj statusObj = BattleSkillStatusObjs[i];
                if (statusObj == null || !statusObj.gameObject.activeSelf)
                    continue;
                statusObj.SetHero(null);
                statusObj.SetObjActive(false);
            }
        }

        // 关局或隐藏时清掉实体引用 防止池化的技能数据写回旧界面
        private void ClearSkillStatusObjs()
        {
            if (BattleSkillStatusObjs == null)
                return;

            for (int i = 0; i < BattleSkillStatusObjs.Count; i++)
            {
                BattleSkillStatusObj statusObj = BattleSkillStatusObjs[i];
                if (statusObj == null || !statusObj.gameObject.activeSelf)
                    continue;
                statusObj.SetHero(null);
                statusObj.SetObjActive(false);
            }
        }

        private void ClearFormationHeroBindings()
        {
            Array.Clear(_formationHeroesByPosition, 0, _formationHeroesByPosition.Length);
        }

        // 战斗开始时给场上已有的英雄补建交互UI 之后新增英雄由EntityInitObj事件驱动
        private void StartHeroInteract()
        {
            _battleRunning = true;

            EntityWorld battleWorld = GetWorld();
            if (battleWorld == null)
                return;

            for (int i = 0; i < battleWorld.EntityList.Count; i++)
                CreateHeroInteractObj(battleWorld.EntityList[i]);
        }

        // 战斗结束时回收全部英雄交互UI
        private void StopHeroInteract()
        {
            _battleRunning = false;
            ReleaseAllHeroInteractObjs();
        }

        // 每个可交互英雄各创建一个交互UI 重复调用会被去重
        private void CreateHeroInteractObj(EntityBase entity)
        {
            if (baseUI == null || e_heroPanelRtf == null || !IsInteractableHero(entity))
                return;

            int entityId = entity.ID;
            if (_heroInteractObjs.ContainsKey(entityId) || !_heroInteractLoadingIds.Add(entityId))
                return;

            baseUI.InstantiateGameObjectAsync(HeroInteractObjPath, e_heroPanelRtf, heroInteractGo =>
            {
                _heroInteractLoadingIds.Remove(entityId);
                if (heroInteractGo == null)
                {
                    Debug.LogError($"冒险战斗英雄交互UI加载失败 Path={HeroInteractObjPath}", this);
                    return;
                }

                // 异步回调可能晚于战斗结束或英雄移除 迟到的实例直接释放
                if (!_battleRunning || _heroInteractObjs.ContainsKey(entityId) || baseUI == null)
                {
                    if (baseUI != null)
                        baseUI.ReleaseGameObject(heroInteractGo);
                    return;
                }

                EntityBase currentEntity = GetInteractableHeroEntity(entityId);
                if (currentEntity == null)
                {
                    baseUI.ReleaseGameObject(heroInteractGo);
                    return;
                }

                BattleHeroInteractObj interactObj = heroInteractGo.GetComponent<BattleHeroInteractObj>();
                if (interactObj == null)
                {
                    Debug.LogError($"{heroInteractGo.name}缺少BattleHeroInteractObj组件", this);
                    baseUI.ReleaseGameObject(heroInteractGo);
                    return;
                }

                _heroInteractObjs.Add(entityId, interactObj);
                interactObj.SetBaseUI(baseUI);
                interactObj.Init();
                interactObj.SetEntity(currentEntity);
                interactObj.InitEventListener();
            });
        }

        private void ReleaseHeroInteractObj(int entityId)
        {
            if (!_heroInteractObjs.TryGetValue(entityId, out BattleHeroInteractObj interactObj))
                return;

            _heroInteractObjs.Remove(entityId);
            if (interactObj == null)
                return;

            interactObj.RemoveEventListener();
            interactObj.Clear();
            if (baseUI != null)
                baseUI.ReleaseGameObject(interactObj.gameObject);
        }

        private void ReleaseAllHeroInteractObjs()
        {
            if (_heroInteractObjs.Count == 0)
                return;

            _releaseEntityIdCache.Clear();
            foreach (var pair in _heroInteractObjs)
                _releaseEntityIdCache.Add(pair.Key);

            for (int i = 0; i < _releaseEntityIdCache.Count; i++)
                ReleaseHeroInteractObj(_releaseEntityIdCache[i]);
            _releaseEntityIdCache.Clear();
        }

        // 取当前战斗中可交互的英雄实体 实体不存在或不可交互时返回null
        private EntityBase GetInteractableHeroEntity(int entityId)
        {
            if (!_battleRunning)
                return null;

            EntityWorld battleWorld = GetWorld();
            if (battleWorld == null || !battleWorld.TryGetEntity(entityId, out EntityBase entity))
                return null;

            return IsInteractableHero(entity) ? entity : null;
        }

        // 只有进攻方的真实英雄才需要交互UI
        private bool IsInteractableHero(EntityBase entity)
        {
            if (entity == null)
                return false;

            CampComponent campComponent = entity.CampComponent;
            return campComponent != null && campComponent.CampType == CAMP_TYPE.CampAttack &&
                   !campComponent.IsCopy && BattleUtils.IsHero(campComponent);
        }
    }
}
