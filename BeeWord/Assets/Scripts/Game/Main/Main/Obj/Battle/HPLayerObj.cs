#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using System.Collections;
using System.Collections.Generic;
using BGame.Battle;
using BGame.Battle.Client;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Base;
using SP.Framework;
using UnityEngine;
namespace Slot.Battle
{ 
    public class HPLayerObj : UIObject
    { 
        private Camera uiCamera;
        public BattleUINormalHpObj battleHPMPObj; 
        public BattleUIBossHpObj bossHPMPObj; 
        private UIObjectPool<BattleUINormalHpObj> hpBarPool;
        private Dictionary<int,BattleUINormalHpObj> hpMPObjs = new Dictionary<int, BattleUINormalHpObj>();  //用于处理血条移动
        private BattleReviveObj battleRevive;
        private int tempBossEntityId = -1;
        private int showScheduleId;
        public override void Init()
        { 
            hpBarPool = ManagerCenter.PoolMgr.GetUIObjectPool<BattleUINormalHpObj>(); 
            uiCamera = ManagerCenter.UiMgr.uiCamera;
        }

        public override void Refresh()
        {
            ClearActiveHpBars();
            hpBarPool.Clear();
            EntityWorld world = BattleDataManager.Instance.GetWorld();
            if (world == null)
                return;
            EntityBase entity = world.HeroEntity;
            if (entity != null)
                OnEntityInitObj(entity.ID);
            entity = world.DefHeroEntity;
            if (entity != null)
                OnEntityInitObj(entity.ID);
            if (BattleDataManager.Instance.BattleMode == BattleMode.PVELineMain)
            {
                gameObject.SetActive(false);
                CancelShowSchedule();
                showScheduleId = RETime.Instance.CreateSchedule(() =>
                {
                    showScheduleId = 0;
                    if (!GameUtils.IsNull(gameObject) && ReferenceEquals(BattleDataManager.Instance.GetWorld(), world))
                        gameObject.SetActive(true);
                }, 3);
            }
        }

        public override void InitEventListener()
        {
            GameEvent.BattleContainer.AddListener<int>(BattleEventType.EntityInitObj,OnEntityInitObj);
            GameEvent.BattleContainer.AddListener<int>(BattleEventType.EntityRemoveObj,OnEntityRemoveObj); 
            GameEvent.BattleContainer.AddListener(BattleEventType.UILateUpdate,OnUILateUpdate); 
            GameEvent.BattleContainer.AddListener<BuffIconData>(BattleEventType.BuffAdd, OnBuffAdd); 
            GameEvent.BattleContainer.AddListener<int, int>(BattleEventType.BuffRemove, OnBuffRemove); 
            GameEvent.BattleContainer.AddListener<int>(BattleEventType.HeroDead,OnHeroDead);
            DataEvent.MainContainer.AddListener<int>(MainDataType.PlayerUP,OnPlayerUP);
            DataEvent.BattleContainer.AddListener<int>(BattleHubEventType.BeHurt,OnBeHurt);
            GameEvent.BattleContainer.AddListener<bool>(BattleEventType.BattleBgMove,OnBattleBgMove); 
            GameEvent.BattleContainer.AddListener(BattleEventType.ClearBattleView, OnClearBattleView);

        }

        public override void RemoveEventListener()
        {
            GameEvent.BattleContainer.RemoveListener<int>(BattleEventType.EntityInitObj,OnEntityInitObj);
            GameEvent.BattleContainer.RemoveListener<int>(BattleEventType.EntityRemoveObj,OnEntityRemoveObj); 
            GameEvent.BattleContainer.RemoveListener(BattleEventType.UILateUpdate,OnUILateUpdate); 
            GameEvent.BattleContainer.RemoveListener<BuffIconData>(BattleEventType.BuffAdd, OnBuffAdd); 
            GameEvent.BattleContainer.RemoveListener<int, int>(BattleEventType.BuffRemove, OnBuffRemove); 
            GameEvent.BattleContainer.RemoveListener<int>(BattleEventType.HeroDead,OnHeroDead);
            DataEvent.MainContainer.RemoveListener<int>(MainDataType.PlayerUP,OnPlayerUP);
            DataEvent.BattleContainer.RemoveListener<int>(BattleHubEventType.BeHurt,OnBeHurt);
            GameEvent.BattleContainer.RemoveListener<bool>(BattleEventType.BattleBgMove,OnBattleBgMove); 
            GameEvent.BattleContainer.RemoveListener(BattleEventType.ClearBattleView, OnClearBattleView);
            CancelShowSchedule();

            foreach (var hp in hpMPObjs)
            {
                hp.Value.Clear();
                GameObject.Destroy(hp.Value.gameObject);
            }
            hpMPObjs.Clear();
        }
        
        private void OnBattleBgMove(bool isBegin)
        {
            if (isBegin)
                ClearActiveHpBars();
        }

        private void OnClearBattleView()
        {
            CancelShowSchedule();
            ClearActiveHpBars();
            gameObject.SetActive(true);
        }

        private void ClearActiveHpBars()
        {
            foreach (var hp in hpMPObjs)
            {
                if (hp.Value != null)
                    hpBarPool.Put(hp.Value);
            }
            hpMPObjs.Clear();
            tempBossEntityId = -1;
        }

        private void CancelShowSchedule()
        {
            if (showScheduleId == 0)
                return;
            RETime.Instance.UnSchedule(showScheduleId);
            showScheduleId = 0;
        }

        private void OnBeHurt(int entityId)
        {
            if(hpMPObjs.TryGetValue(entityId,out BattleUINormalHpObj hPMPObj))
            {
                // Adventure 生存战精英和 Boss 血条常显。
                EntityWorld world = BattleDataManager.Instance.GetWorld();
                if (world != null && world.TryGetEntity(entityId, out EntityBase entity) &&
                    world.Sim.SimBattleMode == BattleMode.PVELineMain &&
                    (BattleUtils.IsElite(entity) || BattleUtils.IsBoss(entity)))
                    return;
                hPMPObj.SetShow(2.5f);
            }
        }

        private void OnPlayerUP(int heroLv)
        {
            // EntityBase entity = BattleDataManager.Instance.GetWorld().HeroEntity;
            // if(entity == null)
            //     return;
            // int entityId = entity.ID;
            // if(hpMPObjs.TryGetValue(entityId,out var hPMPObj))
            // {
            //     int lv = DataCenter.RoleData.RoleLv;
            //     hPMPObj.SetLv(lv);
            // }
        }

        private void OnHeroDead(int entityId)
        { 
            if(!hpMPObjs.TryGetValue(entityId,out var battleHPMPObj))
                return;
            battleHPMPObj.gameObject.SetActive(false);
        }

        private void OnBuffRemove(int entityId, int cfgId)
        {
            if (BattleDataManager.Instance.BattleMode == BattleMode.GuildBoss)
                return;
            // if (bossHPMPObj.EntityId == entityId)
            //     bossHPMPObj.RemoveBuffIcon(cfgId);
        }

        private void OnBuffAdd(BuffIconData iconData)
        {
            if (BattleDataManager.Instance.BattleMode == BattleMode.GuildBoss)
                return;
            int entityId = iconData.EntityId;
            int cfgId = iconData.CfgId;
            long endTime = iconData.EndTime;
            // if (bossHPMPObj.EntityId == entityId)
            // {
            //     SkillStatusCfg statusCfg = ConfigCenter.SkillStatusCfgColl.GetDataById(cfgId);
            //     if (statusCfg == null || string.IsNullOrEmpty(statusCfg.Icon))
            //         return;
            //     if (string.IsNullOrEmpty(statusCfg.Icon))
            //         return;
            //     bossHPMPObj.AddBuffIcon(cfgId, endTime, iconData.AddNum);
            // }
        }   

        private void OnEntityInitObj(int id)
        { 
           
            EntityBase entity = BattleDataManager.Instance.GetEntity(BattleDataManager.Instance.GetWorld(), id);
            if(!BattleUtils.IsLifeBodyEx(entity))
                return;
            if (hpMPObjs.TryGetValue(id, out BattleUINormalHpObj cachedHpObj))
            {
                if (cachedHpObj != null && cachedHpObj.Entity == entity)
                {
                    PrefabComponent prefabComp = entity.PrefabComponent;
                    if (prefabComp.BattleObj != null)
                    {
                        Vector3 wPos = prefabComp.BattleObj.hpTr.position;
                        Vector3 pos = Camera.main.WorldToScreenPoint(wPos);
                        RectTransform reft = (RectTransform)transform;
                        RectTransformUtility.ScreenPointToLocalPointInRectangle(reft, pos, uiCamera, out Vector2 uiPos);
                        cachedHpObj.SetPosition(ref uiPos);
                        cachedHpObj.gameObject.SetActive(true);
                    }
                    return;
                }

                // 切换战斗后实体 ID 可能复用，旧血条必须先回池再绑定新 Entity。
                if (cachedHpObj != null)
                    hpBarPool.Put(cachedHpObj);
                hpMPObjs.Remove(id);
            }

            CampComponent campComp = entity.CampComponent;
            LevelComponent levelComp =  entity.LevelComponent;
            bool isBoss = BattleUtils.IsBoss(entity);
            // if (BattleDataManager.Instance.BattleMode == BattleMode.GuildBoss && isBoss)
            //     return;
            // if (isBoss)
            // {
            //     tempBossEntityId = entity.ID;
            //     bossHPMPObj.gameObject.SetActive(true);
            //     bossHPMPObj.SetEntity(entity, campComp);
            //     bossHPMPObj.Init(); 
            // }
            // else
            {
                BattleUINormalHpObj hpObj = hpBarPool.Get();
                if(hpObj == null)
                    hpObj = GameObject.Instantiate(battleHPMPObj,transform);
                hpObj.gameObject.SetActive(true);
                if (BattleUtils.IsHero(entity.CampComponent))
                    hpObj.SetHpBarVisible(false);
                hpObj.SetBaseUI(baseUI);
                hpObj.SetEntity(entity,campComp,isBoss);
                hpObj.Init(); 
                // 血条跟随怪物显示倍率
                hpObj.transform.localScale = Vector3.one * ViewBornManager.GetAdventureMonsterDisplayScale(entity);
                if (BattleDataManager.Instance.BattleMode == BattleMode.PVELineMain &&
                    (BattleUtils.IsElite(entity) || BattleUtils.IsBoss(entity)))
                    hpObj.gameObject.SetActive(true);
                // if(levelComp != null)
                //     hpObj.SetLv(levelComp.Lv); 
                hpMPObjs.TryAdd(id,hpObj);
                LifeComponent lifeComp = entity.LifeComponent;
                long totalHp = BattleCalcUtils.GetAllAttrVal(entity,AttributeType.Hp);
                hpObj.SetHPData(lifeComp.LifeHP,totalHp);
                PrefabComponent prefabComp = entity.PrefabComponent;
                if (prefabComp.BattleObj != null)
                {
                    Vector3 wPos = prefabComp.BattleObj.hpTr.position;
                    Vector3 pos = Camera.main.WorldToScreenPoint(wPos);
                    RectTransform reft = (RectTransform)transform;
                    RectTransformUtility.ScreenPointToLocalPointInRectangle(reft, pos, uiCamera, out Vector2 uiPos);
                    hpObj.SetPosition(ref uiPos);
                }
            }
        }

        private void OnEntityRemoveObj(int id)
        {
            EntityBase entity = BattleDataManager.Instance.GetEntity(BattleDataManager.Instance.GetWorld(), id);
            // if (tempBossEntityId == id)
            // {
            //     tempBossEntityId = -1;
            //     if (BattleDataManager.Instance.BattleMode != BattleMode.PVELineMain && BattleDataManager.Instance.BattleMode != BattleMode.WorldBoss)
            //         bossHPMPObj.gameObject.SetActive(false);
            // }

            if(!hpMPObjs.TryGetValue(id,out var hPMPObj))
                return;
            if(hPMPObj != null)
                hpBarPool.Put(hPMPObj);
            hpMPObjs.Remove(id);
        }

        /// <summary>
        /// 更新血条或者飘字
        /// </summary>
        private void OnUILateUpdate()
        {
            RefreshHPMP();
        }

        private void RefreshHPMP()
        {
            List<int> invalidEntityIds = null;
            foreach (var hpPair in hpMPObjs)
            {
                int key = hpPair.Key;
                EntityBase entity = BattleDataManager.Instance.GetEntity(BattleDataManager.Instance.GetWorld(), key);
                BattleUINormalHpObj hpObj = hpPair.Value;
                // 旧 World 销毁或实体 ID 复用时，立即回收失效血条。
                if (!BattleUtils.IsLifeBodyEx(entity) || hpObj == null || hpObj.Entity != entity || entity.CampComponent == null)
                {
                    invalidEntityIds ??= new List<int>();
                    invalidEntityIds.Add(key);
                    continue;
                }
                if (entity.VanishComponent != null)
                {
                    if (entity.VanishComponent.State == VANISH_STATE.Active)
                    {
                        hpObj.gameObject.SetActive(false);
                    }
                    else
                    {
                        hpObj.gameObject.SetActive(true);  
                    }
                }
                
                if(!hpObj.gameObject.activeSelf)
                    continue;
                PrefabComponent prefabComp = entity.PrefabComponent;
                LifeComponent lifeComp = entity.LifeComponent;
                long totalHp = BattleCalcUtils.GetAllAttrVal(entity,AttributeType.Hp);
                if(prefabComp != null && prefabComp.BattleObj != null)
                {
                    // if (prefabComp.BattleObj == null)
                    //     continue;
                    Vector3 wPos = prefabComp.BattleObj.hpTr.position;
                    hpObj.SetHPData(lifeComp.LifeHP,totalHp);
                    Vector3 pos = Camera.main.WorldToScreenPoint( wPos);
                    RectTransform reft = (RectTransform)transform;
                    RectTransformUtility.ScreenPointToLocalPointInRectangle(reft, pos,uiCamera, out Vector2 uiPos);
                    hpObj.SetPosition(ref uiPos);
                }
            }

            if (invalidEntityIds != null)
            {
                foreach (int entityId in invalidEntityIds)
                {
                    if (hpMPObjs.TryGetValue(entityId, out BattleUINormalHpObj hpObj) && hpObj != null)
                        hpBarPool.Put(hpObj);
                    hpMPObjs.Remove(entityId);
                }
            }

            // if (bossHPMPObj != null)
            // {
            //     bossHPMPObj.SetHPData(0,0);
            // }
        }
    }
}


#endif  // [disabled]
