using SP.Framework;
using UnityEngine; 
using UnityEngine.Rendering.Universal; 
using BGame.Battle; 
using BGame.Battle.Client;
using SP.Base;
using Slot.Config;
using Slot.Data;
using BGame.Battle.Log;

namespace Slot.Game
{
    public class BattleScene : BaseScene
    {
        public SpriteRenderer spriteRenderer;
        public Camera mainCamera;
        public Transform battleRoot; 
        public BgLayer bgLayer;
        public float cameraSize = 10f;
        public float realScale = 1f;
        private float PauseFrameTime = 0;
        private float ReqAttrFrameTime = 0;
        private bool IsPauseFrame = false;
        private GameObject FireObj;
        private int TimeId;
        public Simulation Sim;
        private float GameSpeed = 1;
        public float FrameLength;              // 每帧长度 
        private float totalLogicTime = 0;       // 累计逻辑帧运行的时间
        private float nextLogicTime = 0;        // 下一个逻辑帧的时间
        public long LogicFrame;  

        public override void Init()
        {
            ManagerCenter.SoundMgr.PlayBattleBgm();
            InitEventListener();
            InitCamera();
            UpdateScale();
            InitBattle();
        }


        private void InitCamera()
        {
            // #if !UNITY_WEBGL && !WECHAT_MINI
            // ManagerCenter.UiMgr.AddCameraToBase(mainCamera);
            // AddCameraStack(ManagerCenter.UiMgr.uiCamera);
            // #endif
                    //    mainCamera.battleTopCamera.enabled = false;
            ManagerCenter.UiMgr.SetUICameraRenderType(CameraRenderType.Overlay);
            AddCameraStack(ManagerCenter.UiMgr.uiCamera);
        }

        public void AddCameraStack(Camera camera)
        {
            var data = mainCamera.GetUniversalAdditionalCameraData();
            data.cameraStack.Add(camera); 
        }

        private void InitBattle()
        { 
            LogFileModule.Open();
            BattleScene battleScene = ManagerCenter.SceneMgr.CurrentScene as BattleScene;
            bgLayer = battleScene.bgLayer; 
          
            GameUtils.SetChapterImage(bgLayer.mainBgSp, BattleDataManager.Instance.BattleMode); 
            bgLayer.ResetBgPos();
            battleRoot = battleScene.battleRoot;
            battleRoot.transform.localPosition = Vector3.zero;
            ViewBornManager.Instance.SetViewLayer(battleRoot);                                  //设置层级
            SyncGameSpeed(BattleController.Instance.GetBattleSpeed());

            Sim = CreateClientSimulation(BattleDataManager.Instance.BattleMode); 
            Sim.GetEntityWorld().IsStart = false;  
            GameEvent.BattleContainer.TriggerEvent(BattleEventType.BeginGame);
        }
        


        public Simulation CreateClientSimulation(BattleMode battleMode)
        {
            BattleCfgManager.InitConfigs();
            BattleDataManager.Instance.InitConfig();
            Simulation sim = new Simulation(BattleConst.CLIENT_SIMULATION_ID, false, battleMode);
            EntityWorld entityWorld = new EntityWorld();
            BattleDataManager.Instance.SetEntityWorld(entityWorld);
            entityWorld.Init(true, sim);
            sim.SetEntityWorld(entityWorld); 
            sim.AddBehaviour(new MsgCommandBehaviour());
            // .AddBehaviour(new BackupWorldBehaviour())
            // .AddBehaviour(new RollbackWorldBehaviour());
            sim.Start();
            // BattleDataManager.Instance.SetAutoUseSkill(entityWorld, true);
            return sim;
        }

        private void SyncGameSpeed(float speed)   
        {
            GameSpeed = speed / BattleConst.INIT_GAME_SPEED;
            BattleConst.USE_FRAME_SPEED = (int)(1.0f * BattleConst.FRAME_SPEED);
            BattleConst.USE_ONE_FRAME_TIME = (int)(1.0f * BattleConst.ONE_FRAME_TIME);
            FrameLength = 1.0f / BattleConst.USE_FRAME_SPEED;
        }


        void Update()
        {
#if UNITY_EDITOR
            UpdateControl();
            UpdateScale();
#endif
            if (PauseFrameTime >= 0)
            {
                PauseFrameTime -= Time.deltaTime;
                if (PauseFrameTime < 0)
                {
                    RecoverFrame();
                }
            }
// #if UNITY_WEBGL && Mr_MiNi
// #else

            // ReqAttrFrameTime += Time.deltaTime;
            // if (ReqAttrFrameTime > 5)
            // {
            //     if (!IsPauseFrame)
            //     {
            //         bool isOk = BattleController.Instance.SendStartBattleEvent();
            //         if (isOk)
            //             ReqAttrFrameTime = 0;
            //     }
            // }
// #endif

             //逻辑处理收到战斗检验之后 才开始
            if (FrameLength <= 0)
                return;
            float deltaTime = Time.deltaTime * GameSpeed;

            totalLogicTime = totalLogicTime + deltaTime;
            while (totalLogicTime >= nextLogicTime)
            {
                // 逻辑帧更新
                LogicFrame++;
                nextLogicTime += FrameLength;
                if (Sim != null)
                {
                    bool isOk = Sim.Run(FrameLength, out JInt isWin);
                    if (!isOk && Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue() && Sim.GetEntityWorld().IsClient)
                    {
                        RETime.Instance.CreateSchedule(() =>
                        {
                            GameEvent.BattleContainer.TriggerEvent(BattleEventType.BattleEnd, Sim.SimBattleMode, isWin);
                        }, 1);
                    }
                }
            }

            // int curTime = Sim.GetEntityWorld().CurTime;

            // if (curTime >= 5763)
            // {
            //     BattleController.Instance.CreateOverGameCommand();
            //     Sim.IsBattleEnd = BattleUtils.GetBoolTrueValue();
            //     Sim.GetEntityWorld().IsStart = false;
            //     GameEvent.BattleContainer.TriggerEvent(BattleEventType.BattleEnd, Sim.SimBattleMode, BattleUtils.GetBoolFalseValue());
            // }
        }

        private void UpdateScale()
        { 
            
            if(Screen.width > Screen.height)
                return;//非设计尺寸不支持
            float windowAspect = (float)Screen.width / (float)Screen.height;
            float targetAspectRatio = 1080f / 1920f;
            float aspectRatioAdjustment = windowAspect / targetAspectRatio;
            mainCamera.orthographicSize = cameraSize / aspectRatioAdjustment; 
        }
        
        public override void ClearData() 
        {
            if (Sim != null)
            {
                Sim.Quit();
                Sim.Dispose();
                Sim = null;
            }
            BattleDataManager.Instance.Clear();
            BattleController.Instance.ClearController();
            ViewBornManager.Instance.Clear();
            ViewBornManager.Instance.SetViewLayer(null);
            PauseFrameTime = 0;
            IsPauseFrame = false;
        }

        public override void Clear()
        {
            RemoveEventListener();
        }

        private void InitEventListener()
        {
            GameEvent.BattleContainer.AddListener(BattleEventType.PauseFrame, PauseFrame);
            GameEvent.BattleContainer.AddListener(BattleEventType.StopGame, StopGame);
            GameEvent.BattleContainer.AddListener(BattleEventType.PlayGame, PlayGame);
            GameEvent.AutoSettingContainer.AddListener(AutoSettingEventType.ChangeBattleSpeed, ChangeBattleSpeed);
            GameEvent.BattleContainer.AddListener<bool, bool>(BattleEventType.BattleRest, BattleRest);
            GameEvent.BattleContainer.AddListener(BattleEventType.BattleDoing, BattleDoing);
            GameEvent.GeneralContainer.AddListener<bool>(GeneralType.ResetBattle, HandleResetBattle);
            BattleDataManager.Instance.SetIsInSampleBattle(false);
            GameEvent.BattleContainer.AddListener(BattleEventType.GoOutTransDoor, GoOutTransDoor);
            GameEvent.BattleContainer.AddListener(BattleEventType.SlowFrameEvent, OnSlowFrameEvent);
            ReqAttrFrameTime = 10;
        }

        private void RemoveEventListener()
        {
            GameEvent.BattleContainer.RemoveListener(BattleEventType.PauseFrame, PauseFrame);
            GameEvent.BattleContainer.RemoveListener(BattleEventType.StopGame, StopGame);
            GameEvent.BattleContainer.RemoveListener(BattleEventType.PlayGame, PlayGame);
            GameEvent.AutoSettingContainer.RemoveListener(AutoSettingEventType.ChangeBattleSpeed, ChangeBattleSpeed);
            GameEvent.BattleContainer.RemoveListener<bool, bool>(BattleEventType.BattleRest, BattleRest);
            GameEvent.BattleContainer.RemoveListener(BattleEventType.BattleDoing, BattleDoing);
            GameEvent.GeneralContainer.RemoveListener<bool>(GeneralType.ResetBattle, HandleResetBattle);
            BattleDataManager.Instance.SetIsInSampleBattle (false);
            GameEvent.BattleContainer.RemoveListener(BattleEventType.GoOutTransDoor, GoOutTransDoor);
            GameEvent.BattleContainer.RemoveListener(BattleEventType.SlowFrameEvent, OnSlowFrameEvent);
        }
        
        private void OnSlowFrameEvent()
        {
               // boss死亡慢放效果
            Time.timeScale = BattleConst.BOSS_DIE_TIME_SCALE;
            RETime.Instance.CreateSchedule(() =>
            {
                Time.timeScale = 1;
            }, BattleConst.BOSS_DIE_DELAY);
        }


        private void HandleResetBattle(bool isReset)
        {
            if (TimeId > 0)
            {
                RETime.Instance.UnBattleSchedule(TimeId);
                TimeId = 0;
            }
       
            if (!GameUtils.IsNull(FireObj))
                GameObject.DestroyImmediate(FireObj);
            FireObj = null;
        }


        private void StopGame()
        {
            PauseFrame();
            PauseFrameTime = 1000000000;
        }

        private void PlayGame()
        {
            PauseFrameTime = 0;
            RecoverFrame();
        }
        
        //顿帧表现
        private void PauseFrame()
        {
            if (IsPauseFrame)
                return;
            PauseFrameTime = 0.08f;
            RETime.Instance.IsStopBattleSch = true;
            IsPauseFrame = true;
            WorldBase world = BattleDataManager.Instance.GetWorld();
            world.IsStart = false;
            foreach(var entity in world.EntityList)
            {
                PrefabComponent prefabComponent = entity.PrefabComponent;
                if (prefabComponent == null || prefabComponent.BattleObj == null)
                {
                    continue;
                }
                prefabComponent.BattleObj.PauseGame();
            }
        }

        private void RecoverFrame()
        {
            IsPauseFrame = false;
            RETime.Instance.IsStopBattleSch = false;
            WorldBase world = BattleDataManager.Instance.GetWorld();
            if(world == null)
                return;
            world.IsStart = true;
            foreach(var entity in world.EntityList)
            {
                PrefabComponent prefabComponent = entity.PrefabComponent;
                if (prefabComponent == null || prefabComponent.BattleObj == null)
                {
                    continue;
                }
                prefabComponent.BattleObj.RecoverGame();
            }
            GameEvent.BattleContainer.TriggerEvent(BattleEventType.RecoverFrame);
        }


        public void ChangeBattleSpeed()
        {
            WorldBase world = BattleDataManager.Instance.GetWorld();
            if(world == null)
                return;
            float speed = BattleController.Instance.GetBattleSpeed();
            SyncGameSpeed(speed);
            foreach(var entity in world.EntityList)
            {
                PrefabComponent prefabComponent = entity.PrefabComponent;
                if (prefabComponent == null || prefabComponent.BattleObj == null)
                {
                    continue;
                }
                prefabComponent.BattleObj.RecoverGame();
            }
        }

        private void BattleRest(bool isBeginGame, bool isForce = false)
        {
            if (Sim == null || Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue())
                return;
            EntityBase entity1 = BattleDataManager.Instance.GetWorld().HeroEntity;
			if (entity1 == null || !BattleUtils.IsLifeBodyEx(entity1))
				return;
            if (isForce)
            {
                RemoveFireObj(true);
            }
            else
            {
                if (FireObj != null)
                {
                    //Debug.LogError("!!!!! in fire !!!!!");
                    return;
                }
            }
            WorldBase world = BattleDataManager.Instance.GetWorld();
            world.IsInRest = true;
            BattleDataManager.Instance.lastFightIsRest = true;
            foreach (var entity in world.EntityList)
            {
                PrefabComponent prefabComponent = entity.PrefabComponent;
                if (prefabComponent == null)
                {
                    continue;
                }
                int count = entity.comps.Length;
                for (int i = 0; i < count; i++)
                {
                    if (entity.comps[i] == null)
                        continue;
                    entity.comps[i].IsExecutable = false;
                }
                prefabComponent.IsExecutable = true;
                if (isBeginGame)
                    BattleUtils.CreateRestComponent(entity, 0, 999999999, false);
                else
                {
                    bool isBullet = BattleUtils.IsBullet(entity.CampComponent);
                    BattleUtils.CreateRestComponent(entity, isBullet ? 0 : 1500, 999999999, true);
                }
                prefabComponent.BattleObj?.Idle();
                CampComponent campComp = entity.CampComponent;
                if (BattleUtils.IsHero(campComp))
                {
                    MoveComponent moveComp = entity.MoveComponent;
                    moveComp.LookDir = LOOK_DIR.LookRight;
                    prefabComponent.IsExecutable = false;
                    prefabComponent.BattleObj?.SyncMove(moveComp, campComp);
                    prefabComponent.BattleObj?.AttackFire();
                }
                else if (BattleUtils.IsTrap(campComp))
                {
                    BattleUtils.SetEntityDead(entity);
                    LifeComponent lifeComponent = entity.LifeComponent;
                    lifeComponent.IsExecutable = true;
                }
            }
            //延时出现火把 大楷前方一米
            string path = "prefabs/model/rest_fire.prefab";
            RETime.Instance.CreateBattleSchedule(() =>
            {
                RemoveFireObj(true);
                ManagerCenter.ResMgr.InstantiateAsync(path, battleRoot, false, (obj) =>
                {
                    RemoveFireObj(true);
                    EntityBase entity = BattleDataManager.Instance.GetWorld().HeroEntity;
                    PrefabComponent prefabComp = entity.PrefabComponent;
                    Vector3 pos = Vector3.zero;
                    if (prefabComp.BattleObj == null)
                    {
                        MoveComponent moveComponent = entity.MoveComponent;
                        pos.x = moveComponent.PosX.AsFloat();
                        pos.y = moveComponent.PosY.AsFloat();
                    }
                    else
                        pos = prefabComp.BattleObj.transform.localPosition;
                    pos.x += 4.2f;
                    pos.z = 4;
                    obj.transform.localPosition = pos;
                    obj.transform.localScale = new Vector3(1, 1, 1);
                    FireObj = obj;
                    GameUtils.SetBattleObjectAdapt(obj.transform);
                    HangUpController.Instance.BattleRest(true);
                });
            }, isBeginGame ? 0.1f : 1.5f);            
        }

        private void RemoveFireObj(bool isForce = false)
        {
            if (GameUtils.IsNull(FireObj))
                return;

            if (TimeId > 0)
            {
                RETime.Instance.UnBattleSchedule(TimeId);
                TimeId = 0;
            }
            if (isForce)
            {
                GameObject.DestroyImmediate(FireObj);
                FireObj = null;
            }
            else
            {
                FireObj.transform.Find("bg/fire").SetActive(false);
                TimeId = RETime.Instance.CreateBattleSchedule(() =>
                {
                    if (!GameUtils.IsNull(FireObj))
                        GameObject.DestroyImmediate(FireObj);
                    FireObj = null;
                }, 5f);
            }
        }

        private void BattleDoing()
        {
            if (Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue())
            {
                RemoveFireObj(true);
                return;
            }
            WorldBase world = BattleDataManager.Instance.GetWorld();
            if (!world.IsInRest)
            {
                RemoveFireObj(true);
                return;
            }
            world.IsInRest = false;
            HangUpController.Instance.BattleRest(false);
            EntityBase heroEntity = BattleDataManager.Instance.GetWorld().HeroEntity;
            bool isAutoUseSkill = AdventureController.Instance.MainBossAutoUseSkill;
            heroEntity.PrefabComponent.BattleObj?.SleepIdle();
            RETime.Instance.CreateSchedule(() =>
            {
                BattleDataManager.Instance.lastFightIsRest = false;
                RemoveFireObj();
                foreach (var entity in world.EntityList)
                {
                    RestComponent restComponent = entity.RestComponent;
                    int count = entity.comps.Length;
                    if (BattleUtils.IsBullet(entity.CampComponent))
                        continue;
                    for (int i = 0; i < count; i++)
                    {
                        if (entity.comps[i] == null)
                            continue;
                        entity.comps[i].IsExecutable = true;
                    }
                    if (restComponent != null)
                    {
                        restComponent.RestDelayTime = 0;
                        restComponent.RMoveTime = 0;
                        restComponent.RestTime = 0;
                    }               
                    if (!isAutoUseSkill && BattleUtils.IsPartner(entity.CampComponent))
                    {
                        SkillComponent skillComp = entity.SkillComponent;
                        // skillComp.AutoUse = false;
                        foreach(int keyId in skillComp.MainSkills.Keys)
                        {
                            skillComp.MainSkills[keyId].IsAuto = false;
                        }
                    }
                }
            }, 0.8f);
        }
        
        // 1、出现传送门  2、角色从传送门走出来  3、衔接上自由战斗
        public void GoOutTransDoor()
        {
            EntityWorld world = BattleDataManager.Instance.GetWorld();
            if(world == null)
                return;
            //强制停止轨道动画
            BattleHero battleHero = world.HeroEntity.PrefabComponent.BattleObj as BattleHero;
            var pos = battleHero.transform.localPosition;
            pos.x = pos.x + 4;
            //给一指令往前走

        }
    }
}
