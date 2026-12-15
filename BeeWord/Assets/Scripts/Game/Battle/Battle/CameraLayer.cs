using System.Collections;
using System.Collections.Generic;
using BGame.Battle;
using Slot.Game;
using SP.Base;
using UnityEngine;

public class CameraLayer : MonoBehaviour
{
    private bool cameraMoveInit = false;
    private Vector2 rolePos;    //角色位置
    private Vector2 cameraPos;  //相机位置
    private float dirX;         //方向+速度
    private float limitDistance = 2.6f;//最大限制X镜头与角色的距离
    private bool IsShake = false;
    public SpriteRenderer mainBgSp;   
    private void LateUpdate()
    {
        // 停止移动
        EntityWorld world = BattleDataManager.Instance.GetWorld();
        if (world == null)
            return;
        EntityBase entity = world.HeroEntity;
        if (entity == null || !BattleUtils.IsLifeBody(entity))
            return;
        if (BattleDataManager.Instance.BattleMode == BattleMode.PilingBattle)
            return;
        // MoveComponent moveComp = entity.MoveComponent;
        // dirX = moveComp.DirX.AsFloat() * 2.5f;
        // float delat = Time.deltaTime;
        // cameraPos.x = cameraPos.x + dirX * delat;
        // float limitPosX;
        // if(dirX > 0)
        // {
        //     limitPosX = rolePos.x - cameraPos.x;
        //     if(cameraPos.x >= rolePos.x + BattleConst.ROLE_CAMERA_POSX)
        //         cameraPos.x = rolePos.x + BattleConst.ROLE_CAMERA_POSX;
        // }
        // else 
        {
            // limitPosX = cameraPos.x - rolePos.x;
            // if(cameraPos.x <= rolePos.x)
                cameraPos.x = rolePos.x;
        }

        // if(limitPosX > limitDistance)
        //     cameraPos.x = rolePos.x - limitDistance;
        if (cameraPos.x < -8.5f)
            cameraPos.x = -8.5f;
        else if (cameraPos.x > 8.5f)
            cameraPos.x = 8.5f;
        // cameraPos.y = 2.4f;
        // Camera.main.transform.localPosition = cameraPos;
        // Vector3 bgPos = mainBgSp.transform.localPosition;
        // mainBgSp.transform.localPosition = new Vector3(cameraPos.x,bgPos.y,bgPos.z);
        GameEvent.BattleContainer.TriggerEvent(BattleEventType.UILateUpdate);
    }

    void Start()
    {
        GameEvent.GeneralContainer.AddListener<bool>(GeneralType.ResetBattle,HandleResetBattle);
        // GameEvent.BattleContainer.AddListener<Vector2>(BattleEventType.CameraMove,OnCameraMove); 
    }

    void OnDestroy()
    {
        GameEvent.GeneralContainer.RemoveListener<bool>(GeneralType.ResetBattle,HandleResetBattle);
        // GameEvent.BattleContainer.RemoveListener<Vector2>(BattleEventType.CameraMove,OnCameraMove); 
    }

    private void HandleResetBattle(bool isReset)
    {
        //重置UI位置
        cameraPos = Vector3.zero;
        rolePos = Vector2.zero;
        cameraMoveInit = false;
    }

    // private void OnCameraMove(Vector2 pos)
    // {  
    //     if (IsShake)
    //         return;
    //     //计算差值
    //     float eftPosx = pos.x - rolePos.x; 
    //     if(eftPosx <= 0 || !cameraMoveInit)
    //     {
    //         //判断相机移动是否初始化阶段完成
    //         if(!cameraMoveInit)
    //             cameraMoveInit = true;
    //         //return;
    //     }
    //     pos.y = 0; 
    //     rolePos = pos;
    //     GameEvent.BattleContainer.TriggerEvent(BattleEventType.BattleBgMove,pos,eftPosx);
    // }
}
