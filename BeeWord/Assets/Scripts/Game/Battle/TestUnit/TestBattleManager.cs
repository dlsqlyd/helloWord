using System;
using System.Collections;
using System.Collections.Generic;
using BGame.Battle;
using BGame.Battle.Client;
using DH.Config; 
using Slot.Config;
using Slot.Data;
using Slot.Game;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace SP.Framework
{
    public class TestBattleManager : MonoBehaviour
    { 
        public UIClickEvent upHeroLvBtn;
        public Transform heroLayer;
        public Transform []moveLayer;
        public Transform bulletLayer;
        public Transform fullFxLayer;
        public Transform bottomLayer; 
        public Transform hpLayer;
        public Transform skillGroupsTr;
        public Transform passSkillGroupsTr;
        public Transform bgLayer;
        public Camera uiCamera;
        public UIClickEvent addEquipBtn;
        public UIClickEvent removeEquipBtn;
        public TMP_InputField equipInput;
        public TMP_InputField equipPosInput;
        public UIClickEvent addAtkBtn;
        private Simulation simulation;
        public long LogicFrame { get; private set; }//当前执行了多少帧
        private float frameLength;// = 0.05f;          // 每帧长度 
        private float totalLogicTime = 0;           // 累计逻辑帧运行的时间
        private float nextLogicTime = 0;            // 下一个逻辑帧的时间  
        private Vector2 cameraPos;
        private float moveBg1offset = -14.44f;
        //private int heroLv = 1;
        public TextMeshProUGUI []texts;
        public TextMeshProUGUI normalCDText; 
        private Dictionary<int,TestHPMPObj> hpObjs = new Dictionary<int, TestHPMPObj>();
        private void Awake()
        {  
            Application.targetFrameRate = 60;
            DataTableManager.LanguageChanged("cn");
            GameEvent.BattleContainer.AddListener<Vector2>(BattleEventType.CameraMove,OnCameraMove);
            //GameEvent.BattleContainer.AddListener<Vector2>(BattleEventType.BgMove,OnBgMove);
            GameEvent.BattleContainer.AddListener<int>(BattleEventType.EntityInitObj,OnEntityAddHP);
            GameEvent.BattleContainer.AddListener<int>(BattleEventType.EntityRemoveObj,OnEntityRemoveHP); 
            GameEvent.BattleContainer.AddListener<int, long, HURT_TYPE, int>(BattleEventType.DamageHurt,OnDamageHurt);
            OnInitBattle(); 
            upHeroLvBtn.AddClickListener(OnUPHeroLvBtn);  
            removeEquipBtn.AddClickListener(OnRemoveEquipBtn);
            addAtkBtn.AddClickListener(OnAddAtkBtn);
        }

        private void OnAddAtkBtn()
        {
            AttrComponent attrComp = BattleDataManager.Instance.GetWorld().HeroEntity.AttrComponent;
            AttrManager.Instance.BuffModify(attrComp, AttributeType.AdDmg, AttributeCalcType.Add, AttributeValueType.ValBase,9999);
        }

        private void OnRemoveEquipBtn()
        { 
        } 

        private void OnDamageHurt(int id, long hp, HURT_TYPE type, int extreaNum)
        {
            EntityBase entity = BattleDataManager.Instance.GetWorld().GetEntity(id);
            if(BattleUtils.IsLifeBody(entity))
            {
                CampComponent campComp = entity.CampComponent;
                if(BattleUtils.IsHero(campComp))
                { 
                    texts[0].text = hp.ToString();
                }
                else
                { 
                    texts[1].text = hp.ToString();
                }
            }
        }

        private void OnEntityRemoveHP(int id)
        {
            TestHPMPObj hpObj = hpObjs[id];
            GameObject.Destroy(hpObj.gameObject);
            hpObjs.Remove(id);
        }

        private void OnEntityAddHP(int id)
        {
            Transform hpTr = hpLayer.GetChild(0);
            GameObject hpObj = GameObject.Instantiate(hpTr.gameObject,hpLayer);
            hpObj.SetActive(true);
            hpObjs.Add(id,hpObj.GetComponent<TestHPMPObj>());
        }

        private void OnUPHeroLvBtn()
        {
        }

        private void OnBgMove(float x)
        {
            Transform tr1 = moveLayer[0];
            Vector3 bgPos = tr1.localPosition;
            bgPos.x += x * -1;
            tr1.localPosition = bgPos;
            //bgPos.x += moveBg1offset;
            //计算第二个背景位置
            bgPos.x += moveBg1offset;
            Transform tr2 = moveLayer[1];
            tr2.localPosition = bgPos;
            //替换背景位置
            if(bgPos.x <= moveBg1offset)
            {
                moveLayer[0] = tr2;
                moveLayer[1] = tr1;
                bgPos.x = Math.Abs(moveBg1offset);
                tr2.localPosition = bgPos;
            } 
        }
    
        private void OnCameraMove(Vector2 pos)
        {
            float bgPosx = pos.x - cameraPos.x;
            OnBgMove(bgPosx);
            //
            cameraPos = pos;
            cameraPos.y  += 6f; 
            //
            Vector3 bgPos = cameraPos;
            bgPos.z = 10;
            bgLayer.position = bgPos;
        }

        private void LateUpdate()
        {   //
          
            //normalCDText.text = "技能CD:"+BattleCalcUtils.GetHeroSkillCD(); 
        }

        private void OnInitBattle()
        { 
            
        }
 
        //战斗主循环
        public void Update()
        {
            float deltaTime = UnityEngine.Time.deltaTime;
            totalLogicTime = totalLogicTime + deltaTime;
            while (totalLogicTime >= nextLogicTime)
            {
                // 逻辑帧更新
                LogicFrame++;
                nextLogicTime += frameLength;
                if (simulation != null)
                    simulation.Run(frameLength, out JInt iswin);
            }  

            //刷新技能按钮
            for(int i=0;i<skillGroupsTr.childCount;i++)
            {
                Transform tr = skillGroupsTr.GetChild(i);
                GameObject gameObject = tr.gameObject;
                Image image = tr.GetComponent<Image>();
                image.raycastTarget = true;
                if(gameObject.activeSelf)
                {
                    int skillId = int.Parse(tr.name);
                    SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataById(skillId);
                    bool checkEnable = BattleUtils.IsPublicSkillCD(BattleDataManager.Instance.GetWorld().HeroEntity);
                    if(checkEnable) 
                    {
                        SetColor(true,image);
                        var skillFreeds = skillCfg.SkillFreed;
                        int skillFreed = skillFreeds[0];
                        bool isFight = false;//BattleUtils.IsFighting();
                        if(skillFreed == 1)
                        {
                            if(isFight)
                                SetColor(true,image);
                            else
                                SetColor(false,image);
                            image.raycastTarget = isFight;
                        }
                        else if(skillFreed == 2)
                        {
                            if(!isFight)
                                SetColor(true,image);
                            else
                                SetColor(false,image);
                            image.raycastTarget = !isFight;
                        }
                        else if(skillFreed == 6)
                        {
                            bool isMiss = BattleUtils.GetHeroStatus(BattleDataManager.Instance.GetWorld(), BuffSpecialTag.Miss); 
                            bool isParry = BattleUtils.GetHeroStatus(BattleDataManager.Instance.GetWorld(), BuffSpecialTag.Parry); 
                            if(isMiss || isParry)
                            {
                               SetColor(true,image);
                            } 
                            else
                            {
                                SetColor(false,image);
                            }
                        } 
                        else if(skillFreed == 7)
                        {
                            float values = (float)skillFreeds[1]/1000f;
                            bool isLow = BattleUtils.CheckTargetHPLow(BattleDataManager.Instance.GetWorld(), values);
                            if(isFight && isLow)
                                SetColor(true,image);
                            else
                                SetColor(false,image);
                            image.raycastTarget = isLow;
                        }
                    }
                    else
                    { 
                        if(skillCfg.CommonCd != 0)
                        {
                            SetColor(false,image);
                            image.raycastTarget = false;
                        }  
                    }  
                } 
            }
        } 

        private void SetColor(bool isActive,Image image)
        { 
            if(isActive)
                image.color = new Color32(255,255,255,255);
            else
                image.color = new Color32(0,0,0,255);
        }
    }
}
