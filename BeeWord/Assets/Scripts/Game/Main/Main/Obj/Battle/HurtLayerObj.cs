#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System.Collections;
using System.Collections.Generic;
using BGame.Battle;
using BGame.Battle.Client;
using Slot.Config;
using Slot.Game;
using SP.Framework;
using UnityEngine;
using Slot.Data;
using System;
using SP.Base;

namespace Slot.Battle
{ 
    public enum HurtType
    {
        Hurt, //伤害
        Heal,   //治疗
        Miss,   //闪避
        Cirt, //暴击
        Exp, //经验
        Power, //能量/怒气
        SKill,//用技能
        Dot,
        PARRY,//格挡
        BRKL,//破击
        ABSORB, //吸收
        APPEND, //附加
    }

    struct HurtData {
        public EntityWorld World;
        public int Generation;
        public int EntityId;
        public string Hp;
        public string ColorHex;
        public HurtType HurtType;
        public int ExtraNum;

        public HurtData(EntityWorld world, int generation, int entityId, string hp, string colorHex, HurtType hurtType, int extraNum)
        {
            this.World = world;
            this.Generation = generation;
            this.EntityId = entityId;
            this.Hp = hp;
            this.ColorHex = colorHex; 
            this.HurtType = hurtType;
            this.ExtraNum = extraNum;
        }
    }

    public class HurtLayerObj : UIObject
    {  
        
        private Dictionary<int,List<BattleHurtTextObj>> huertObjs = new Dictionary<int, List<BattleHurtTextObj>>();
        private UIObjectPool<BattleHurtTextObj> hurtPool;
        private Dictionary<int,float> parryTimes = new Dictionary<int, float>();    //用于记录上次格挡的票字时间
        private Dictionary<int,float> brklTimes = new Dictionary<int, float>();    //用于记录上次格挡的票字时间

        public Transform TextParent; // 纯文本飘字
        public Transform OtherParent; // 非纯文本飘字 （暂时放一起）

        private Dictionary<HurtType, string> ColorMap = new Dictionary<HurtType, string>() { [HurtType.Hurt] = "#f36933",
         [HurtType.Heal] = "#72e63a", [HurtType.Miss] = "#f36933", [HurtType.Cirt] = "#ee2121", [HurtType.ABSORB] = "#ffffff",
         [HurtType.Exp] = "#ecb54e", [HurtType.Power] = "#ffe74d", [HurtType.SKill] = "#ffffff", [HurtType.Dot] = "#a82e11",
         [HurtType.PARRY] = "#ffffff", [HurtType.BRKL] = "#ffffff",  [HurtType.APPEND] = "#ffffff"};

        private float signleTimeOut = 0.5f;
        private Queue<HurtData> HurtDataPool = new Queue<HurtData>();
        private int QueueCount = 0;
        private int frameCount;
        // UI 会被缓存复用，用代际隔离关闭前创建的异步飘字。
        private int hurtGeneration;
        #region 相机ui坐标
		//参照点
		private Vector3 referUIPos;
		public Vector3 ReferUIPos => referUIPos;
		#endregion

        public override void Init()
        {
            hurtGeneration++;
            hurtPool = ManagerCenter.PoolMgr.GetUIObjectPool<BattleHurtTextObj>();
            HurtDataPool.Clear();
            QueueCount = 0;
        }

        public void Update()
        {
            if (BattleDataManager.Instance.IsInSampleBattle)
                return;
            CameraLayer camera = BattleController.Instance.GetCameraLayer();
			if (camera != null)
            {
                Vector3 pos = camera.GetComponent<Camera>().WorldToScreenPoint(Vector3.zero);
                // Vector3 uiPos = ManagerCenter.UiMgr.uiCamera.ScreenToWorldPoint(pos);
                referUIPos = pos;
                BattleController.Instance.CameraUIPos = referUIPos;
                // RectTransformUtility.ScreenPointToWorldPointInRectangle(GetComponent<RectTransform>(), pos, ManagerCenter.UiMgr.uiCamera, out referUIPos);
            }


            frameCount++;
            float target = 3;
            if (QueueCount > 200)
                target = 0.1f;
            else if (QueueCount > 100)
                target = 0.3f;
            else if (QueueCount > 50)
                target = 1;
            else if (QueueCount > 30)
                target = 2;
            else if (QueueCount > 20)
                target = 3;
            if (frameCount < target)
                return;
            frameCount = 0;
            if (QueueCount > 0)
            {
                int showCount = target > 1 ? 1 : (int)(1 / target);
                showCount = showCount > QueueCount ? QueueCount : showCount;
                for (int i = 0; i < showCount; i++)
                {
                    _FlyText(HurtDataPool.Dequeue());
                    QueueCount--;
                }
            }
        }

        public override void InitEventListener()
        { 
            GameEvent.BattleContainer.AddListener<int, long, HURT_TYPE, int>(BattleEventType.DamageHurt,OnDamageHurt);
            GameEvent.BattleContainer.AddListener<int, long >(BattleEventType.HealHp,OnHealHp);
            GameEvent.BattleContainer.AddListener<int>(BattleEventType.DamageParry,OnParry);
            GameEvent.BattleContainer.AddListener<int>(BattleEventType.DamageMiss,OnMiss);
            GameEvent.BattleContainer.AddListener<int, int>(BattleEventType.UseMainSkill,OnUseSkill);
            // DataEvent.ItemContainer.AddListener<int>(ItemEventType.AddExp,OnAddExp);
            GameEvent.BattleContainer.AddListener<int, int>(BattleEventType.RecoverMp,OnRecoverMp);
            GameEvent.BattleContainer.AddListener(BattleEventType.ClearBattleView, ClearBattleViewObjects);
        }
        

        public override void RemoveEventListener()
        {
            GameEvent.BattleContainer.RemoveListener<int, long, HURT_TYPE, int>(BattleEventType.DamageHurt,OnDamageHurt);
            GameEvent.BattleContainer.RemoveListener<int, long>(BattleEventType.HealHp,OnHealHp);
            GameEvent.BattleContainer.RemoveListener<int>(BattleEventType.DamageParry,OnParry);
            GameEvent.BattleContainer.RemoveListener<int>(BattleEventType.DamageMiss,OnMiss);
            GameEvent.BattleContainer.RemoveListener<int, int>(BattleEventType.UseMainSkill,OnUseSkill);
            // DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.AddExp,OnAddExp);
            GameEvent.BattleContainer.RemoveListener<int, int>(BattleEventType.RecoverMp,OnRecoverMp);
            GameEvent.BattleContainer.RemoveListener(BattleEventType.ClearBattleView, ClearBattleViewObjects);
        }

        //通用飘字
        private void FlyText(int entityId, string hp, HurtType hurtType, int extraNum = 0)
        {
            if (BattleDataManager.Instance.IsInSampleBattle)
                return;
            EntityWorld world = BattleDataManager.Instance.GetWorld();
            if (world == null)
                return;
            string colorHex = ColorMap[hurtType];
            // 记录事件产生时的 World，避免切换战斗后用相同实体 ID 命中新战斗实体。
            HurtDataPool.Enqueue(new HurtData(world, hurtGeneration, entityId, hp, colorHex, hurtType, extraNum));
            QueueCount++;
        }

        private bool IsHurtContextValid(EntityWorld world, int generation)
        {
            return generation == hurtGeneration
                   && world != null
                   && ReferenceEquals(BattleDataManager.Instance.GetWorld(), world);
        }
        
        private async void FlySkillNameText(int entityId, string text, HurtType hurtType)
        {
            if (BattleDataManager.Instance.IsInSampleBattle)
                return;

            EntityWorld world = BattleDataManager.Instance.GetWorld();
            int generation = hurtGeneration;
            if (!IsHurtContextValid(world, generation))
                return;
            EntityBase entity = BattleDataManager.Instance.GetEntity(world, entityId);
            if (entity == null)
                return;
            string path = "prefabs/ui/battle/object/battle_skill_text.prefab";
            var obj = await ManagerCenter.ResMgr.UniTaskInstantiateAsync(path, OtherParent, false);
            if (obj == null)
                return;
            // 加载完成时旧 World 或旧 UI 代际已经失效，实例必须立即释放。
            if (!IsHurtContextValid(world, generation))
            {
                ManagerCenter.ResMgr.ReleaseInstance(obj);
                return;
            }
            entity = BattleDataManager.Instance.GetEntity(world, entityId);
            if (entity == null)
            {
                ManagerCenter.ResMgr.ReleaseInstance(obj);
                return;
            }
            BattleSkillNameTextObj hurtTextObj = obj.GetComponent<BattleSkillNameTextObj>();
            if (hurtTextObj == null)
            {
                ManagerCenter.ResMgr.ReleaseInstance(obj);
                return;
            }
            SetTextPos(entity, hurtType, 1, hurtTextObj.transform, out Vector3 uiPos);
            uiPos.z = (entity.World.CurTime % 100000) / 1000000f + QueueCount / 100f;
            hurtTextObj.InitPosition(uiPos);
            hurtTextObj.PlayAnima(entityId, text, hurtType);
        }

        private async void _FlyText(HurtData hurtData)
        {
            EntityWorld world = hurtData.World;
            int generation = hurtData.Generation;
            if (!IsHurtContextValid(world, generation))
                return;
            int entityId = hurtData.EntityId;
            string hp = hurtData.Hp;
            string colorHex = hurtData.ColorHex;
            HurtType hurtType = hurtData.HurtType;
                float scale = 1;
            if (QueueCount > 50)
                scale = 1.4f;
            else if (QueueCount > 30)
                scale = 1.3f;
            else if (QueueCount > 20)
                scale = 1.2f;
            else if (QueueCount > 10)
                scale = 1.1f;

            EntityBase entity = BattleDataManager.Instance.GetEntity(world, entityId);
            if (entity == null)
                return;
            DeadComponent deadComp = entity.DeadComponent;
            if(!BattleUtils.IsLifeBody(entity) && deadComp != null && entity.World.CurTime - deadComp.BeginDeadTime > 500f)
            {
                return;
            }
            CampComponent campComp = entity.CampComponent;
            BattleHurtTextObj hurtTextObj = hurtPool.Get();
            Transform parent = null;
            if (hurtType == HurtType.Hurt || hurtType == HurtType.Heal || hurtType == HurtType.Dot || hurtType == HurtType.Exp || hurtType == HurtType.APPEND)
                parent = TextParent;
            else
                parent = OtherParent;
            if (hurtTextObj == null)
            {
                string path = "prefabs/ui/battle/object/battle_hurt_text.prefab";
                var obj = await ManagerCenter.ResMgr.UniTaskInstantiateAsync(path, parent, false);
                if (obj == null)
                    return;
                // Addressables 实例化不可依赖对象存活判断，必须校验所属 World 和 UI 代际。
                if (!IsHurtContextValid(world, generation))
                {
                    ManagerCenter.ResMgr.ReleaseInstance(obj);
                    return;
                }
                entity = BattleDataManager.Instance.GetEntity(world, entityId);
                if (entity == null)
                {
                    ManagerCenter.ResMgr.ReleaseInstance(obj);
                    return;
                }
                campComp = entity.CampComponent;
                hurtTextObj = obj.GetComponent<BattleHurtTextObj>();
                if (hurtTextObj == null)
                {
                    ManagerCenter.ResMgr.ReleaseInstance(obj);
                    return;
                }
            }
            else
                hurtTextObj.transform.SetParent(parent);
            EntityBase heroEntity = world.HeroEntity;
            if (heroEntity == null || heroEntity.PrefabComponent == null || heroEntity.PrefabComponent.BattleObj == null)
            {
                hurtPool.Put(hurtTextObj);
                return;
            }
            if(!huertObjs.TryGetValue(entityId,out var hurtDatas))
            {
                hurtDatas = new List<BattleHurtTextObj>();
                huertObjs.Add(entityId,hurtDatas);
            }
            hurtTextObj.gameObject.SetActive(true);
            hurtDatas.Insert(0, hurtTextObj);
            SetTextPos(entity, hurtType, scale, hurtTextObj.transform, out Vector3 uiPos);
            uiPos.z = (entity.World.CurTime % 100000) / 1000000f + QueueCount / 100f;
            hurtTextObj.InitPosition(baseUI, campComp.CampType, this, hurtType, uiPos);
            // Debug.LogError("==============hurtType = " + hurtType + "  /  hp = " + hp);
            hurtTextObj.PlayAnima(campComp.CampType,entityId, hp,colorHex,AnimaFinish,hurtType);
            int healIndex = 0;
            int dotIndex = 0;
            int OtherIndex = 0;
            int defHurtTextNum = 0;
            int index = 0;
            for (int i = 0; i < hurtDatas.Count; i++)
            {
                BattleHurtTextObj tempTextObj = hurtDatas[i];
                if (tempTextObj.HurtType == HurtType.SKill || tempTextObj.HurtType == HurtType.Exp || tempTextObj.HurtType == HurtType.Power)
                    continue;
                float height = 40 / (scale + 0.2f);
                Vector3 textPos = tempTextObj.transform.localPosition;
                if (hurtType == HurtType.Heal && tempTextObj.HurtType == HurtType.Heal)
                {
                    healIndex++;
                    index = healIndex;
                }
                else if (hurtType == HurtType.Dot && tempTextObj.HurtType == HurtType.Dot)
                {
                    dotIndex++;
                    index = dotIndex;
                }
                else if ((hurtType != HurtType.Heal && tempTextObj.HurtType == HurtType.Heal)
                         || (hurtType != HurtType.Dot && tempTextObj.HurtType == HurtType.Dot))
                    continue;
                else
                {
                    OtherIndex++;
                    if (campComp.CampType == CAMP_TYPE.CampDef)
                        defHurtTextNum++;
                    index = OtherIndex;
                }
                
                if (textPos.y < uiPos.y + index * height + defHurtTextNum * 30)
                {
                    textPos.y = uiPos.y + index * height + defHurtTextNum * 30;
                    if (textPos.y <= 700)
                        tempTextObj.transform.localPosition = textPos;
                }
            } 
           
        }

        // //单个票字
        // private void FlaySignleText(int entityId,long val,HurtType hurtType)
        // {
        //     EntityBase entity = BattleDataManager.Instance.GetEntity(entityId);
        //     if(!BattleUtils.IsLifeBody(entity))
        //         return;
        //     PrefabComponent prefabComp = entity.PrefabComponent;
        //     if (prefabComp == null || prefabComp.BattleObj == null)
        //         return; 
        //     BattleHurtTextObj hurtTextObj = hurtPool.Get();
        //     if(hurtTextObj == null)
        //         hurtTextObj = Instantiate(battleHurtTextObj,battleHurtTextObj.transform.parent,false);
        //     Vector3 battleObjPos = prefabComp.BattleObj.midTr.position;
        //     SetTextPos(hurtTextObj,ref battleObjPos, out Vector2 uiPos);
        //     hurtTextObj.InitPosition(uiPos);
        // }

        private void SetTextPos(EntityBase entity, HurtType hurtType, float scale, Transform hurtTextObj, out Vector3 uiPosData)
        {
            Vector3 battleObjPos = Vector3.zero;
            float offsetY = 0;
            float force = 1;//强度
            PrefabComponent prefabComp = null;
            uiPosData = hurtTextObj.localPosition;
            if (entity == null)
                return;
            prefabComp = entity.PrefabComponent;
            if (!BattleUtils.IsLifeBody(entity) || (prefabComp !=null && GameUtils.IsNull(prefabComp.BattleObj)))
            {
                MoveComponent moveComp = entity.MoveComponent;
                EntityWorld entityWorld = entity.World as EntityWorld;
                EntityBase heroEntity = entityWorld == null ? null : entityWorld.HeroEntity;
                Vector3 offset = Vector3.zero;
                if (heroEntity != null && heroEntity.PrefabComponent != null && heroEntity.PrefabComponent.BattleObj != null)
                {
                    Transform transform = heroEntity.PrefabComponent.BattleObj.transform;
                    Vector3 heroPos = transform.position;
                    Vector3 heroLocalPos = transform.localPosition;
                    offset = transform.position - transform.localPosition;
                }
                //这个为空不能去坐标
                if(moveComp != null)
                {
                    battleObjPos.x = moveComp.PosX.AsFloat() + offset.x;
                    battleObjPos.y = moveComp.PosY.AsFloat() + offset.y + 2;
                }
            }
            else
            {
                if (hurtType == HurtType.Exp || hurtType == HurtType.Dot)
                {
                    if(prefabComp != null && prefabComp.BattleObj != null && prefabComp.BattleObj.downTr != null)
                        battleObjPos = prefabComp.BattleObj.downTr.position;
                    force = 5;
                }
                else if (hurtType == HurtType.Power)
                {
                    if (prefabComp != null && prefabComp.BattleObj != null && prefabComp.BattleObj.midTr != null)
                        battleObjPos = prefabComp.BattleObj.midTr.position;
                    force = 5;
                }
                else if (hurtType == HurtType.SKill || hurtType == HurtType.Heal)
                {
                    LOOK_DIR lookDir = entity.MoveComponent.LookDir;
                    if (prefabComp != null && prefabComp.BattleObj != null && prefabComp.BattleObj.upTr != null)
                        battleObjPos = prefabComp.BattleObj.upTr.position;
                    if (hurtType == HurtType.SKill)
                    {
                        battleObjPos.y += 0.9f;
                    }
                    force = 5;
                }
                else
                {
                    if (prefabComp != null && prefabComp.BattleObj != null && prefabComp.BattleObj.upTr != null)
                        battleObjPos = prefabComp.BattleObj.upTr.position;
                    force = 1;
                    offsetY = 0.5f;
                }
            }
            //如果是
            if (BattleUtils.IsHero(entity.CampComponent) && hurtType != HurtType.SKill)
            {
                LOOK_DIR lookDir = entity.MoveComponent.LookDir;
                if (lookDir == LOOK_DIR.LookRight)
                    battleObjPos.x += 0.6f;
                else
                    battleObjPos.x -= 0.6f;
                 battleObjPos.y -= 0.5f;
            }

            int clock = (int)System.DateTime.Now.Ticks;
            battleObjPos.x += (entity.ID * clock % 100 - 50) / 120f * scale / force;
            battleObjPos.y += offsetY + ((entity.ID + clock) % 100 - 50) / 500.0f / scale;

            Vector3 pos = Camera.main.WorldToScreenPoint(battleObjPos);
            RectTransform reft = (RectTransform)transform.parent;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(reft, pos, ManagerCenter.UiMgr.uiCamera, out Vector2 uiPos);
            hurtTextObj.localPosition = uiPos;
            uiPosData = hurtTextObj.localPosition;
        }

        private void AnimaFinish(BattleHurtTextObj textObj)
        {
            if (textObj == null)
                return;
            if (!huertObjs.TryGetValue(textObj.EntityId, out List<BattleHurtTextObj> huerts))
            {
                hurtPool.Put(textObj);
                return;
            }
            //移除第0个
            int removeIndex = huerts.Count - 1;
            huerts.RemoveAt(removeIndex);
            if(huerts.Count == 0)
                huertObjs.Remove(textObj.EntityId);
            hurtPool.Put(textObj); 
        }

        private void OnHealHp(int entityId, long hp)
        {
            if (hp <= 1 && hp >= -1)
                return;
            FlyText(entityId,Math.Abs(hp).ToString(),HurtType.Heal);
        }

        private void OnDamageHurt(int entityId, long hp, HURT_TYPE hurtType, int extraNum)
        {
            // Debug.LogError(" ==undefine HURT_TYPE = " + hurtType + " / hp = "  + hp);
            if (hp <= 1 && hp >= -1)
                return;
            HurtType uiHurtType = HurtType.Hurt;
            if (hurtType == HURT_TYPE.NORMAL)
                uiHurtType = HurtType.Hurt;
            else if (hurtType == HURT_TYPE.DOT)
                uiHurtType = HurtType.Dot;
            else if (hurtType == HURT_TYPE.CRIT)
                uiHurtType = HurtType.Cirt;
            else if (hurtType == HURT_TYPE.PARRY)
                uiHurtType = HurtType.PARRY;
            else if (hurtType == HURT_TYPE.BRKL)
                uiHurtType = HurtType.BRKL;
            else if (hurtType == HURT_TYPE.ABSORB)
                uiHurtType = HurtType.ABSORB;
            else if (hurtType == HURT_TYPE.APPEND)
                uiHurtType = HurtType.APPEND;
            else
                Debug.LogError(" ==undefine HURT_TYPE = " + hurtType);
            if (uiHurtType == HurtType.APPEND)
            {
                string str = string.Format("<color=#f36933>{0}</color><color=#FCE18E>  +{1}</color>", Math.Abs(hp - extraNum), extraNum);
                FlyText(entityId, str,uiHurtType,extraNum);
            }
            else
                FlyText(entityId,Math.Abs(hp).ToString(),uiHurtType,extraNum);
        }

        private void OnParry(int entityId)
        {
            if(parryTimes.TryGetValue(entityId,out float timeFrame))
            {
                float time = Time.realtimeSinceStartup - timeFrame;
                if(time < signleTimeOut)
                    return;
            }
            string text = "";// ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBattle14);
            FlyText(entityId,text,HurtType.PARRY);
        }

        private void OnMiss(int entityId)
        {
            string text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBattle13);
            FlyText(entityId,text,HurtType.Miss);
        }

        private void OnUseSkill(int entityId, int skillCfgId)
        {
            SkillLanguageCfg cfg = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfgId);
            if (cfg == null)
            {
                Debug.LogError($"SkillLanguageCfg {skillCfgId} is null");
                return;
            }
            string text = cfg.SkillName;
            FlySkillNameText(entityId,text,HurtType.SKill);
        }

        // private void OnAddExp(int addExp)
        // {
        //     EntityBase entity = BattleDataManager.Instance.GetWorld().HeroEntity;
        //     if (entity == null)
        //         return;
        //     int entityId = entity.ID;
        //     string text = string.Format("EXP+{0}", addExp);
        //     FlyText(entityId,text,HurtType.Exp);
        // }

        private void OnRecoverMp(int entityId, int addMp)
        {
            string text = string.Format(addMp >= 0 ? "+{0}" : "{0}", addMp);
            FlyText(entityId,text,HurtType.Power);
        }

        public override void OnClose()
        {
            base.OnClose();
            ClearBattleViewObjects();
        }

        private void ClearBattleViewObjects()
        {
            // 先让已经完成但尚未派发的异步结果失效，再清理缓存和对象池。
            hurtGeneration++;
            HurtDataPool.Clear();
            QueueCount = 0;
            frameCount = 0;
            GameUtils.RemoveAllChildren(TextParent);
            GameUtils.RemoveAllChildren(OtherParent);
            hurtPool.Clear();
            huertObjs.Clear();
            parryTimes.Clear();
            brklTimes.Clear();
        }
    } 
}

#endif  // [disabled]
