using System.Collections.Generic;
using BGame.Battle.Client;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Base;
using SP.Framework;
using UnityEngine;
using System;

namespace BGame.Battle
{
    public class DropLayer : MonoBehaviour
    {
        public DropItem dropItem;
        private float totalTime;
        private List<DropItem> dropTrs = new List<DropItem>();
        private List<DropItem> dropWorldBossBox = new List<DropItem>();
        private UIObjectPool<DropItem> dropPool;

        private int tempBossEntityId;

        void Start()
        {
            tempBossEntityId = -1;
            if (dropPool == null)
                dropPool = ManagerCenter.PoolMgr.GetUIObjectPool<DropItem>();
            else
                dropPool.Clear();
            GameEvent.BattleContainer.AddListener<int>(BattleEventType.EntityInitObj, OnEntityInitObj);
            GameEvent.BattleContainer.AddListener<int>(BattleEventType.EntityRemoveObj, OnEntityRemoveObj);
            GameEvent.BattleContainer.AddListener<List<RewardData>, int>(BattleEventType.MonsterDrop, OnMonsterDrop);
            // GameEvent.BattleContainer.AddListener<float>(BattleEventType.HeroMove,OnHeroMove);
            GameEvent.BattleContainer.AddListener<int>(BattleEventType.HeroDead, OnHeroDead);
            GameEvent.GeneralContainer.AddListener<FunctionType, int>(GeneralType.MapChange, OnMapChange);
            GameUtils.SetBattleObjectAdapt(transform);
        }

        void OnDestroy()
        {
            GameEvent.BattleContainer.RemoveListener<int>(BattleEventType.EntityInitObj, OnEntityInitObj);
            GameEvent.BattleContainer.RemoveListener<int>(BattleEventType.EntityRemoveObj, OnEntityRemoveObj);
            GameEvent.BattleContainer.RemoveListener<List<RewardData>, int>(BattleEventType.MonsterDrop, OnMonsterDrop);
            // GameEvent.BattleContainer.RemoveListener<float>(BattleEventType.HeroMove,OnHeroMove);
            GameEvent.BattleContainer.RemoveListener<int>(BattleEventType.HeroDead, OnHeroDead);
            GameEvent.GeneralContainer.RemoveListener<FunctionType, int>(GeneralType.MapChange, OnMapChange);
        }

        public void Update()
        {
            float deltaTime = Time.deltaTime;
            totalTime = totalTime + deltaTime;
            if (totalTime > 1)
            {
                totalTime = 0;
                DOPickUpAction();
            }
        }

        private void GetDropItem(Transform parent, Action<DropItem> call)
        {
            DropItem dropItem = dropPool.Get();
            if (dropItem == null)
            {
                string path = "prefabs/model/drop_item.prefab";
                ManagerCenter.ResMgr.LoadAssetAsync<GameObject>(path, (obj) =>
                {
                    if (parent == null)
                    {
                        ManagerCenter.ResMgr.Release(obj);
                        return;
                    }
                    GameObject itemObj = GameObject.Instantiate(obj, parent, false);
                    dropItem = itemObj.GetComponent<DropItem>();
                    dropItem.gameObject.SetActive(true);
                    dropItem.SetPutCallback(PutDropItem);
                    call?.Invoke(dropItem);
                });
            }
            else
            {
                dropItem.gameObject.SetActive(true);
                dropItem.SetPutCallback(PutDropItem);
                call?.Invoke(dropItem);
            }
        }

        private void PutDropItem(DropItem item)
        {
            if (item == null)
                return;
            item.gameObject.SetActive(false);
            dropPool.Put(item);
        }

        private void OnMapChange(FunctionType function, int id)
        {
            Clear();
        }

        private void OnHeroDead(int id)
        {
            Clear();
        }

        private void Clear()
        {
            for (int i = dropTrs.Count - 1; i >= 0; i--)
            {
                DropItem tr = dropTrs[i];
                GameObject.Destroy(tr.gameObject);
#if BEEWORD_DH_ONLINE
                DH.Asset.AssetsManager.ReleaseInstance(tr.gameObject);
#else
                UnityEngine.Object.Destroy(tr.gameObject);
#endif
            }
            dropTrs.Clear();
            for (int i = dropWorldBossBox.Count - 1; i >= 0; i--)
            {
                DropItem tr = dropWorldBossBox[i];
                if (!GameUtils.IsNull(tr.gameObject))
                {
                    GameObject.Destroy(tr.gameObject);
#if BEEWORD_DH_ONLINE
                    DH.Asset.AssetsManager.ReleaseInstance(tr.gameObject);
#else
                    UnityEngine.Object.Destroy(tr.gameObject);
#endif
                }
            }
            dropWorldBossBox.Clear();

            dropPool.Clear();
        }

        PrefabComponent GetHeroPrefabComp()
        {
            EntityBase entity = BattleDataManager.Instance.GetWorld().HeroEntity;
            if (!BattleUtils.IsLifeBody(entity))
                return null;
            PrefabComponent prefabComp = entity.PrefabComponent;
            return prefabComp;
        }


        private void DOPickUpAction()
        {
            for (int i = dropTrs.Count - 1; i >= 0; i--)
            {
                DropItem item = dropTrs[i];
                if (item.liftTime >= 1.1f)
                {
                    item.ShowPickUpAction();
                    dropTrs.Remove(item);
                }
            }

            for (int i = dropWorldBossBox.Count - 1; i >= 0; i--)
            {
                DropItem item = dropWorldBossBox[i];
                if (item.liftTime >= 1.1f)
                {
                    item.ShowPickUpAction();
                    dropWorldBossBox.Remove(item);
                }
            }
        }

        private void OnEntityInitObj(int id)
        {
            EntityBase entity = BattleDataManager.Instance.GetEntity(BattleDataManager.Instance.GetWorld(), id);
            if (!BattleUtils.IsLifeBodyEx(entity))
                return;
            CampComponent campComp = entity.CampComponent;
            var battleMode = BattleDataManager.Instance.BattleMode;
            if (battleMode == BattleMode.WorldBoss && BattleUtils.IsBoss(entity))
            {
                tempBossEntityId = id;
            }
        }

        private void OnEntityRemoveObj(int id)
        {
            var battleMode = BattleDataManager.Instance.BattleMode;
            if (tempBossEntityId == id)
            {
                tempBossEntityId = -1;
                if (battleMode == BattleMode.WorldBoss)
                {
                    ShowWorldBossDropBox(id);
                }
            }
        }

        // 世界boss宝箱掉落
        private void ShowWorldBossDropBox(int entityId)
        {
            var world = BattleDataManager.Instance.GetWorld();
            if (world == null) return;
            EntityBase bossEntity = BattleDataManager.Instance.GetEntity(world, entityId);

            if (bossEntity == null || bossEntity.MoveComponent == null)
                return;

            MoveComponent moveComp = bossEntity.MoveComponent;
            float bossPosX = moveComp.PosX.AsFloat();
            float bossPosY = moveComp.PosY.AsFloat();

            float heroPosY = world.HeroEntity.MoveComponent.PosY.AsFloat();
            GetDropItem(this.transform, (item) =>
            {
                if (GameUtils.IsNull(item))
                    return;

                item.gameObject.SetActive(true);
                float offsetX = 1 + entityId % 5 / 5f;
                float posX = bossPosX;
                float posY = heroPosY;//moveComp.PosY.AsFloat() - 0.8f; // 让宝箱掉落在地上
                item.transform.localPosition = new Vector3(offsetX + posX, posY, 0);
                item.ShowWorldBossDropAction(0, 1);
                dropWorldBossBox.Add(item);
            });
        }

        private void OnMonsterDrop(List<RewardData> rewards, int entityId)
        {
            EntityBase entity = BattleDataManager.Instance.GetEntity(BattleDataManager.Instance.GetWorld(), entityId);
            if (entity == null || entity.MoveComponent == null)
                return;

            // 装备奖励在结算时入账，只有具备地面道具表现的奖励才领取池对象
            int total = 0;
            foreach (var reward in rewards)
            {
                if (GetDropItemConfig(reward) != null)
                    total++;
            }

            MoveComponent move = entity.MoveComponent;
            float startX = move.PosX.AsFloat() + 1 + entityId % 5 / 5f;
            float startY = move.PosY.AsFloat() - 0.8f;
            int index = 0;
            foreach (var reward in rewards)
            {
                ItemCfg cfg = GetDropItemConfig(reward);
                if (cfg == null)
                    continue;

                int dropIndex = index++;
                GetDropItem(transform, item =>
                {
                    item.transform.localPosition = new Vector3(startX + dropIndex * 0.5f, startY, 0);
                    item.ShowDropAction(reward, cfg, dropIndex, total);
                    dropTrs.Add(item);
                });
            }
        }

        private ItemCfg GetDropItemConfig(RewardData reward)
        {
            if (reward.Type != RewardType.Item || reward.Id == ItemConst.PlayerAdvanceExp)
                return null;
            return ConfigCenter.ItemCfgColl.GetDataById(reward.Id);
        }
    }
}
