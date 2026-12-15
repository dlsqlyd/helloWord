using System.Collections.Generic;
using System;
using BGame.Battle;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using Slot.Config;
using Slot.Data;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
    public class AdventureBattleMainObj : AdventureBattleMainObjBase
    {
        // 冒险入口英雄预览使用的UI Spine模板地址
        private const string PreviewHeroSpinePrefabPath = "prefabs/ui/match/match_hero_spine.prefab";
        // 冒险入口展示的初始卡组英雄数量
        private const int PreviewHeroCount = 3;
        // 冒险入口展示的关卡怪物数量
        private const int PreviewMonsterCount = 3;

        /* 旧装备拖拽区域
        private enum DragArea
        {
            None,
            EquipSlots,
            EquipBag
        }
        */

        public List<AdventureEquipSlotObj> EquipSlotObjs;
        public AdventureBattleTopObj BattleTopObj;
        public MainTaskObj MainTaskObj;
        public MainChatObj ChatObj;
        public AdventureDragEquipObj DragEquipObj;
        public CommonHeadInfoObj HeadInfoObj;
        public Animator hangupAnimator;
        public ChapterTxtObj ChapterTxtObj;
        public Slider levelRewardSlider;
        public List<BoxRewardCellObj> levelRewardBoxs;
        public AdventureBoxRewardPreviewObj BoxRewardPreviewObj;


        /* 旧装备背包、槽位和拖拽状态
        private EquipDataHub equipDataHub => DataCenter.EquipData;
        private readonly int combine_all_max_num = 10000; // 一键合成最大上限
        private readonly int combine_mat_all_max_num = 10; // 一键合成材料最大上限
        private readonly Vector3[] rectCorners = new Vector3[4];
        private List<EquipBagItemData> bagDatas;
        private Image[] jobImages;
        private ScrollRect bagScrollRect;
        private RectTransform dragEquipRect;
        private DragArea dragArea;
        private Vector2 lastPointerPosition;
        private int dragFingerId = -1;
        private bool isDragging;

        private long targetEquipPkId;

        private Camera uiCamera;

        private AdventureEquipSlotObj dragSourceSlot; // 拖拽的装备栏装备
        private AdventureEquipSlotObj equipSlotTarget; // 装备栏拖拽处的目标槽位

        private AdventureBattleMainObjCell dragSourceBagCell; // 拖拽的装备背包列表
        private AdventureBattleMainObjCell bagCellTarget; // 背包列表目标格子
        private AdventureBattleMainObjCell[] dragCheckBagActivedCells;
        private int dragEquipInSlotSameSlot; // 拖拽的装备在装备栏中同部位的槽位
        private bool bagDataChanged;

        private EquipBagItemData combine1Data, combine2Data;
        private Transform guideDragTarget; // 新手引导拖拽的目标

        private bool isWearSameJobEquip;
        */
        // 当前三个预览槽位持有的UI Spine实例
        private readonly GameObject[] previewHeroObjects = new GameObject[PreviewHeroCount];
        // 当前三个预览槽位请求的HeroMerge模型名
        private readonly string[] previewHeroModels = new string[PreviewHeroCount];
        // 当前三个预览槽位持有的怪物UI Spine实例
        private readonly GameObject[] previewMonsterObjects = new GameObject[PreviewMonsterCount];

        public override void Init()
        {
            base.Init();
            InitCfg();
            BattleTopObj.SetBaseUI(baseUI);
            BattleTopObj.Init();
            MainTaskObj.SetBaseUI(baseUI);
            MainTaskObj.Init();
            ChatObj.SetBaseUI(baseUI);
            ChatObj.Init();
            HeadInfoObj.SetBaseUI(baseUI);
            HeadInfoObj.Init();
            ChapterTxtObj.SetBaseUI(baseUI);
            ChapterTxtObj.Init();
            ChapterTxtObj.SetClickAction(OnChapterTextClick);
            
            if (BoxRewardPreviewObj != null)
            {
                BoxRewardPreviewObj.SetBaseUI(baseUI);
                BoxRewardPreviewObj.Init();
            }
            else
            {
                Debug.LogError("主线进度宝箱奖励预览Obj未绑定", this);
            }

            if (levelRewardBoxs != null && levelRewardBoxs.Count > 0)
            {
                for (int i = 0; i < levelRewardBoxs.Count; i++)
                {
                    BoxRewardCellObj rewardBox = levelRewardBoxs[i];
                    rewardBox.SetBaseUI(baseUI);
                    rewardBox.SetClickAction(OnLevelRewardBoxClick);
                    rewardBox.Init();
                    rewardBox.gameObject.SetActive(false);
                }
            }
            /* 旧装备面板和拖拽控件初始化
            for (int i = 0; i < EquipSlotObjs.Count; i++)
            {
                var obj = EquipSlotObjs[i];
                obj.SetBaseUI(baseUI);
                obj.SetDragAction(OnEquipSlotStartDrag);
                obj.Init();
            }

            bagDatas = new List<EquipBagItemData>();
            jobImages = new[]
            {
                e_job1Img,
                e_job2Img,
                e_job3Img,
                e_job4Img,
                e_job5Img,
                e_job6Img
            };
            bagScrollRect = e_bagScroll.GetComponent<ScrollRect>();
            DragEquipObj.transform.SetParent(transform, false);
            DragEquipObj.transform.SetAsLastSibling();
            DragEquipObj.SetBaseUI(baseUI);
            DragEquipObj.Init();
            dragEquipRect = DragEquipObj.RectTransform;
            dragEquipRect.anchorMin = new Vector2(0.5f, 0.5f);
            dragEquipRect.anchorMax = new Vector2(0.5f, 0.5f);
            dragEquipRect.pivot = new Vector2(0.5f, 0.5f);
            e_dragTipsRtf.SetParent(transform, false);
            e_dragTipsRtf.anchorMin = new Vector2(0.5f, 0.5f);
            e_dragTipsRtf.anchorMax = new Vector2(0.5f, 0.5f);
            e_dragTipsRtf.pivot = new Vector2(0.5f, 0f);
            e_dragTipsRtf.gameObject.SetActive(false);
            var dragTipGraphics = e_dragTipsRtf.GetComponentsInChildren<Graphic>(true);
            for (int i = 0; i < dragTipGraphics.Length; i++)
            {
                dragTipGraphics[i].raycastTarget = false;
            }
            e_slotMaskRtf.gameObject.SetActive(false);
            e_bagListMaskRtf.gameObject.SetActive(false);

            uiCamera = ManagerCenter.UiMgr.uiCamera;

            dragCheckBagActivedCells = new AdventureBattleMainObjCell[] { };
            */
            var sortHelper = GetComponent<UISortObjHelper>();
            sortHelper?.SortObjList(baseUI.BaseCanvas.sortingOrder);
            SetBattleVisible(false);
            // AdaptUI();
            RefreshPreviewHeroes();
            RefreshPower();
        }

        private void InitCfg()
        {
            e_challengeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMatch3PrefabText1);
        }

        /* 旧装备背包高度适配
        private void AdaptUI()
        {
            if (!GameUtils.IsFullScreen()) return;

            const float standardUiHeight = 1920f;
            var rootRect = transform as RectTransform;
            float extraHeight = Mathf.Max(0f, rootRect.rect.height - standardUiHeight);
            float extraBottomHeight = extraHeight * 0.5f;
            if (extraBottomHeight <= 0f) return;

            e_equipBagNodeRtf.sizeDelta += Vector2.up * extraBottomHeight;

            var addSize = Vector2.up * extraBottomHeight;
            var bagScrollRtf = e_bagScroll.transform as RectTransform;
            bagScrollRtf.sizeDelta += addSize;
            var bagViewportRtf = bagScrollRect.viewport;
            bagViewportRtf.sizeDelta += addSize;
        }
        */

        public override void LanguageChange()
        {
            BattleTopObj.LanguageChange();
            MainTaskObj.LanguageChange();
            ChatObj.LanguageChange();
            ChapterTxtObj.SetChapterText(DataCenter.AdventureData.CurLevel);
            // e_allCombineBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipment16);
        }

        public override void RefreshContent()
        {
            SetBattleVisible(false);
            // bagDataChanged = false;
            RefreshPower();
            RefreshLevelRewards();
            AdventureController.Instance.SendReqPreviewRewardMainLevel();
            /* 旧装备面板刷新
            CancelDrag();
            RefreshPanel();
            */
            RefreshSpeed();
            RefreshMainTask();
            HeadInfoObj.Refresh(true, true, true);
            BattleTopObj.RefreshContent();
            RefreshPreviewHeroes();
            RefreshPreviewMonsters();
            InitCfg();
        }

        // 刷新冒险入口体力显示
        private void RefreshPower()
        {
            AdventureDataHub adventureData = DataCenter.AdventureData;
            MainChapterCfg chapterCfg = adventureData.GetCurLevelCfg();
            // 挑战按钮展示本关消耗 与点击时的体力校验保持一致
            if (chapterCfg == null || chapterCfg.ChallengeConsume < 0)
            {
                e_challengeRemainTxt.text = "-";
                Debug.LogError($"冒险入口挑战体力消耗配置缺失或非法 Level={adventureData.CurLevel}", this);
            }
            else
            {
                e_challengeRemainTxt.text = GameUtils.Num2Str(chapterCfg.ChallengeConsume);
            }
            e_powerNumTxt.text = $"{GameUtils.Num2Str(adventureData.CurPower)}/{GameUtils.Num2Str(adventureData.MaxPower)}";
            RefreshPowerRestoreTime();
        }

        // 刷新下一点体力恢复倒计时
        private void RefreshPowerRestoreTime()
        {
            AdventureDataHub adventureData = DataCenter.AdventureData;
            bool showRestoreTime = adventureData.CurPower < adventureData.MaxPower
                                   && adventureData.PowerRestoreCd > 0;
            e_powerNumRtf.SetActive(showRestoreTime);
            if (!showRestoreTime)
                return;

            long restoreSeconds = adventureData.PowerRestoreCd;
            // e_powerTimeTxt.SetText("{0:00}:{1:00}后", restoreSeconds / 60, restoreSeconds % 60);
            var txtArg = $"{restoreSeconds / 60}:{restoreSeconds % 60:00}";
            e_powerTimeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventurePowerText1, txtArg);
        }

        private void HandleAdventureItemChanged(int itemId)
        {
            if (itemId == ItemConst.BattlePowerItemId)
                RefreshPower();
        }

        // 刷新当前章节进度条与进度宝箱
        private void RefreshLevelRewards()
        {
            var adventureData = DataCenter.AdventureData;
            int displayChapter = adventureData.GetAchieveRewardDisplayChapter();
            List<MainChapterCfg> rewardLevels = adventureData.GetAchieveRewardLevelsByChapterId(displayChapter);

            for (int i = 0; i < levelRewardBoxs.Count; i++)
            {
                BoxRewardCellObj rewardBox = levelRewardBoxs[i];
                bool hasReward = i < rewardLevels.Count;
                rewardBox.gameObject.SetActive(hasReward);
                if (!hasReward) continue;
                MainChapterCfg rewardLevel = rewardLevels[i];
                LevelRewardBoxState state = GetLevelRewardBoxState(rewardLevel.Id);
                rewardBox.Refresh(rewardLevel, state, i + 1);
            }

            if (rewardLevels.Count > levelRewardBoxs.Count)
                Debug.LogError($"主线章节进度宝箱数量超过UI槽位 Chapter={displayChapter} RewardCount={rewardLevels.Count} SlotCount={levelRewardBoxs.Count}", this);

            float sliderValue = 0f;
            MainChapterCfg passLevelCfg = ConfigCenter.MainChapterCfgColl.GetDataById(adventureData.PassLevel);
            if (passLevelCfg != null)
            {
                if (passLevelCfg.Chapter > displayChapter)
                    sliderValue = 1f;
                else if (passLevelCfg.Chapter == displayChapter)
                    sliderValue = GetLevelRewardSliderValue(rewardLevels, passLevelCfg.Stage);
            }

            levelRewardSlider.interactable = false;
            levelRewardSlider.minValue = 0f;
            levelRewardSlider.maxValue = 1f;
            levelRewardSlider.value = sliderValue;

            BoxRewardPreviewObj.Sync(rewardLevels, levelRewardBoxs);
        }

        // 根据宝箱实际关卡间隔计算等长分段进度
        private float GetLevelRewardSliderValue(IReadOnlyList<MainChapterCfg> rewardLevels, int passedStage)
        {
            int rewardCount = rewardLevels.Count;
            if (rewardCount == 0)
                return 0f;
            if (rewardCount == 1)
                return passedStage >= rewardLevels[0].Stage ? 1f : 0f;

            int segmentCount = rewardCount - 1;
            if (passedStage <= rewardLevels[0].Stage)
                return 0f;

            for (int i = 0; i < segmentCount; i++)
            {
                int startStage = rewardLevels[i].Stage;
                int endStage = rewardLevels[i + 1].Stage;
                if (passedStage > endStage)
                    continue;

                float segmentProgress = Mathf.InverseLerp(startStage, endStage, passedStage);
                return (i + segmentProgress) / segmentCount;
            }

            return 1f;
        }

        // 获取指定宝箱的当前显示状态
        private LevelRewardBoxState GetLevelRewardBoxState(int levelId)
        {
            AdventureDataHub adventureData = DataCenter.AdventureData;
            if (adventureData.IsAchieveRewardClaimed(levelId))
                return LevelRewardBoxState.Get;

            return adventureData.PassLevel >= levelId
                ? LevelRewardBoxState.CanGet
                : LevelRewardBoxState.Normal;
        }

        // 处理进度宝箱点击
        private void OnLevelRewardBoxClick(BoxRewardCellObj rewardBox, int levelId, LevelRewardBoxState state)
        {
            // 可领取直接请求 不可领取显示奖励预览
            if (state == LevelRewardBoxState.CanGet)
            {
                BoxRewardPreviewObj.Hide();
                AdventureController.Instance.SendReqDrawAchieveRewardMainLevel(levelId);
                return;
            }

            MainChapterCfg rewardLevel = ConfigCenter.MainChapterCfgColl?.GetDataById(levelId);
            if (rewardLevel == null || rewardLevel.AchieveReward == null || rewardLevel.AchieveReward.Count == 0)
            {
                Debug.LogError($"主线进度宝箱奖励配置无效 LevelId={levelId}", this);
                return;
            }

            if (BoxRewardPreviewObj == null)
            {
                Debug.LogError("主线进度宝箱奖励预览Obj未绑定", this);
                return;
            }

            var rewardRectTrans = (RectTransform)rewardBox.transform;
            BoxRewardPreviewObj.Toggle(rewardRectTrans, levelId, rewardLevel.AchieveReward, new Vector2(0, -(rewardRectTrans.rect.height + 5)));
        }

        // 根据StartingDeck前三个HeroMerge配置刷新入口预览
        private void RefreshPreviewHeroes()
        {
            var startingDeckCfg = ConfigCenter.ConstCfgColl?.GetDataById((int)ConstCfgId.StartingDeck);
            if (startingDeckCfg?.ValueList == null)
            {
                Debug.LogError($"冒险入口初始卡组配置无效 ConstId={ConstCfgId.StartingDeck}", this);
                ClearPreviewHeroSlots();
                return;
            }

            for (int i = 0; i < PreviewHeroCount; i++)
            {
                RectTransform parent = GetPreviewHeroParent(i);
                if (parent == null)
                {
                    Debug.LogError($"冒险入口英雄预览节点缺失 Index={i}", this);
                    ClearPreviewHero(i);
                    continue;
                }

                if (i >= startingDeckCfg.ValueList.Count)
                {
                    ClearPreviewHero(i);
                    parent.gameObject.SetActive(false);
                    continue;
                }

                int heroMergeId = startingDeckCfg.ValueList[i];
                HeroMergeCfg heroMergeCfg = ConfigCenter.HeroMergeCfgColl?.GetDataById(heroMergeId);
                if (heroMergeCfg == null || string.IsNullOrEmpty(heroMergeCfg.Model))
                {
                    Debug.LogError($"冒险入口英雄预览配置无效 HeroMergeId={heroMergeId}", this);
                    ClearPreviewHero(i);
                    parent.gameObject.SetActive(false);
                    continue;
                }

                parent.gameObject.SetActive(true);
                if (previewHeroModels[i] == heroMergeCfg.Model)
                    continue;

                ClearPreviewHero(i);
                LoadPreviewSpine(previewHeroObjects, previewHeroModels, i, heroMergeCfg.Model, parent,
                    $"Assets/GameRes/spines/hero/{heroMergeCfg.Model}/{heroMergeCfg.Model}_SkeletonData.asset", "英雄", showShadow: true);
            }
        }

        // 返回指定初始卡组预览槽位的父节点
        private RectTransform GetPreviewHeroParent(int index)
        {
            switch (index)
            {
                case 0:
                    return e_previewHero1Rtf;
                case 1:
                    return e_previewHero2Rtf;
                case 2:
                    return e_previewHero3Rtf;
                default:
                    return null;
            }
        }

        // 清理所有入口英雄预览槽位
        private void ClearPreviewHeroSlots()
        {
            ClearPreviewSpineSlots(previewHeroObjects, previewHeroModels);
        }

        // 清理指定入口英雄预览槽位
        private void ClearPreviewHero(int index)
        {
            ClearPreviewSpine(previewHeroObjects, previewHeroModels, index);
        }

        // 根据当前关卡的波次类型和怪物配置刷新入口怪物预览
        private void RefreshPreviewMonsters()
        {
            int levelId = DataCenter.AdventureData.CurLevel;
            if (!GameUtils.GetMainChapterLevelPreviewMonsterIds(levelId, PreviewMonsterCount,
                    out List<int> previewMonsterIds, out _))
            {
                Debug.LogError($"冒险入口怪物预览关卡配置无效 Level={levelId}", this);
                ClearPreviewMonsterSlots();
                return;
            }

            ClearPreviewMonsterSlots();
            for (int i = 0; i < PreviewMonsterCount; i++)
            {
                RectTransform parent = GetPreviewMonsterParent(i);
                if (parent == null)
                {
                    Debug.LogError($"冒险入口怪物预览节点缺失 Index={i}", this);
                    continue;
                }

                if (i >= previewMonsterIds.Count)
                {
                    parent.gameObject.SetActive(false);
                    continue;
                }

                MonsterCfg monsterCfg = ConfigCenter.MonsterCfgColl?.GetDataById(previewMonsterIds[i]);
                if (monsterCfg == null || string.IsNullOrEmpty(monsterCfg.Model))
                {
                    Debug.LogError($"冒险入口怪物预览配置无效 MonsterId={previewMonsterIds[i]}", this);
                    parent.gameObject.SetActive(false);
                    continue;
                }

                parent.gameObject.SetActive(true);
                LoadPreviewSpine(previewMonsterObjects, null, i, monsterCfg.Model, parent,
                    $"Assets/GameRes/spines/monster/{monsterCfg.Model}/{monsterCfg.Model}_SkeletonData.asset", "怪物", showShadow: true);
            }
        }

        // 返回指定怪物预览槽位的父节点 第一个槽位位于中间
        private RectTransform GetPreviewMonsterParent(int index)
        {
            switch (index)
            {
                case 0:
                    return e_previewMonster1Rtf;
                case 1:
                    return e_previewMonster2Rtf;
                case 2:
                    return e_previewMonster3Rtf;
                default:
                    return null;
            }
        }

        // 清理所有入口怪物预览槽位
        private void ClearPreviewMonsterSlots()
        {
            ClearPreviewSpineSlots(previewMonsterObjects, null);
        }

        // 异步实例化并初始化英雄或怪物的UI Spine预览
        private void LoadPreviewSpine(GameObject[] previewObjects, string[] previewModels, int index, string model,
            RectTransform parent, string skeletonPath, string previewType, bool showShadow = false)
        {
            if (previewModels != null)
                previewModels[index] = model;

            baseUI.InstantiateGameObjectAsync(PreviewHeroSpinePrefabPath, parent, previewObject =>
            {
                if (previewObject == null)
                {
                    if (previewModels != null)
                        previewModels[index] = null;
                    Debug.LogError($"冒险入口{previewType}预览模板加载失败 Path={PreviewHeroSpinePrefabPath}", this);
                    return;
                }

                var spineObject = previewObject.GetComponent<UISpineRoleObject>();
                if (spineObject == null)
                {
                    baseUI.ReleaseGameObject(previewObject);
                    if (previewModels != null)
                        previewModels[index] = null;
                    Debug.LogError($"冒险入口{previewType}预览模板缺少UISpineRoleObject Index={index}", this);
                    return;
                }

                previewObject.transform.localScale = Vector3.one;
                previewObjects[index] = previewObject;
                spineObject.SetSpine(skeletonPath, null, showShadow);
            });
        }

        // 清理指定预览槽位
        private void ClearPreviewSpine(GameObject[] previewObjects, string[] previewModels, int index)
        {
            if (index < 0 || index >= previewObjects.Length)
                return;

            if (previewModels != null)
                previewModels[index] = null;
            GameObject previewObject = previewObjects[index];
            previewObjects[index] = null;
            if (previewObject != null && baseUI != null)
                baseUI.ReleaseGameObject(previewObject);
        }

        // 清理全部预览槽位
        private void ClearPreviewSpineSlots(GameObject[] previewObjects, string[] previewModels)
        {
            for (int i = 0; i < previewObjects.Length; i++)
                ClearPreviewSpine(previewObjects, previewModels, i);
        }

        private void SetBattleVisible(bool isVisible)
        {
            // 入口重新显示时读取最新关卡 覆盖结算推进后返回的情况
            if (!isVisible)
                ChapterTxtObj.SetChapterText(DataCenter.AdventureData.CurLevel);
            e_powerItemBtn.SetActive(!isVisible);
            e_bottomNodeRtf.gameObject.SetActive(!isVisible);
            e_boxRewardRtf.gameObject.SetActive(!isVisible);
            if (isVisible)
                BoxRewardPreviewObj.Hide();
            ChapterTxtObj.SetObjActive(!isVisible);
            BattleTopObj.SetObjActive(isVisible);
            ChatObj.SetObjActive(!isVisible);
            if (baseUI is MainUI mainUI)
                mainUI.SetTabNodesVisible(!isVisible);
            if (!isVisible)
                HeadInfoObj.SetObjActive(true);
        }

        public override void OnClose()
        {
            BoxRewardPreviewObj.OnClose();
            ClearPreviewHeroSlots();
            ClearPreviewMonsterSlots();
            BattleTopObj.OnClose();
            ChapterTxtObj.OnClose();
            base.OnClose();
        }

        /* 旧装备拖拽清理
        private void OnDisable()
        {
            CancelDrag(false);
        }
        */

        private void RefreshMainTask()
        {
            if (DataCenter.MainTaskData.isFinishAllTask)
            {
                MainTaskObj.gameObject.SetActive(false);
                // var rect = chatObj.transform.GetComponent<RectTransform>();
                // rect.sizeDelta = new Vector2(rect.sizeDelta.x + 494f, rect.sizeDelta.y);
                // rect.pivot = new Vector2(0.5f, 0.5f);
                // rect.anchoredPosition = new Vector2(0, rect.anchoredPosition.y);
            }
            else
            {
                MainTaskObj.Refresh();
            }
        }

        /* 旧装备槽位、背包、拖拽、穿戴及合成操作
        private void RefreshPanel()
        {
            CancelDrag();
            RefreshEquipSlots();
            RefreshEquipBagList();
            RefreshJobBtn();
            RefreshBottom();
        }

        private void RefreshBottom()
        {
            bool isUnLock = DataCenter.AdventureData.PassLevel >= equipDataHub.ConstQuickCombineCondition;
            GameUtils.SetGrey(e_allCombineBtn.transform, !isUnLock);
            GameUtils.SetGreyText(e_allCombineBtnTxt, !isUnLock);
        }

        // 刷新职业按钮
        private void RefreshJobBtn()
        {
            var jobNums = equipDataHub.JobActivedNums; // k: 职业类型 v:激活数量
            for (int i = 0; i < jobImages.Length; i++)
            {
                jobImages[i].gameObject.SetActive(false);
            }

            var dicList = new List<KeyValuePair<int, int>>(jobNums);
            dicList.Sort((x, y) => x.Value == y.Value ? x.Key.CompareTo(y.Key) : x.Value.CompareTo(y.Value));

            int index = 0;
            foreach (var item in dicList)
            {
                int job = item.Key;
                for (int i = 0; i < item.Value; i++)
                {
                    var img = jobImages[index];
                    img.gameObject.SetActive(true);
                    baseUI.SetImageSprite(img, GameConst.ImageBattlePath, $"battle_tpye{job}");
                    index++;
                }
            }
        }

        private void RefreshEquipSlots()
        {
            EntityWorld world = BattleDataManager.Instance.GetWorld();
            EntityBase entity = world?.HeroEntity ?? null;
            for (int i = 0; i < EquipSlotObjs.Count; i++)
            {
                var obj = EquipSlotObjs[i];
                int slot = i;

                var wearEquip = equipDataHub.GetWearEquipBySlot(slot);
                SkillData skillData = null;
                if (wearEquip != null && entity != null && entity.SkillComponent != null)
                {
                    var mainSkills = entity.SkillComponent.MainSkills;
                    if (mainSkills.ContainsKey(wearEquip.SkillCfgId))
                    {
                        skillData = entity.SkillComponent.MainSkills[wearEquip.SkillCfgId];
                    }
                }

                obj.Refresh(slot, wearEquip, skillData, entity);
            }
        }

        private void OnBeginGame()
        {
            RefreshEquipSlots();
        }

        private void RefreshEquipBagList()
        {
            bagDatas.Clear();

            var allEquip = equipDataHub.GetAllEquipDic();
            var wearedEquip = equipDataHub.WearedDic;

            var costItemIds = equipDataHub.ConstEquipUpgradeItemIds;
            for (int i = 0; i < costItemIds.Count; i++)
            {
                int itemId = costItemIds[i];
                long num = DataCenter.BagData.GetItemNum(itemId);
                if (num == 0) continue;
                long secondNum = num / 2;
                long firstNum = num - secondNum;
                var bagData1 = new EquipBagItemData(RewardType.Item, null, itemId, firstNum);
                bagDatas.Add(bagData1);
                if (secondNum > 0)
                {
                    var bagData2 = new EquipBagItemData(RewardType.Item, null, itemId, secondNum);
                    bagDatas.Add(bagData2);
                }
            }

            foreach (var item in allEquip)
            {
                long pkId = item.Key;
                var equip = item.Value;
                bool isWeared = wearedEquip.TryGetValue(equip.Part, out var wearEquip) && wearEquip.PkId == pkId;
                if (isWeared) continue;
                var bagData = new EquipBagItemData(RewardType.Equip, equip, 0, 1);
                bagDatas.Add(bagData);
            }

            SortBagList();

            int bagDataCount = bagDatas.Count;
            int bagScrollDataCount = e_bagScroll.GetTotalCount();
            if (bagScrollDataCount != bagDataCount)
            {
                e_bagScroll.RefillCells(bagDataCount);
            }
            else
            {
                e_bagScroll.RefreshAll();
            }
        }

        private void SortBagList()
        {
            bagDatas.Sort((a, b) =>
            {
                int typeCompare = a.RewardTyp.CompareTo(b.RewardTyp);
                if (typeCompare != 0)
                {
                    return typeCompare;
                }

                int qualityCompare = b.Quality.CompareTo(a.Quality);
                if (qualityCompare != 0)
                {
                    return qualityCompare;
                }

                int stageCompare = b.SortStage.CompareTo(a.SortStage);
                if (stageCompare != 0)
                {
                    return stageCompare;
                }

                return a.SortId.CompareTo(b.SortId);
            });
        }


        #region 拖拽

        private void Update()
        {
            OnDrag();
        }

        private void OnBagCellStartDrag(AdventureBattleMainObjCell cell)
        {
            EntityWorld world = BattleDataManager.Instance.GetWorld();
            EntityBase entity = world?.HeroEntity ?? null;
            if (entity == null) return; // 需要等到战斗开始才能拖拽

            if (isDragging || cell.Data == null) return;
            ResetDragData();
            dragSourceBagCell = cell;
            bagScrollRect.StopMovement();
            bagScrollRect.enabled = false;
            dragSourceBagCell.SetDragSourceHidden(true);
            BeginDrag(cell.Data);
        }

        private void OnEquipSlotStartDrag(AdventureEquipSlotObj slot)
        {
            EntityWorld world = BattleDataManager.Instance.GetWorld();
            EntityBase entity = world?.HeroEntity ?? null;
            if (entity == null) return; // 需要等到战斗开始才能拖拽

            if (isDragging || slot.EquipEntity == null) return; // 没有穿戴装备的装备栏不能拖拽
            ResetDragData();
            dragSourceSlot = slot;
            dragSourceSlot.SetDragSourceHidden(true);
            BeginDrag(new EquipBagItemData(RewardType.Equip, slot.EquipEntity, 0, 1));
        }

        private void ResetDragData()
        {
            dragSourceSlot = null;
            dragSourceBagCell = null;
            equipSlotTarget = null;
            bagCellTarget = null;
            dragEquipInSlotSameSlot = -1;
            dragCheckBagActivedCells = null;
        }

        private void BeginDrag(EquipBagItemData sourceData)
        {
            dragFingerId = GetActiveFingerId();
            lastPointerPosition = GetCurrentPointerPosition();
            DragEquipObj.Show(sourceData);

            dragCheckBagActivedCells = bagScrollRect.content.GetComponentsInChildren<AdventureBattleMainObjCell>();
            if (sourceData.RewardTyp == RewardType.Equip)
            {
                for (int i = 0; i < EquipSlotObjs.Count; i++)
                {
                    var slotObj = EquipSlotObjs[i];
                    var equip = slotObj.EquipEntity;
                    if (equip != null && equip.Part == sourceData.Equip.Part)
                    {
                        dragEquipInSlotSameSlot = slotObj.Slot;
                        break;
                    }
                }
            }

            isDragging = true;
        }

        // 获取合并配置表数据
        private EquipmentCompositeCfg GetCombineCfg(EquipBagItemData sourceData, EquipBagItemData targetData, bool showTips = false)
        {
            if (sourceData == null || targetData == null) return null;

            if (sourceData == targetData) return null;

            var sourceRewardType = sourceData.RewardTyp;
            var targetRewardType = targetData.RewardTyp;

            if (sourceRewardType != targetRewardType) return null;

            if (sourceData.Quality != targetData.Quality) // 品质不一致不能合成
            {
                if (showTips) GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipment18));
                return null;
            }

            if (sourceRewardType == RewardType.Item)
            {
                // 道具合成条件检测
                long ownNum = DataCenter.BagData.GetItemNum(sourceData.ItemId);
                if (ownNum < 2) return null; // 至少2个及以上可以合并
            }
            else if (sourceRewardType == RewardType.Equip)
            {
                // 装备合成条件检测

            }

            int sourceQuality = sourceData.Quality;
            int compositeCfgId = sourceData.CompositeType * 1000 + sourceQuality;
            EquipmentCompositeCfg cfg = ConfigCenter.EquipmentCompositeCfgColl.GetDataById(compositeCfgId);
            if (cfg == null)
            {
                if (showTips) GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipment38));
                return null;
            }

            int playerAdvanceCondition = cfg.CompositeCondi;
            if (playerAdvanceCondition > DataCenter.PlayerAdvanceData.AdvancedId)
            {
                // 检测主角阶级，阶级达到一定程度才可以继续合成高品质
                if (showTips)
                {
                    var lanCfg = ConfigCenter.PlayerAdvanceLanguageCfgColl.GetDataById(playerAdvanceCondition);
                    string playerAdvanceName = lanCfg.ArenaLv;
                    if (sourceData.CompositeType == 1)
                    {
                        int qlt = cfg.Id % 10 + 1;
                        string strQlt = GameUtils.GetQualityName(qlt);
                        GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipment28, playerAdvanceName, strQlt));
                    }
                    else
                    {
                        GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipment25, playerAdvanceName));
                    }
                }
                return null;
            }

            return cfg;
        }

        // 拖拽中执行
        private void OnDrag()
        {
            if (!isDragging) return;
            guideDragTarget = GuideController.Instance.GetDragTargetTrasnform();
            TryGetDragPointer(out Vector2 screenPosition, out bool released);
            lastPointerPosition = screenPosition;
            HideDragTips();
            DragEquipObj.SetLightActive(false);
            if (released)
            {
                // 拖拽结束
                OnDragEnd();
                return;
            }

            equipSlotTarget = null;
            bagCellTarget = null;

            // 更新拖拽物体的位置
            UpdateDragObjPosition(screenPosition);

            // 拖拽装备栏装备
            if (dragSourceSlot != null)
            {
                UpdateSlotSwapTarget(dragSourceSlot, out var target);
                equipSlotTarget = target;
                DragEquipObj.SetLightActive(target != null);
                return;
            }

            // 拖拽背包列表
            if (dragSourceBagCell != null)
            {
                // 高亮检测显示
                var dragRewardType = dragSourceBagCell.Data.RewardTyp;
                // 拖拽的时候需要把装备栏所有可以穿戴的空位高亮
                for (int i = 0; i < EquipSlotObjs.Count; i++)
                {
                    var slotObj = EquipSlotObjs[i];
                    slotObj.HideMask();
                    bool isUnLock = slotObj.IsUnLock;
                    if (!isUnLock) continue;

                    if (dragRewardType != RewardType.Equip) continue;

                    bool showLight = false;
                    var slotEquip = slotObj.EquipEntity;

                    if (guideDragTarget != null)
                    {
                        showLight = guideDragTarget == slotObj.transform;
                    }
                    else if (slotEquip == null && dragEquipInSlotSameSlot < 0)
                    {
                        showLight = true;
                    }
                    else if (slotEquip != null && dragEquipInSlotSameSlot == slotObj.Slot) // 如果是同部位，则高亮，表示可以穿戴替换
                    {
                        showLight = true;
                    }

                    if (showLight)
                    {
                        slotObj.ShowLight();
                    }
                    else
                    {
                        slotObj.HideLight();
                    }
                }

                dragArea = GetDragArea(screenPosition);
                e_bagListMaskRtf.gameObject.SetActive(dragArea == DragArea.EquipSlots);
                if (dragArea == DragArea.EquipBag) // 拖动区域在背包列表
                {
                    // 显示列表高亮
                    for (int i = 0; i < dragCheckBagActivedCells.Length; i++)
                    {
                        var bagCell = dragCheckBagActivedCells[i];
                        bagCell.HideLight();
                        bagCell.ShowMask();

                        if (guideDragTarget != null && bagCell.name != guideDragTarget.name) continue; // 引导中只给对应位置提示

                        var bagData = bagCell.Data;
                        var combineCfg = GetCombineCfg(dragSourceBagCell.Data, bagData);
                        Consume upgradeConsume = null;
                        // 还需要检测是否可以对列表的装备进行升级
                        if (dragRewardType == RewardType.Item && bagData.RewardTyp == RewardType.Equip)
                        {
                            var equip = bagData.Equip;
                            var consume = equip.GetUpgradeConsume();
                            if (consume != null && consume.Id == dragSourceBagCell.Data.ItemId)
                            {
                                upgradeConsume = consume;
                            }
                        }

                        // 如果拖拽的是材料， 那么背包列表只有符合条件的材料才会高亮
                        if (combineCfg != null)
                        {
                            bagCell.ShowSmallLight();
                            bagCell.HideMask();
                        }
                        else
                        {
                            bagCell.HideSmallLight();
                        }

                        bool containsPointer = RectTransformUtility.RectangleContainsScreenPoint(bagCell.transform as RectTransform, GetCurrentPointerPosition(), uiCamera);
                        if (!containsPointer) continue;

                        if (combineCfg != null)
                        {
                            bagCell.ShowLight();
                            bagCell.HideMask();
                        }

                        bagCellTarget = bagCell;
                        ShowDragTips(containsPointer, bagCell.transform, upgradeConsume, combineCfg);
                    }
                }
                else if (dragArea == DragArea.EquipSlots)
                {
                    // 检测是否需要显示消耗数量
                    for (int i = 0; i < EquipSlotObjs.Count; i++)
                    {
                        var slotObj = EquipSlotObjs[i];

                        bool inArea = RectTransformUtility.RectangleContainsScreenPoint(slotObj.transform as RectTransform, screenPosition, uiCamera);
                        if (!inArea)
                        {
                            continue;
                        }

                        equipSlotTarget = slotObj;

                        if (slotObj.EquipEntity == null) continue;

                        var consume = slotObj.EquipEntity.GetUpgradeConsume();
                        if (consume == null) continue;

                        if (consume.Id != dragSourceBagCell.Data.ItemId)
                        {
                            // 拖拽的道具和需要的消耗道具不一致
                            continue;
                        }

                        bool showDragTips = dragRewardType == RewardType.Item;
                        ShowDragTips(showDragTips, equipSlotTarget.transform, consume, null);
                        DragEquipObj.SetLightActive(true);
                    }
                }
            }
        }

        private void UpdateSlotSwapTarget(AdventureEquipSlotObj dragSourceSlot, out AdventureEquipSlotObj target)
        {
            target = null;
            float maxOverlapArea = 0;
            Bounds dragBounds = GetRectBounds(dragEquipRect);

            for (int i = 0; i < EquipSlotObjs.Count; i++)
            {
                var slot = EquipSlotObjs[i];
                slot.HideLight();
                if (!slot.IsUnLock) continue;
                if (slot == dragSourceSlot) continue;

                // 当前只有空槽位才显示高亮
                bool showLight = slot.EquipEntity == null;
                if (guideDragTarget != null)
                {
                    showLight = guideDragTarget == slot.transform;
                }

                if (showLight) slot.ShowLight();

                Bounds slotBounds = GetRectBounds(slot.transform as RectTransform);
                float overlapArea = GetOverlapArea(dragBounds, slotBounds);
                if (overlapArea <= maxOverlapArea) continue;

                maxOverlapArea = overlapArea;
                target = slot;
            }
        }

        private Bounds GetRectBounds(RectTransform rect)
        {
            rect.GetWorldCorners(rectCorners);
            Bounds bounds = new Bounds(transform.InverseTransformPoint(rectCorners[0]), Vector3.zero);
            for (int i = 1; i < rectCorners.Length; i++) bounds.Encapsulate(transform.InverseTransformPoint(rectCorners[i]));
            return bounds;
        }

        private static float GetOverlapArea(Bounds a, Bounds b)
        {
            float width = Mathf.Min(a.max.x, b.max.x) - Mathf.Max(a.min.x, b.min.x);
            float height = Mathf.Min(a.max.y, b.max.y) - Mathf.Max(a.min.y, b.min.y);
            return width > 0 && height > 0 ? width * height : 0;
        }

        private void UpdateDragObjPosition(Vector2 screenPosition)
        {
            RectTransform rootRect = transform as RectTransform;
            if (RectTransformUtility.ScreenPointToWorldPointInRectangle(rootRect, screenPosition, uiCamera, out Vector3 worldPosition))
            {
                DragEquipObj.transform.position = worldPosition;
            }
        }

        private DragArea GetDragArea(Vector2 screenPosition)
        {
            if (RectTransformUtility.RectangleContainsScreenPoint(e_equipSlotsNodeRtf, screenPosition, uiCamera))
            {
                return DragArea.EquipSlots;
            }

            if (RectTransformUtility.RectangleContainsScreenPoint(e_equipBagNodeRtf, screenPosition, uiCamera))
            {
                return DragArea.EquipBag;
            }

            return DragArea.None;
        }

        private void ShowDragTips(bool show, Transform targetTran, Consume consume, EquipmentCompositeCfg combineCfg)
        {
            if (!show || targetTran == null)
            {
                HideDragTips();
                return;
            }

            if (consume == null && combineCfg == null)
            {
                HideDragTips();
                return;
            }

            string content = string.Empty;

            if (consume != null)
            {
                int consumeId = consume.Id;
                int consumeCount = consume.Count;
                bool enough = DataCenter.BagData.GetItemNum(consumeId) >= consumeCount;

                string str = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipment13, consumeCount);
                if (!enough)
                {
                    content = $"<color={GameConst.Red1Color}>{str}</color>";
                }
                else
                {
                    content = str;
                }
            }

            if (combineCfg != null)
            {
                float rate = combineCfg.BasePrShow / 10f;
                content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipment14, $"{rate:0.#}%");
            }

            DragEquipObj.SetLightActive(true);

            var rect = targetTran as RectTransform;
            rect.GetWorldCorners(rectCorners);
            e_dragTipsTxt.text = content;
            e_dragTipsRtf.position = (rectCorners[1] + rectCorners[2]) * 0.5f;
            e_dragTipsRtf.gameObject.SetActive(true);
            e_dragTipsRtf.SetAsLastSibling();
        }

        private void HideDragTips()
        {
            e_dragTipsRtf.gameObject.SetActive(false);
        }

        private void OnDragEnd()
        {
            if (!isDragging) return;
            isDragging = false;

            if (dragSourceSlot != null) // 当前拖拽的是装备栏的装备
            {
                if (guideDragTarget != null && guideDragTarget != equipSlotTarget?.transform)
                {
                    CancelDrag();
                    return;
                }

                var sourceEquip = dragSourceSlot.EquipEntity;
                if (equipSlotTarget != null)
                {
                    int sourceSlot = dragSourceSlot.Slot;
                    int targetSlot = equipSlotTarget.Slot;

                    long sourcePkId = sourceEquip.PkId;
                    long targetPkId = equipSlotTarget.EquipEntity?.PkId ?? 0;

                    Dictionary<int, long> wearDic = new Dictionary<int, long>();
                    wearDic.Add(targetSlot, sourcePkId);
                    wearDic.Add(sourceSlot, targetPkId);
                    // 交换槽位
                    SendWearEquip(wearDic, 1);
                }

                CancelDrag();
                return;
            }

            if (dragSourceBagCell == null)
            {
                CancelDrag();
                return;
            }

            // 拖拽的是背包数据
            var dragRewardType = dragSourceBagCell.Data.RewardTyp;
            if (equipSlotTarget != null) // 目标物是装备栏槽位
            {
                if (guideDragTarget != null && guideDragTarget != equipSlotTarget.transform)
                {
                    CancelDrag();
                    return;
                }

                var targetEquipEntity = equipSlotTarget.EquipEntity;
                int tarSlot = equipSlotTarget.Slot;
                bool isUnLock = equipSlotTarget.IsUnLock;
                if (dragRewardType == RewardType.Equip) // 需要穿戴
                {
                    if (!isUnLock)
                    {
                        int condition = equipDataHub.GetSlotUnLockCondition(tarSlot);
                        GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipment23, $"{condition / 100}-{condition % 100}")); // 解锁提示
                        CancelDrag();
                        return;
                    }

                    var sourceEquip = dragSourceBagCell.Data.Equip;
                    int dragSourceSlot = sourceEquip.Slot;

                    long sourcePkId = sourceEquip.PkId;
                    long targetPkId = targetEquipEntity?.PkId ?? 0;

                    if (dragEquipInSlotSameSlot >= 0 && dragEquipInSlotSameSlot != tarSlot)// 有槽位穿了同部位装备
                    {
                        GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipment36));
                        CancelDrag();
                        return;
                    }
                    isWearSameJobEquip = targetEquipEntity != null && targetEquipEntity.Job == sourceEquip.Job;

                    Dictionary<int, long> wearDic = new Dictionary<int, long>();
                    wearDic.Add(tarSlot, sourcePkId);
                    SendWearEquip(wearDic); // 穿戴装备

                    equipSlotTarget.ShowWearEffect();
                }
                else if (dragRewardType == RewardType.Item) // 道具用于升级
                {
                    if (targetEquipEntity == null)
                    {
                        CancelDrag();
                        return;
                    }

                    bool validUpgrade = targetEquipEntity.CanUpgrade;
                    if (!validUpgrade)
                    {
                        GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipment19)); // 该品质装备无法升级
                        CancelDrag();
                        return;
                    }

                    // 判断是否满级
                    bool isMaxLevel = targetEquipEntity.IsMaxLevel;
                    if (isMaxLevel)
                    {
                        GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipmentCode10));
                        CancelDrag();
                        return;
                    }

                    var consume = targetEquipEntity.GetUpgradeConsume();
                    if (consume == null || consume.Id != dragSourceBagCell.Data.ItemId)
                    {
                        CancelDrag();
                        return;
                    }

                    // 判断消耗是否足够，否则弹不足提示
                    bool enough = DataCenter.BagData.GetItemNum(consume.Id) >= consume.Count;
                    if (!enough)
                    {
                        GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipment20)); // 材料不足
                        CancelDrag();
                        return;
                    }

                    targetEquipPkId = targetEquipEntity.PkId;
                    SendEquipUpgrade(targetEquipEntity.PkId); // 装备升级
                }
            }
            else if (bagCellTarget != null) // 拖拽的目标是背包位置，需要处理合成
            {
                if (guideDragTarget != null && guideDragTarget != bagCellTarget.transform)
                {
                    CancelDrag();
                    return;
                }

                var combineCfg = GetCombineCfg(dragSourceBagCell.Data, bagCellTarget.Data, true);
                if (combineCfg != null)
                {
                    SendCombine(dragSourceBagCell.Data, bagCellTarget.Data, combineCfg);
                }
                else if (dragRewardType == RewardType.Item && bagCellTarget.Data.RewardTyp == RewardType.Equip)
                {
                    var targetEquip = bagCellTarget.Data.Equip;
                    bool validUpgrade = targetEquip.CanUpgrade;
                    if (!validUpgrade)
                    {
                        GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipment19)); // 该品质装备无法升级
                        CancelDrag();
                        return;
                    }

                    // 判断是否满级
                    bool isMaxLevel = targetEquip.IsMaxLevel;
                    if (isMaxLevel)
                    {
                        GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipmentCode10));
                        CancelDrag();
                        return;
                    }

                    var consume = targetEquip.GetUpgradeConsume();
                    if (consume == null || consume.Id != dragSourceBagCell.Data.ItemId)
                    {
                        CancelDrag();
                        return;
                    }

                    // 判断消耗是否足够，否则弹不足提示
                    bool enough = DataCenter.BagData.GetItemNum(consume.Id) >= consume.Count;
                    if (!enough)
                    {
                        GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipment20)); // 材料不足
                        CancelDrag();
                        return;
                    }
                    else
                    {
                        targetEquipPkId = bagCellTarget.Data.Equip.PkId;
                        SendEquipUpgrade(bagCellTarget.Data.Equip.PkId); // 装备升级
                    }
                }
            }

            CancelDrag();
        }

        private void CancelDrag(bool notifySourceCell = true)
        {
            isDragging = false;

            bagScrollRect.enabled = true;

            DragEquipObj.Hide();
            HideDragTips();

            if (dragSourceBagCell != null)
            {
                dragSourceBagCell.SetDragSourceHidden(false);
            }

            if (dragSourceSlot != null)
            {
                dragSourceSlot.SetDragSourceHidden(false);
            }

            dragArea = DragArea.None;
            e_slotMaskRtf.gameObject.SetActive(false);
            e_bagListMaskRtf.gameObject.SetActive(false);

            for (int i = 0; i < EquipSlotObjs.Count; i++)
            {
                var obj = EquipSlotObjs[i];
                obj.HideMask();
                obj.HideLight();
            }

            if (notifySourceCell && dragSourceBagCell != null && dragSourceBagCell.gameObject.activeInHierarchy)
            {
                dragSourceBagCell.NotifyDragEnded();
            }

            for (int i = 0; i < dragCheckBagActivedCells.Length; i++)
            {
                var bagCell = dragCheckBagActivedCells[i];
                bagCell.HideLight();
                bagCell.HideSmallLight();
                bagCell.HideMask();
            }

            dragSourceBagCell = null;
            dragSourceSlot = null;
            dragFingerId = -1;

            if (bagDataChanged)
            {
                bagDataChanged = false;
                RefreshEquipBagList();
            }

        }

        private int GetActiveFingerId()
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                if (touch.phase != TouchPhase.Ended && touch.phase != TouchPhase.Canceled)
                {
                    return touch.fingerId;
                }
            }

            return -1;
        }

        private Vector2 GetCurrentPointerPosition()
        {
            if (dragFingerId >= 0)
            {
                for (int i = 0; i < Input.touchCount; i++)
                {
                    Touch touch = Input.GetTouch(i);
                    if (touch.fingerId == dragFingerId)
                    {
                        return touch.position;
                    }
                }
            }

            return Input.mousePosition;
        }

        private bool TryGetDragPointer(out Vector2 screenPosition, out bool released)
        {
            if (dragFingerId >= 0)
            {
                for (int i = 0; i < Input.touchCount; i++)
                {
                    Touch touch = Input.GetTouch(i);
                    if (touch.fingerId != dragFingerId)
                    {
                        continue;
                    }

                    screenPosition = touch.position;
                    released = touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled;
                    return true;
                }

                screenPosition = lastPointerPosition;
                released = true;
                return false;
            }

            screenPosition = Input.mousePosition;
            released = !Input.GetMouseButton(0);
            return true;
        }

        #endregion

        // 穿戴装备
        private void SendWearEquip(Dictionary<int, long> wearDic, int wearTyp = 0)
        {
            if (wearDic.Count == 0) return;
            EquipController.Instance.SendWearEquip(wearDic, wearTyp);
        }

        private void SendCombine(EquipBagItemData source, EquipBagItemData target, EquipmentCompositeCfg cfg)
        {
            List<long> combineEquipPkIds = new List<long>();
            Dictionary<int, int> matItems = new Dictionary<int, int>();
            if (source.RewardTyp == RewardType.Item)
            {
                matItems.Add(source.ItemId, 2);
            }

            if (source.RewardTyp == RewardType.Equip)
            {
                combineEquipPkIds.Add(source.Equip.PkId);
                combineEquipPkIds.Add(target.Equip.PkId);
            }

            combine1Data = new EquipBagItemData(source.RewardTyp, source.Equip, source.ItemId, source.Num);
            combine2Data = new EquipBagItemData(target.RewardTyp, target.Equip, target.ItemId, target.Num);
            EquipController.Instance.SendComposeEquipAndMaterial(combineEquipPkIds, matItems);
        }

        // 槽位装备升级
        private void SendEquipUpgrade(long pkId)
        {
            EquipController.Instance.SendUpStageLvEquip(pkId);
        }

        // 一键合成
        private void CombineAll()
        {
            // 一键合成
            int levelCondition = equipDataHub.ConstQuickCombineCondition;
            bool isUnLock = DataCenter.AdventureData.PassLevel >= equipDataHub.ConstQuickCombineCondition;
            if (!isUnLock)
            {
                string strLevel = GameUtils.GetChapter(levelCondition);
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipment24, strLevel));
                return;
            }



            int bagDataCount = bagDatas.Count;
            int maxCombineNum = combine_all_max_num - combine_all_max_num % 2;
            if (bagDataCount == 0 || maxCombineNum <= 0) return;
            int equipListCapacity = bagDataCount < maxCombineNum ? bagDataCount : maxCombineNum;
            List<long> combineEquipPkIds = new List<long>(equipListCapacity);
            Dictionary<int, int> matItems = new Dictionary<int, int>(combine_mat_all_max_num);
            int playerAdvanceId = DataCenter.PlayerAdvanceData.AdvancedId;
            int dataIndex = 0;

            // bagDatas 已按 RewardType、Quality、SortId 排序，相同材料会连续出现。
            int currentMaterialId = 0;
            long currentMaterialNum = 0;
            bool currentMaterialCanCombine = false;
            bool currentMaterialAccepted = false;
            int acceptedMaterialTypeCount = 0;
            int lastMaterialCompositeId = int.MinValue;
            bool lastMaterialCanCombine = false;

            for (; dataIndex < bagDataCount; dataIndex++)
            {
                var bagData = bagDatas[dataIndex];
                if (bagData.RewardTyp != RewardType.Item) break;
                if (bagData.ItemId <= 0) continue;

                if (bagData.ItemId != currentMaterialId)
                {
                    if (currentMaterialAccepted && currentMaterialNum >= 2)
                    {
                        int consumeNum = (int)(currentMaterialNum - currentMaterialNum % 2);
                        matItems.Add(currentMaterialId, consumeNum);
                    }

                    currentMaterialId = bagData.ItemId;
                    currentMaterialNum = 0;
                    currentMaterialAccepted = false;

                    int compositeId = bagData.CompositeType * 1000 + bagData.Quality;
                    if (compositeId != lastMaterialCompositeId)
                    {
                        var compositeCfg = ConfigCenter.EquipmentCompositeCfgColl.GetDataById(compositeId);
                        lastMaterialCanCombine = compositeCfg != null && compositeCfg.CompositeCondi <= playerAdvanceId;
                        lastMaterialCompositeId = compositeId;
                    }
                    currentMaterialCanCombine = lastMaterialCanCombine;
                }

                if (!currentMaterialCanCombine || bagData.Num <= 0) continue;
                if (!currentMaterialAccepted)
                {
                    if (acceptedMaterialTypeCount >= combine_mat_all_max_num) continue;
                    currentMaterialAccepted = true;
                    acceptedMaterialTypeCount++;
                }
                if (currentMaterialNum >= maxCombineNum) continue;
                long remainingNum = maxCombineNum - currentMaterialNum;
                currentMaterialNum += bagData.Num > remainingNum ? remainingNum : bagData.Num;
            }

            if (currentMaterialAccepted && currentMaterialNum >= 2)
            {
                int consumeNum = (int)(currentMaterialNum - currentMaterialNum % 2);
                matItems.Add(currentMaterialId, consumeNum);
            }

            // 装备按品质连续排列，每个品质只查一次配置，仅保留一个待配对 ID。
            int currentQuality = int.MinValue;
            bool currentQualityCanCombine = false;
            long pendingEquipPkId = 0;

            for (; dataIndex < bagDataCount && combineEquipPkIds.Count < maxCombineNum; dataIndex++)
            {
                var bagData = bagDatas[dataIndex];
                if (bagData.RewardTyp != RewardType.Equip) continue;

                if (bagData.Quality != currentQuality)
                {
                    currentQuality = bagData.Quality;
                    pendingEquipPkId = 0;
                    int compositeId = bagData.CompositeType * 1000 + currentQuality;
                    var compositeCfg = ConfigCenter.EquipmentCompositeCfgColl.GetDataById(compositeId);
                    currentQualityCanCombine = compositeCfg != null && compositeCfg.CompositeCondi <= playerAdvanceId;
                }
                if (!currentQualityCanCombine) continue;

                var equip = bagData.Equip;
                if (equip == null || equip.PkId <= 0) continue;
                if (pendingEquipPkId <= 0)
                {
                    pendingEquipPkId = equip.PkId;
                    continue;
                }

                combineEquipPkIds.Add(pendingEquipPkId);
                combineEquipPkIds.Add(equip.PkId);
                pendingEquipPkId = 0;
            }

            if (combineEquipPkIds.Count == 0 && matItems.Count == 0)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipment37));
                return;
            }

            EquipController.Instance.SendComposeEquipAndMaterial(combineEquipPkIds, matItems);
        }
        */

        private void RefreshSpeed()
        {
            int speed = AdventureController.Instance.MainBossBattleSpeed;
            e_speed1Go.SetActive(speed == 1);
            e_speed2Go.SetActive(speed == 2);
            e_speed3Go.SetActive(speed == 3);
        }

        /* 旧装备背包列表绑定
        protected override void OnBagScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as AdventureBattleMainObjCell;
            cell.SetParentUI(baseUI);
            cell.SetDragClickAction(OnBagCellStartDrag);
            cell.Init();
            //cell.InitDragCallBack(OnBagCellDrag);
        }

        protected override void OnBagScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as AdventureBattleMainObjCell;
            cell.Refresh(bagDatas[idx]);
        }
        */

        protected override void OnSpeedBtn()
        {
            // 战斗倍速

            int speed = AdventureController.Instance.MainBossBattleSpeed;
            speed += 1;

            if (speed == 2)
            {
                bool isUnlock = GameUtils.CheckModuleIsOpen(FunctionType.BattleSpeedx2, true);
                if (!isUnlock) speed = 1;
            }

            // if (speed == 3)
            // {
            //     bool isUnlock = GameUtils.CheckModuleIsOpen(FunctionType.BattleSpeedx3, true);
            //     if (!isUnlock) speed = 1;
            // }

            if (speed > 2) speed = 1;
            DataUtils.SetLocalPrivateIntData(AdventureController.MAIN_BOSS_BATTLE_SPEED_KEY, speed);
            RefreshSpeed();
            GameEvent.AutoSettingContainer.TriggerEvent(AutoSettingEventType.ChangeBattleSpeed);
        }

        protected override void OnChallengeBtn()
        {
            AdventureDataHub adventureData = DataCenter.AdventureData;
            MainChapterCfg chapterCfg = adventureData.GetCurLevelCfg();
            if (chapterCfg == null)
            {
                Debug.LogError($"冒险入口挑战关卡配置不存在 Level={adventureData.CurLevel}", this);
                return;
            }

            if (chapterCfg.ChallengeConsume < 0)
            {
                Debug.LogError($"冒险入口挑战体力消耗配置非法 Level={chapterCfg.Id} Consume={chapterCfg.ChallengeConsume}", this);
                return;
            }

            if (adventureData.CurPower < chapterCfg.ChallengeConsume)
            {
                // GameUtils.ShowToast("体力不足");
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMatch3CodeText13));
                MainController.Instance.OpenAddPowerUI();
                return;
            }

            AdventureController.Instance.SendReqChallengeMainLevelForMatch(adventureData.CurLevel);
        }

        /* 旧装备职业入口
        protected override void OnJobDetailBtn()
        {
            // EquipController.Instance.OpenEquipJobDetailUI();
        }
        */
        

        protected override void OnHangUpBtn()
        {
            // 挂机界面入口
            AdventureController.Instance.OpenAdventureHangUpUI();
        }

        /* 旧装备一键合成入口
        protected override void OnAllCombineBtn()
        {
            combine1Data = null;
            combine2Data = null;
            CombineAll();
        }
        */

        protected override void OnPowerItemBtn()
        {
            MainController.Instance.OpenAddPowerUI();
        }

        // 打开当前关卡详情
        private void OnChapterTextClick()
        {
            AdventureController.Instance.OpenAdventureLevelDetailUI(DataCenter.AdventureData.CurLevel);
        }

        public override void InitEventListener()
        {
            BattleTopObj.InitEventListener();
            MainTaskObj.InitEventListener();
            HeadInfoObj.InitEventListener();
            ChapterTxtObj.InitEventListener();
            /* 旧装备槽事件
            for (int i = 0; i < EquipSlotObjs.Count; i++)
            {
                EquipSlotObjs[i].InitEventListener();
            }
            */

            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTick);
            DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleAdventureItemChanged);
            // DataEvent.EquipContainer.AddListener(EquipEventType.EquipBagDataChanged, HandleEquipBagDataChanged);
            // GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWearEquip, HandleWearEquip);
            // GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspComposeEquipAndMaterial, HandleRspComposeEquipAndMaterial);
            // GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDecomposeEquip, HandleRspDecomposeEquip);
            // GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpStageLvEquip, HandleRspUpStageLvEquip);
            DataEvent.MainTaskContainer.AddListener(MainTaskEventType.TaskNumRefresh, RefreshMainTask);
            DataEvent.MainTaskContainer.AddListener(MainTaskEventType.NewTask, RefreshMainTask);
            // GameEvent.BattleContainer.AddListener(BattleEventType.BeginGame, OnBeginGame);
            GameEvent.BattleContainer.AddListener<bool>(BattleEventType.ShowNewChapter, OnShowNewChapter);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSettleMainLevel, HandleSettleMainLevel);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawAchieveRewardMainLevel, HandleDrawAchieveRewardMainLevel);
            GameEvent.AdventruenContainer.AddListener<bool, bool>(AdventureEventType.StartBattle, OnStartBattle);
        }

        public override void RemoveEventListener()
        {
            BattleTopObj.RemoveEventListener();
            MainTaskObj.RemoveEventListener();
            HeadInfoObj.RemoveEventListener();
            ChapterTxtObj.RemoveEventListener();
            /* 旧装备槽事件
            for (int i = 0; i < EquipSlotObjs.Count; i++)
            {
                EquipSlotObjs[i].RemoveEventListener();
            }
            */

            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTick);
            DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleAdventureItemChanged);
            // DataEvent.EquipContainer.RemoveListener(EquipEventType.EquipBagDataChanged, HandleEquipBagDataChanged);
            // GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWearEquip, HandleWearEquip);
            // GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspComposeEquipAndMaterial, HandleRspComposeEquipAndMaterial);
            // GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDecomposeEquip, HandleRspDecomposeEquip);
            // GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpStageLvEquip, HandleRspUpStageLvEquip);
            DataEvent.MainTaskContainer.RemoveListener(MainTaskEventType.TaskNumRefresh, RefreshMainTask);
            DataEvent.MainTaskContainer.RemoveListener(MainTaskEventType.NewTask, RefreshMainTask);
            // GameEvent.BattleContainer.RemoveListener(BattleEventType.BeginGame, OnBeginGame);
            GameEvent.BattleContainer.RemoveListener<bool>(BattleEventType.ShowNewChapter, OnShowNewChapter);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSettleMainLevel, HandleSettleMainLevel);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawAchieveRewardMainLevel, HandleDrawAchieveRewardMainLevel);
            GameEvent.AdventruenContainer.RemoveListener<bool, bool>(AdventureEventType.StartBattle, OnStartBattle);
        }

        private void OnShowNewChapter(bool isShow)
        {
            if (DataCenter.AdventureData.IsFinishAllLevel())
                return;
            e_chapterBlackGo.SetActive(isShow);
            var cfg = ConfigCenter.MainChapterCfgColl.GetDataById(DataCenter.AdventureData.CurLevel);
            string chapterName = ConfigCenter.GetGlobalString(cfg.ChapterName);
            e_chapterNameTxt.text = $"{chapterName}";
        }

        private void HandleTick()
        {
            RefreshPowerRestoreTime();
            long curRewardTime = DataCenter.HangUpData.GetHangupTime();

            string strMaxTime = GameUtils.FormatTime(DataCenter.HangUpData.MaxHangUpTime);
            if (curRewardTime >= DataCenter.HangUpData.MaxHangUpTime)
            {
                // curRewardTime = ConstMaxTime;
                e_hangUpTimeTxt.text = $"<color=#ef5916>{strMaxTime}</color>";
                if (!hangupAnimator.enabled)
                {
                    hangupAnimator.enabled = true;
                }
            }
            else
            {
                e_hangUpTimeTxt.text = $"<color=#79ccb7>{GameUtils.FormatTime(curRewardTime)}</color>";
                if (hangupAnimator.enabled)
                {
                    hangupAnimator.enabled = false;
                }
            }
            // if (curRewardTime > DataCenter.HangUpData.MaxHangUpTime)
            // {
            //     curRewardTime = DataCenter.HangUpData.MaxHangUpTime;
            // }

            // if (curRewardTime % DataCenter.HangUpData.HangUpSettleTime == 0)
            // {
            //     // 说明可以刷新奖励预览列表了
            //     AdventureController.Instance.SendReqPreviewRewardMainLevel();
            // }
        }
        
        private void OnStartBattle(bool visible, bool battleStart)
        {
            SetBattleVisible(visible);
            if (battleStart)
                BattleTopObj.SetObjActive(true);    
            else
                BattleTopObj.SetObjActive(false);
            if (!visible)
                return;

            ClearPreviewHeroSlots();
            ClearPreviewMonsterSlots();
            HeadInfoObj.SetObjActive(false);
        }

        /* 旧装备背包通知
        private void HandleEquipBagDataChanged()
        {
            if (isDragging)
            {
                bagDataChanged = true;
                return;
            }

            RefreshEquipBagList();
        }
        */


        // 穿戴装备
        // private void HandleWearEquip(IMessage message)
        // {
            // var data = message as RspWearEquip;
            // if (data.Status != 0) return;
            // RefreshPanel();

            // if (data.WearTyp != 0 || isWearSameJobEquip) return; // 只有背包穿戴到装备栏的才显示激活成功

            // var equipIds = data.EquipIds;
            // foreach (var item in equipIds)
            // {
                // long pkId = item.Value;
                // if (pkId == 0) continue;
                // var equip = equipDataHub.GetEquip(pkId);
                // EquipController.Instance.OpenEquipJobActiveUI(equip.Job);
            // }
        // }

        // 合成装备和材料
        // private void HandleRspComposeEquipAndMaterial(IMessage message)
        // {
            // var data = message as RspComposeEquipAndMaterial;
            // if (data.Status != 0) return;

            // EquipController.Instance.OpenCombineSuccessUI(data.Rewards, combine1Data, combine2Data);
        // }

        // 分解装备
        // private void HandleRspDecomposeEquip(IMessage message)
        // {
            // var data = message as RspDecomposeEquip;
            // if (data.Status != 0) return;
            // RefreshPanel();
        // }

        // 装备升阶
        // private void HandleRspUpStageLvEquip(IMessage message)
        // {
            // var data = message as RspUpStageLvEquip;
            // if (data.Status != 0) return;
            // RefreshPanel();

            // var topUI = ManagerCenter.UiMgr.GetTopUI();
            // if (topUI.UiPath != baseUI.UiPath) return;

            // if (!gameObject.activeSelf) return;
            // 判断是否打开升阶界面
            // var equip = equipDataHub.GetEquip(targetEquipPkId);
            // if (equip == null) return;

            // EquipController.Instance.OpenUpgradeSuccessUI(targetEquipPkId);
        // }

        private void HandleSettleMainLevel(IMessage message)
        {
            var data = message as RspSettleMainLevel;
            if (data.Status != 0) return;
            if (!data.IsWin) return;
            /* 旧装备槽和合成入口刷新
            RefreshEquipSlots();
            RefreshBottom();
            */
            RefreshLevelRewards();
        }

        // 在DataHub完成状态更新后刷新进度宝箱
        private void HandleDrawAchieveRewardMainLevel(IMessage message)
        {
            var data = message as RspDrawAchieveRewardMainLevel;
            if (data == null || data.Status != 0)
                return;

            RefreshLevelRewards();
        }
    }

    /* 旧冒险装备背包条目
    public class EquipBagItemData : IComparable<EquipBagItemData>
    {
        public RewardType RewardTyp;
        public EquipEntity Equip;
        public int ItemId;
        public long Num;
        public int Quality;
        public int SortStage;
        public int SortId;
        public int CompositeType; // 合成类型  1：装备   2：道具
        internal int ItemSplitIndex;
        internal int SyncVersion;
        internal int DisplayJob;
        internal bool IsInBagList;

        public EquipBagItemData(RewardType rType, EquipEntity equip, int itemId, long num)
        {
            RewardTyp = rType;
            Equip = equip;
            ItemId = itemId;
            Num = num;

            if (itemId > 0)
            {
                var itemCfg = ConfigCenter.ItemCfgColl.GetDataById(itemId);
                Quality = itemCfg.Qlt;
                SortStage = 0;
                SortId = itemId;
                CompositeType = 2;
            }
            else
            {
                Quality = equip.Quality;
                SortStage = equip.StageLevel;
                SortId = equip.CfgId;
                CompositeType = 1;
                DisplayJob = equip.Job;
            }
        }

        public bool RefreshEquip(EquipEntity equip, out bool contentChanged)
        {
            bool sortChanged = RewardTyp != RewardType.Equip || Quality != equip.Quality || SortStage != equip.StageLevel || SortId != equip.CfgId;
            contentChanged = sortChanged || !ReferenceEquals(Equip, equip) || DisplayJob != equip.Job;

            RewardTyp = RewardType.Equip;
            Equip = equip;
            ItemId = 0;
            Num = 1;
            Quality = equip.Quality;
            SortStage = equip.StageLevel;
            SortId = equip.CfgId;
            CompositeType = 1;
            DisplayJob = equip.Job;
            return sortChanged;
        }

        public int CompareTo(EquipBagItemData other)
        {
            if (other == null) return 1;

            int result = RewardTyp.CompareTo(other.RewardTyp);
            if (result != 0) return result;

            result = other.Quality.CompareTo(Quality);
            if (result != 0) return result;

            result = other.SortStage.CompareTo(SortStage);
            if (result != 0) return result;

            result = SortId.CompareTo(other.SortId);
            if (result != 0) return result;

            if (RewardTyp == RewardType.Item)
            {
                return ItemSplitIndex.CompareTo(other.ItemSplitIndex);
            }

            return (Equip?.PkId ?? 0).CompareTo(other.Equip?.PkId ?? 0);
        }
    }
    */
}
