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
            
        }

        private void InitEventListener()
        {
           
        }

        private void RemoveEventListener()
        {
          
        }
        

     


   
    }
}
