using System;
using System.Collections.Generic; 
using UnityEngine; 
using Slot.Game;

/*
管理物体的移动、创建、销毁
*/

namespace BGame.Battle.Client
{
    public class PrefabSystem : SystemBase
    {
        public override Type[] GetFilter()
        {
            return new Type[] {
                typeof(MoveComponent),
                typeof(PrefabComponent),
            };
        }

        public override void Init()
        {  
            BattleLog.Log("Prefab System Init");
            AddEntityCreaterLisnter();
            AddEntityDestroyLisnter();
            AddEntityCompAddLisenter();
            AddEntityCompRemoveLisenter();
        }

        public override void Dispose()
        {
            RemoveEntityCreaterLisnter();
            RemoveEntityDestroyLisnter();
            RemoveEntityCompAddLisenter();
            RemoveEntityCompRemoveLisenter();
        } 

        public override void FixedUpdate(int deltaTime)
        {
            // BattleLog.Log("prefabs System FixedUpdate deltaTime = " + deltaTime);
            List<EntityBase> list = GetEntityList();
            int count = list.Count;
            bool isSimpleMove = m_world.FrameCount % 3 != 0;
            for (int i = 0; i < count; i++)
            {
                EntityBase entity = list[i];
                PrefabComponent prefabComponent = entity.PrefabComponent;
                GameObject GameObj = prefabComponent.BattleObj?.gameObject;
                if (GameObj != null)
                {
                    //有延时组件需要等待延时完成之后才显示。
                    DelayComponent delayComp = entity.DelayComponent;
                    if(delayComp != null)
                    {
                        bool state = delayComp.DelayState == DELAY_STATE.Finish;
                        if (state != GameObj.activeSelf)
                            GameObj.SetActive(state);
                    }
                    else
                    {
                        if (!prefabComponent.IsExecutable)
                            continue;
                        if (entity.VanishComponent == null && prefabComponent.IsExecutable != GameObj.activeSelf)
                            GameObj.SetActive(prefabComponent.IsExecutable);
                    }
                    MoveComponent moveComponent = entity.MoveComponent;
                    if (isSimpleMove)
                        prefabComponent.BattleObj?.SimpleMove(moveComponent);
                    else
                        prefabComponent.BattleObj?.SyncMove(moveComponent, entity.CampComponent);
                }
                //后续封装战斗对象接口 去同步坐标
            }
        } 

        public override void OnEntityCompAdd(EntityBase entity, int compIndex, ComponentBase component)
        {
            if (component is PrefabComponent)
                BattleUtils.AddPrefab(entity);
        }

        public override void OnEntityCompRemove(EntityBase entity, int compIndex, ComponentBase component)
        {
            if (component is PrefabComponent)
                RemovePrefab(entity, (PrefabComponent)component);
        }

        public override void OnEntityCreate(EntityBase entity)
        {  
            BattleUtils.UpdatePrefab(entity,true);
        } 

        public override void OnEntityDestroy(EntityBase entity)
        {
            RemovePrefab(entity, entity.PrefabComponent);
        } 

        private void RemovePrefab(EntityBase entity, PrefabComponent prefabComponent)
        {
            GameEvent.BattleContainer.TriggerEvent(BattleEventType.RemoveEntityEvent, entity.ID, prefabComponent != null ? prefabComponent.BattleObj?.gameObject : null);
            ViewBornManager.Instance.ReleaseBattleEntity(entity, prefabComponent);
        } 
    }
}