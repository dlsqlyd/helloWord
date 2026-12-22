#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System.Collections;
using System.Collections.Generic;
using BGame.Battle;
using BGame.Battle.Client;
using Slot.Data;
using Slot.Game;
using SP.Framework;
using UnityEngine;

public class ClickLayer : UIObject
{ 
    public UIClickEvent touhBtn;
    public override void Refresh()
    {
        touhBtn.AddClickListener(OnTouhBtn);
    }

    private void OnTouhBtn()
    {
        // var world = BattleDataManager.Instance.GetWorld();
        // List<EntityBase> entities = world.EntityList;
        // for(int i=0;i<entities.Count;i++)
        // {
        //     EntityBase entity = entities[i];
        //     if(!BattleUtils.IsLifeBody(entity))
        //         continue;
        //     PrefabComponent prefabComp = entity.PrefabComponent;
        //     if(prefabComp == null || prefabComp.BattleObj == null)
        //         continue;
        //     // 获取鼠标在屏幕上的位置
        //     Vector3 mousePos = Input.mousePosition; 
        //     // 将鼠标位置转换为世界坐标
        //     Camera cam = Camera.main;
        //     Vector3 wPos = cam.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y,0)); 
        //     Vector3 entityPos =prefabComp.BattleObj.transform.position;
        //     var spine = prefabComp.BattleObj.skeletonMecanim; 
        //     float x1 = entityPos.x - 1f;
        //     float x2 = entityPos.x + 1f;
        //     float y1 = entityPos.y - 0f;
        //     float y2 = entityPos.y + 2.2f;
        //     CampComponent campComp = entity.CampComponent;
        //     if(BattleUtils.IsHero(campComp))
        //     {
        //         y1 = entityPos.y - 10f;
        //         y2 = entityPos.y + 10f;
        //     }
        //     // 输出世界坐标 
        //     if(wPos.x >= x1 && wPos.x<x2 && wPos.y >= y1 && wPos.y < y2) 
        //     {
                
        //         if(BattleUtils.IsMonster(campComp)|| BattleUtils.IsPartner(campComp))
        //         { 
        //             GameEvent.BattleContainer.TriggerEvent(BattleEventType.ClickMonster,BattleDataManager.Instance.BattleMode,campComp);
        //             break;
        //         }
        //         if(BattleUtils.IsHero(campComp))
        //         {
        //             HeroComponent heroComp = entity.HeroComponent;
        //             RoleInfoController.Instance.OpenPlayerInfoUI(heroComp.RoleId);
        //             break;
        //         } 
        //     } 
        //}
    }
}

#endif  // [disabled]
