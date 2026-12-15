using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
using Slot.Battle;
using SP.Base;
using DG.Tweening;
using BGame.Battle;
using BGame.Battle.Client;
using Slot.Config;


namespace Slot.Game
{
	public class BattleUIBossHpObj : BattleUIBossHpObjBase
	{
        [Header("延时多久扣黄色血条:")]
        public float delayTime = 0.5f;
        [Header("扣黄色血条时间:")]
        public float tweenDuration = 0.3f;
        public BuffIconObj buffIconObj;
        private EntityWorld world;
        private CAMP_TYPE campType;
        public EntityBase Entity {get;private set;}

        public int EntityId {get;private set;}

		private Dictionary<int,BuffIconObj> buffIconObjs = new Dictionary<int, BuffIconObj>();

		public void AddBuffIcon(int buffId,long endTime,int addBuffNum)
		{
            if (BattleDataManager.Instance.BattleMode == BattleMode.BattleTest)
                return;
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
              if (BattleDataManager.Instance.BattleMode == BattleMode.BattleTest)
                return;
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
		
		 public void SetPosition(ref Vector2 pos)
        {
            transform.localPosition = pos;
        }

        public void SetHPData(long hpVal,long all)
        {
            if(!BattleUtils.IsLifeBodyEx(Entity))
                return; 
            PrefabComponent prefabComp = Entity.PrefabComponent;
            LifeComponent lifeComp = Entity.LifeComponent;
            all = BattleCalcUtils.GetAllAttrVal(Entity,AttributeType.Hp);
            hpVal = lifeComp.LifeHP;
            e_hpProgressValueImg.fillAmount = ((float)hpVal)/all;
            if(hpVal < 0)
                hpVal = 0;
            float r = e_hpProgressValueImg.fillAmount;
            // 第二段血条变化
            DOVirtual.DelayedCall(delayTime, () =>
            {
                e_hpMask.DOFillAmount((float)r, tweenDuration);
            });
            e_hpProgressValueTxt.text = string.Format("{0}", hpVal);
        }

        public void SetEntity(EntityBase entity, CampComponent camp)
        {
            EntityId = entity.ID;
            Entity = entity;
            this.campType = camp.CampType;
            e_hpProgressNumTxt.text = "";
            if (entity.World.Sim.SimBattleMode == BattleMode.WorldBoss)
            {
                MonsterGenerateSingletonComponent monsterGenerateComp = entity.World.GetSingletonComp<MonsterGenerateSingletonComponent>();
                MonsterGenerateData data = monsterGenerateComp.DefGenerate;
                e_bossName.text = string.Format("Lv.{0}", data.ChapterId + data.TotallKillNum);
                MonsterCfg monsterCfg = ConfigCenter.MonsterCfgColl.GetDataById(entity.CampComponent.CfgId);
                if (monsterCfg != null)
                {
                    baseUI.SetImageSprite(e_headImg, GameConst.IconHeadMonsterPath, monsterCfg.HeadIcon);
                }
            }
            else
            {
                e_bossName.text = "";
                MonsterCfg monsterCfg = ConfigCenter.MonsterCfgColl.GetDataById(entity.CampComponent.CfgId);
                if (monsterCfg != null)
                {
                    baseUI.SetImageSprite(e_headImg, GameConst.IconHeadMonsterPath, monsterCfg.HeadIcon);
                }
            }
        }

        private void Update()
        {
            int buffEndId = 0;
            foreach(int buffId in buffIconObjs.Keys)
            {
                BuffIconObj buffIcon = buffIconObjs[buffId];
                if (buffIcon == null)
                {
                    break;
                }
                buffIcon.SetProgress(world.CurTime);
                if(buffIcon.IsFInish())
                {
                    buffEndId = buffId;
                    GameObject.Destroy(buffIcon.gameObject);
                    break;
                }
            }
            buffIconObjs.Remove(buffEndId);
        }

        private int hpTimeId = 0;
        public override void Clear()
        {
	        e_hpProgressValueImg.fillAmount = 1;
            foreach(var buffIcon in buffIconObjs.Values)
                GameObject.Destroy(buffIcon.gameObject);
            buffIconObjs.Clear();
            gameObject.SetActive(false);
            RemoveEventListener();
            if(hpTimeId != 0)
            {
                RETime.Instance.UnSchedule(hpTimeId);
                hpTimeId = 0;
            }
        }

	}
}
