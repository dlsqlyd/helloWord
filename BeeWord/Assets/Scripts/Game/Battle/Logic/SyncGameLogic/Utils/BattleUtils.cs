using System.Collections.Generic;
using System;
using BGame.Battle.TrueSync;
using Slot.Config;
using System.Linq; 
using Slot.Game; 
using BGame.Battle.Client;

namespace BGame.Battle
{
    public static class BattleUtils
    {
        public static void Clear()
        {
        }

        public static bool IsVanished(EntityBase entity)
        {
            if (entity == null)
                return false;
            VanishComponent vanishComp = entity.VanishComponent;
            return vanishComp != null && vanishComp.State == VANISH_STATE.Active;
        }

        public static bool IsLifeBodyEx(EntityBase entity)
        {
            if(entity == null)
                return false;
            bool isDead = entity.DeadComponent != null;
            if (isDead)
                return false;
            CampComponent camp = entity.CampComponent;
            if(camp == null)
                return false;
            if(IsOther(camp))
                return false;
            if(IsVanished(entity))
                return false;
            return true;
        }

        public static bool IsLifeBody(EntityBase entity)
        { 
             return IsLifeBodyEx(entity);
            // if(entity == null)
            //     return false;
            // bool isDead = entity.DeadComponent != null;
            // if (isDead)
            //     return false;
            // CampComponent camp = entity.CampComponent;
            // if(camp == null)
            //     return false;
            // if(IsItem(camp))
            //     return false;
            // bool isExecutable = camp.IsExecutable;
            // if (!isExecutable)
            //     return false;
            // return true;
        }

        //检测延时组件
        public static bool CheckDelayCompFinsh(EntityBase entity)
        {
            if(entity == null)
                return true;
            DelayComponent delayComp = entity.DelayComponent;
            if(delayComp == null)
                return true;
            //如果当前延时还没有到，那么这个entity实际还没有激活但是存在
            return delayComp.DelayState == DELAY_STATE.Finish;
        }

        public static void CreateSplitSpecialFxCommands(EntityBase hitEntity, JInt bulletCfgId)
        {
            if (hitEntity == null || !CommandUtils.IsCanCreateCommand(hitEntity.LogicCommandComponent))
                return;
            BulletCfg bulletCfg = BattleCfgManager.BulletColl.GetDataById(bulletCfgId);
            if (bulletCfg == null || bulletCfg.SpecialFxDelay == null || bulletCfg.SpecialFx == null)
                return;
            if (bulletCfg.SpecialFxDelay.Count != bulletCfg.SpecialFx.Count)
            {
                BattleLog.LogError($"BulletCfg:{bulletCfgId} SpecialFxDelay 和 SpecialFx 长度不一致");
                return;
            }

            for (int i = 0; i < bulletCfg.SpecialFx.Count; i++)
            {
                Fx specialFx = bulletCfg.SpecialFx[i];
                if (specialFx == null || string.IsNullOrEmpty(specialFx.FxName))
                    continue;
                CommandUtils.CreatePlayEffectCommand(hitEntity, specialFx.FxName, specialFx.Bind,
                    Math.Max(bulletCfg.SpecialFxDelay[i], 0), 5000);
            }
        }

        public static void SetEntityDead(EntityBase entity) 
        { 
            entity.LifeComponent.LifeTime = entity.World.CurTime - 1;
        }

        public static void SetBossModeDie(EntityBase entity)
        {
            JInt count = entity.comps.Length;
            for (int i = 0; i < count; i++) // 0: CampCompoent 1:AttrComponent 2:MoveComponent 3:CollisionComponent 所以不移除
            {
                if(entity.comps[i] == null)
                    continue;
                entity.comps[i].IsExecutable = false;
            }
            CampComponent campComp = entity.CampComponent;
            AddDeadTag(campComp,entity,99999999);
            PrefabComponent prefabComp = entity.PrefabComponent;
            if(prefabComp == null)
                return;
            //死亡播放动画
            prefabComp.BattleObj?.Dead(false);
        }
        
        /// <summary>
        /// 设置Entity死亡
        /// </summary> 
        public static void SetEntityDelayDead(EntityBase entity) 
        {
            CampComponent campComp = entity.CampComponent;        
            JInt count = entity.comps.Length;
            for (int i = 0; i < count; i++) // 0: CampCompoent 1:AttrComponent 2:MoveComponent 3:CollisionComponent 所以不移除
            {
                if(entity.comps[i] == null)
                    continue;
                if (i < 6)
                    entity.comps[i].IsExecutable = false;
                else
                {
                    string name = entity.comps[i].Name;
                    entity.compMap.Remove(name);
                    entity.RemoveComp(i);
                }
            }
            BattleLog.Log("time:"+ entity.World.CurTime + "EntityDelayDead EntityID:" + entity.ID + " type " + entity.CampComponent.ObjectType + " CfgId:" + entity.CampComponent.CfgId);
            AddDeadTag(campComp,entity);
        }

        private static void AddDeadTag(CampComponent campComp,EntityBase entity,long delay = 0)
        {
            DeadComponent deadComp = entity.DeadComponent;
            if (deadComp == null)
            {
                deadComp = entity.World.componentPool.GetObject<DeadComponent>(); 
                entity.AddComp<DeadComponent>(deadComp);
            }
            deadComp.BeginDeadTime = entity.World.CurTime;
            if (IsHero(campComp))
                deadComp.DeadTime = entity.World.CurTime + 8000 + delay; //保存尸体10s
            else if (IsMonster(campComp))
                deadComp.DeadTime = entity.World.CurTime + 3000 + delay; //保存尸体5s
            else
                deadComp.DeadTime = entity.World.CurTime + 2000 + delay; //保存尸体1s
            
        }

        //设置英雄死亡
        public static void SetHeroDead(EntityBase entity)
        {
            JInt count = entity.comps.Length;
            for (int i = 0; i < count; i++) // 0: CampCompoent 1:AttrComponent 2:MoveComponent 3:CollisionComponent 所以不移除
            {
                if(entity.comps[i] == null)
                    continue;
                entity.comps[i].IsExecutable = false;
            }
            if (entity.World.IsClient)
                GameEvent.BattleContainer.TriggerEvent(BattleEventType.HeroDead,entity.ID);
            PrefabComponent prefabComp = entity.PrefabComponent;
            AddDeadTag(entity.CampComponent, entity);
            if(prefabComp == null)
                return;
            //死亡播放动画
            prefabComp.BattleObj?.Dead(true);
        }
    
        public static bool IsHero(CampComponent campComponent) 
        { 
           return campComponent.ObjectType == OBJECT_TYPE.Hero;
        }

        public static bool IsBullet(CampComponent campComponent ) 
        { 
            return campComponent.ObjectType == OBJECT_TYPE.Bullet;
        }

        public static bool IsPartner(CampComponent campComponent) 
        { 
            return campComponent.ObjectType == OBJECT_TYPE.Partner;
        }

        public static bool IsMonster(CampComponent campComponent ) 
        {  
            return campComponent.ObjectType == OBJECT_TYPE.Monster;
        }

        // 是否建筑单位
        public static bool IsBuilding(CampComponent campComponent)
        {
            return campComponent != null && campComponent.ObjectType == OBJECT_TYPE.Building;
        }

        public static bool IsBoss(EntityBase entity) 
        {
            if (entity.CampComponent.ObjectType == OBJECT_TYPE.Monster)
            {
                return entity.MonsterComponent.MonsterType == MONSTER_TYPE.Boss;
            }

            return false;
        }
        
        public static bool IsElite(EntityBase entity) 
        {
            if (entity.CampComponent.ObjectType == OBJECT_TYPE.Monster)
            {
                return entity.MonsterComponent.MonsterType == MONSTER_TYPE.Elite;
            }

            return false;
        }

        public static bool IsTrap(CampComponent campComponent) 
        { 
            return campComponent.ObjectType == OBJECT_TYPE.Trap;
        }

        public static bool IsItem(CampComponent campComponent) 
        { 
            return campComponent.ObjectType == OBJECT_TYPE.Item;
        }

        //用处判断非主角，随从，英雄
        public static bool IsOther(CampComponent campComponent)
        {
            // Building属于战斗单位，不算Other
            return campComponent.ObjectType >= OBJECT_TYPE.Bullet;
        }

        public static bool IsMoving(MoveComponent moveComp) 
        { 
            if (moveComp.IsStopMove)   
                return false;
            if (moveComp.DirX != 0 || moveComp.DirY != 0)
                return true;
            return false;
        }

        public static FP Disance(EntityBase entityA, EntityBase entityB) 
        { 
            MoveComponent moveA = entityA.MoveComponent;
            MoveComponent moveB = entityB.MoveComponent;
            FP dis = (FP) FP.Sqrt((moveA.PosX - moveB.PosX)*(moveA.PosX - moveB.PosX) + (moveA.PosY - moveB.PosY)*(moveA.PosY - moveB.PosY));
            return dis;
        }

        //todo 支持矩圆碰撞
        public static bool IsCollision(EntityBase entityA, EntityBase entityB, float extraDis = 0f) 
        { 
            if (entityA.ID == entityB.ID)
                return false;
            MoveComponent moveA = entityA.MoveComponent;
            MoveComponent moveB = entityB.MoveComponent;
            CollisionComponent collisionA = entityA.CollisionComponent;
            CollisionComponent collisionB = entityB.CollisionComponent;
            if (collisionA == null || collisionB == null)
                return false;
            if (collisionA.CollType == CollisionType.Circle && collisionB.CollType == CollisionType.Circle)
            {
                return IsCircleByCircle(collisionA, moveA.PosX + collisionA.OffsetX, moveA.PosY + collisionA.OffsetY, collisionB, moveB.PosX + collisionB.OffsetX, moveB.PosY + collisionB.OffsetY, extraDis);
            }
            else if (collisionA.CollType == CollisionType.Rect && collisionB.CollType == CollisionType.Circle)
            {
                return IsCircleByRect(collisionB, moveB.PosX + collisionB.OffsetX, moveB.PosY + collisionB.OffsetY, collisionA, moveA.PosX + collisionA.OffsetX, moveA.PosY + collisionA.OffsetY, extraDis);
            }
            else if (collisionA.CollType == CollisionType.Circle && collisionB.CollType == CollisionType.Rect)
            {
                return IsCircleByRect(collisionA, moveA.PosX + collisionA.OffsetX, moveA.PosY + collisionA.OffsetY, collisionB, moveB.PosX + collisionB.OffsetX, moveB.PosY + collisionB.OffsetY, extraDis);
            }
            return false;
        }

        public static bool IsCircleByRect(CollisionComponent circleA, FP posAX, FP posAY, CollisionComponent rectB, FP posBX, FP posBY, float extraDis) 
        { 
            FP width = rectB.Width + circleA.Radius * 2 + extraDis * 2;
            FP heigth = rectB.Height + circleA.Radius * 2 + extraDis * 2;
            if (posAX <= posBX + width / 2.0f && posAX >= posBX - width / 2.0f && posAY <= posBY + heigth / 2.0f &&  posAY >= posBY - heigth / 2.0f)
            {
                return true;
            }
            return false;
        }

        public static bool IsCircleByCircle(CollisionComponent circleA, FP posAX, FP posAY, CollisionComponent circleB, FP posBX, FP posBY, float extraDis) 
        { 
            FP dis = (FP) FP.Sqrt((posAX - posBX)*(posAX - posBX) + (posAY - posBY)*(posAY - posBY));
            if (dis <= circleA.Radius + circleB.Radius + extraDis)
                return true;
            return false;
        }

        //根据 x,y的公式，默认发射点在坐标原点，已知 v0 和 g，目标点 x1 y1，联合求得发射角度a和时间t
        //isHigh: 高抛线/低抛线
        public static void GetParabolaParma(out FP t, out FP a, FP x1, FP y1, FP v0, bool isHigh = false)
        {
            float g = BattleConst.GRAVITY_NUM;
            FP v02 = v0 * v0; 
            FP gy1 = g * y1; 
            FP numb = (gy1 - v02) * (gy1 - v02);
            FP numa = 0;
            if (isHigh)
                numa = (((v02 - gy1 + FP.Sqrt((numb - g*g*(x1*x1 + y1*y1)))) / g) + y1) / x1;
            else
                numa = (((v02 - gy1 - FP.Sqrt((numb - g*g*(x1*x1 + y1*y1)))) / g) + y1) / x1;
            a = FP.Atan(numa);
            t = x1 / (v0 * FP.Cos(a));
        }

        //所有敌方 战车或者怪物单位 且 和自己两栖一样的单位 距离在攻击范围内触发
        public static bool IsCanFireOther(List<EntityBase> entityList, EntityBase attackEntity, out EntityBase beAttackEntity)
        {
            if(attackEntity == null)
            {
                beAttackEntity = null;
                return false;
            }
            JInt count = entityList.Count;
            CampComponent attackCamp = attackEntity.CampComponent;
            float raduis = 1f;
            if (attackEntity.CollisionComponent != null)
            {
                raduis = attackEntity.CollisionComponent.Radius.AsFloat();
            }
            AttackComponent atkComp = attackEntity.AttackComponent;
            for (int i = 0; i < count; i++) 
            {
                EntityBase entity = entityList[i];
                if (!BattleUtils.IsLifeBody(entity))
                    continue;
                CampComponent campComp = entity.CampComponent;
                if (attackCamp.CampType != campComp.CampType && (IsMonster(campComp) || IsHero(campComp) || IsPartner(campComp) || IsBuilding(campComp)))
                {
                    float extradis = atkComp.AttackDis.AsFloat() + GridToWorld(atkComp.OffAtkDis).AsFloat();
                    if (IsCollision(entity, attackEntity, extradis > raduis ? extradis - raduis : 0f))
                    {
                        beAttackEntity = entity;
                        return true;
                    }
                }
            }
            beAttackEntity = null;
            return false;
        }

        //是否从攻击到移动状态（停火）
        public static bool IsStopFireOther(List<EntityBase> entityList, EntityBase attackEntity)
        {
            if(attackEntity == null)
            {
                return false;
            }
            JInt count = entityList.Count;
            CampComponent attackCamp = attackEntity.CampComponent;
            for (int i = 0; i < count; i++) 
            {
                EntityBase entity = entityList[i];
                if (!BattleUtils.IsLifeBody(entity))
                    continue;
                CampComponent campComp = entity.CampComponent;
                if (attackCamp.CampType != campComp.CampType && (IsMonster(campComp) || IsHero(campComp) || IsPartner(campComp) || IsBuilding(campComp)))
                {
                    float raduis = 1f;
                    if (attackEntity.CollisionComponent != null)
                    {
                        raduis = attackEntity.CollisionComponent.Radius.AsFloat();
                    }
                    AttackComponent atkComp = attackEntity.AttackComponent;
                    float extradis = atkComp.AttackRange.AsFloat() + GridToWorld(atkComp.OffAtkDis).AsFloat();
                    if (IsCollision(entity, attackEntity, extradis > raduis ? extradis - raduis : 0f))
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        //判断是否多人碰撞到一起
        public static List<EntityBase> IsCollisions(List<EntityBase> entityList, EntityBase attackEntity,float extraDis)
        {
            List<EntityBase> beAttackEntitys = null;
            if(attackEntity == null)
                return beAttackEntitys;
            JInt count = entityList.Count;
            CampComponent attackCamp = attackEntity.CampComponent;
            for (int i = 0; i < count; i++) 
            {
                EntityBase entity = entityList[i];
                if (!IsLifeBody(entity))
                    continue;
                CampComponent campComp = entity.CampComponent;
                if (attackCamp.CampType != campComp.CampType && (IsMonster(campComp) ||IsHero(campComp) || IsPartner(campComp)))
                {
                    if (IsCollision(entity, attackEntity,extraDis))
                    {
                        if(beAttackEntitys == null)
                            beAttackEntitys = new List<EntityBase>();
                        beAttackEntitys.Add(entity);
                    }
                }
            }
            return beAttackEntitys;
        }

        /// <summary>
        /// 序列化所有战数据
        /// </summary> 
        public static byte[] WriteWorld(WorldBase world)
        {
            using(ByteBuffer buffer = new ByteBuffer())
            {
                buffer.WriteInt32(world.CurTime);
                buffer.WriteInt32(world.FrameCount);
                //all entity
                JInt count = world.m_entityList.Count;
                buffer.WriteInt32(count);
                string log = "";
                for (int i = 0; i < count; i++)
                {
                    EntityBase entity = world.m_entityList[i];
                    buffer.WriteInt32(entity.ID);
                    buffer.WriteString(entity.name);
                    JInt len = entity.comps.Length;
                    JInt size = 0;
                    for (int j = 0; j < len; j++)
                    {
                        if (entity.comps[j] != null && !entity.comps[j].IsClientComp)
                            size++;
                    }
                    buffer.WriteInt32(size);
                    for (int j = 0; j < len; j++)
                    {
                        ComponentBase componentBase = entity.comps[j];
                        if (componentBase != null && !entity.comps[j].IsClientComp)
                        {
                            buffer.WriteString(componentBase.GetType().FullName.Replace("BGame.Battle.", ""));
                            buffer.WriteBytes(componentBase.Serialize(false, ref log));
                        }
                    }
                }
                var keys = world.m_singleCompDict.Keys.ToList();
                keys.Sort((a, b) => a.CompareTo(b));
                buffer.WriteInt32(keys.Count);
                for (int i = 0; i < keys.Count; i++)
                {
                    ComponentBase comp = world.m_singleCompDict[keys[i]];
                    buffer.WriteString(comp.GetType().FullName.Replace("BGame.Battle.", ""));
                    buffer.WriteBytes(comp.Serialize(false, ref log));
                }
                buffer.WriteInt32(world.AutoEntityID);
                return buffer.Getbuffer();
            }
        }

        public static void ReadWorld(WorldBase world, byte[] bytes)
        {
            using (ByteBuffer buffer = new ByteBuffer(bytes))
            {
                world.CurTime = buffer.ReadInt32();
                world.FrameCount = buffer.ReadInt32();
                //all entity
                JInt count = buffer.ReadInt32();
                for (int i = 0; i < count; i++)
                {
                    JInt ID = buffer.ReadInt32();
                    string name = buffer.ReadString();
                    EntityBase entity = world.CreateEntity(name, ID);
                    JInt len = buffer.ReadInt32();
                    for (int j = 0; j < len; j++)
                    {
                        string compName = buffer.ReadString();
                        Type compType = Type.GetType("BGame.Battle." + compName);
                        ComponentBase comp = (ComponentBase)compType.Assembly.CreateInstance(compType.FullName);
                        comp.Deserialize(buffer.ReadBytes());
                        entity.AddComp(compName, comp);
                    }
                }
                world.m_entityList.Sort((a, b) => a.ID - b.ID);
                count = buffer.ReadInt32();
                for (int i = 0; i < count; ++i)
                {

                    string name = buffer.ReadString();
                    SingletonComponent comp = world.GetSingletonComp(name);
                    comp.Deserialize(buffer.ReadBytes());
                }
                world.AutoEntityID = buffer.ReadInt32();
            }
        }

        //根据快照缓存覆盖逻辑世界
        public static void CoverWorldByBytes(WorldBase world, byte[] bytes)
        {
            Dictionary<int, int> exitEntity = new Dictionary<int, int>();
            using (ByteBuffer buffer = new ByteBuffer(bytes))
            {
                world.CurTime = buffer.ReadInt32();
                world.FrameCount = buffer.ReadInt32();
                //all entity
                JInt count = buffer.ReadInt32();
                for (int i = 0; i < count; i++)
                {
                    JInt ID = buffer.ReadInt32();
                    string name = buffer.ReadString();
                    EntityBase entity = null;
                    if (world.GetEntityIsExist(ID))
                        entity = world.GetEntity(ID);
                    else
                        entity = world.CreateEntity(name, ID);
                    JInt len = buffer.ReadInt32();
                    exitEntity.Add(ID, 1);
                    Dictionary<int, int> exitComps = new Dictionary<int, int>();
                    exitComps.Add(world.componentType.GetComponentIndex("PrefabComponent"), 1);
                    for (int j = 0; j < len; j++)
                    {
                        string compName = buffer.ReadString();
                        if (entity.GetExistComp(compName))
                        {
                            ComponentBase comp = entity.GetComp(compName);
                            comp.Clear();
                            comp.Deserialize(buffer.ReadBytes());
                        }
                        else
                        {
                            Type compType = Type.GetType("BGame.Battle." + compName);
                            ComponentBase comp = (ComponentBase)compType.Assembly.CreateInstance(compType.FullName);
                            comp.Deserialize(buffer.ReadBytes());
                            entity.AddComp(compName, comp);
                        }
                        exitComps.Add(world.componentType.GetComponentIndex(compName), 1);
                    }
                    //移除多余的组件
                    for (int k = 0; k < entity.comps.Length; k++)
                    {
                        if (entity.comps[k] != null && !exitComps.ContainsKey(k))
                        {
                            entity.RemoveComp(k);
                        }
                    }
                }
                //移除多余的entity
                JInt size = world.m_entityList.Count;
                for (int k = size - 1; k >= 0; k--)
                {
                    EntityBase entity = world.m_entityList[k];
                    if (!exitEntity.ContainsKey(entity.ID))
                    {
                        world.RemoveEntity(entity);
                    }
                }
                world.m_entityList.Sort((a, b) => a.ID - b.ID);
                world.group.SortAllEntityList((a, b) => a.ID - b.ID);
                count = buffer.ReadInt32();
                
                world.ClearSingleComp();
                for (int i = 0; i < count; ++i)
                {
                    string name = buffer.ReadString();
                    SingletonComponent comp = world.GetSingletonComp(name);
                    comp.Clear();
                    comp.Deserialize(buffer.ReadBytes());
                }
                world.AutoEntityID = buffer.ReadInt32();
            }
        }

        //快进
        public static void ChaseLogicWorld(Simulation sim, JInt targetFrameId)
        {
            if (targetFrameId <= sim.GetEntityWorld().FrameCount)
                return;
            if (!sim.GetEntityWorld().IsStart)
                return;
            float interval = BattleConst.USE_ONE_FRAME_TIME / 1000f;
            while (sim.GetEntityWorld().FrameCount < targetFrameId)
            {
                bool isOkRun = sim.Run(interval, out JInt iswin);
                if (!isOkRun)
                {
                    break;
                }
            }
            //快进完成给所有entity 更新 图形。
            EntityWorld entityWorld = sim.GetEntityWorld();
            foreach(var entity in entityWorld.EntityList)
            { 
                if(!BattleUtils.CheckDelayCompFinsh(entity) || BattleUtils.IsLifeBody(entity))
                    BattleUtils.UpdatePrefab(entity, true);
            }
        }

        public static void CreatePull(EntityBase entity,EntityBase beEntity,int buffId,int skillId,int time = 100)
        {
            if (entity.PullComponent != null)
                return;
            //目标已经死亡
            if(!IsLifeBody(beEntity))
                return;
            PullComponent pullComp = entity.World.componentPool.GetObject<PullComponent>();
            pullComp.Time = entity.World.CurTime + time;
            pullComp.BuffId = buffId;
            pullComp.SKillId = skillId;
            entity.AddComp<PullComponent>(pullComp);
        }

        //击退
        public static void CreateRepelComponent(EntityBase entity,int skillId = 0, int time = 100,int direc = 1)
        {
            if (IsBoss(entity))
                return;
            if (entity.RepelComponent != null)
                return;
            AttackComponent attackComp = entity.AttackComponent;
            float timea = attackComp.LastAttackTime - entity.World.CurTime;
            if (timea > 0)
            {
                return;//霸体状态
            }
            JInt randomTime = (entity.ID % 10 - 5);
            RepelComponent component = entity.World.componentPool.GetObject<RepelComponent>();
            MoveComponent moveComponent = entity.MoveComponent;
            //沿移动方向的反方向击退
            TSVector2 repelDir = new TSVector2(-moveComponent.DirX, -moveComponent.DirY);
            if (repelDir.x == 0 && repelDir.y == 0)
            {
                repelDir.y = 1;
            }
            repelDir.Normalize();
            component.RepelEndTime = entity.World.CurTime + time + randomTime;
            component.SkillId = skillId;
            component.RepelSpd = Math.Abs(direc) * 2;
            component.RepelDirX = repelDir.x;
            component.RepelDirY = repelDir.y;
            entity.AddComp<RepelComponent>(component);
        }

         //无敌闪烁
        public static void CreateInvincibleComponent(EntityBase entity, int delayTime = 10, int time = 1000)
        {
            // if (entity.InvincibleComponent != null)
            //     return;
            // InvincibleComponent invincible = entity.World.componentPool.GetObject<InvincibleComponent>();
            // int delay = delayTime;
            // invincible.DelayTime = entity.World.CurTime + delay;
            // invincible.EndTime = entity.World.CurTime + delay + time;
            // entity.AddComp<InvincibleComponent>(invincible);
        }

        //休息组件
        public static void CreateRestComponent(EntityBase entity, JInt delayTime, JInt fireTime, bool isNeedReomve)
        {
            if (entity.RestComponent != null)
                return;
            RestComponent component = entity.World.componentPool.GetObject<RestComponent>();
            component.RestDelayTime = (int)entity.World.CurTime + delayTime;
            component.RestTime = (int)entity.World.CurTime + delayTime + fireTime;
            component.RMoveTime = isNeedReomve ? (int)entity.World.CurTime + delayTime + 2500 : (int)entity.World.CurTime;
            component.IdleSleepTime = delayTime == 0 ? 0 : (int)entity.World.CurTime + BattleConst.IDLE_SLEEP_TIME;
            entity.AddComp<RestComponent>(component);
        }

        //添加击飞组件
        public static void CreateSprints(EntityBase entity,EntityBase beEntity,int buffId,int skillId,int time = 100)
        {
            if (entity.SprintsComponent != null)
                return;
            //目标已经死亡
            if(!IsLifeBody(beEntity))
                return;
            SprintsComponent sprintsComp = entity.World.componentPool.GetObject<SprintsComponent>();
            sprintsComp.Time = entity.World.CurTime + time;
            sprintsComp.BuffId = buffId;
            sprintsComp.SKillId = skillId;
            entity.AddComp<SprintsComponent>(sprintsComp);
        }

        public static void SetHandStatus(EntityBase entity,HandSpecialTag tag)
        {
            if(!BattleUtils.IsLifeBody(entity))
                return;
            StatusComponent statusComp = entity.StatusComponent;
            if(statusComp != null && !statusComp.GetHandStatus(tag))
                statusComp.SetHandStatus(tag,true);
        }

        public static void RemoveHandStatus(EntityBase entity,HandSpecialTag tag)
        {
            if(!BattleUtils.IsLifeBody(entity))
                return;
            StatusComponent statusComp = entity.StatusComponent;
            if(statusComp != null &&  statusComp.GetHandStatus(tag))
                statusComp.SetHandStatus(tag,false);
        }

        /// <summary>
        /// 更新逻辑的UI组件。
        /// </summary> 
        public static void UpdatePrefab(EntityBase entity,bool force = false)
        {
            //item道具是没有对应的prefabs，都在UI界面处理
            if (entity == null)
                return;
            PrefabComponent prefabCom = entity.PrefabComponent;
            if(prefabCom != null)
                return;
            CampComponent campCom = entity.CampComponent;
            if(campCom == null || BattleUtils.IsItem(campCom))
                return; 
            if(!force)
                return; 
            //默认所有实例 都有对应的prefabs
            entity.AddComp(new PrefabComponent());
        }

        public static async void AddPrefab(EntityBase entity)
        { 
            if (entity.PrefabComponent != null && entity.PrefabComponent.BattleObj != null)
            {
                return;
            }
            PrefabComponent prefabComponent = await ViewBornManager.Instance.CreateBattleEntity(entity);
            if (prefabComponent == null)
                return;
            DelayComponent delayComponent = entity.DelayComponent;  
            if (delayComponent != null)
            {
                //如果是正常创建，那么有延时器，时间到了自动会显示,通过重连或者快进的，早就延时好了。
                if(delayComponent.DelayState != DELAY_STATE.Finish)
                {
                    prefabComponent.IsExecutable = false;
                    prefabComponent.BattleObj.gameObject.SetActive(false);
                }  
            } 
            if (entity.World.IsClient)
                GameEvent.BattleContainer.TriggerEvent(BattleEventType.CreateEntityEvent, entity.ID);
        }  

        /// <summary>
        /// 检测公共CD是否可用
        /// </summary> 
        public static bool IsPublicSkillCD(EntityBase entity)
        {
            var world = entity.World;
            SkillComponent skillComp = entity.SkillComponent;
            return world.CurTime > skillComp.PublicCD;
        }

        public static bool GetHeroStatus(EntityWorld world, BuffSpecialTag specialTag)
        { 
            EntityBase entity = world.HeroEntity;
            StatusComponent statusComp = entity.StatusComponent;
            return statusComp.GetStatus(specialTag);
        }

        /// <summary>
        /// 检查当前目标血量是否低于某个值
        /// </summary> 
        public static bool CheckTargetHPLow(EntityWorld world, double value)
        {
            EntityBase entity1 = world.HeroEntity;
            AttackComponent attackComp = entity1.AttackComponent;
            if(attackComp.AtkTargetId != 0)
            {
                EntityBase beEntity = BattleDataManager.Instance.GetEntity(world, attackComp.AtkTargetId);
                //目标死亡并且延时组件完成
                if(!BattleUtils.IsLifeBody(beEntity) && CheckDelayCompFinsh(beEntity))
                    return false;
                LifeComponent lifeComp = beEntity.LifeComponent;
                JLong maxHP = BattleCalcUtils.GetAllAttrVal(beEntity,AttributeType.Hp);
                double hpProgress = ((double)lifeComp.LifeHP)/((double)maxHP);
                return hpProgress < value;
            }
            return false;
        }

        public static JInt GetBoolTrueValue()
        {
            JInt value = 1;
            return value;
        }

        public static JInt GetBoolFalseValue()
        {
            JInt value = 0;
            return value;
        }

        public static JInt SetBoolValue(bool b)
        {
            return b ? GetBoolTrueValue() : GetBoolFalseValue();
        }

        public static bool CustomBoolIsTrue(JInt value)
        {
            return value == GetBoolTrueValue();
        }
        
        public static void AddTrackMove(EntityBase entity, SkillAnimationCfg cfg, bool isBullet = false, int index = 0)
        {
            // TrackComponent TrackComponent = entity.TrackComponent;
            // if (TrackComponent == null)
            //     return;
            // TrackComponent.Clear();
            // int[] KeyFrames;
            // string[] PosXs, PosYs;
            // if (isBullet)
            // {
            //     KeyFrames = cfg.BulletFrame[index].ToArray();
            //     PosXs = cfg.BulletPosX[index].ToArray();
            //     PosYs = cfg.BulletPosY[index].ToArray();
            // }
            // else
            // {
            //     KeyFrames = cfg.KeyFrame.ToArray();
            //     PosXs = cfg.PosX.ToArray();
            //     PosYs = cfg.PosY.ToArray();
            // }
            //
            // int[] filledPosX = ProcessXCoordinates(KeyFrames, PosXs);
            // int[] filledPosY = ProcessXCoordinates(KeyFrames, PosYs);
            // for (int i = 0; i < PosXs.Length; i++)
            // {
            //     TrackPoint point = new TrackPoint();
            //     point.Frame = KeyFrames[i];
            //     point.X = filledPosX[i] / 1000f;
            //     point.Y = filledPosY[i] / 1000f;
            //     TrackComponent.TrackPoints.Add(point);
            // }
            //
            // MoveComponent moveComponent = entity.MoveComponent;
            // TrackComponent.BeginTime = entity.World.CurTime;
            // TrackComponent.BeginX = moveComponent.PosX.AsFloat();
            // TrackComponent.BeginY = moveComponent.PosY.AsFloat();
            // TrackComponent.AnimaCfgId = cfg.Id;
            // TrackComponent.IsFinished = false;
            // TrackComponent.BeginLookDir = moveComponent.LookDir;
            // TrackComponent.IsCanJoyMove = cfg.MoveMarker != 0;
            // TrackComponent.IsScaleBySpd= cfg.AttackMark == 1;
            // moveComponent.IsExecutable = TrackComponent.IsCanJoyMove;
            // if (isBullet)
            // {
            //     TrackComponent.IsCanJoyMove = false;
            //     moveComponent.IsExecutable = false;
            // }
        }
        
        /// <summary>
        /// 处理X坐标数组，填充零值，基于递增的Y坐标进行线性插值
        /// </summary>
        /// <param name="yCoordinates">Y坐标数组（递增且不为0）</param>
        /// <param name="xCoordinates">X坐标数组</param>
        /// <returns>处理后的X坐标数组</returns>
        public static int[] ProcessXCoordinates(int[] yCoordinates, string[] xCoordinates)
        {
            // 验证Y坐标是否递增且不为0
            // ValidateYCoordinates(yCoordinates);
            
            string[] result = (string[])xCoordinates.Clone();
            
            // 找出所有非零X值的索引
            List<int> nonZeroIndices = new List<int>();
            for (int i = 0; i < result.Length; i++)
            {
                if (result[i] != "T") // 使用容差值判断是否为0
                {
                    nonZeroIndices.Add(i);
                }
            }

            // 如果没有非零值或只有一个非零值，无法进行插值
            if (nonZeroIndices.Count < 2)
                return xCoordinates.Select(int.Parse).ToArray();

            // 处理开头连续的零
            if (nonZeroIndices[0] > 0)
            {
                FillStartXZeros(result, yCoordinates, nonZeroIndices[0]);
            }

            // 处理结尾连续的零
            if (nonZeroIndices[nonZeroIndices.Count - 1] < result.Length - 1)
            {
                FillEndXZeros(result, yCoordinates, nonZeroIndices[nonZeroIndices.Count - 1]);
            }

            // 处理中间的零值段 - 基于Y坐标进行线性插值
            for (int k = 0; k < nonZeroIndices.Count - 1; k++)
            {
                int startIdx = nonZeroIndices[k];
                int endIdx = nonZeroIndices[k + 1];
                
                // 如果相邻的非零索引之间有空隙（即有零值）
                if (endIdx - startIdx > 1)
                {
                    FillMiddleXZeros(result, yCoordinates, startIdx, endIdx);
                }
            }

            return result.Select(int.Parse).ToArray();
        }

        // /// <summary>
        // /// 验证Y坐标是否递增且不为0
        // /// </summary>
        // private static void ValidateYCoordinates(int[] yCoordinates)
        // {
        //     for (int i = 0; i < yCoordinates.Length; i++)
        //     {
        //         if (Math.Abs(yCoordinates[i]) < 1e-10)
        //             throw new ArgumentException($"Y坐标不能为0，位置 {i} 的值为0");
        //
        //         if (i > 0 && yCoordinates[i] <= yCoordinates[i - 1])
        //             throw new ArgumentException($"Y坐标必须严格递增，位置 {i-1} 和 {i} 的值不满足递增条件");
        //     }
        // }

        /// <summary>
        /// 填充开头的X零值（使用第一个非零X值）
        /// </summary>
        private static void FillStartXZeros(string[] xCoordinates, int[] yCoordinates, int firstNonZeroIdx)
        {
            int firstNonZeroX = int.Parse(xCoordinates[firstNonZeroIdx]);
            
            for (int i = 0; i < firstNonZeroIdx; i++)
            {
                xCoordinates[i] = firstNonZeroX.ToString();
            }
        }

        /// <summary>
        /// 填充结尾的X零值（使用最后一个非零X值）
        /// </summary>
        private static void FillEndXZeros(string[] xCoordinates, int[] yCoordinates, int lastNonZeroIdx)
        {
            int lastNonZeroX = int.Parse(xCoordinates[lastNonZeroIdx]);
            
            for (int i = lastNonZeroIdx + 1; i < xCoordinates.Length; i++)
            {
                xCoordinates[i] = lastNonZeroX.ToString();
            }
        }

        /// <summary>
        /// 填充中间的X零值，基于Y坐标进行线性插值
        /// 确保在XY平面上形成一条直线
        /// </summary>
        private static void FillMiddleXZeros(string[] xCoordinates, int[] yCoordinates, int startIdx, int endIdx)
        {
            int startX = int.Parse(xCoordinates[startIdx]);
            int endX = int.Parse(xCoordinates[endIdx]);
            int startY = yCoordinates[startIdx];
            int endY = yCoordinates[endIdx];
            
            for (int i = startIdx + 1; i < endIdx; i++)
            {
                // 基于Y坐标进行线性插值
                // 公式: X = X1 + (Y - Y1) * (X2 - X1) / (Y2 - Y1)
                float t = (yCoordinates[i] - startY) * 1f / (endY - startY);
                xCoordinates[i] = ((int)(startX + t * (endX - startX))).ToString();
            }
        }

        
        public static Dictionary<int, int> GetBookSkillIdBySkillList(List<int> list,  Dictionary<int, int> bookLvDic)
        {
            //todo 羁绊重计算 （回收旧数据，添加新数据）
            Dictionary<int, int> dic = new Dictionary<int, int>();
            for (int i = 0; i < list.Count; i++)
            {
                SkillGrowCfg skillGrowCfg = BattleCfgManager.SkillGrowColl.GetDataById(list[i]);
                if (dic.ContainsKey(skillGrowCfg.Group))
                {
                    dic[skillGrowCfg.Group]++;
                }
                else
                {
                    dic.Add(skillGrowCfg.Group, 1);
                }
            }
            Dictionary<int, int> dic2 = new Dictionary<int, int>();
            foreach (var item in dic)
            {
                SkillContractCfg skillContractCfg = BattleCfgManager.SkillContractColl.GetDataById(item.Key);
                int level = item.Value / 2;
                level = level > 3 ? 3 : level;
                if (level >= 1)
                {
                    int skillGroupId = skillContractCfg.Skill[level - 1];
                    int skillLevel = 1;
                    if (bookLvDic != null && bookLvDic.ContainsKey(item.Key))
                        skillLevel = bookLvDic[item.Key];
                    SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataBySkillSkillLevel(skillGroupId, skillLevel);
                    dic2.Add(item.Key, skillCfg.Id);
                }
            }

            return dic2;
        }
        
        
        public static void AddVanishComponent(EntityBase entity, float time = 0, float endTime = 0)
        {
            VanishComponent vanish = entity.VanishComponent;
            if (vanish == null)
            {
                vanish = entity.World.componentPool.GetObject<VanishComponent>();
                if (endTime <= 0)
                    vanish.EndTime = -1;
                else
                {
                    vanish.EndTime = entity.World.CurTime + (int)(endTime * 1000);
                }
                if (time <= 0)
                    vanish.DelayTime = 0;
                else
                {
                    vanish.DelayTime = entity.World.CurTime + (int)(time * 1000);
                }
                vanish.State = VANISH_STATE.Waiting;
                entity.AddComp<VanishComponent>(vanish);
            }
        }

        public static void JumpBack(EntityBase entity)
        {
            List<EntityBase> targetList = SkillUtils.FindTargetsByCamp(entity.World.EntityList, entity, SelectTargetCampType.Enemy, true);
            if (targetList.Count <= 0)
                return;
            MoveComponent moveComponent = targetList[0].MoveComponent;
            float targetX = 0;
            if (moveComponent.LookDir == LOOK_DIR.LookLeft)
            {
                targetX = moveComponent.PosX.AsFloat() + 1;
                entity.MoveComponent.LookDir = LOOK_DIR.LookLeft;
            }
            else
            {
                targetX = moveComponent.PosX.AsFloat() - 1;
                entity.MoveComponent.LookDir = LOOK_DIR.LookRight;
            }
            entity.MoveComponent.PosX = targetX;
            entity.MoveComponent.PosY = moveComponent.PosY;
            // if (entity.TrackComponent != null)
            //     entity.TrackComponent.BeginX = entity.MoveComponent.PosX;
        }
        
        /// <summary>
        /// 为技能实体按需创建完整的普通连击组件组，并返回连击计数组件。
        /// </summary>
        public static bool TryGetOrCreateNormalStrikeComponents(EntityBase entity,
            out NormalStrikeComponent normalStrikeComponent)
        {
            normalStrikeComponent = null;
            if (entity == null || entity.World == null || entity.SkillComponent == null)
                return false;

            normalStrikeComponent = entity.NormalStrikeComponent;
            if (normalStrikeComponent == null)
            {
                normalStrikeComponent = entity.World.componentPool.GetObject<NormalStrikeComponent>();
                entity.AddComp<NormalStrikeComponent>(normalStrikeComponent);
            }

            if (entity.NormalStrikeBulletComponent == null)
            {
                NormalStrikeBulletComponent bulletComponent =
                    entity.World.componentPool.GetObject<NormalStrikeBulletComponent>();
                entity.AddComp<NormalStrikeBulletComponent>(bulletComponent);
            }

            return true;
        }

        /// <summary>
        /// 判断指定实体当前是否可以继续触发该普通技能的连击，并返回连击计数组件。
        /// </summary>
        public static bool CanTriggerNormalStrike(EntityBase entity, int skillId,
            out NormalStrikeComponent normalStrikeComponent)
        {
            if (!TryGetExecutableNormalStrikeComponents(entity, skillId, out normalStrikeComponent, out _))
                return false;

            return normalStrikeComponent.Count < normalStrikeComponent.MaxCount;
        }

        /// <summary>
        /// 重置一次普通攻击对应的连击次数、复用目标及后续子弹状态。
        /// </summary>
        public static void ResetNormalStrikeAttackState(EntityBase entity)
        {
            if (entity == null)
                return;

            NormalStrikeComponent normalStrikeComponent = entity.NormalStrikeComponent;
            if (normalStrikeComponent != null)
            {
                normalStrikeComponent.Count = 0;
                normalStrikeComponent.ShootTargetEntityId = 0;
            }

            NormalStrikeBulletComponent bulletComponent = entity.NormalStrikeBulletComponent;
            if (bulletComponent != null)
            {
                bulletComponent.Position = TSVector2.zero;
                bulletComponent.Direction = TSVector2.zero;
                bulletComponent.IsFollowup = false;
            }
        }

        /// <summary>
        /// 尝试取得后续连击应继续攻击的有效目标。
        /// </summary>
        public static bool TryGetNormalStrikeFollowupTarget(EntityBase entity, out EntityBase targetEntity)
        {
            targetEntity = null;
            if (!TryGetNormalStrikeComponents(entity, out NormalStrikeComponent normalStrikeComponent,
                    out NormalStrikeBulletComponent bulletComponent) ||
                entity.World == null || !bulletComponent.IsFollowup ||
                !HasNormalStrikeShootTarget(normalStrikeComponent))
                return false;

            return entity.World.TryGetEntity(normalStrikeComponent.ShootTargetEntityId, out targetEntity) &&
                   IsLifeBody(targetEntity);
        }

        /// <summary>
        /// 普通技能创建子弹时，复用已记录的出生状态，或为首次及重选目标记录新状态
        /// </summary>
        public static void ApplyNormalStrikeBulletState(EntityBase entity, int skillId, EntityBase targetEntity,
            MoveComponent bulletMoveComponent)
        {
            if (targetEntity == null || bulletMoveComponent == null || !IsNormalSkill(entity, skillId) ||
                !TryGetNormalStrikeComponents(entity, out NormalStrikeComponent normalStrikeComponent,
                    out NormalStrikeBulletComponent bulletComponent))
                return;

            bool reuseState = bulletComponent.IsFollowup && HasNormalStrikeShootTarget(normalStrikeComponent) &&
                              normalStrikeComponent.ShootTargetEntityId == targetEntity.ID;
            if (reuseState)
            {
                bulletMoveComponent.PosX = bulletComponent.Position.x;
                bulletMoveComponent.PosY = bulletComponent.Position.y;
                bulletMoveComponent.DirX = bulletComponent.Direction.x;
                bulletMoveComponent.DirY = bulletComponent.Direction.y;
                return;
            }

            if (HasNormalStrikeShootTarget(normalStrikeComponent) && !bulletComponent.IsFollowup)
                return;

            normalStrikeComponent.ShootTargetEntityId = targetEntity.ID;
            bulletComponent.Position = new TSVector2(bulletMoveComponent.PosX, bulletMoveComponent.PosY);
            bulletComponent.Direction = new TSVector2(bulletMoveComponent.DirX, bulletMoveComponent.DirY);
        }

        /// <summary>
        /// 校验普通连击执行条件，并将后续子弹组件切换到创建中状态
        /// </summary>
        public static bool TryBeginNormalStrikeFollowup(EntityBase entity, int skillId)
        {
            if (!TryGetExecutableNormalStrikeComponents(entity, skillId, out _, out NormalStrikeBulletComponent bulletComponent) || SkillUtils.IsStopAttack(entity))
                return false;

            bulletComponent.IsFollowup = true;
            return true;
        }

        /// <summary>
        /// 结束后续连击子弹创建状态；可在 finally 中安全调用
        /// </summary>
        public static void EndNormalStrikeFollowup(EntityBase entity)
        {
            if (entity?.NormalStrikeBulletComponent != null)
                entity.NormalStrikeBulletComponent.IsFollowup = false;
        }

        /// <summary>
        /// 校验实体连击状态
        /// </summary>
        private static bool TryGetExecutableNormalStrikeComponents(EntityBase entity, int skillId,
            out NormalStrikeComponent normalStrikeComponent,
            out NormalStrikeBulletComponent bulletComponent)
        {
            if (!IsLifeBody(entity) || entity.StatusComponent == null ||
                !entity.StatusComponent.GetStatus(BuffSpecialTag.NormalStrike) || !IsNormalSkill(entity, skillId))
            {
                normalStrikeComponent = null;
                bulletComponent = null;
                return false;
            }

            return TryGetNormalStrikeComponents(entity, out normalStrikeComponent, out bulletComponent);
        }

        /// <summary>
        /// 尝试取得实体已挂载的完整普通连击组件组
        /// </summary>
        private static bool TryGetNormalStrikeComponents(EntityBase entity,
            out NormalStrikeComponent normalStrikeComponent,
            out NormalStrikeBulletComponent bulletComponent)
        {
            normalStrikeComponent = entity?.NormalStrikeComponent;
            bulletComponent = entity?.NormalStrikeBulletComponent;
            return normalStrikeComponent != null && bulletComponent != null;
        }

        /// <summary>
        /// 判断技能是否为实体当前持有的普通攻击（包含替换后的技能）
        /// </summary>
        public static bool IsNormalSkill(EntityBase entity, int skillId)
        {
            SkillComponent skillComponent = entity?.SkillComponent;
            if (skillComponent == null)
                return false;

            if (skillComponent.MainSkills.TryGetValue(skillId, out SkillData skillData))
                return skillData.IsNormal;

            for (int i = 0; i < skillComponent.MainSkills.Keys.Count; i++)
            {
                int originalSkillId = skillComponent.MainSkills.Keys[i];
                SkillData originalSkillData = skillComponent.MainSkills[originalSkillId];
                if (originalSkillData.IsNormal &&
                    skillComponent.SkillReplaceMap.TryGetValue(originalSkillId, out int replaceSkillId) &&
                    replaceSkillId == skillId)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 判断连击组件是否已记录可复用的目标
        /// </summary>
        private static bool HasNormalStrikeShootTarget(NormalStrikeComponent normalStrikeComponent)
        {
            return normalStrikeComponent != null && normalStrikeComponent.ShootTargetEntityId > 0;
        }
        
        
        public static FP GridToWorld(long gridPermille)
        {
            return GridToWorld((FP)gridPermille);
        }

        public static FP GridToWorld(FP gridPermille)
        {
            return gridPermille * BattleConst.GRID_WORLD_SIZE / 1000f;
        }

        public static void StopThrowBullet(MoveComponent moveComponent, ThrowBulletComponent throwBulletComponent)
        {
            throwBulletComponent.IsStopped = true;
            //停止位移但保留最后的移动方向，表现层继续沿该方向显示子弹朝向。
            moveComponent.IsExecutable = false;
        }

        /// <summary>
        /// 在指定城墙站位上阵英雄 必须在逻辑帧内调用 否则与服务端重放结果不一致
        /// </summary>
        public static EntityBase AddFormationHero(EntityWorld world, int positionIndex, int heroMergeId, int star)
        {
            if (world == null || world.Sim == null)
                return null;

            if (positionIndex < 0 || positionIndex >= BattleConst.AdventureFormationSlotCount)
            {
                BattleLog.LogError($"上阵站位非法 Position={positionIndex}");
                return null;
            }

            HeroMergeCfg heroMergeCfg = BattleCfgManager.HeroMergeColl?.GetDataById(heroMergeId);
            if (heroMergeCfg == null)
            {
                BattleLog.LogError($"上阵英雄配置无效 HeroMergeId={heroMergeId}");
                return null;
            }

            // 必须在创建新英雄之前取出被替换英雄 否则新英雄会先占住该站位坐标导致就近判定选中自己
            EntityBase oldHero = FindFormationHero(world, positionIndex);

            // 局中助战沿用英雄模板并使用开局时该英雄的装备快照
            EntityBase mainHero = world.HeroEntity;
            int heroLv = mainHero?.LevelComponent != null ? (int)mainHero.LevelComponent.Lv : 1;
            int roleId = mainHero?.HeroComponent != null ? (int)mainHero.HeroComponent.RoleId : 0;

            var equipment = world.Sim.FormationHeroes != null &&
                world.Sim.FormationHeroes.TryGetValue(heroMergeCfg.HeroId, out var formationHero)
                ? formationHero.EquipAttrs : null;
            EntityBase hero = BornManager.Instance.CreateMainHero(world, CAMP_TYPE.CampAttack,
                heroMergeCfg.HeroId, heroLv, roleId, null,
                true, heroMergeCfg.Quality, star, equipment);
            if (hero == null)
                return null;

            hero.MoveComponent.PosX = BattleConst.ADVENTURE_HERO_POS_X[positionIndex];
            hero.MoveComponent.PosY = BattleConst.ADVENTURE_HERO_POS_Y[positionIndex];
            hero.MoveComponent.DirX = 0;
            hero.MoveComponent.DirY = 0;

            // 新英雄创建成功后再移除被替换英雄 避免创建失败时站位数据先丢失
            if (oldHero != null)
            {
                world.RemoveEntity(oldHero);
                // 被替换英雄就是主英雄时必须把主英雄指针转给新英雄 否则主英雄会悬空指向已移除实体
                if (world.HeroEntity == oldHero)
                    world.HeroEntity = hero;
            }
            if (world.HeroEntity == null)
                world.HeroEntity = hero;

            BattleLog.Log($"++AddFormationHero entity id = {hero.ID} / heroMergeId = {heroMergeId} / position = {positionIndex}");
            return hero;
        }

        /// <summary>
        /// 按站位坐标查找占用该站位的攻击方英雄 英雄会被击退或位移 因此按最近距离判定
        /// </summary>
        public static EntityBase FindFormationHero(EntityWorld world, int positionIndex)
        {
            if (world == null || positionIndex < 0 || positionIndex >= BattleConst.AdventureFormationSlotCount)
                return null;

            var posX = BattleConst.ADVENTURE_HERO_POS_X[positionIndex];
            var posY = BattleConst.ADVENTURE_HERO_POS_Y[positionIndex];
            // 判定半径小于任意两个站位的最小间距 不会误配到相邻站位
            var maxDistance = BattleConst.GRID_WORLD_SIZE * 0.6f;
            var nearestDistance = maxDistance * maxDistance;
            EntityBase nearest = null;
            List<EntityBase> entityList = world.EntityList;
            for (int i = 0; i < entityList.Count; i++)
            {
                EntityBase entity = entityList[i];
                CampComponent campComponent = entity.CampComponent;
                MoveComponent moveComponent = entity.MoveComponent;
                if (campComponent == null
                    || moveComponent == null
                    || campComponent.ObjectType != OBJECT_TYPE.Hero
                    || campComponent.CampType != CAMP_TYPE.CampAttack)
                    continue;

                var offsetX = moveComponent.PosX - posX;
                var offsetY = moveComponent.PosY - posY;
                var distance = offsetX * offsetX + offsetY * offsetY;
                if (distance > nearestDistance)
                    continue;

                nearestDistance = distance;
                nearest = entity;
            }

            return nearest;
        }
    }
}
