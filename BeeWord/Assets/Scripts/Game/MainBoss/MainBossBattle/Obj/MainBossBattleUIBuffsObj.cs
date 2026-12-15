using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using BGame.Battle;
using Slot.Battle;
using System.Collections.Generic;
using Slot.Config;
using System.Linq;

namespace Slot.Game
{
	public class MainBossBattleUIBuffsObj : MainBossBattleUIBuffsObjBase
	{
        public BuffIconObj buffIconObj;
        private Dictionary<int, BuffIconObj> buffIconObjs = new Dictionary<int, BuffIconObj>();
        private EntityWorld world;
        private EntityBase entity;


        public override void Init()
        {
            base.Init();
            buffIconObj.gameObject.SetActive(false);
        }

        public void Refresh(EntityBase entity, EntityWorld world)
        { 
            this.entity = entity;
            this.world = world;
            if (entity == null) return;
            RefreshBuffs();
        }

        //public void OnDisable()
        //{
        //    foreach (var buffIcon in buffIconObjs.Values)
        //        GameObject.Destroy(buffIcon.gameObject);
        //    buffIconObjs.Clear();
        //}

        private void RefreshBuffs()
        {
            int buffEndId = 0;
            foreach (var buffId in buffIconObjs.Keys)
            {
                var buffIcon = buffIconObjs[buffId];
                buffIcon.SetProgress(world.CurTime);
                if (buffIcon.IsFInish())
                {
                    buffEndId = buffId;
                    GameObject.Destroy(buffIcon.gameObject);
                    break;
                }
            }
            buffIconObjs.Remove(buffEndId);
        }

        private void AddBuffIcon(int buffId, long endTime, int addBuffNum)
        {
            if (!buffIconObjs.TryGetValue(buffId, out var buffObj))
            {
                buffObj = GameObject.Instantiate(buffIconObj, transform, false);
                buffObj.gameObject.SetActive(true);
                buffObj.SetBaseUI(this.baseUI);
                buffIconObjs.Add(buffId, buffObj);
            }
            buffObj.SetData(buffId, addBuffNum, endTime);
        }

        private void RemoveBuffIcon(int buffId)
        {
            if (buffIconObjs.TryGetValue(buffId, out var buffObj))
            {
                buffObj.buffInex -= 1;
                if (buffObj.buffInex <= 0)
                {
                    GameObject.Destroy(buffObj.gameObject);
                    buffIconObjs.Remove(buffId);
                }
            }
        }

        private void InitLogicGame()
        {
            RemoveAllBuffIcon();
        }

        private void RemoveAllBuffIcon()
        {
            //移除所有buff
            int[] buffIds = buffIconObjs.Keys.ToArray();
            foreach (var buffId in buffIds)
            {
                if (buffIconObjs.TryGetValue(buffId, out BuffIconObj buffObj))
                {
                    GameObject.Destroy(buffObj.gameObject);
                    buffIconObjs.Remove(buffId);
                }
            }
            buffIconObjs.Clear();
        }


        public override void InitEventListener()
        {
            GameEvent.BattleContainer.AddListener<BuffIconData>(BattleEventType.BuffAdd, OnBuffAdd);
            GameEvent.BattleContainer.AddListener<int, int>(BattleEventType.BuffRemove, OnBuffRemove);
            GameEvent.BattleContainer.AddListener(BattleEventType.InitLogicGame, InitLogicGame);
        }

        public override void RemoveEventListener()
        {
            GameEvent.BattleContainer.RemoveListener<BuffIconData>(BattleEventType.BuffAdd, OnBuffAdd);
            GameEvent.BattleContainer.RemoveListener<int, int>(BattleEventType.BuffRemove, OnBuffRemove);
            GameEvent.BattleContainer.RemoveListener(BattleEventType.InitLogicGame, InitLogicGame);
        }


        private void OnBuffAdd(BuffIconData iconData)
        {
            if (entity == null) return;

            int entityId = iconData.EntityId;
            if (entityId != entity.ID) return;

            int cfgId = iconData.CfgId;
            long endTime = iconData.EndTime;
            SkillStatusCfg statusCfg = ConfigCenter.SkillStatusCfgColl.GetDataById(cfgId);
            if (statusCfg == null || string.IsNullOrEmpty(statusCfg.Icon))
                return;
            AddBuffIcon(cfgId, endTime, iconData.AddNum);
        }

        private void OnBuffRemove(int entityId, int cfgId)
        {
            if (entity == null) return;

            if (entityId != entity.ID) return;
            RemoveBuffIcon(cfgId);
        }


    }
}
