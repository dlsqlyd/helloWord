#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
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
	public class GuildBossTopObj : UIObject
	{
        public Image e_hpProgressValueImg; //root/battle_ui/top/e_boss_hp_obj/e_hp_progress_value_img
        public Image e_hpBottomImg;
		public Image e_hpMask;
		public TextMeshProUGUI e_hpProgressValueTxt; //root/battle_ui/top/e_boss_hp_obj/e_hp_progress_value_txt
		public TextMeshProUGUI e_hpProgressNumTxt; //root/battle_ui/top/e_boss_hp_obj/e_hp_progress_num_txt
		public Image e_headImg; //root/battle_ui/top/e_boss_hp_obj/head_bg/e_head_img
		public RectTransform e_bossBuffLayoutRtf; //root/battle_ui/top/e_boss_hp_obj/e_boss_buff_layout_rtf
        public TextMeshProUGUI e_timeTxt;
        public TextMeshProUGUI e_BossLv;
        public GameObject boxEffectGo;

        [Header("延时多久扣黄色血条:")]
        public float delayTime = 0.5f;
        [Header("扣黄色血条时间:")]
        public float tweenDuration = 0.3f;
        public BuffIconObj buffIconObj;
        private EntityWorld world;
        private CAMP_TYPE campType;
        private int curLayer = -1;
        public EntityBase Entity {get;private set;}
        private long totalHp = 0;
        public int EntityId {get;private set;}

		private Dictionary<int,BuffIconObj> buffIconObjs = new Dictionary<int, BuffIconObj>();
        private string[] baseLayerColors = new string[]
        {
            "#cc0000",
            "#f0962c",
            "#b834b0",
            "#26afef",
        };

		public override void Refresh()
		{
			world = BattleDataManager.Instance.GetWorld();
            MonsterGenerateSingletonComponent monsterGenerateComp = world.GetSingletonComp<MonsterGenerateSingletonComponent>();
            e_BossLv.text = string.Format("Lv.{0}", monsterGenerateComp.DataLevelId);
            var bossId = ConfigCenter.GuildBossCfgColl.GetDataById(monsterGenerateComp.DataLevelId);
            if (bossId != null)
            {
                var head = ConfigCenter.MonsterCfgColl.GetDataById(bossId.MonsterId).HeadIcon;
                baseUI.SetImageSprite(e_headImg, GameConst.IconHeadMonsterPath,head);
            }
            e_timeTxt.text =  GameUtils.FormatTime((BattleDataManager.Instance.GuildbossTime * 1000 - world.CurTime) / 1000f, false);
            var list = ConfigCenter.GuildBossDmgRewardCfgColl.DataItems;
            long total = list[0].Num[1];
            SetHPData(0, total, 0);
            e_hpProgressNumTxt.text = string.Format("x{0}", 0);
            SetHpColor(0);
        }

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
        
         
         public void HandleTick(EntityBase entity)
         {
             if (world.Sim.IsBattleEnd == BattleUtils.GetBoolFalseValue())
                e_timeTxt.text =  GameUtils.FormatTime((BattleDataManager.Instance.GuildbossTime * 1000 - world.CurTime) / 1000f, false);
             if (entity == null || !BattleUtils.IsLifeBody(entity))
                 return;
             Entity = entity;
             EntityId = entity.ID;
             if (totalHp == 0)
                totalHp = BattleCalcUtils.GetAllAttrVal(Entity, AttributeType.Hp);
             long curHp = entity.LifeComponent.LifeHP;
             UpdateNormalHp(totalHp - curHp, out long cur, out long total, out long baseHp);
             SetHPData(cur, total, baseHp);
         }

         public void SetHPData(long hpVal,long all, long baseHp)
         {
             float fill = 1 - ((float)hpVal - baseHp) / (all - baseHp);
            e_hpProgressValueImg.fillAmount = fill;
            if(hpVal < 0)
                hpVal = 0;
            float r = e_hpProgressValueImg.fillAmount;
            // 第二段血条变化
            e_hpProgressValueTxt.text = string.Format("{0}/{1}", hpVal, all);
            DOVirtual.DelayedCall(delayTime, () =>
            {
                e_hpMask.DOFillAmount((float)r, tweenDuration);
            });
         }


        private int UpdateNormalHp(long dmg, out long cur, out long total, out long baseHp)
        {
            var list = ConfigCenter.GuildBossDmgRewardCfgColl.DataItems;
            int layer = 0;
            for (int i = 0; i < list.Count; i++)
            {
                if (dmg < list[i].Num[0])
                {
                    break;
                }
                else if (dmg >= list[i].Num[0] && dmg <= list[i].Num[1])
                {
                    layer = i;
                }
            }

            baseHp = list[layer].Num[0];
            cur = dmg;
            total = list[layer].Num[1];
            SetHpColor(layer);
            return layer;
        }

        public void SetEntity(EntityBase entity, CampComponent camp)
        {
            EntityId = entity.ID;
            Entity = entity;
            this.campType = camp.CampType;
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
        public void SetShow(float time)
        {
            gameObject.SetActive(true);
            if(hpTimeId != 0)
            {
                RETime.Instance.UnSchedule(hpTimeId);
                hpTimeId = 0;
            }
            hpTimeId = RETime.Instance.CreateSchedule(()=>{
                if (!GameUtils.IsNull(gameObject))
                    gameObject.SetActive(false);}
            ,time);
        }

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

         private Color GetHpColor(int idx)
        {
            int len = baseLayerColors.Length;
            if (idx < 0) idx = 0;
            idx = idx % len;
            string colorStr = baseLayerColors[idx];
            ColorUtility.TryParseHtmlString(colorStr, out Color color);
            return color;
        }

        private void SetHpColor(int layer)
        {
            if (layer != curLayer)
            {
                curLayer = layer;
                var topHpColor = GetHpColor(layer);
                e_hpProgressValueImg.color = topHpColor;
                e_hpBottomImg.color = GetHpColor(layer + 1);
                e_hpProgressNumTxt.text = string.Format("x{0}", layer);
                boxEffectGo.SetActive(true);
                RETime.Instance.CreateSchedule(()=>{
                    if (!GameUtils.IsNull(boxEffectGo))
                        boxEffectGo.SetActive(false);
                }, 1f);
            }
        }

	}
}

#endif  // [disabled]
