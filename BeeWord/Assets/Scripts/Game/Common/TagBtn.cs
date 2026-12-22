#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using BGame.Battle;
using Slot.Config;
using Slot.Data;
using SP.Base;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using BGame.Battle.Client;


namespace Slot.Game
{
    public enum MainTagType
    {
        Home = 0,
        Skill = 1, // 技能
        Battle = 2,
        Adventure = 3, // 历练
        Town = 4,
    }

    public class TagBtn : UIObject
    {
        public int Index;
        public MainTagType TagType;
        public GameObject[] checkedShowGos; //选中时显示，取消选中隐藏
        public GameObject[] checkedHideGos; //选中时隐藏，取消选中显示
        public GameObject highLightObj; // 高亮物体
        public UIClickEvent clickBtn; // 页签按钮
        public TextMeshProUGUI tagText; // 未选中时页签上的文字
        public TextMeshProUGUI tagTextHighLight; // 选中时页签上的文字
        public string tagTextId; // 页签上的文字id
        public GameObject objectToBeActive; // 选中页签后要激活的物体
        public GameObject resetFlag; // 选中页签后要激活的物体
        public GameObject battleEff; //
        public Action clickCb;
        public bool isAutoRefreshUIObj = true;
        public GameObject lockGo;
        public GameObject ConsumeGo;
        public TextMeshProUGUI consumeTxt;
        public Image consumeIcon;
        public GameObject NormalLightIcon;
        public CommonMainSkillObj SkillObj;
        public GameObject ClickEffect;
        [HideInInspector]
        public bool state = false; //是否选中
        public GameObject newSkillRedGo;
        TagGroup.checkingOpen checkingFunc;//检查页签开启 返回true为开启
        private int timeSid;
        private JLong nextUseTime; // 下次技能使用时间 
        private int partnerAtkSid = 0;
        public override void Init()
        {
            base.Init();
            Hide(); 
            clickBtn.AddClickListener(OnClick);
        }

        public override void Refresh()
        {
            base.Refresh();
            if (tagText != null && !string.IsNullOrEmpty(tagTextId))
                tagText.text = ConfigCenter.GetGlobalString(tagTextId);
            if (tagTextHighLight != null)
                tagTextHighLight.text = ConfigCenter.GetGlobalString(tagTextId);
            nextUseTime = 0;
            //战斗先刷新。
            if(TagType == MainTagType.Battle)
                SetConsume(ItemConst.ReleaseSkillCost, false);
            NewSKilRed();
        }

        public void RefreshBattleFlag()
        {
            if (TagType != MainTagType.Battle || Index != 2)
                return;
            if (state)
            {
                var world = BattleDataManager.Instance.GetWorld();
                if (world != null)
                {
                 
                }
                tagText.gameObject.SetActive(false);
                tagTextHighLight.gameObject.SetActive(false);
            }
            else
            {
                resetFlag.SetActive(false);
                SkillObj.gameObject.SetActive(false);
                bool isAutoUseSkill = AdventureController.Instance.MainBossAutoUseSkill;
                 var world = BattleDataManager.Instance.GetWorld();
                bool isRest = false;
              
                if(battleEff != null)
                    battleEff.SetActive(isAutoUseSkill && !isRest);
            }
        }

        public void SetLock(bool isUnlock, TagGroup.checkingOpen cb)
        {
            lockGo.SetActive(!isUnlock);
            checkingFunc = cb;
        }

        public void SetCb(Action cb, int idx)
        {
            clickCb = cb;
            Index = idx;
        }

        public void Hide()
        {
            state = false;
            if (objectToBeActive) objectToBeActive.SetActive(false);
            if (highLightObj) highLightObj.SetActive(false);
            if (tagTextHighLight != null)
            {
                tagText.gameObject.SetActive(true);
                tagTextHighLight.gameObject.SetActive(false);
            }
            if(NormalLightIcon) NormalLightIcon.SetActive(false);
            //取消选中时，隐藏
            for (int i = 0; i < checkedShowGos.Length; i++)
            {
                checkedShowGos[i].SetActive(false);
            }

            //取消选中时，显示
            for (int i = 0; i < checkedHideGos.Length; i++)
            {
                checkedHideGos[i].SetActive(true);
            }
            RefreshBattleFlag();
        }

        public void Show()
        {
            state = true;
            if (TagType == MainTagType.Battle && Index == 2)
                ClickEffect.SetActive(false);
            if (objectToBeActive) objectToBeActive.SetActive(true);
            if (highLightObj) highLightObj.SetActive(true);
            if (tagTextHighLight != null)
            {
                tagText.gameObject.SetActive(false);
                tagTextHighLight.gameObject.SetActive(true);
            }

            if (isAutoRefreshUIObj && objectToBeActive != null)
            {
                var obj = objectToBeActive.GetComponent<UIObject>();
                if (obj != null)
                {
                    obj.Refresh();
                }
            }

            if(NormalLightIcon) NormalLightIcon.SetActive(TagType != MainTagType.Battle);
            AutoUseSkill(false); 
            //选中时显示
            for (int i = 0; i < checkedShowGos.Length; i++)
            {
                checkedShowGos[i].SetActive(true);
            }

            //选中时隐藏
            for (int i = 0; i < checkedHideGos.Length; i++)
            {
                checkedHideGos[i].SetActive(false);
            } 
            RefreshBattleFlag();
        }

        private void AutoUseSkill(bool isUse = true)
        {
            if (SkillObj != null)
            {
                SkillObj.Init();
                SkillObj.SetBaseUI(baseUI);
                SkillObj.gameObject.SetActive(TagType == MainTagType.Battle);
                if (TagType == MainTagType.Battle)
                {
                    RemoveTimeSchedule();
                    RETime.Instance.CreateBattleSchedule(() => { SetUseSKill(isUse); }, 0.25f);
                    bool isAutoUseSkill = AdventureController.Instance.MainBossAutoUseSkill;
                    if (isAutoUseSkill)
                        AutoReleaseSkill();
                }
            }
        }

        private void delayStopPartnerAtk(bool isStopAtk)
        {  
            WorldBase world = BattleDataManager.Instance.GetWorld();
            if (world == null || world.IsStart == false)
                return;
            foreach(var entity in world.EntityList)
            {
               
                if (BattleUtils.IsPartner(entity.CampComponent))
                {
                    SkillComponent skillComp = entity.SkillComponent;
                    if (skillComp == null)
                        continue;
                }
            }
        }

        private void SetUseSKill(bool isUse = true)
        {
            // // 默认释放一个技能
            // int skillId = BattleController.Instance.GetNextSKill();
            // if(skillId != 0)
            // {
            //     SkillObj.Refresh(skillId);
            //     SetConsume(ItemConst.ReleaseSkillCost, isUse);
            // }
        }

        private void SetConsume(int itemId,bool isUse = true)
        {
            //游戏已经被重置
            if (ConfigCenter.ItemCfgColl == null)
                return;
            ItemCfg itemCfg = ConfigCenter.ItemCfgColl.GetDataById(itemId);
            long count = DataCenter.BagData.GetItemNum(itemId);
            int cost = MainController.Instance.MainBattleConsumeNum;
            if (count < cost && isUse)
            {
                baseUI.SetImageSprite(consumeIcon,GameConst.IconItemPath,itemCfg.Icon);
                consumeTxt.text = count.ToString();
                GameEvent.BattleContainer.TriggerEvent<bool, bool>(BattleEventType.BattleRest, false, true);
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter29));
                return;
            }
            baseUI.SetImageSprite(consumeIcon,GameConst.IconItemPath,itemCfg.Icon);
            consumeTxt.text = $"{count}";
        }

        private void RemoveTimeSchedule()
        {
            if (timeSid > 0)
            {
                RETime.Instance.UnBattleSchedule(timeSid);
                timeSid = 0;
            }
        }

        // 自动释放技能
        private void AutoReleaseSkill()
        {
            RemoveTimeSchedule();
            timeSid = RETime.Instance.CreateBattleSchedule(() =>
            {
                ReleaseSkill(true);
            }, 0.05f, true);
        }

        private int releaseSkillTimeId;
        // 释放技能
        private void ReleaseSkill(bool isAuto = false)
        {
            var word = BattleDataManager.Instance.GetWorld();
            if(word == null || nextUseTime > word.CurTime) 
                return;
            int skillId = BattleController.Instance.GetNextSKill(); 
            if (skillId == 0) 
                return;
            EntityBase heroEntity = BattleDataManager.Instance.GetWorld().HeroEntity;
            if(!BattleUtils.IsLifeBody(heroEntity))
                return;
            bool isExecutable = heroEntity.CampComponent.IsExecutable;
            if (!isExecutable)
                return;
            //冲刺期间不允许释放
            StatusComponent statusComp = heroEntity.StatusComponent;
            if(statusComp.GetHandStatus(HandSpecialTag.BeSprint))
                return;
            AttackComponent attackComp = heroEntity.AttackComponent;
            bool isItemEnough = RefreshCurSkillInfo();
            if (!isItemEnough)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter29));
                RemoveTimeSchedule();
                GameEvent.BattleContainer.TriggerEvent<bool, bool>(BattleEventType.BattleRest, false, true);
                return;
            }
            // if (!attackComp.IsCanfire && !isAuto)
            // {
            //     GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon10));
            //     return;
            // }

            if (isItemEnough && attackComp.IsCanfire)
            {
                int consume = MainController.Instance.MainBattleConsumeNum;
                BattleController.Instance.UseNowSKill(consume);
                SkillObj.SetCommondCD();
                SkillCfg skillCfg = ConfigCenter.SkillCfgColl.GetDataById(skillId);
                nextUseTime = word.CurTime + (JLong)skillCfg.CommonCd;
                SetConsume(ItemConst.ReleaseSkillCost,false);
                //公共时间过了再设置下一个技能。
                //SetUseSKill();
                releaseSkillTimeId = RETime.Instance.CreateSchedule(()=>{SetUseSKill();},skillCfg.CommonCd/1000f);
                ClickEffect.SetActive(false);
                ClickEffect.SetActive(true);
            }
           
            if (partnerAtkSid > 0)
            {
                RETime.Instance.UnBattleSchedule(partnerAtkSid);
                partnerAtkSid = 0;
            }
            delayStopPartnerAtk(false);
            partnerAtkSid = RETime.Instance.CreateBattleSchedule(() => {
                if (partnerAtkSid > 0)
                {
                    RETime.Instance.UnBattleSchedule(partnerAtkSid);
                    partnerAtkSid = 0;
                }
                delayStopPartnerAtk(true);
            }, 6f);
        }

        private bool RefreshCurSkillInfo()
        {
            // 判断消耗是否足够
            var itemNum = DataCenter.BagData.GetItemNum(ItemConst.ReleaseSkillCost);
            long costMultiple = MainController.Instance.MainBattleConsumeNum;
            if (itemNum < costMultiple) 
                return false; // 道具不足
            return true;
        } 

        void OnClick()
        {
            bool oldState = state;
            if (checkingFunc != null && !checkingFunc())
                return;
            clickCb?.Invoke();
            if (oldState && state && SkillObj && TagType == MainTagType.Battle)
            {
                var world = BattleDataManager.Instance.GetWorld();
                if (world != null)
                {
                    long count = DataCenter.BagData.GetItemNum(ItemConst.ReleaseSkillCost);
                    int cost = MainController.Instance.MainBattleConsumeNum;
                    if (count < cost)
                    {
                        // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter29));
                        return;
                    }
                    EntityBase entity = BattleDataManager.Instance.GetWorld().HeroEntity;
                    if (entity != null && entity.RestComponent != null)
                    {
                        RestComponent restComponent = entity.RestComponent;
                        if (restComponent.RMoveTime >  (int)restComponent.Entity.World.CurTime)
                        {
                            // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon11));
                            return;
                        }
                    }

                    GameEvent.BattleContainer.TriggerEvent(BattleEventType.BattleDoing);
                    BattleDoing();
                }
                else
                    ReleaseSkill(); //只有战斗按钮并且显示中才会调用
            }
        }

        public void BattleRest(bool isBeginGame, bool isForce)
        {
            RefreshBattleFlag();
        }

        public void BattleDoing()
        {
             RefreshBattleFlag();
        }

        public override void InitEventListener()
        {
            GameEvent.AutoSettingContainer.AddListener(AutoSettingEventType.ChapterSetAutoBattleChange, HandleSetAutoBattleChange);
            DataEvent.SkillContainer.AddListener(SkillEventType.MainSkillChange,HandleMainSkillChange);
            GameEvent.BattleContainer.AddListener<bool, bool>(BattleEventType.BattleRest, BattleRest);
            GameEvent.BattleContainer.AddListener(BattleEventType.BattleDoing, BattleDoing);
            DataEvent.ItemContainer.AddListener<int>(ItemEventType.SkillItemChange, HandleItemChange);
            DataEvent.SkillContainer.AddListener<int>(SkillEventType.NewSkill,HandleNewSKil);
        }

        public override void RemoveEventListener()
        {
            GameEvent.AutoSettingContainer.RemoveListener(AutoSettingEventType.ChapterSetAutoBattleChange, HandleSetAutoBattleChange);
            DataEvent.SkillContainer.RemoveListener(SkillEventType.MainSkillChange,HandleMainSkillChange);
            GameEvent.BattleContainer.RemoveListener<bool, bool>(BattleEventType.BattleRest, BattleRest);
            GameEvent.BattleContainer.RemoveListener(BattleEventType.BattleDoing, BattleDoing);
            DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.SkillItemChange, HandleItemChange);
            DataEvent.SkillContainer.RemoveListener<int>(SkillEventType.NewSkill,HandleNewSKil);
            if (partnerAtkSid > 0)
            {
                RETime.Instance.UnBattleSchedule(partnerAtkSid);
                partnerAtkSid = 0;
            }
        }

        private void HandleNewSKil(int groupId)
        {
            NewSKilRed();
        }

        private void NewSKilRed()
        {
        }

        private void HandleItemChange(int num)
        {
            if (TagType != MainTagType.Battle || Index != 2)
                return;
            long count = DataCenter.BagData.GetItemNum(ItemConst.ReleaseSkillCost);
            consumeTxt.text = count.ToString();
            bool isItemEnough = RefreshCurSkillInfo();
            if (isItemEnough && timeSid <= 0)
            { 
                bool isAutoUseSkill = AdventureController.Instance.MainBossAutoUseSkill;
                if (isAutoUseSkill)
                    AutoReleaseSkill();
            }
        }


        private void HandleSetAutoBattleChange()
        {
            if (SkillObj != null && TagType == MainTagType.Battle)
            {
                AutoUseSkill();
            }
        }

        private void HandleMainSkillChange()
        {
            if (SkillObj != null && TagType == MainTagType.Battle)
            {
                RETime.Instance.AddDelayOneFrame(()=>
                {
                    BattleController.Instance.ClearNextSkill();
                    SetUseSKill();
                });
            }
        }

        public override void OnClose()
        {
            RemoveTimeSchedule();
        }
        
    }
}
#endif  // [disabled]
