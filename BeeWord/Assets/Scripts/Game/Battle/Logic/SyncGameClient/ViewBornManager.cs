using System;
using System.Collections.Generic;
using UnityEngine;
using BGame.Battle.TrueSync;
using SP.Framework;
using Slot.Config;
using Slot.Game;
using SP.Base;
using Cysharp.Threading.Tasks;
using Slot.Data;

namespace BGame.Battle.Client
{
    public class ViewBornManager
    {
        static ViewBornManager ins;
        private Transform HeroLayer;
        private Transform BulletLayer;
        private Transform FullFxLayer; //全屏特效挂点
        private Transform BottomLayer; 
        private BattleGridView battleGridView;
        private bool drawCollisionBody = false;

        public bool isDrawCollisionBody
        {
            get => drawCollisionBody;
            set
            {
                if (drawCollisionBody == value)
                    return;

                drawCollisionBody = value;
                battleGridView?.SetVisible(value);
            }
        }

        public BattleViewObject MainHeroObj = null;
        // 已从逻辑世界移除、正在等待死亡动画结束的表现对象。
        // 切换战斗会取消 BattleTime 调度，因此必须单独持有并在 Clear 时立即回收。
        private readonly HashSet<PrefabComponent> pendingReleaseComponents = new HashSet<PrefabComponent>();
        private const string doorPath = "prefabs/model/function/door.prefab";

        public static ViewBornManager Instance
        {
            get
            {
                if (ins == null) ins = new ViewBornManager();
                return ins;
            }
        }
     
        private ViewBornManager()
        {
            
        }

        public void Clear()
        {
            ReleasePendingBattleEntities();
            MainHeroObj = null;
        }

        private void ReleasePendingBattleEntities()
        {
            if (pendingReleaseComponents.Count == 0)
                return;

            List<PrefabComponent> pendingComponents = new List<PrefabComponent>(pendingReleaseComponents);
            pendingReleaseComponents.Clear();
            for (int i = 0; i < pendingComponents.Count; i++)
                _ReleaseBattleEntity(pendingComponents[i]);
        }

        public void SetViewLayer(Transform battleRoot)
        {
            ReleaseBattleGridView();
            HeroLayer = null;
            BulletLayer = null;
            FullFxLayer = null;
            BottomLayer = null;
            if (battleRoot == null)
                return;

            Transform heroLayer = battleRoot.Find("hero_layer");
            Transform bulletLayer = battleRoot.Find("bullet_layer");
            Transform sceneEffRoot = battleRoot.Find("scene_eff_root");
            Transform bottomLayer = battleRoot.Find("bottom_layer");
            HeroLayer = heroLayer;
            BulletLayer = bulletLayer;
            FullFxLayer = sceneEffRoot;
            BottomLayer = bottomLayer;
            // 独立技能效果沿用现有挂点分组 避免角色整体排序抬高后遮住子弹和全屏效果
            SetEffectLayerSortingOrder(bulletLayer, BattleObjectLayer.BulletSortingOrder);
            SetEffectLayerSortingOrder(sceneEffRoot, BattleObjectLayer.FullEffectSortingOrder);
            SetEffectLayerSortingOrder(bottomLayer, BattleObjectLayer.GroundSortingOrder);
            GameUtils.SetBattleObjectAdapt(heroLayer);
            GameUtils.SetBattleObjectAdapt(bulletLayer);
            GameUtils.SetBattleObjectAdapt(sceneEffRoot);
            GameUtils.SetBattleObjectAdapt(bottomLayer);
            CreateBattleGridView(battleRoot);
        }

        private void SetEffectLayerSortingOrder(Transform layer, int sortingOrder)
        {
            if (layer == null)
                return;

            var sortingGroup = layer.GetComponent<UnityEngine.Rendering.SortingGroup>();
            if (sortingGroup == null)
                sortingGroup = layer.gameObject.AddComponent<UnityEngine.Rendering.SortingGroup>();
            sortingGroup.sortingLayerID = 0;
            sortingGroup.sortingOrder = sortingOrder;
        }

        private void CreateBattleGridView(Transform battleRoot)
        {
            BattleGridView view = new BattleGridView();
            if (!view.Create(battleRoot))
            {
                view.Dispose();
                return;
            }

            view.SetVisible(isDrawCollisionBody);
            battleGridView = view;
        }

        private void ReleaseBattleGridView()
        {
            battleGridView?.Dispose();
            battleGridView = null;
        }

        public void RemoveAllEnetity(bool isFilterHero)
        {
            GameUtils.RemoveAllChildren(BulletLayer);
            GameUtils.RemoveAllChildren(FullFxLayer);
            GameUtils.RemoveAllChildren(BottomLayer);
            for (int i = HeroLayer.childCount - 1; i >= 0; i--)
            {
                Transform transform = HeroLayer.GetChild(i);
                if (isFilterHero)
                {
                    if (!transform.gameObject.name.ToLower().Contains("hero"))
                        GameObject.Destroy(transform.gameObject);
                }
                else
                {
                    GameObject.Destroy(transform.gameObject);
                }
            }
        }

        public void ReleaseBattleEntity(EntityBase entity, PrefabComponent prefabComp)
        {
            if (prefabComp == null)
                return;
            // 销毁战斗时直接回收表现对象
            if (entity?.World?.Sim == null || entity.World.Sim.IsTearingDown)
            {
                _ReleaseBattleEntity(prefabComp);
                return;
            }
            CampComponent campComp = entity.CampComponent;
            prefabComp.BattleObj?.Dead(false);
            if (BattleUtils.IsMonster(campComp) || BattleUtils.IsPartner(campComp))
            {  
                if (prefabComp.BattleObj != null)
                {
                    float time = prefabComp.BattleObj.GetDeadAnimTime() + 0.5f;
                    pendingReleaseComponents.Add(prefabComp);
                    entity.World.Sim.battleTime.CreateSchedule(() =>
                    {
                        if (!pendingReleaseComponents.Contains(prefabComp))
                            return;
                        _ReleaseBattleEntity(prefabComp);
                    }, time);
                }
            } 
            else
            {
                _ReleaseBattleEntity(prefabComp);
            } 
        }

        public void _ReleaseBattleEntity(PrefabComponent prefabComp)
        {
            if (prefabComp == null)
                return;

            pendingReleaseComponents.Remove(prefabComp);
            prefabComp.BattleObj?.Destory();
            if (prefabComp.BattleObj != null)
            {
                // GameObject.DestroyImmediate(prefabComp.ScGameObj);
                BattleViewManager.Instance.PutPool(prefabComp.PrefabPath,prefabComp.BattleObj.gameObject);
                // prefabComp.ScGameObj = null;
                prefabComp.BattleObj = null;
            }
        }

        public async UniTask CreateCheatHeroEntity()
        {
            string path = $"prefabs/model/hero/hero.prefab";
            GameObject gameObject = await ManagerCenter.ResMgr.UniTaskInstantiateAsync(path, HeroLayer, false);
            gameObject.transform.SetParent(HeroLayer);    
            gameObject.transform.localPosition = new Vector3(BattleConst.HERO_POS[0], BattleConst.HERO_POS[1], 0); 
            gameObject.transform.localEulerAngles = Vector3.zero;
            gameObject.transform.localScale = Vector3.one;

            MainHeroObj = gameObject.GetComponent<BattleViewObject>();
            ((BattleHero)MainHeroObj).InitDefaultSkins();
        }

        public async UniTask<PrefabComponent> CreateBattleEntity(EntityBase entity)
        {
            // 保存发起加载时的战斗引用
            Simulation ownerSimulation = entity?.World?.Sim;
            if (ownerSimulation == null || ownerSimulation.IsTearingDown || ownerSimulation.IsDisposed)
                return null;
             // BattleLog.LogError("prefabs System OnEntityCompAdd = " + entity.ID);
            PrefabComponent prefabComponent = entity.PrefabComponent;
            CampComponent campComp = entity.CampComponent;
            // 只有主英雄才复用MainHeroObj 战斗中途上阵的其他英雄必须各自创建表现 否则会和主英雄抢同一个表现对象
            if (BattleUtils.IsHero(campComp) && campComp.CampType == CAMP_TYPE.CampAttack && MainHeroObj != null &&
                entity == (entity.World as EntityWorld)?.HeroEntity &&
                entity.World.Sim.SimBattleMode == BattleMode.PVELineMain)
            {
                MainHeroObj.ReInit(MainHeroObj.gameObject, entity);
                GameEvent.BattleContainer.TriggerEvent(BattleEventType.EntityInitObj,entity.ID);
                return null;
            }
            //isCreateOk = false;
            if (campComp != null && prefabComponent != null && prefabComponent.BattleObj?.gameObject == null)
            {
                //isCreateOk = true;
                // BattleLog.LogError("prefabs System OnEntityCompAdd =22222 " );
                if (BattleUtils.IsBullet(campComp)) //子弹
                {
                    BulletCfg bullet = BattleCfgManager.BulletColl.GetDataById(campComp.CfgId);
                    string preStr = "";
                    if (bullet.TrapSkin == 1 && campComp.WeaponId > 0)
                    {
                        int modeId = ConfigCenter.WeaponCfgColl.GetDataById(campComp.WeaponId).Model;
                        preStr = string.Format("_{0:D4}", modeId);
                    }

                    if (bullet.TrackType == (int)BulletType.GlobalScreen)
                    {
                        prefabComponent.PrefabPath = "prefabs/model/alpha_bullet_0.prefab";
                        CreateFullEffect(bullet.FxTarget);
                    }
                    else
                    {
                        if (bullet.BulletRes == null || bullet.BulletRes == string.Empty)
                            prefabComponent.PrefabPath = "prefabs/model/alpha_bullet_0.prefab";
                        else
                            prefabComponent.PrefabPath = string.Format(GameConst.BulletSceneSpinePath, bullet.BulletRes+preStr);
                        
                    }
                }
                else if (BattleUtils.IsPartner(campComp))
                {
                    PartnerCfg partner = ConfigCenter.PartnerCfgColl.GetDataById(campComp.CfgId);
                    string Model = "";
                    if (partner != null)
                        Model = partner.Model;
                    else
                    {
                        MonsterCfg monster = BattleCfgManager.MonsterColl.GetDataById(campComp.CfgId);
                        Model = monster.Model;
                    }
                    prefabComponent.PrefabPath = $"prefabs/model/partner/{Model}.prefab";
                }
                else if (BattleUtils.IsBuilding(campComp))
                {
                    prefabComponent.PrefabPath = "prefabs/model/environment/wall.prefab";
                }
                else if(BattleUtils.IsHero(campComp))
                {
                    HeroMergeCfg heroMergeCfg = GetHeroMergeCfg(entity);
                    if (heroMergeCfg == null)
                    {
                        return null;
                    }

                    prefabComponent.PrefabPath = $"prefabs/model/hero/{heroMergeCfg.Model}.prefab";
                }
                else if (BattleUtils.IsTrap(campComp))
                {
                    SkillTrapCfg trap = BattleCfgManager.SkillTrapColl.GetDataById(campComp.CfgId);
                    if (trap.FxTrap == null || trap.FxTrap == string.Empty)
                        prefabComponent.PrefabPath = "prefabs/model/trap/alpha_trap_0.prefab";
                    else
                        prefabComponent.PrefabPath = string.Format("prefabs/model/trap/{0}.prefab", trap.FxTrap);
                }
                else if(BattleUtils.IsItem(campComp))
                {
                    //isCreateOk = false;
                }
                else
                {
                    MonsterCfg monster = BattleCfgManager.MonsterColl.GetDataById(campComp.CfgId);
                    prefabComponent.PrefabPath = string.Format(GameConst.MonsterSceneSpinesPath, monster.Model);
                }

                GameObject prefabObj = BattleViewManager.Instance.GetPool(prefabComponent.PrefabPath,null);
                if(prefabObj == null)
                {
                    prefabObj = await ManagerCenter.ResMgr.UniTaskInstantiateAsync(prefabComponent.PrefabPath, BattleViewManager.Instance.BattlePoolTr, false);
                    // 旧战斗加载完成的资源直接释放
                    if (ownerSimulation.IsTearingDown || ownerSimulation.IsDisposed || entity?.World?.Sim != ownerSimulation)
                    {
                        if (prefabObj != null)
                            ManagerCenter.ResMgr.ReleaseInstance(prefabObj);
                        return null;
                    }
                    // 地址缺失或加载失败时立即结束，不能把 null 传入表现初始化链。
                    if (prefabObj == null)
                    {
                        BattleLog.LogError("[ViewBornManager] 战斗 Prefab 加载失败: " + prefabComponent.PrefabPath);
                        return null;
                    }
                    //CampComponent组件没了，加载完成这个组件就销毁了。
                    if (entity.CampComponent == null || entity.DeadComponent != null)
                    {
                        BattleViewManager.Instance.PutPool(prefabComponent.PrefabPath, prefabObj);
                        return null;
                    }
                    InitPrefabObj(prefabObj,campComp,prefabComponent,entity);
                }
                else
                {
                    InitPrefabObj(prefabObj,campComp,prefabComponent,entity);
                }
                
                if (isDrawCollisionBody)
                {
                    CreateCollisionBody(entity, prefabComponent, entity.CollisionComponent).Forget();
                }
            }
            return prefabComponent;
        }
        
        //初始化御制体
        private void InitPrefabObj(GameObject obj,CampComponent campComp,PrefabComponent prefabComponent,EntityBase entity)
        {
            if (obj == null)
            {
                Debug.LogError("PrefabPath = " + prefabComponent.PrefabPath);
                return;
            }
            BattleViewObject battleObject = obj.GetComponent<BattleViewObject>();
            if (battleObject == null)
            {
                // 战斗 Prefab 必须提供 BattleViewObject，避免错误资源继续产生级联空引用。
                Debug.LogError("Prefab 缺少 BattleViewObject: " + prefabComponent.PrefabPath);
                ManagerCenter.ResMgr.ReleaseInstance(obj);
                return;
            }
            if (BattleUtils.IsTrap(campComp)) 
            {
                if (battleObject == null || !(battleObject is BattleTrap))
                    Debug.LogError("PrefabPath = " + prefabComponent.PrefabPath);
                battleObject.Init(obj, BottomLayer, entity);
            }
            else if (BattleUtils.IsBullet(campComp)) //子弹
            {
                battleObject.Init(obj, BulletLayer, entity);
            }
            else if (BattleUtils.IsHero(campComp))
            {
                HeroMergeCfg heroMergeCfg = GetHeroMergeCfg(entity);
                if (heroMergeCfg == null)
                {
                    ManagerCenter.ResMgr.ReleaseInstance(obj);
                    return;
                }

                battleObject.Init(obj, HeroLayer, entity, heroMergeCfg.Model);
            }
            else if (BattleUtils.IsMonster(campComp))
            {
                MonsterCfg monster = BattleCfgManager.MonsterColl.GetDataById(campComp.CfgId);
                battleObject.Init(obj, HeroLayer, entity, monster.Model);
            }
            else if (BattleUtils.IsBuilding(campComp))
            {
                battleObject.Init(obj, HeroLayer, entity);
                RefreshAdventureFormationSlots(obj, entity);
            }
            else
            {
                battleObject.Init(obj, HeroLayer, entity);
            }
      
            battleObject.name = $"{campComp.ObjectType.ToString()}_{campComp.CfgId}";
            prefabComponent.BattleObj = battleObject;
            if (entity.RestComponent != null)
                battleObject.Idle();
            // 五英雄共用表现链，但只记录确定性创建的中间主英雄。
            if (BattleUtils.IsHero(campComp) && campComp.CampType == CAMP_TYPE.CampAttack &&
                (entity.World as EntityWorld)?.HeroEntity == entity)
                MainHeroObj = battleObject;
            if (BattleUtils.IsHero(campComp) || BattleUtils.IsMonster(campComp))
                GameEvent.BattleContainer.TriggerEvent(BattleEventType.EntityInitObj,entity.ID);
        }

        // 将城墙五个站位显示同步为战场上实际站位的英雄 站位解锁状态同样按实际站位判定
        private void RefreshAdventureFormationSlots(GameObject wallObject, EntityBase entity)
        {
            AdventureFormationSlotView[] slotViews =
                wallObject.GetComponentsInChildren<AdventureFormationSlotView>(true);
            for (int i = 0; i < slotViews.Length; i++)
                slotViews[i].SetEmpty();

            if (slotViews.Length != BattleConst.AdventureFormationSlotCount)
            {
                BattleLog.LogError(
                    $"[ViewBornManager] 城墙布阵站位数量错误: actual={slotViews.Length}, expected={BattleConst.AdventureFormationSlotCount}");
                return;
            }

            EntityWorld world = entity?.World as EntityWorld;
            if (world?.Sim == null || world.Sim.SimBattleMode != BattleMode.PVELineMain)
                return;

            for (int i = 0; i < slotViews.Length; i++)
            {
                AdventureFormationSlotView slotView = slotViews[i];
                int slotPosition = slotView.PositionIndex;
                // 站位显示以战场实体为准 战斗中上阵的英雄不回写布阵快照也能正确显示
                HeroComponent heroComponent = BattleUtils.FindFormationHero(world, slotPosition)?.HeroComponent;
                if (heroComponent == null)
                {
                    // 空站位按功能解锁条件显示 已站英雄的站位不再显示锁定
                    bool isLocked = FormationUtils.GetPositionLockState(slotPosition, out string lockTips);
                    slotView.SetLocked(isLocked, lockTips);
                    continue;
                }

                slotView.SetLocked(false);
                slotView.SetData(heroComponent.Quality, heroComponent.Star);
            }
        }

        // 战斗中上阵英雄后立即重刷城墙站位显示
        public void RefreshAdventureFormationSlots()
        {
            EntityBase wallEntity = BattleDataManager.Instance.GetWorld()?.DefHeroEntity;
            PrefabComponent prefabComponent = wallEntity?.PrefabComponent;
            if (prefabComponent?.BattleObj == null)
            {
                BattleLog.LogError("[ViewBornManager] 刷新城墙站位失败 城墙表现对象不存在");
                return;
            }

            RefreshAdventureFormationSlots(prefabComponent.BattleObj.gameObject, wallEntity);
        }

        private HeroMergeCfg GetHeroMergeCfg(EntityBase entity)
        {
            CampComponent campComp = entity?.CampComponent;
            HeroComponent heroComp = entity?.HeroComponent;
            if (campComp == null || heroComp == null)
            {
                BattleLog.LogError("[ViewBornManager] 英雄模型配置读取失败: CampComponent 或 HeroComponent 为空");
                return null;
            }

            int heroId = campComp.CfgId;
            int quality = heroComp.Quality;
            int heroMergeCfgId = heroId * 100 + quality;
            HeroMergeCfg heroMergeCfg = BattleCfgManager.HeroMergeColl?.GetDataById(heroMergeCfgId);
            if (heroMergeCfg == null || string.IsNullOrEmpty(heroMergeCfg.Model))
            {
                BattleLog.LogError($"[ViewBornManager] HeroMergeCfg 模型配置无效: heroId={heroId}, quality={quality}, cfgId={heroMergeCfgId}");
                return null;
            }

            return heroMergeCfg;
        }

        public static float GetAdventureMonsterDisplayScale(EntityBase entity)
        {
            if (entity?.World?.Sim == null || entity.World.Sim.SimBattleMode != BattleMode.PVELineMain ||
                entity.MonsterComponent == null)
                return 1f;

            switch (entity.MonsterComponent.MonsterType)
            {
                case MONSTER_TYPE.Elite:
                    return 1.2f;
                case MONSTER_TYPE.Boss:
                    return 1.4f;
                default:
                    return 1f;
            }
        }

        public async UniTask CreateCollisionBody(EntityBase entity, PrefabComponent prefabComponent, CollisionComponent collisionComponent)
        {
            if (entity == null || prefabComponent == null)
                return;

            CampComponent campComponent = entity.CampComponent;
            if (campComponent == null || (!BattleUtils.IsHero(campComponent) && collisionComponent == null))
                return;

            BattleViewObject battleObject = prefabComponent.BattleObj;
            Simulation ownerSimulation = entity.World?.Sim;
            if (battleObject == null || GameUtils.IsNull(battleObject.gameObject) || ownerSimulation == null ||
                ownerSimulation.IsTearingDown || ownerSimulation.IsDisposed)
                return;

            int entityId = entity.ID;
            int requestVersion = battleObject.BeginCollisionBodyRequest(entity);
            if (requestVersion < 0)
                return;

            CollisionType collisionType = collisionComponent == null ? CollisionType.Circle : collisionComponent.CollType;
            float radius = collisionComponent == null ? 1.0f : collisionComponent.Radius.AsFloat() * 2;
            float width = collisionComponent == null ? 0 : collisionComponent.Width.AsFloat();
            float height = collisionComponent == null ? 0 : collisionComponent.Height.AsFloat();
            float collisionOffsetX = collisionComponent == null ? 0 : collisionComponent.OffsetX.AsFloat();
            float collisionOffsetY = collisionComponent == null ? 0 : collisionComponent.OffsetY.AsFloat();
            float moveOffsetX = entity.MoveComponent == null ? 0 : entity.MoveComponent.OffSetX.AsFloat();
            float moveOffsetY = entity.MoveComponent == null ? 0 : entity.MoveComponent.OffSetY.AsFloat();
            OBJECT_TYPE objectType = campComponent.ObjectType;
            string collisionBodyPath = collisionType == CollisionType.Circle
                ? "prefabs/model/debug/Circle_Collision_Circle.prefab"
                : "prefabs/model/debug/Circle_Collision_Box.prefab";
            GameObject collisionBody = null;
            try
            {
                // 先实例化到池根，校验通过后再挂到实体，避免迟到结果短暂污染已复用对象。
                collisionBody = await ManagerCenter.ResMgr.UniTaskInstantiateAsync(
                    collisionBodyPath, BattleViewManager.Instance.BattlePoolTr, false);
                if (collisionBody == null)
                {
                    BattleLog.LogError($"[ViewBornManager] 碰撞调试 Prefab 加载失败: {collisionBodyPath}, EntityId:{entityId}");
                    return;
                }

                collisionBody.SetActive(false);
                bool isRequestValid = !ownerSimulation.IsTearingDown && !ownerSimulation.IsDisposed &&
                                      entity.World?.Sim == ownerSimulation && entity.ID == entityId &&
                                      entity.PrefabComponent == prefabComponent && prefabComponent.BattleObj == battleObject &&
                                      !GameUtils.IsNull(battleObject.gameObject);
                if (!isRequestValid)
                    return;

                Transform parent = battleObject.transform;
                collisionBody.transform.SetParent(parent, false);
                Vector3 parentLocalScale = parent.localScale;
                collisionBody.transform.localScale = collisionType == CollisionType.Circle
                    ? new Vector3(radius / parentLocalScale.x, radius / parentLocalScale.y, radius / parentLocalScale.z)
                    : new Vector3(width / parentLocalScale.x, height / parentLocalScale.y, 1);
                collisionBody.transform.localEulerAngles = Vector3.zero;
                Vector3 collisionCenterWorld = parent.position + new Vector3(collisionOffsetX - moveOffsetX, collisionOffsetY - moveOffsetY, 0);
                collisionBody.transform.localPosition = parent.InverseTransformPoint(collisionCenterWorld);
                SetCollisionBodyColor(collisionBody, objectType);

                if (!battleObject.TrySetCollisionBody(collisionBody, requestVersion, entity))
                    return;

                collisionBody.SetActive(true);
                collisionBody = null; // 所有权已交给 BattleViewObject，回池时统一释放。
            }
            catch (Exception exception)
            {
                BattleLog.LogError($"[ViewBornManager] 创建碰撞调试对象异常, EntityId:{entityId}, Path:{collisionBodyPath}, Exception:{exception}");
            }
            finally
            {
                // 未被有效 BattleViewObject 接管的正常失败、迟到或异常结果都在这里配对释放。
                if (!GameUtils.IsNull(collisionBody))
                    ManagerCenter.ResMgr.ReleaseInstance(collisionBody);
            }
        }

        private void SetCollisionBodyColor(GameObject collisionBody, OBJECT_TYPE objectType)
        {
            SpriteRenderer spriteRenderer = collisionBody.GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
                return;

            switch (objectType)
            {
                case OBJECT_TYPE.Hero:
                    spriteRenderer.color = new Color32(64, 220, 96, 100);
                    break;
                case OBJECT_TYPE.Partner:
                    spriteRenderer.color = new Color32(64, 160, 255, 100);
                    break;
                case OBJECT_TYPE.Monster:
                    spriteRenderer.color = new Color32(255, 64, 64, 100);
                    break;
                case OBJECT_TYPE.Building:
                    spriteRenderer.color = new Color32(255, 144, 32, 100);
                    break;
                case OBJECT_TYPE.Bullet:
                    spriteRenderer.color = new Color32(255, 224, 64, 100);
                    break;
                case OBJECT_TYPE.Trap:
                    spriteRenderer.color = new Color32(224, 64, 255, 100);
                    break;
                case OBJECT_TYPE.Item:
                    spriteRenderer.color = new Color32(255, 255, 255, 100);
                    break;
                default:
                    spriteRenderer.color = new Color32(128, 128, 128, 100);
                    break;
            }
        }

        //创建全屏特效
        public void CreateFullEffect(string effectName)
        {
            if (effectName == null || effectName == string.Empty)
                return;
            string path = string.Format("prefabs/battle_effect/{0}.prefab", effectName);
            GameObject effectObj = BattleViewManager.Instance.GetPool(path,FullFxLayer);
            if(effectObj == null)
            {
                string effectPath = path;
                ManagerCenter.ResMgr.InstantiateAsync(path, FullFxLayer, false, (gameObj) =>
                {
                    if(gameObj == null)
                        return;
                    InitFullEffect(effectPath,gameObj);
                });
            }
            else
            {
                string effectPath = path;
                InitFullEffect(effectPath,effectObj);
            }
        }

        private void InitFullEffect(string path,GameObject gameObj)
        {
            gameObj.transform.localScale = Vector3.one;
            gameObj.transform.localPosition = Vector3.zero;
            if (BattleDataManager.Instance.CampSelf == CAMP_TYPE.CampDef)
                gameObj.transform.localEulerAngles = new Vector3(0, 0, 180);
            else
                gameObj.transform.localEulerAngles = Vector3.zero;

            SetParticleTimeScale(gameObj, BattleController.Instance.GetBattleSpeed());
            RETime.Instance.CreateSchedule(() =>
            {
                if (!GameUtils.IsNull(gameObj))
                {
                    BattleViewManager.Instance.PutPool(path,gameObj);
                }
            }, 5);//默认全屏特效时间最长5s
        }

        public void CreateSpecialEffect(string effectName, Vector3 position)
        {
            if (string.IsNullOrEmpty(effectName) || BottomLayer == null)
                return;

            string path = string.Format("prefabs/model/trap/{0}.prefab", effectName);
            Transform parent = BottomLayer;
            GameObject effectObj = BattleViewManager.Instance.GetPool(path, parent);
            if (effectObj == null)
            {
                ManagerCenter.ResMgr.InstantiateAsync(path, parent, false, (gameObj) =>
                {
                    if (GameUtils.IsNull(gameObj))
                        return;
                    if (parent != BottomLayer)
                    {
                        BattleViewManager.Instance.PutPool(path, gameObj);
                        return;
                    }

                    InitSpecialEffect(path, gameObj, position);
                });
                return;
            }

            InitSpecialEffect(path, effectObj, position);
        }

        private void InitSpecialEffect(string path, GameObject gameObj, Vector3 position)
        {
            gameObj.transform.localScale = Vector3.one;
            gameObj.transform.localPosition = position;
            gameObj.transform.localEulerAngles = Vector3.zero;
            SetParticleTimeScale(gameObj, BattleController.Instance.GetBattleSpeed());
            RETime.Instance.CreateSchedule(() =>
            {
                if (!GameUtils.IsNull(gameObj))
                    BattleViewManager.Instance.PutPool(path, gameObj);
            }, 5);
        }

         /// <summary>
        /// 设置粒子速度
        /// </summary>
        public void SetParticleTimeScale(GameObject obj, float timeScale)
        {
            var list = obj.transform.GetComponentsInChildren<ParticleSystem>();
            foreach (var par in list)
            {
                var main = par.main;
                main.simulationSpeed = timeScale;
            }
        }

        //创建传送门
        public void CreateTransDoor(Vector3 pos)
        {
            string path = doorPath;
            ManagerCenter.ResMgr.InstantiateAsync(path, HeroLayer, false, (gameObj) =>
            {
                if(gameObj == null)
                    return;
                
                gameObj.transform.localScale = Vector3.one;
                gameObj.transform.localPosition = pos;
                gameObj.transform.localEulerAngles = Vector3.zero;
                 RETime.Instance.CreateSchedule(() =>
                {
                    if (!GameUtils.IsNull(gameObj))
                    {
                        Animator animator = gameObj.transform.GetComponentsInChildren<Animator>()[0];
                        animator.Play("disappear");
                    }
                }, 2);

                RETime.Instance.CreateSchedule(() =>
                {
                    if (!GameUtils.IsNull(gameObj))
                    {
                        BattleViewManager.Instance.PutPool(path,gameObj);
                    }
                }, 5);
            });
        
        }
    }
}
