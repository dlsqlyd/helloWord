using System;
using System.Collections;
using System.Collections.Generic;
using BGame.Battle.Client;
using BGame.Battle;
using Slot.Game;
using SP.Framework;
using UnityEngine;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Base;

public class BattleUIController : BaseController<BattleUIController>
{
    public const string BattleBuffTipsUIPath = "prefabs/ui/battle/battle_buff_tips_ui.prefab";
    public const string BattlesUIPath = "prefabs/ui/battle/battle_ui.prefab";
    public const string BattlePauseUIPath = "prefabs/ui/battle/battle_pause_ui.prefab";
    public const string BattleRelationUIPath = "prefabs/ui/battle/battle_relation_ui.prefab";
    public const string BattleReplaceUIPath = "prefabs/ui/battle/battle_replace_ui.prefab";
    public const string BattleSelectUIPath = "prefabs/ui/battle/battle_select_ui.prefab";
    public const string BattleSkillInfoUIPath = "prefabs/ui/battle/battle_skill_info_ui.prefab";
    public const string BattleHeroDetailUIPath = "prefabs/ui/battle/battle_hero_detail_ui.prefab";
    public const string BattleWinFailUIPath = "prefabs/ui/battle/battle_winfail_ui.prefab";
    private bool IsWillIOpen = false;
    private bool isTempWin;
    private int tempCurLevel;
    private Rewards tempRewards;
    private int waitingTime = 5;
    private bool battleLock = false;

    public override void ClearController()
    {
        battleLock = false;
    }
    
    // 判断当前是否需要能打开结算界面
    public bool CheckCanOpenSettleUI()
    {
        var topUI = ManagerCenter.UiMgr.GetTopUI();
        if (topUI.UiPath != MainController.Instance.uiPath)
        {
            return false; // 最上层的界面不是战斗主界面不打开战斗结算界面
        }

        if (MainController.Instance.CurTag != MainUITagType.Adventure)
        {
            return false;
        }

        return true;
    }


    public void OpenBattleBuffTipsUI(int id, RectTransform targetRtf, TipsAlignType alignType)
    {
        BuffIconTipsData tipsData = new BuffIconTipsData();
        tipsData.buffId = id;
        tipsData.TargetRtf = targetRtf;
        tipsData.TipsAlign = alignType;
        ManagerCenter.UiMgr.OpenUI<BattleBuffTipsUI>(BattleBuffTipsUIPath, tipsData);
    }

    public void OpenBattleUI()
    {
        ManagerCenter.UiMgr.OpenUI<BattleUI>(BattlesUIPath);
    }

    // 打开三消或布阵英雄详情
    public void OpenBattleHeroDetailUI(int heroMergeId, int star, EntityBase battleHero = null)
    {        
        if (GuideController.Instance.InGuide)
        {
            RELog.LogWarning("当前引导中，不允许打开英雄详情");
            return;
        }

        if (heroMergeId <= 0)
        {
            Debug.LogError($"打开英雄详情失败 HeroMergeId={heroMergeId}");
            return;
        }
        Dictionary<AttributeType, long> battleAttributes = null;
        if (battleHero != null)
        {
            // 在点击时读取已包含品质和星级的出生属性 异步打开后实体可能已被回收
            var baseAttributes = battleHero.AttrComponent.BaseAttrs;
            battleAttributes = new Dictionary<AttributeType, long>(baseAttributes.Keys.Count);
            var copy = new BGame.Battle.Attribute();
            foreach (var type in baseAttributes.Keys)
            {
                copy.Clear();
                copy.AdAllVal(baseAttributes[type]);
                battleAttributes.Add(type, copy.CalcAttribute());
            }
        }
        ManagerCenter.UiMgr.OpenUI<BattleHeroDetailUI>(BattleHeroDetailUIPath, heroMergeId, Math.Max(0, star), battleAttributes);
    }

    public void OpenPauseUI()
    {
        ManagerCenter.UiMgr.OpenUI<BattlePauseUI>(BattlePauseUIPath);
    }

    public void OpenSkillSelectUI(List<BattleSkillInfo> selectSkills)
    {
        ManagerCenter.UiMgr.OpenUI<BattleSelectUI>(BattleSelectUIPath, selectSkills);
    }

    public void OpenSkillRepelaceUI(BattleSkillInfo selectSkill, int selectIndex)
    {
        ManagerCenter.UiMgr.OpenUI<BattleReplaceUI>(BattleReplaceUIPath, selectSkill, selectIndex);
    }

    public void OpenBattleRelationUI(SkillFactionType factionType, bool isNeedStopGame, List<SkillEntity> skills = null)
    {
        ManagerCenter.UiMgr.OpenUI<BattleRelationUI>(BattleRelationUIPath, factionType, isNeedStopGame, skills);
    }

    public void OpenBattleSkillInfoUI(SkillEntity selectSkill, List<SkillEntity> allSkills, int curIndex, Action closeCallback = null, bool isView = false)
    {
        //SkillEntity skillEntity = DataCenter.SkillData.GetSkillEntity(selectSkill.Id);
        List<SkillEntity> list = new List<SkillEntity>();
        if (allSkills != null)
        {
            for (int i = 0; i < allSkills.Count; i++)
            {
                var skill = allSkills[i];
                //selectSkill = skill;//ataCenter.SkillData.GetSkillEntity(allSkills[i].Id);
                list.Add(skill);
            }
        }
        SkillController.Instance.OpenSkillInfoUI(selectSkill, list, closeCallback, isView);
    }

    public void OpenBattleWinfailUI(bool isWin, int curLevel, Rewards rewards = null)
    {
        var rewardDatas = DataUtils.ServerRewardsConvertReward(rewards);
        isTempWin = isWin;
        tempCurLevel = curLevel;
        tempRewards = rewards;
        waitingTime = 5;
        if (!CheckCanOpenSettleUI())
        {
            Debug.LogError("CloseBattleWinfailUI watting");
            IsWillIOpen = true;
            return;
        }
        _OpenBattleWinfailUI(isTempWin, tempCurLevel, tempRewards);
    }
    
    public void _OpenBattleWinfailUI(bool isWin, int curLevel, Rewards rewards = null)
    {
        IsWillIOpen = false;
        var list = DataUtils.ServerRewardsConvertReward(rewards);
        ManagerCenter.UiMgr.OpenUI<BattleWinfailUI>(BattleWinFailUIPath, isWin, curLevel, list, waitingTime);
        // RETime.Instance.CreateSchedule(() =>
        // {
        //     CloseBattleWinfailUI();
        // }, 5f);
    }
     
     public void CloseBattleWinfailUI()
     {
         BaseUI baseUI = ManagerCenter.UiMgr.GetUI(BattleWinFailUIPath);
         if (baseUI == null)
         {
             Debug.LogError("CloseBattleWinfailUI fail! because winFailUI is null");
             return;
         }
         waitingTime = 0;
         IsWillIOpen = false;
         ManagerCenter.UiMgr.CloseUI(BattleWinFailUIPath, false);
         GameEvent.BattleContainer.TriggerEvent(BattleEventType.ClearBattleScene);
         ManagerCenter.SoundMgr.PlayMainBgm();
         GameEvent.MainUIContainer.TriggerEvent(MainUIType.SwitchTag, MainUITagType.Adventure, 0, 0);
         // BeginNextBattle();
     }

     public void BeginNextBattle()
     {
         Debug.Log("========BeginNextBattle =");
         //移除开战定时器 开战
         waitingTime = 0;
         IsWillIOpen = false;
         if (battleLock)
             return;
         battleLock = true;
         RETime.Instance.CreateSchedule(() =>
         {
             battleLock = false;
         }, 0.66f);
         ViewBornManager.Instance.RemoveAllEnetity(true);
         // if (isTempWin)
         float chapterShowTime = 0f;
         if (DataCenter.AdventureData.IsShowNewChapter)
         {
             chapterShowTime = 2f;
             GameEvent.BattleContainer.TriggerEvent(BattleEventType.ShowNewChapter, true);
             RETime.Instance.CreateSchedule(() =>
             {
                 GameEvent.BattleContainer.TriggerEvent(BattleEventType.ShowNewChapter, false);
             }, chapterShowTime, false);
         }
         if (ViewBornManager.Instance.MainHeroObj != null)
         {
             BattleHero battleHero = ViewBornManager.Instance.MainHeroObj as BattleHero;
             battleHero.SetAimaBoolean("run", 0, true);
         }
         GameEvent.BattleContainer.TriggerEvent(BattleEventType.BattleBgMove, true);
         RETime.Instance.CreateSchedule(() =>
         {
             GameEvent.BattleContainer.TriggerEvent(BattleEventType.BattleBgMove, false);
             BattleHero battleHero = ViewBornManager.Instance.MainHeroObj as BattleHero;
             if (battleHero == null)
                 return;
             battleHero.SetAimaBoolean("idle", 0, true);
             var atkForm = AdventureController.Instance.GetAtkForm(DataCenter.RoleData.CurHeroId);
             AdventureController.Instance.SendReqChallengeMainLevel(DataCenter.AdventureData.CurLevel, atkForm);
         }, chapterShowTime + 2f, false);

        // else
        // {
        //     GameEvent.BattleContainer.TriggerEvent(BattleEventType.BattleBgMove, true);
        //     GameEvent.BattleContainer.TriggerEvent(BattleEventType.BattleBgMove, false);
        //     RETime.Instance.CreateSchedule(() =>
        //     {
        //         var atkForm = AdventureController.Instance.GetAtkForm(DataCenter.RoleData.CurHeroId);
        //         AdventureController.Instance.SendReqChallengeMainLevel(DataCenter.AdventureData.CurLevel, atkForm);
        //     }, 1f);
        // }
    }

     public override void InitEventListener()
    {
        GameEvent.MainUIContainer.AddListener<MainUITagType>(MainUIType.ChangedTag, OnChangedTag);
        ManagerCenter.UiMgr.closeUICall += CloseUI;

    }

    public override void RemoveEventListener()
    {
        GameEvent.MainUIContainer.RemoveListener<MainUITagType>(MainUIType.ChangedTag, OnChangedTag);
        ManagerCenter.UiMgr.closeUICall -= CloseUI;
    }

    private void HandleTick()
    {
        if (waitingTime <= 0)
            return;

        if (tempCurLevel <= DataCenter.AdventureData.ConstAdventureAutoCloseLevel) return; // 105之前都必须要打开结算界面，否则新手引导会无法触发

        waitingTime--;
        if (waitingTime <= 0)
        {
            IsWillIOpen = false;
            BeginNextBattle();
        }
    }
    
    private void OnChangedTag(MainUITagType tag)
    {
        if (IsWillIOpen && CheckCanOpenSettleUI())
        {
            _OpenBattleWinfailUI(isTempWin, tempCurLevel, tempRewards);
        }
    }

    private void CloseUI()
    {
        if (IsWillIOpen && CheckCanOpenSettleUI())
        {
            _OpenBattleWinfailUI(isTempWin, tempCurLevel, tempRewards);
        }
    }
}
