using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
using BGame.Battle;
using Qd.Proto;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
    public class ArenaBattleUITopObj : UIObject
    {
        public TextMeshProUGUI e_timeTxt;
        public ArenaLeftRoleInfoObj LeftRoleInfoObj;
        public ArenaRightRoleInfoObj RightRoleInfoObj;
        public BuffIconObj buffIconObj;
        public RectTransform e_bossBuffLayoutRtf; //root/battle_ui/top/e_boss_hp_obj/e_boss_buff_layout_rtf
        private Dictionary<int,BuffIconObj> buffIconObjs = new Dictionary<int, BuffIconObj>();
        private EntityBase rightPlayer;
        private PlayerInfoEntity rightPlayerInfo;
        private ArenaFormModeType formType;

        private Dictionary<int, int> activedCount;

        public override void Init()
        {
            base.Init();
            
            LeftRoleInfoObj.SetBaseUI(baseUI);
            LeftRoleInfoObj.Init();
            RightRoleInfoObj.SetBaseUI(baseUI);
            RightRoleInfoObj.Init();

        }

      
        // 刷新别人
        public void Refresh(PlayerInfoEntity playerLeftEntity, PlayerInfoEntity playerRightEntity)
        {
            rightPlayer = BattleDataManager.Instance.GetWorld().DefHeroEntity;
            rightPlayerInfo = playerRightEntity;
            LeftRoleInfoObj.gameObject.SetActive(true);
            RightRoleInfoObj.gameObject.SetActive(true);
            LeftRoleInfoObj.Refresh();
            RightRoleInfoObj.Refresh(playerRightEntity);
            HandleTick();
        }
        
        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTick);
            GameEvent.BattleContainer.AddListener<BuffIconData>(BattleEventType.BuffAdd, OnBuffAdd); 
            GameEvent.BattleContainer.AddListener<int, int>(BattleEventType.BuffRemove, OnBuffRemove);
            GameEvent.BattleContainer.AddListener<int>(BattleEventType.EntityInitObj, OnEntityInitObj);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTick);
            GameEvent.BattleContainer.RemoveListener<BuffIconData>(BattleEventType.BuffAdd, OnBuffAdd); 
            GameEvent.BattleContainer.RemoveListener<int, int>(BattleEventType.BuffRemove, OnBuffRemove);
            GameEvent.BattleContainer.RemoveListener<int>(BattleEventType.EntityInitObj, OnEntityInitObj);
        }
        
        private void OnEntityInitObj(int id)
        { 
            if (BattleDataManager.Instance.BattleMode != BattleMode.ArenaSingle)
                return;
            EntityBase entity = BattleDataManager.Instance.GetEntity(BattleDataManager.Instance.GetWorld(), id);
            if(!BattleUtils.IsHero(entity.CampComponent))
                return;
            if (entity.HeroComponent.RoleId == rightPlayerInfo.roleId)
                rightPlayer = entity;
        }
        
        private void HandleTick()
        {
            if (BattleDataManager.Instance.BattleMode != BattleMode.ArenaSingle)
                return;
            EntityWorld world = BattleDataManager.Instance.GetWorld();
            int maxTime = BattleDataManager.Instance.ArenaPVPTime * 1000;
            e_timeTxt.text = GameUtils.FormatTime((maxTime - world.CurTime) / 1000f, false);
        }
        
        private void OnBuffRemove(int entityId, int cfgId)
        {
            if (BattleDataManager.Instance.BattleMode != BattleMode.ArenaSingle)
                return;
            if (rightPlayer.ID != entityId)
                return;
            RemoveBuffIcon(cfgId);
        }

        private void OnBuffAdd(BuffIconData iconData)
        {
            if (BattleDataManager.Instance.BattleMode != BattleMode.ArenaSingle)
                return;
            int entityId = iconData.EntityId;
            int cfgId = iconData.CfgId;
            long endTime = iconData.EndTime;
            if (rightPlayer.ID == entityId)
            {
                SkillStatusCfg statusCfg = ConfigCenter.SkillStatusCfgColl.GetDataById(cfgId);
                if (statusCfg == null || string.IsNullOrEmpty(statusCfg.Icon))
                    return;
                if (string.IsNullOrEmpty(statusCfg.Icon))
                    return;
                AddBuffIcon(cfgId, endTime, iconData.AddNum);
            }
        }  
        
        public void AddBuffIcon(int buffId,long endTime,int addBuffNum)
        {
            if(!buffIconObjs.TryGetValue(buffId,out var buffObj))
            {
                buffObj = GameObject.Instantiate(buffIconObj, e_bossBuffLayoutRtf,false);
                buffObj.gameObject.SetActive(true);
                buffObj.SetBaseUI(this.baseUI);
                buffIconObjs.Add(buffId,buffObj);
            }
            buffObj.SetData(buffId,addBuffNum,endTime);
        }

        public void RemoveBuffIcon(int buffId)
        {
            if(buffIconObjs.TryGetValue(buffId,out var buffObj))
            {
                buffObj.buffInex -= 1;
                if(buffObj.buffInex<=0)
                {
                    GameObject.Destroy(buffObj.gameObject);
                    buffIconObjs.Remove(buffId);
                }
            }
        }

        public int GetActivedSkillCount(int factionTyp)
        {
            activedCount.TryGetValue(factionTyp, out int count);
            return count;
        }
    }
}
