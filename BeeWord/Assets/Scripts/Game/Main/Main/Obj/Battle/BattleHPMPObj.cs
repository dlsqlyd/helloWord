#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System.Collections;
using System.Collections.Generic;
using BGame.Battle;
using DG.Tweening;
using Slot.Config;
using Slot.Game;
using SP.Base;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Slot.Battle
{ 
    public class BattleHPMPObj : UIObject
    { 
        public Image hp;
        public Image hpMask;
        public Image hpBg;
        public Image mp;
        public TextMeshProUGUI hpText;
        public TextMeshProUGUI mpText;
        public TextMeshProUGUI lv;
        public Image lvBg;
        public Image lightBg;
        public RectTransform buffIconContentTr;
        public BuffIconObj buffIconObj;
        [Header("延时多久扣黄色血条:")]
        public float delayTime = 0.5f;
        [Header("扣黄色血条时间:")]
        public float tweenDuration = 0.3f;
        private Dictionary<int,BuffIconObj> buffIconObjs = new Dictionary<int, BuffIconObj>();
        private EntityWorld world;
        private CAMP_TYPE campType;
        public int EntityId {get;private set;}
        
        public override void Init()
        {
            world = BattleDataManager.Instance.GetWorld();
            buffIconObj.gameObject.SetActive(false);
            mp.fillAmount = 0;
            InitEventListener();
        }

        public override void InitEventListener()
        {
            if(campType !=  CAMP_TYPE.CampAttack)
            {
                GameEvent.BattleContainer.AddListener<float>(BattleEventType.SingSkillProgress,OnSingSkillProgress); 
            }
            else
            {
                GameEvent.BattleContainer.AddListener(BattleEventType.PartnerUP,PartnerUP); 
            } 
        }

        public override void RemoveEventListener()
        {
            if(campType !=  CAMP_TYPE.CampAttack)
            {
                GameEvent.BattleContainer.RemoveListener<float>(BattleEventType.SingSkillProgress,OnSingSkillProgress);
            }
            else
            {
                GameEvent.BattleContainer.RemoveListener(BattleEventType.PartnerUP,PartnerUP); 
            }
        }

        private void PartnerUP()
        {
            var word = BattleDataManager.Instance.GetWorld();
            if(word.TryGetEntity(EntityId,out var entity))
            {
                if(!BattleUtils.IsLifeBodyEx(entity))
                    return;
                CampComponent campComp = entity.CampComponent;
                if(BattleUtils.IsPartner(campComp))
                {
                    var partnerSingle = world.GetSingletonComp<PartnerSingletonComponent>();
                    PartnerData partnerData = partnerSingle.AtkPartners[campComp.CfgId];
                    lv.text = partnerData.Lv.ToString();
                }
            }
        }

        private void OnSingSkillProgress(float progress)
        {
            if(progress == 0)
                mp.fillAmount = 0;
            else
            {
                // baseUI.SetImageSprite(mp, GameConst.ImageBattlePath, "battle_bloodbar_power2", (sprite) =>
                // {
                //     mp.fillAmount = 1f - progress;
                // } );
            }
        }


        public void AddBuffIcon(int buffId,long endTime,int addBuffNum)
        {
            if(!buffIconObjs.TryGetValue(buffId,out var buffObj))
            {
                buffObj = GameObject.Instantiate(buffIconObj,buffIconContentTr,false);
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

        public void SetPosition(ref Vector2 pos)
        {
            transform.localPosition = pos;
        }

        public void SetHPData(long hpVal,long all)
        {
            hp.fillAmount = ((float)hpVal)/all;
            if(hpVal < 0)
                hpVal = 0;
            //hpText.text = $"{hpVal}";
            float r = hp.fillAmount;
            // 第二段血条变化
            DOVirtual.DelayedCall(delayTime, () =>
            {
                hpMask.DOFillAmount((float)r, tweenDuration);
            });
        }

        public void SetMPData(long mpVal,long all)
        {
            if(campType != CAMP_TYPE.CampAttack)
                return;
            mp.fillAmount = ((float)mpVal)/all;
            mpText.text = $"{mpVal}/{all}";
        }

        public void SetEntity(int id, CampComponent camp, bool isBoss)
        {
            EntityId = id;
            this.campType = camp.CampType;
            lvBg.gameObject.SetActive(false);
            if (BattleUtils.IsMonster(camp))
            {
                MonsterCfg cfg = ConfigCenter.MonsterCfgColl.GetDataById(camp.CfgId);
                lightBg.gameObject.SetActive(cfg.Qlt > (int)MONSTER_TYPE.Normal);
                 Color a = Color.white;
                if (cfg.Qlt == (int)MONSTER_TYPE.Elite)
                    a = new Color(0, 0.5f, 1, 1);
                // else if (cfg.Qlt == (int)MONSTER_TYPE.Rare)
                //     a = Color.yellow;
                else if (cfg.Qlt == (int)MONSTER_TYPE.Boss)
                    a = Color.red;
                lightBg.color = a;
            }
            else
                lightBg.gameObject.SetActive(false);
            // if(campType == CAMP_TYPE.CampAttack)
            // { 
            //     //重置资源。
            //     baseUI.SetImageSprite(hpBg, GameConst.ImageBattlePath, "battle_bloodbar_our1", null);
            //     baseUI.SetImageSprite(hp, GameConst.ImageBattlePath, "battle_bloodbar_our2", null);
            //     baseUI.SetImageSprite(mp, GameConst.ImageBattlePath, "battle_bg_energy_1", null);
            //     baseUI.SetImageSprite(lvBg, GameConst.ImageBattlePath, "battle_bg_us", null);
            //     if(ColorUtility.TryParseHtmlString("#6AC36F",out Color color))
            //         lv.color = color;
            // }
            // else
            // { 
            //     if(isBoss)
            //     { 
            //         baseUI.SetImageSprite(hpBg, GameConst.ImageBattlePath, "battle_bloodbar_boss1");
            //         baseUI.SetImageSprite(hp, GameConst.ImageBattlePath, "battle_bloodbar_boss2");
            //     }
            //     else
            //     { 
            //         baseUI.SetImageSprite(hpBg, GameConst.ImageBattlePath, "battle_bloodbar_foe1");
            //         baseUI.SetImageSprite(hp, GameConst.ImageBattlePath, "battle_bloodbar_foe2");
            //     }
            //     if(ColorUtility.TryParseHtmlString("#EB6666",out Color color))
            //         lv.color = color;
            //     baseUI.SetImageSprite(lvBg, GameConst.ImageBattlePath, "battle_bg_enemy");
            // }
        }

        public void SetLv(int lvVal)
        {
            this.lv.text = lvVal.ToString();
        }

        private void Update()
        {
            int buffEndId = 0;
            foreach(int buffId in buffIconObjs.Keys)
            {
                BuffIconObj buffIcon = buffIconObjs[buffId];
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
            hp.fillAmount = 1;
            mp.fillAmount = 1;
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


#endif  // [disabled]
