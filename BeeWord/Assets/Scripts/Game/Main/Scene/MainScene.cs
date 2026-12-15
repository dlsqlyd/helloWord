using System.Collections.Generic;
using SP.Framework;
using UnityEngine; 
using UnityEngine.Rendering.Universal; 
using BGame.Battle; 
using BGame.Battle.Client;
using Google.Protobuf;
using Qd.Proto;
using SP.Base;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
    public class MainScene : BaseScene
    {
        public Camera mainCamera;
        public float cameraSize = 9.2f;
        public BgLayer bgLayer;
        public Transform battleRoot; 
        public Transform heroLayer; // 战斗英雄层hero_layer 在Main场景上赋值
        public Simulation Sim;
        private float GameSpeed = 1;
        private float FrameLength;              // 每帧长度 
        private float totalLogicTime = 0;       // 累计逻辑帧运行的时间
        private float nextLogicTime = 0;        // 下一个逻辑帧的时间
        public long LogicFrame;                 //当前执行了多少帧
        private float PauseFrameTime = 0;
        private bool IsPauseFrame = false;
        private int timeId;
        private int battleEpoch;
        private bool settlementScheduled;
        private Simulation settlementSimulation;
        public override void Init()
        {
            ManagerCenter.SoundMgr.PlayMainBgm();
            InitEventListener();
            InitCamera();
            UpdateScale();
            InitBattle();
        }
        
        private void InitBattle()
        { 
            // LogFileModule.Open();
            ViewBornManager.Instance.SetViewLayer(battleRoot);                                  //设置层级
            SyncGameSpeed(BattleController.Instance.GetBattleSpeed());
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
        
        private void SyncGameSpeed(float speed)   
        {
            GameSpeed = speed / BattleConst.INIT_GAME_SPEED;
            BattleConst.USE_FRAME_SPEED = (int)(1.0f * BattleConst.FRAME_SPEED);
            BattleConst.USE_ONE_FRAME_TIME = (int)(1.0f * BattleConst.ONE_FRAME_TIME);
            FrameLength = 1.0f / BattleConst.USE_FRAME_SPEED;
        }
        
        public void AddCameraStack(Camera camera)
        {
            var data = mainCamera.GetUniversalAdditionalCameraData();
            data.cameraStack.Add(camera); 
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
                    Simulation runningSim = Sim;
                    bool isOk = runningSim.Run(FrameLength, out JInt isWin);
                    EntityWorld runningWorld = runningSim.GetEntityWorld();
                    if (!isOk && runningSim.IsBattleEnd == BattleUtils.GetBoolTrueValue() &&
                        runningWorld != null && runningWorld.IsClient &&
                        (!settlementScheduled || settlementSimulation != runningSim))
                    {
                        settlementScheduled = true;
                        settlementSimulation = runningSim;
                        int runningEpoch = battleEpoch;
                        BattleRest(runningSim);
                        timeId = RETime.Instance.CreateSchedule(() =>
                        {
                            timeId = 0;
                            if (Sim != runningSim || battleEpoch != runningEpoch ||
                                runningSim.IsDisposed || runningSim.GetEntityWorld() == null)
                                return;
                            GameEvent.BattleContainer.TriggerEvent(BattleEventType.BattleEnd,
                                runningSim.SimBattleMode, isWin);
                        }, 1);
                    }
                }
                else
                {
                    Simulation currentSimulation = BattleController.Instance.Sim;
                    if (currentSimulation != null && !currentSimulation.IsDisposed)
                    {
                        battleEpoch++;
                        settlementScheduled = false;
                        settlementSimulation = null;
                        Sim = currentSimulation;
                    }
                }
            }
        }

        private void UpdateScale()
        {
            if (mainCamera == null || Screen.width <= 0 || Screen.height <= 0)
                return;

            float targetCameraSize = cameraSize;
            if (Screen.width <= Screen.height)
            {
                float windowAspect = (float)Screen.width / Screen.height;
                float targetAspectRatio = 1080f / 1920f;
                if (windowAspect <= targetAspectRatio)
                    targetCameraSize = cameraSize / (windowAspect / targetAspectRatio);
            }

            mainCamera.orthographicSize = targetCameraSize;
        }
        
       
        public override void Clear()
        {
            RemoveEventListener();
            if (timeId > 0)
            {
                RETime.Instance.UnSchedule(timeId);
                timeId = 0;
            }
        }
        
        public override void ClearData() 
        {
            if (Sim != null)
            {
                Sim.Quit();
                Sim.Dispose();
                Sim = null;
            }
            battleEpoch++;
            settlementScheduled = false;
            settlementSimulation = null;
            BattleDataManager.Instance.Clear();
            BattleController.Instance.ClearController();
            ViewBornManager.Instance.Clear();
            ViewBornManager.Instance.SetViewLayer(null);
            PauseFrameTime = 0;
            IsPauseFrame = false;
            BattleController.Instance.Sim = null;
        }

        private void InitEventListener()
        {
            GameEvent.BattleContainer.AddListener(BattleEventType.PauseFrame, PauseFrame);
            GameEvent.BattleContainer.AddListener(BattleEventType.StopGame, StopGame);
            GameEvent.BattleContainer.AddListener(BattleEventType.PlayGame, PlayGame);
            GameEvent.BattleContainer.AddListener(BattleEventType.OpenTransDoor,GotoTransDoor);
            GameEvent.BattleContainer.AddListener(BattleEventType.ClearBattleScene, OnClearBattleScene); 
            GameEvent.AutoSettingContainer.AddListener(AutoSettingEventType.ChangeBattleSpeed, ChangeBattleSpeed);
        }

        private void RemoveEventListener()
        {
            GameEvent.BattleContainer.RemoveListener(BattleEventType.PauseFrame, PauseFrame);
            GameEvent.BattleContainer.RemoveListener(BattleEventType.StopGame, StopGame);
            GameEvent.BattleContainer.RemoveListener(BattleEventType.PlayGame, PlayGame);
            GameEvent.BattleContainer.RemoveListener(BattleEventType.OpenTransDoor, GotoTransDoor);
            GameEvent.BattleContainer.RemoveListener(BattleEventType.ClearBattleScene, OnClearBattleScene); 
            GameEvent.AutoSettingContainer.RemoveListener(AutoSettingEventType.ChangeBattleSpeed, ChangeBattleSpeed);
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
        
        private void OnClearBattleScene()
        {
            battleEpoch++;
            settlementScheduled = false;
            settlementSimulation = null;
            if (timeId > 0)
            {
                RETime.Instance.UnSchedule(timeId);
                timeId = 0;
            }
            GameEvent.BattleContainer.TriggerEvent(BattleEventType.ClearBattleView);
            if (Sim != null)
            {
                Simulation oldSimulation = Sim;
                Sim.Quit();
                Sim.Dispose();
                Sim = null;
                if (BattleController.Instance.Sim == oldSimulation)
                    BattleController.Instance.Sim = null;
            }
            totalLogicTime = 0;
            nextLogicTime = 0;
            LogicFrame = 0;
            PauseFrameTime = 0;
            IsPauseFrame = false;
            RETime.Instance.IsStopBattleSch = false;
            ViewBornManager.Instance.Clear();
            BattleController.Instance.ClearCurrentAdventureFormation();
            BattleDataManager.Instance.Clear();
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
            if (world == null)
                return;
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

        private void StopGame()
        {
            PauseFrame();
            PauseFrameTime = float.MaxValue;
        }

        private void PlayGame()
        {
            PauseFrameTime = 0;
            RecoverFrame();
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

        //1、隐藏站桩怪并停止刷怪 2、出现传送门 3、角色走进传送门 4、停顿2秒切场景
        public void GotoTransDoor()
        {           
        }

        private void BattleRest(Simulation simulation)
        {
            // 使用结束时保存的战斗引用
            WorldBase world = simulation?.GetEntityWorld();
            if (world == null)
                return;
            foreach (var entity in world.EntityList)
            {
                PrefabComponent prefabComponent = entity.PrefabComponent;
                if (prefabComponent == null)
                    continue;
                prefabComponent.BattleObj?.Idle();
                CampComponent campComp = entity.CampComponent;
            }
        }
    }
}
