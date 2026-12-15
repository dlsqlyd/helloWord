using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using System;
using SP.Framework;
using BGame.Battle.TrueSync;
using Slot.Config;
using Slot.Game;
using SP.Base;
using System.Linq;
#if BEEWORD_DH_ONLINE
#if BEEWORD_DH_ONLINE
using DH.Asset;
#endif
#endif
using Slot.Data;
using Spine.Unity;

namespace BGame.Battle.Client
{
    public class BattleObjectLayer
    {
        public static int LayerHero = 0;
        public static int LayerTrap = 1;
        public static int LayerMonster = 2;
        public static int LayerBullet = 3;
        public static int LayerPartner = 4;
        public static int LayerMax = 5;

        public const int GroundSortingOrder = 5; // 地面陷阱与落点效果排序
        public const int MonsterSortingOrder = 10; // 普通怪物与Boss整体排序
        public const int MonsterShadowSortingOrder = MonsterSortingOrder - 1; // 怪物脚底阴影位于地面效果与怪物本体之间
        public const int WallSortingOrder = 20; // 城墙及站位渲染整体排序
        public const int HeroSortingOrder = 40; // 英雄本体整体排序
        public const int AttachedEffectSortingOrder = 45; // 挂点特效高于英雄并低于飞行子弹
        public const int BulletSortingOrder = 50; // 飞行子弹排序
        public const int FullEffectSortingOrder = 60; // 全屏技能效果排序
        public const int FormationInfoSortingOrder = 70; // 站位星级与锁定提示排序
    }

    public class BattleViewObject : MonoBehaviour
    {
        public SkeletonAnimation skeletonAnimation;
        public Animator animator;
        public SpriteRenderer spriteRenderer;
        protected BattleObjectState curState;
        public GameObject shadow;
        public Transform upTr;
        public Transform midTr;
        public Transform downTr;
        public Transform hpTr;
        protected FP lastDirX;
        protected LOOK_DIR lastLookDir;
        protected FP lastDirY; 
        private FP posX;
        private FP posY;
        private float spdX;
        private float spdY;
        protected EntityBase Entity;
        public bool IsShowBuff = true;//比如基地 和 场景英雄 是隐藏模式 
        private Dictionary<string, int> BuffTimes = new Dictionary<string, int>(); //资源名字对应buffId
        private Dictionary<string, GameObject> BuffRes = new Dictionary<string, GameObject>(); //资源名字对应节点
        public  Dictionary<string, List<Sprite>> FramesDic = new Dictionary<string, List<Sprite>>();
        private int attacksid;
        private bool isInitEvent;
        protected string RoleName = "baseball";
        public string IdleAnim = "idle";
        protected string HitAnim = "hurt";
        protected string WalkAnim = "run";
        protected string BornAnim = "appear";
        protected string AttackAnim = "attack";
        public string DieAnim = "die";
        private float DeadlockTime;
        private float DeadlockDelayTime;
        protected bool IsPauseGame;
        protected Dictionary<int,GameObject> cacheEffects = new Dictionary<int,GameObject>();
        protected float scale = 1f;
        private bool IsInHide;
        protected Dictionary<string, float> AnimaTimes = new Dictionary<string, float>(); //动画名字对应时长

        private string yellowMaterialPath = "Assets/GameRes/materials/YellowStrongTint.mat";
        protected Material yellowMaterial;
        protected Material DefaultMaterial;

        protected int lastAnimaCfgId;
        protected SkillAnimationCfg skillAnimationCfg = null;
        protected int inRunTrackIdx = -1;
        private const string CollisionBodyNamePrefix = "Circle_Collision_";
        private const string BindSegmentSeparator = "_"; //分段挂点命名分隔符 如 up_3 mid_5
        private GameObject collisionBody;
        private int collisionBodyRequestVersion;
        private SortingGroup _sortingGroup; // 表现对象持有并随对象池复用的整体排序组

        #region 设置材质颜色
        private MeshRenderer _statusFlashRenderer;
        private MaterialPropertyBlock _flashProperties;
        private MaterialPropertyBlock _originalFlashProperties;
        private BattleTime _flashClock;
        private int _flashSchedule;
        private Action _restoreFlash;
        private Color? _persistentColor;
        private bool _isSlowed;
        protected bool IsStatusFlashing => _flashSchedule != 0;
        #endregion

        public virtual GameObject Init(GameObject gobject, Transform parent, EntityBase entity, string roleName = "")
        {
            // animterScale = BattleConst.ANIMATOR_FRAME_SPEED * 1.0f / BattleConst.FRAME_SPEED;
            IsPauseGame = false;
            IsInHide = false;
            RoleName = roleName;
            ReleaseCollisionBody();
            gameObject.SetActive(true);
            InitEventListener();
            SetBattleEntity(entity);
            PrefabComponent prefabComponent = entity.PrefabComponent;
            MoveComponent moveComponent = entity.MoveComponent;
            gameObject.transform.SetParent(parent);    
            // prefabComponent.ScGameObj = gameObject;
            gameObject.transform.localPosition = new Vector3(moveComponent.PosX.AsFloat()+moveComponent.OffSetX.AsFloat(), moveComponent.PosY.AsFloat()+moveComponent.OffSetY.AsFloat(), GetLayerID() - BattleObjectLayer.LayerMax  + prefabComponent.EntityId % 10 / -10f); 
            gameObject.transform.localEulerAngles = Vector3.zero;
            InitSortingOrder();
            if (shadow != null)
            {
                shadow.SetActive(true);
            }
            RecoverGame();
            Born();
            return gameObject;
        }

        public virtual GameObject ReInit(GameObject gobject, EntityBase entity)
        {
            IsPauseGame = false;
            IsInHide = false;
            ReleaseCollisionBody();
            gameObject.SetActive(true);
            GameUtils.RemoveAllChildren(downTr);
            GameUtils.RemoveAllChildren(upTr);
            GameUtils.RemoveAllChildren(midTr);
            SetBattleEntity(entity);
            PrefabComponent prefabComponent = entity.PrefabComponent;
            MoveComponent moveComponent = entity.MoveComponent;
            // prefabComponent.ScGameObj = gameObject;
            prefabComponent.BattleObj = this;
            gameObject.transform.localPosition = new Vector3(moveComponent.PosX.AsFloat()+moveComponent.OffSetX.AsFloat(), moveComponent.PosY.AsFloat()+moveComponent.OffSetY.AsFloat(), GetLayerID() - BattleObjectLayer.LayerMax  + prefabComponent.EntityId % 10 / -10f); 
            gameObject.transform.localEulerAngles = Vector3.zero;
            InitSortingOrder();
            if (shadow != null)
            {
                shadow.SetActive(true);
            }
            RecoverGame();
            Idle();
            return gameObject;
        }

        // 本体保留Spine内部排序 挂点特效独立参与全局排序以免被英雄遮挡
        private void InitSortingOrder()
        {
            CampComponent campComponent = Entity?.CampComponent;
            if (campComponent == null)
            {
                Debug.LogError($"战斗表现排序缺少CampComponent Object={name}", this);
                return;
            }

            int sortingOrder;
            if (BattleUtils.IsHero(campComponent))
                sortingOrder = BattleObjectLayer.HeroSortingOrder;
            else if (BattleUtils.IsBuilding(campComponent))
                sortingOrder = BattleObjectLayer.WallSortingOrder;
            else if (BattleUtils.IsMonster(campComponent))
            {
                sortingOrder = BattleObjectLayer.MonsterSortingOrder;
                InitMonsterShadowSorting();
            }
            else
                return;

            if (_sortingGroup == null)
            {
                _sortingGroup = GetComponent<SortingGroup>();
                if (_sortingGroup == null)
                    _sortingGroup = gameObject.AddComponent<SortingGroup>();
            }

            _sortingGroup.sortingLayerID = 0;
            _sortingGroup.sortingOrder = sortingOrder;

            InitBindEffectSortingOrder(upTr);
            InitBindEffectSortingOrder(midTr);
            InitBindEffectSortingOrder(downTr);
        }

        private void InitMonsterShadowSorting()
        {
            if (shadow == null)
                return;
            if (shadow.TryGetComponent<SortingGroup>(out _))
                return;

            var shadowGroup = shadow.AddComponent<SortingGroup>();
            shadowGroup.sortAtRoot = true;
            shadowGroup.sortingLayerID = 0;
            shadowGroup.sortingOrder = BattleObjectLayer.MonsterShadowSortingOrder;
        }

        private void InitBindEffectSortingOrder(Transform bindTransform)
        {
            if (bindTransform == null || bindTransform == transform || !bindTransform.IsChildOf(transform))
            {
                Debug.LogError($"战斗挂点特效排序失败 挂点缺失或不属于本体子节点 Object={name}", this);
                return;
            }

            SortingGroup effectSortingGroup = bindTransform.GetComponent<SortingGroup>();
            if (effectSortingGroup == null)
                effectSortingGroup = bindTransform.gameObject.AddComponent<SortingGroup>();

            // 排序组留在挂点上 避免特效回池后污染全屏或其他用途的排序
            effectSortingGroup.sortAtRoot = true;
            effectSortingGroup.sortingLayerID = 0;
            effectSortingGroup.sortingOrder = BattleObjectLayer.AttachedEffectSortingOrder;
        }

        public int BeginCollisionBodyRequest(EntityBase entity)
        {
            ReleaseCollisionBody();
            return ReferenceEquals(Entity, entity) ? collisionBodyRequestVersion : -1;
        }

        public bool TrySetCollisionBody(GameObject body, int requestVersion, EntityBase entity)
        {
            if (body == null || requestVersion != collisionBodyRequestVersion ||
                !ReferenceEquals(Entity, entity) || !GameUtils.IsNull(collisionBody) || GameUtils.IsNull(gameObject))
                return false;

            collisionBody = body;
            return true;
        }

        private void ReleaseCollisionBody()
        {
            collisionBodyRequestVersion++;
            GameObject trackedCollisionBody = collisionBody;
            collisionBody = null;
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                Transform child = transform.GetChild(i);
                if (!child.name.StartsWith(CollisionBodyNamePrefix, StringComparison.Ordinal))
                    continue;

                GameObject childObject = child.gameObject;
                if (ReferenceEquals(trackedCollisionBody, childObject))
                    trackedCollisionBody = null;
                childObject.SetActive(false);
                child.SetParent(null, false);
                ManagerCenter.ResMgr.ReleaseInstance(childObject);
            }

            if (!GameUtils.IsNull(trackedCollisionBody))
            {
                trackedCollisionBody.SetActive(false);
                trackedCollisionBody.transform.SetParent(null, false);
                ManagerCenter.ResMgr.ReleaseInstance(trackedCollisionBody);
            }
        }

        public void SetAimaBoolean(string name, int layer = -1, bool isLoop = false)
        {
            if (animator != null)
            {
                animator.Rebind();
                animator.Play(name, layer, 0);
                float speed = BattleController.Instance.GetBattleSpeed();
                if (name == AttackAnim)
                {
                    speed *= GetSpdTimeScale(Entity);
                }
                if (animator != null)
                    animator.speed = speed;
            }
        }

        public Sprite LoadSpriteSync(string atlas, string spriteName)
        {
            var spritePath = string.Format("{0}[{1}]", atlas, spriteName);
            return ManagerCenter.ResMgr.LoadSpriteSync(spritePath);
        }


        public virtual void Destory()
        {
            ResetStatusFlash();
            ReleaseCollisionBody();
            RemoveBuffAndEffect();
        }
        
        public void RemoveBuffAndEffect() 
        {
            RemoveEventListener();
            var effectNames = BuffRes.Keys.ToArray();
            foreach(string effectName in effectNames)
                RemoveBuffEffct(effectName);

            foreach(int key in cacheEffects.Keys)
            {
                GameObject effectObj = cacheEffects[key];
                ManagerCenter.ResMgr.ReleaseInstance(effectObj);
                GameObject.DestroyImmediate(effectObj);
            }
            cacheEffects.Clear();
        }

        public virtual void PauseGame()
        {
            IsPauseGame = true;
            PauseFrame();
        }

        public virtual void RecoverGame()
        {
            IsPauseGame = false;
            RecoverFrame();
        }


        protected virtual void PauseFrame()
        {
            if (animator != null)
                animator.speed = 0;
            var list = transform.GetComponentsInChildren<ParticleSystem>();
            foreach (var par in list)
            {
                par.Pause(true);
            }
            foreach(var item in cacheEffects)
            {
                if (GameUtils.IsNull(item.Value))
                    continue;
                Animator animator = item.Value.GetComponentInChildren<Animator>();
                if (animator != null)
                    animator.speed = 0;
            }
        }

        protected virtual void RecoverFrame()
        {
            if (IsPauseGame || GameUtils.IsNull(transform))
                return;
            float speed = BattleController.Instance.GetBattleSpeed();
            
            if (animator != null)
            {
                if (animator.name == AttackAnim)
                    speed *= GetSpdTimeScale(Entity);
                animator.speed = speed;
            }
            foreach(var item in cacheEffects)
            {
                if (GameUtils.IsNull(item.Value))
                    continue;
                Animator animator = item.Value.GetComponentInChildren<Animator>();
                if (animator != null)
                    animator.speed = speed;
            }
            var list = transform.GetComponentsInChildren<ParticleSystem>();
            foreach (var par in list)
            {
                par.Play(true);
                var main = par.main;
                main.simulationSpeed = speed;
            }
        }

        public void SetBattleEntity(EntityBase entity)
        {
            ResetStatusFlash();
            Entity = entity;
            SetStatusColor(entity.StatusComponent?.StatusFlag ?? 0L);
        }

        public void SetStatusColor(long statusFlag)
        {
            const long slowMask = 1L << ((int)BuffSpecialTag.DecSpeed - 1);
            bool isSlowed = (statusFlag & slowMask) != 0;
            if (_isSlowed == isSlowed)
                return;

            _isSlowed = isSlowed;
            if (isSlowed)
                SetStatusColor("#5FB0FF");
            else
                ClearStatusColor();
        }

        // splashTime 以战斗秒计 默认保持底色 直到状态移除时调用 ClearStatusColor
        public void SetStatusColor(string hexColor, float splashTime = -1f)
        {
            if (skeletonAnimation == null)
                return;

            string htmlColor = hexColor.StartsWith("#", StringComparison.Ordinal) ? hexColor : "#" + hexColor;
            if (!ColorUtility.TryParseHtmlString(htmlColor, out Color color))
                throw new FormatException($"无效的十六进制颜色 {hexColor}");

            if (_statusFlashRenderer == null)
            {
                _statusFlashRenderer = skeletonAnimation.GetComponent<MeshRenderer>();
                _flashProperties = new MaterialPropertyBlock();
                _originalFlashProperties = new MaterialPropertyBlock();
                _restoreFlash = RestoreStatusColor;
            }
            
            if (!_persistentColor.HasValue && !IsStatusFlashing)
                _statusFlashRenderer.GetPropertyBlock(_originalFlashProperties);

            if (splashTime < 0f)
            {
                _persistentColor = color;
                if (!IsStatusFlashing)
                    ApplyStatusColor(color);
                return;
            }

            ApplyStatusColor(color);
            if (IsStatusFlashing)
                _flashClock.UnSchedule(_flashSchedule);
            _flashClock = Entity.World.Sim.battleTime;
            _flashSchedule = _flashClock.CreateSchedule(_restoreFlash, splashTime);
        }

        public void ClearStatusColor()
        {
            if (!_persistentColor.HasValue)
                return;

            _persistentColor = null;
            if (!IsStatusFlashing)
                RestoreStatusColor();
        }

        private void ApplyStatusColor(Color color)
        {
            _statusFlashRenderer.GetPropertyBlock(_flashProperties);
            _flashProperties.SetColor("_FillColor", color);
            _flashProperties.SetFloat("_FillPhase", 0.5f);
            _statusFlashRenderer.SetPropertyBlock(_flashProperties);
        }

        private void RestoreStatusColor()
        {
            if (_persistentColor.HasValue)
                ApplyStatusColor(_persistentColor.Value);
            else
                _statusFlashRenderer.SetPropertyBlock(_originalFlashProperties.isEmpty ? null : _originalFlashProperties);

            _flashSchedule = 0;
            _flashClock = null;
        }

        private void ResetStatusFlash()
        {
            _isSlowed = false;
            ClearStatusColor();
            if (IsStatusFlashing)
            {
                _flashClock.UnSchedule(_flashSchedule);
                RestoreStatusColor();
            }
        }

        public virtual int GetLayerID()
        {
            return 0;
        }


        public virtual bool SimpleMove(MoveComponent moveComp)
        {
            UpdateTrackEvent();
            if (spdX != 0 || spdY != 0)
            {
                var localPosition = gameObject.transform.localPosition;
                localPosition.x += spdX;
                localPosition.y += spdY;
                gameObject.transform.localPosition = localPosition;
                return true;
            }
            return false;
        }
        /// <summary>
        /// 根据攻速计算特效速度或者动作的播放速度
        /// </summary> 
        protected float GetSpdTimeScale(EntityBase entity)
        {
            //entity不存在就直接返回1
            if (entity == null || !entity.World.GetEntityIsExist(entity.ID))
                return 1f;
            AttrComponent attrComp = entity.AttrComponent;
            SkillComponent skillComp = entity.SkillComponent;
            if (attrComp == null || skillComp == null)
                return 1f;

            // 与逻辑层共用安全倍率，禁止把 NaN/Infinity 写入 Animator 或 Spine TimeScale。
            float scale = BattleCalcUtils.GetAtkSpeedScale(attrComp, skillComp.InitAtkSpeed);
            scale = scale < 0.5f ? 0.5f : scale;
            scale = scale > 5 ? 5 : scale;
            return scale;
        }

        void Update()
        {
            //  float oldDeadlockDelayTime = DeadlockDelayTime;
            // DeadlockDelayTime = DeadlockDelayTime - Time.deltaTime;
            // if (oldDeadlockDelayTime >= 0 && DeadlockDelayTime <= 0)
            // {
            //     PauseFrame();
            // }
            // float oldDeadlockTime = DeadlockTime;
            // DeadlockTime = DeadlockTime - Time.deltaTime;
            // if (oldDeadlockTime >= 0 && DeadlockTime <= 0)
            // {
            //     RecoverFrame();
            // }
        }

        // public void SetDeadlockTime(float delaytime, float duration)
        // {
        //     DeadlockDelayTime = delaytime;
        //     DeadlockTime = duration;
        // }

        public virtual BattleObjectState SyncMove(MoveComponent moveComp, CampComponent campComp)
        {
            bool isMove = false; 
            spdX = 0;
            spdY = 0;
            // VanishComponent vanish = Entity.VanishComponent;
            // if (vanish != null && vanish.State == VANISH_STATE.Active)
            // {
            //     if (!IsInHide)
            //     {
            //         IsInHide = true;
            //         transform.localScale = Vector3.zero;
            //     }
            //
            //     return BattleObjectState.Default;
            // }

            // if (IsInHide && vanish != null && vanish.State == VANISH_STATE.Expired)
            // {
            //     PlaySimpleEffect("monster_boss_10005_skill_born_effect");
            //     IsInHide = false;
            //     if (lastLookDir == LOOK_DIR.LookLeft)
            //     {
            //         transform.localScale = new Vector3(-1, 1, 1);
            //     }
            //     else
            //     {
            //         transform.localScale = new Vector3(1, 1, 1);
            //     }
            // }

            UpdateTrackEvent();
            if ((posX != (moveComp.PosX +  moveComp.OffSetX)) || (posY != moveComp.PosY + moveComp.OffSetY))
            {
                var localPosition = gameObject.transform.localPosition;
                FP newPosX = moveComp.PosX + moveComp.OffSetX;
                FP newPosY = moveComp.PosY + moveComp.OffSetY;
                spdX = (newPosX.AsFloat() - localPosition.x) / 3f;
                spdY = (newPosY.AsFloat() - localPosition.y) / 3f;
                localPosition.x += spdX;
                localPosition.y += spdY;
                posX = newPosX;
                posY = newPosY;
                gameObject.transform.localPosition = localPosition;
                isMove = true;
            }
            //子弹直接返回
            if (BattleUtils.IsBullet(campComp))
            {
                // if (lastDirX != moveComp.DirX || lastDirY != moveComp.DirY)
                // {
                //     var localEulerAngles = gameObject.transform.localEulerAngles;
                //     localEulerAngles.z = (float)(Math.Atan2(moveComp.DirY.AsFloat(), moveComp.DirX.AsFloat()) / Math.PI * 180.0f) + 90f;
                //     gameObject.transform.localEulerAngles = localEulerAngles;
                // }
                return curState;
            }
            CheckBuf();
            if(!isMove)
            {
                switch (curState)
                {
                    case BattleObjectState.Attack:
                    case BattleObjectState.SkillSing:
                    case BattleObjectState.Hit:
                        return curState;
                }
            }

            //怪物攻击和吟唱不处理
            if(BattleUtils.IsMonster(campComp))
            {
                switch (curState)
                {
                    case BattleObjectState.Attack:
                    case BattleObjectState.SkillSing:
                        return curState;
                }
            }
            
            StatusComponent statusComp = moveComp.Entity.StatusComponent;
            if (statusComp != null)
            {
                bool isBeSprint = statusComp.GetHandStatus(HandSpecialTag.BeSprint);
                if (isBeSprint)
                    return BattleObjectState.BeSprint;
            }
            return isMove ? BattleObjectState.Walk : BattleObjectState.Idle;
         }

        //受击和其他状态不互斥（可以在第二轨道运行）
        public virtual bool Hurt(string hurtEff,float time = 0.3f,string bindPos = "mid") 
        {
            if (curState == BattleObjectState.InSkill)
                return false;
            if(!BattleUtils.IsLifeBody(this.Entity))
                return false;
            //不在攻击范围
            curState = BattleObjectState.Hit;
            if(Entity.AttackComponent != null && !Entity.AttackComponent.IsCanfire)
                return false;
            time = GetAnimationTime(HitAnim);
            if (BattleDataManager.Instance.BattleMode != BattleMode.PilingBattle)
            {
                if (attacksid > 0)
                {
                    BattleDataManager.Instance.GetWorld().Sim.battleTime.UnSchedule(attacksid);
                    attacksid = 0;
                }
                attacksid = BattleDataManager.Instance.GetWorld().Sim.battleTime.CreateSchedule(() => { curState = BattleObjectState.Default; }, time);
            }
            return true; 
        }

        public virtual void HurtByAttacked() 
        {
        
        }
        
        public virtual void UpdateTrackEvent()
        {
        }
        
        public void ClearAttackId()
        {
            if (attacksid > 0)
            {
                BattleDataManager.Instance.GetWorld().Sim.battleTime.UnSchedule(attacksid);
                attacksid = 0;
            }
        }

        //记录下一次可以播放受击时间
        public virtual bool Attack(string name) 
        {   
            if (curState == BattleObjectState.InSkill)
                return false;
            float time = GetAnimationTime(name);
            curState = BattleObjectState.Attack;
            ClearAttackId();
            attacksid = BattleDataManager.Instance.GetWorld().Sim.battleTime.CreateSchedule(() =>
            {
                curState = BattleObjectState.Default;
            }, time - 0.1f);
            return true; 
        }

        public virtual bool SkillSing()
        {
            if (curState == BattleObjectState.InSkill)
                return false;
            if(curState == BattleObjectState.SkillSing)
                return false;
            ClearAttackId();
            curState = BattleObjectState.SkillSing;
            return true;
        }

        public virtual bool AttackFire()
        {
            if (curState == BattleObjectState.InSkill)
                return false;
            curState = BattleObjectState.Idle;

            foreach(int key in cacheEffects.Keys)
            {
                GameObject effectObj = cacheEffects[key];
                ManagerCenter.ResMgr.ReleaseInstance(effectObj);
                GameObject.DestroyImmediate(effectObj);
            }
            cacheEffects.Clear();
            var effectNames = BuffRes.Keys.ToArray();
            foreach(string effectName in effectNames)
                RemoveBuffEffct(effectName);
            return true;
        }

        public virtual bool SkillBreak()
        {
            if (curState == BattleObjectState.InSkill)
                return false;
            curState = BattleObjectState.Hit;
            ClearAttackId();
            attacksid = BattleDataManager.Instance.GetWorld().Sim.battleTime.CreateSchedule(() =>
            {
                curState = BattleObjectState.Idle;
            }, 0.5f);
            return true;
        }

        public virtual void Born()
        {
        }

        public virtual bool Dead(bool isAnima) 
        {
            if (shadow != null)
                shadow.SetActive(false);
            if (curState != BattleObjectState.Die)
            {
                curState = BattleObjectState.Die;
                return true;
            }
            return false;
        }

        public virtual float GetDeadAnimTime()
        {
            float time = 1;
            if (animator != null)
                time = GetAnimationTime(DieAnim);
            return time;
        }

        public virtual bool Idle() 
        {
            if (curState == BattleObjectState.InBorn)
                return false;
            if (curState == BattleObjectState.InSkill)
                return false;
            if (curState == BattleObjectState.Stun)
                return false;
            if (curState != BattleObjectState.Idle)
            {
                curState = BattleObjectState.Idle;
                return true;
            }
            return false;
        }

        private bool isDizziness;
        public virtual bool Stun() 
        {
            if (!isDizziness)
            {
                isDizziness = true;
                curState = BattleObjectState.Stun;
                PlaySimpleEffect("common_dizziness", 999, bindPos: "up");
                return true;
            }
            return false;
        }

        public virtual void ClearStun()
        {
            if (isDizziness)
            {
                isDizziness = false;
                curState = BattleObjectState.Idle;
                RemoveSimpleEffect("common_dizziness");
            }
        }


        public virtual bool Walk()
        {
            if (curState == BattleObjectState.InSkill)    
                return false;       
            if (curState == BattleObjectState.Stun)
                return false;
            if (curState != BattleObjectState.Walk)
            {
                curState = BattleObjectState.Walk;
                return true;
            }
            return false;
        }

        public virtual bool IdleSleep()
        {
            curState = BattleObjectState.IdleSleep;
            return true;
        }

        public virtual bool SleepIdle()
        {
            curState = BattleObjectState.SleepIdle;
            return true;
        }

        public virtual void InitEventListener()
        { 
            if (!IsShowBuff)
                return;
			GameEvent.BattleContainer.AddListener<BuffIconData>(BattleEventType.BuffAdd, HandleBuffAdd); 
            isInitEvent = true; 
        } 
        public virtual void RemoveEventListener()
        {  
            BuffTimes.Clear();
            if (!IsShowBuff || !isInitEvent)
                return;
            isInitEvent = false;
			GameEvent.BattleContainer.RemoveListener<BuffIconData>(BattleEventType.BuffAdd, HandleBuffAdd); 
        } 

        //buff添加事件
        private void HandleBuffAdd(BuffIconData iconData)
        { 
            int cfgId = iconData.CfgId;
            int entityId = iconData.EntityId;
            long endTime = iconData.EndTime;
            if (this.Entity.ID != entityId)
                return; 
            string effectName = GetBuffEffectName(cfgId);
            if(string.IsNullOrEmpty(effectName))
                return;
            SkillStatusCfg cfg = ConfigCenter.SkillStatusCfgColl.GetDataById(cfgId); 
            if (cfg.Duration <= 0)
                endTime += 3000; //持续全局10分钟 
            if(BuffTimes.ContainsKey(effectName))
            { 
                BuffTimes[effectName] = cfgId;
            }
            else
            { 
                BuffTimes.Add(effectName, cfgId);
                //计算开始时间
                float startTime = (iconData.StartTime - Entity.World.CurTime)/1000f;
                BattleDataManager.Instance.GetWorld().Sim.battleTime.CreateSchedule(()=>{
                    AddBuffEffct(effectName,cfg);
                },startTime);
            }
        } 

        //检查buff是否已经没了，并且移除buff特效
        private void CheckBuf()
        {
            if(this.Entity == null)
                return;
            string removeKey = null;
            BuffComponent buffComp = this.Entity.BuffComponent;
            foreach (var item in BuffTimes)
            {
                if(!buffComp.BuffDatas.TryGetValue(item.Value,out var buffDatas) || buffDatas.Count == 0)
                {
                    removeKey = item.Key;
                    break;
                } 
            }
            if(removeKey != null)
                RemoveBuffEffct(removeKey);
        }

        private string GetBuffEffectName(int cfgId)
        {
            if(Entity == null)
                return "";
            SkillStatusCfg cfg = ConfigCenter.SkillStatusCfgColl.GetDataById(cfgId);
            string effectName = "";
            CampComponent campCom = Entity.CampComponent;
            if(campCom == null)
                return effectName;
            if(cfg.FxSelfUi != null)
            {
                if (BattleUtils.IsHero(campCom) || BattleUtils.IsMonster(campCom) || BattleUtils.IsPartner(campCom))
                {
                    if(!string.IsNullOrEmpty(cfg.FxSelfUi.FxName))
                        effectName = cfg.FxSelfUi.FxName;   
                }
            }
            else if(cfg.FxSelfScenes != null)
            {
                if(cfg.FxSelfScenes != null && !string.IsNullOrEmpty(cfg.FxSelfScenes.FxName))
                    effectName = cfg.FxSelfScenes.FxName;
            } 
            return effectName;
        } 

        //移除buff特效
        private void RemoveBuffEffct(string effectName)
        {
            if (BuffRes.ContainsKey(effectName))
            {
                BattleViewManager.Instance.PutPool(effectName,BuffRes[effectName]);
                BuffRes.Remove(effectName);
                BuffTimes.Remove(effectName);
            }
        }

        //添加buff特效
        private void AddBuffEffct(string effectName,SkillStatusCfg cfg)
        {
            if (string.IsNullOrEmpty(effectName) || cfg == null)
                return;
            if (BuffRes.ContainsKey(effectName))
                return;
            // if (BattleDataManager.Instance.IsInSampleBattle)
            //     return;
            string path = string.Format("prefabs/battle_effect/{0}.prefab", effectName);
            Transform parent = midTr;
            if(cfg.FxSelfScenes!= null)
                parent = GetBindPosTr(cfg.FxSelfScenes.Bind);
            if(cfg.FxSelfUi != null)
                parent = GetBindPosTr(cfg.FxSelfUi.Bind);
            GameObject effectObj = BattleViewManager.Instance.GetPool(effectName,parent); 
            if(effectObj == null)
            { 
                ManagerCenter.ResMgr.InstantiateAsync(path, parent, false, (obj) =>
                {
                    if (BuffRes.ContainsKey(effectName))
                    {
                        BattleViewManager.Instance.PutPool(effectName,obj);
                        return;
                    }
                    if(obj == null)
                        return;
                    InitEffectData(effectName,obj);
                });   
            }
            else
            { 
                effectObj.transform.SetParent(parent);
                InitEffectData(effectName,effectObj);
            }
        }

        private void InitEffectData(string effectName,  GameObject obj)
        {
            obj.transform.localScale = Vector3.one;
            obj.transform.localEulerAngles = Vector3.zero;
            obj.transform.localPosition = Vector3.zero;
            BuffRes.Add(effectName, obj);
            SetParticleTimeScale(obj, BattleController.Instance.GetBattleSpeed());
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
        /// <summary>
        /// 玩家和怪物路径不同
        /// </summary> 
        public virtual async void PlaySimpleEffect(string effectName,float delayDestroy = 3,string bindPos = "mid")
        {
            if (string.IsNullOrEmpty(effectName) || Entity == null)
                return; 
            string path = string.Format("prefabs/battle_effect/{0}.prefab", effectName);
           PlaySimpleEffectByPath(path, delayDestroy, bindPos);
        }

        public virtual async void PlayHeroEffect(string effectName, Transform bindTr, LOOK_DIR dir, float delayDestroy = 3)
        {
            if (string.IsNullOrEmpty(effectName) || Entity == null)
                return; 
            string path = string.Format("prefabs/model/hero_effect/{0}.prefab", effectName);
            var pos = transform.localPosition;
            MoveComponent moveComponent = Entity.MoveComponent;
            pos.x = moveComponent.PosX.AsFloat();
            pos.y = moveComponent.PosY.AsFloat();
            pos.z = pos.z + 0.5f;
            GameObject effectObj = BattleViewManager.Instance.GetPool(path,bindTr);
            if(effectObj == null)
            {
                effectObj = await ManagerCenter.ResMgr.UniTaskInstantiateAsync(path, bindTr, false);
                if (GameUtils.IsNull(effectObj))
                        return ; 
                effectObj.transform.parent = bindTr;
                InitEffectData(path,effectObj,null,delayDestroy);
                effectObj.transform.localPosition = pos;
            }
            else
            { 
                effectObj.transform.SetParent(bindTr);
                InitEffectData(path,effectObj,null,delayDestroy);
                effectObj.transform.localPosition = pos;
            }

            if (dir == LOOK_DIR.LookLeft)
                effectObj.transform.localScale = new Vector3(-1, 1, 1);
            else
                effectObj.transform.localEulerAngles =  new Vector3(1, 1, 1);
        }

        private  async void PlaySimpleEffectByPath(string path, float delayDestroy = 3,string bindPos = "mid")
        {
            Transform bindTr = GetBindPosTr(bindPos); 
            if (GameUtils.IsNull(bindTr) || GameUtils.IsNull(gameObject))
                return;
            GameObject effectObj = BattleViewManager.Instance.GetPool(path,bindTr);
            if(effectObj == null)
            {
                effectObj = await ManagerCenter.ResMgr.UniTaskInstantiateAsync(path, bindTr, false);
                if (GameUtils.IsNull(effectObj))
                {
                        return ; 
                }
                effectObj.transform.parent = bindTr;
                // UIEffect uIEffect = effectObj.AddComponent<UIEffect>();
                // effectObj.name = path;
                InitEffectData(path,effectObj,/* uIEffect */ null,delayDestroy);
            }
            else
            { 
                // UIEffect uIEffect = effectObj.GetComponent<UIEffect>();
                effectObj.transform.SetParent(bindTr);
                // effectObj.name = path;
                InitEffectData(path,effectObj,/* uIEffect */ null,delayDestroy);
            }
        }

        public virtual void RemoveSimpleEffect(string effectName)
        {
            int []ids = cacheEffects.Keys.ToArray();
            foreach(int id in ids)
            {
                if(cacheEffects[id].name == effectName || cacheEffects[id].name == effectName + "(Clone)")
                {
                    GameObject obj = cacheEffects[id];
                    cacheEffects.Remove(id);
                    GameObject.Destroy(obj);
                    break;
                }
            }
        }

        private void InitEffectData(string path,GameObject obj,UIEffect uIEffect,float time)
        { 
            // if(uIEffect != null)
            //     uIEffect.orderLevel = OrderLevel.Level0;
            //
            obj.transform.localScale = Vector3.one;
            obj.transform.localEulerAngles = Vector3.zero;
            obj.transform.localPosition = Vector3.zero;
            CampComponent campComp = Entity.CampComponent;
            //
            GameObject gameObj = obj;
            string effectPath = path;
            if(campComp == null && !GameUtils.IsNull(obj))
            {
                BattleViewManager.Instance.PutPool(effectPath,gameObj);
                return ;
            } 
            cacheEffects.Add(gameObj.GetInstanceID(),gameObj);
         
            SetParticleTimeScale(obj, BattleConst.INIT_GAME_SPEED);
            float delayTime = time;
            int effectTimeId = BattleDataManager.Instance.GetWorld().Sim.battleTime.CreateSchedule(() =>
            { 
                if (!GameUtils.IsNull(gameObj))
                {
                    cacheEffects.Remove(gameObj.GetInstanceID());
                    BattleViewManager.Instance.PutPool(effectPath,gameObj);
                }
            }, delayTime);//默认全屏特效时间最长5s
            float speed = BattleController.Instance.GetBattleSpeed();
            if (IsPauseGame)
                speed = 0;
            speed *= GetSpdTimeScale(Entity);

            Animator animator = obj.GetComponentInChildren<Animator>();
            if (animator != null)
                animator.speed = speed;
            
            var list = obj.GetComponentsInChildren<ParticleSystem>();
            foreach (var par in list)
            {
                par.Play(true);
                var main = par.main;
                main.simulationSpeed = speed;
            }
        }

        // 基础挂点只有 mid/down/up 只有它们支持 up_3 一类的分段扩展挂点
        private bool IsBaseBindName(string bindName)
        {
            return bindName == "mid" || bindName == "down" || bindName == "up";
        }

        // 基础挂点名转挂点
        private Transform GetBaseBindTr(string bindName)
        {
            switch (bindName)
            {
                case "mid":
                    return midTr;
                case "down":
                    return downTr;
                case "up":
                    return upTr;
                default:
                    return null;
            }
        }

        /// <summary>
        /// 按分段序号生成分段挂点名 只有基础挂点参与分段 其余挂点名原样返回
        /// </summary>
        public string GetSegmentBindName(string bindPos, int segmentIndex)
        {
            if (!IsBaseBindName(bindPos))
                return bindPos;
            return bindPos + BindSegmentSeparator + (segmentIndex + 1);
        }

        protected Transform GetBindPosTr(string bindPos)
        {
            // 基础挂点直接返回 未序列化时返回 null 由调用方判定是否播特效
            if (IsBaseBindName(bindPos))
                return GetBaseBindTr(bindPos);
            // 分段挂点名形如 up_3 前缀决定基础挂点 子挂点缺失时退回基础挂点 挂点名无效时沿用 mid 兜底
            if (string.IsNullOrEmpty(bindPos))
                return midTr;
            int separatorIndex = bindPos.IndexOf(BindSegmentSeparator, StringComparison.Ordinal);
            if (separatorIndex <= 0)
                return midTr;
            string baseBindName = bindPos.Substring(0, separatorIndex);
            if (!IsBaseBindName(baseBindName))
                return midTr;
            Transform baseBindTr = GetBaseBindTr(baseBindName);
            Transform segmentTr = baseBindTr != null ? baseBindTr.Find(bindPos) : null;
            return segmentTr != null ? segmentTr : baseBindTr;
        }

        private bool isShield;      //是否护盾状态
        public virtual bool AddShield()
        {
            if(isShield)
                return isShield;
            isShield = true;
            // PlaySimpleEffect("commoneffect_baseball_shield_ab",999,bindPos:"mid");
            return isShield;
        }

        public virtual bool RemoveShield()
        {
            if(!isShield)
                return isShield;
            // RemoveSimpleEffect("commoneffect_baseball_shield_ab");
            // PlaySimpleEffect("commoneffect_baseball_shield_c",1,bindPos:"mid");
            isShield = false;
            return isShield;
        }
        protected bool isSuckShield;      //是否护盾状态
        public virtual bool AddSuckShield()
        {
            if(isSuckShield)
                return isSuckShield;
            isSuckShield = true;
            if (spriteRenderer != null)
            {
                if (yellowMaterial == null)
                    yellowMaterial = Resources.Load<Material>(yellowMaterialPath);
                spriteRenderer.material = yellowMaterial;
            }

            return isSuckShield;
        }

        public virtual bool RemoveSuckShield()
        {
            if(!isSuckShield)
                return isSuckShield;
            if (!GameUtils.IsNull(spriteRenderer))
                spriteRenderer.material = DefaultMaterial;
            isSuckShield = false;
            return isSuckShield;
        }

        //添加麻痹
        private bool isParalysis;   //是否麻痹状态
        public virtual bool AddParalysis()
        {
            if(isParalysis)
                return isParalysis;
            isParalysis = true;
        
            return isParalysis;
        }
        
        public virtual bool RemoveParalysis()
        {
            if(!isParalysis)
                return isParalysis;
            //RemoveSimpleEffect("common_shield");
            isParalysis = false;
            return isParalysis;
        }


        public virtual void HideEffect(bool isRightNow) 
        { 
        }  
        
        protected virtual float GetAnimationTime(string name)
        {
            float time = 0;
            if (animator != null)
                time = GameUtils.GetAnimationClipLength(animator, name);
            else 
                time = BattleController.Instance.GetFrameCount(name) * 0.0333f;
            return time;
        }
    }
}
