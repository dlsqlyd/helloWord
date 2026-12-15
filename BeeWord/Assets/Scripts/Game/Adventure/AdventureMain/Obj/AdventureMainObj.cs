using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
using Slot.Data;
using Slot.Config;
using System;
using BGame.Battle;
using System.Threading.Tasks;
using SP.Base;
namespace Slot.Game
{
    public class AdventureMainObj : AdventureMainObjBase
    {
        public MainUIChapterProgressNodeObj Progress1;
        public MainUIChapterProgressNodeObj Progress2;
        public MainUIChapterProgressNodeObj Progress3;
        public UIPreRewardsObj preRewardsObj;

        public AdventureHangupRewardObj HangupRewardObj;

        //可以领取的箱子的列表
        [HideInInspector]
        public List<int> canRewardBox;



        private List<AdventureBannerObj> bannerPool;
        private List<AdventureRouteObj> routePool;
        private List<MainChapterCfg> levelCfgs;
        private MainChapterCfg curLevelCfg;
        private int curLevelId;
        private int refreshVersion;
        private int routeRefreshVersion;
        private const int PriorityLoadRange = 5;


        public override void Init()
        {
            base.Init();
            Progress1.Init();
            Progress1.SetBaseUI(baseUI);
            Progress2.Init();
            Progress2.SetBaseUI(baseUI);
            Progress3.Init();
            Progress3.SetBaseUI(baseUI);
            preRewardsObj.Init();
            preRewardsObj.baseUI = baseUI;
            HangupRewardObj.SetBaseUI(baseUI);
            HangupRewardObj.Init();
            AdaptUI();
        }

        private void AdaptUI()
        {
            var scrollRect = e_uscroll.GetComponent<ScrollRect>();
            var rectScroll = e_uscroll.GetComponent<RectTransform>();
            var rectViewPort = scrollRect.viewport;
            rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
            rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y));
        }

        public override void Refresh()
        {
            var sortObjHelper = GetComponent<UISortObjHelper>();
            sortObjHelper?.SortObjList(baseUI.BaseCanvas.sortingOrder);
            HangupRewardObj.Refresh();
            RefreshTexts();
        }

        public override void RefreshContent()
        {
            int version = ++refreshVersion;
            HangupRewardObj.RefreshContent();
            RefreshChapterBox();
            curLevelId = 0;
            SetAdventureContentVisible(false);
            e_chapterBgImg.color = new Color(255, 255, 255, 0);
            e_backTopBgImg.color = new Color(255, 255, 255, 0);
            e_backBottomBgImg.color = new Color(255, 255, 255, 0);
            int chapter = DataCenter.AdventureData.CurChapter;
            levelCfgs = DataCenter.AdventureData.GetChapterConfigs(chapter);
            curLevelCfg = DataCenter.AdventureData.GetCurLevelCfg();
            if (GameUtils.IsNull(levelCfgs) || levelCfgs.Count <= 0)
            {
                return;
            }

            LocateToCurLevel();
            RefreshBg(version);
            RefreshBanner(version);
            ShowRoute(version);
        }

        private void RefreshTexts()
        {
            e_challengeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText1);
        }

        private void SetAdventureContentVisible(bool visible)
        {
            e_chapterBgImg.gameObject.SetActive(visible);
            e_frontBgImg.gameObject.SetActive(visible);
            e_bannerNodeRtf.gameObject.SetActive(visible);
            e_routeNodeRtf.gameObject.SetActive(visible);
        }

        private void LocateToCurLevel()
        {
            // if (curLevelCfg == null || GameUtils.IsNull(curLevelCfg.Coordinate) || curLevelCfg.Coordinate.Count < 2)
            // {
            //     return;
            // }

            curLevelId = curLevelCfg.Id;
            Canvas.ForceUpdateCanvases();

            RectTransform content = e_uscroll.content;
            RectTransform viewport = e_uscroll.viewport;
            // Vector3 levelWorldPosition = e_bannerNodeRtf.TransformPoint(new Vector3(curLevelCfg.Coordinate[0], curLevelCfg.Coordinate[1]));
            // Vector3 levelViewportPosition = viewport.InverseTransformPoint(levelWorldPosition);
            //
            // float offsetY = viewport.rect.center.y - levelViewportPosition.y;
            // float maxScrollY = Mathf.Max(0f, content.rect.height - viewport.rect.height);
            // Vector2 contentPosition = content.anchoredPosition;
            // contentPosition.y = Mathf.Clamp(contentPosition.y + offsetY, 0f, maxScrollY);

            e_uscroll.StopMovement();
            // content.anchoredPosition = contentPosition;
        }

        private int GetCurLevelIndex(List<MainChapterCfg> configs)
        {
            if (GameUtils.IsNull(configs) || configs.Count <= 0)
            {
                return 0;
            }

            int curLevel = DataCenter.AdventureData.CurLevel;
            for (int i = 0; i < configs.Count; i++)
            {
                if (configs[i].Id == curLevel)
                {
                    return i;
                }
            }

            return 0;
        }

        private void GetPriorityLoadRange(List<MainChapterCfg> configs, out int startIndex, out int endIndex)
        {
            if (GameUtils.IsNull(configs) || configs.Count <= 0)
            {
                startIndex = 0;
                endIndex = -1;
                return;
            }

            int curIndex = GetCurLevelIndex(configs);
            startIndex = Math.Max(0, curIndex - PriorityLoadRange);
            endIndex = Math.Min(configs.Count - 1, curIndex + PriorityLoadRange);
        }

        private async Task<bool> DelayLoadRestOneFrame(int version)
        {
            var taskCompletionSource = new TaskCompletionSource<bool>();
            RETime.Instance.AddDelayOneFrame(() => taskCompletionSource.TrySetResult(true));
            await taskCompletionSource.Task;
            return version == refreshVersion;
        }

        private void RefreshBg(int version)
        {
            e_chapterBgImg.gameObject.SetActive(false);
            e_frontBgImg.gameObject.SetActive(false);

            var cfg = levelCfgs[0];
            // string path = string.Format(GameConst.LevelBgSpriteName, cfg.Map_2);
            // baseUI.LoadAssetAsync(path, (Sprite sp) =>
            // {
            //     if (version != refreshVersion)
            //     {
            //         return;
            //     }
            //
            //     e_chapterBgImg.sprite = sp;
            //     e_chapterBgImg.color = new Color(255, 255, 255, 255);
            //     e_chapterBgImg.SetNativeSize();
            //     e_uscroll.content.sizeDelta = e_chapterBgImg.rectTransform.sizeDelta;
            //     LocateToCurLevel();
            //     e_chapterBgImg.gameObject.SetActive(true);
            // });

            // string pathFront = string.Format(GameConst.LevelBgSpriteName, cfg.Map_1);
            // baseUI.LoadAssetAsync(pathFront, (Sprite sp) =>
            // {
            //     if (version != refreshVersion)
            //     {
            //         return;
            //     }
            //
            //     e_frontBgImg.sprite = sp;
            //     e_frontBgImg.SetNativeSize();
            //     e_frontBgImg.gameObject.SetActive(true);
            // });

            // ColorUtility.TryParseHtmlString(cfg.Color[0], out var topColor);
            // ColorUtility.TryParseHtmlString(cfg.Color[1], out var bottomColor);
            // e_backTopBgImg.color = topColor;
            // e_backBottomBgImg.color = bottomColor;
        }


        private async void RefreshBanner(int version)
        {
            e_bannerNodeRtf.gameObject.SetActive(false);

            if (GameUtils.IsNull(bannerPool))
            {
                bannerPool = new List<AdventureBannerObj>();
            }

            RecycleAllBanners();
            var configs = levelCfgs;

            GetPriorityLoadRange(configs, out int startIndex, out int endIndex);
            if (!await RefreshBannerRange(configs, startIndex, endIndex, version))
            {
                return;
            }

            if (version != refreshVersion)
            {
                return;
            }

            LocateToCurLevel();
            e_chapterBgImg.gameObject.SetActive(true);
            e_bannerNodeRtf.gameObject.SetActive(true);

            if (!await DelayLoadRestOneFrame(version))
            {
                return;
            }

            if (!await RefreshBannerRange(configs, endIndex + 1, configs.Count - 1, version))
            {
                return;
            }

            await RefreshBannerRange(configs, 0, startIndex - 1, version);
        }

        private async Task<bool> RefreshBannerRange(List<MainChapterCfg> configs, int startIndex, int endIndex, int version)
        {
            if (startIndex > endIndex)
            {
                return true;
            }

            for (int i = endIndex; i >= startIndex; i--)
            {
                if (version != refreshVersion)
                {
                    return false;
                }

                var obj = await GetBannerObj();
                if (obj == null)
                {
                    RELog.LogError("Adventure banner object load failed.");
                    return false;
                }

                if (version != refreshVersion)
                {
                    obj.Recycle();
                    return false;
                }

                RefreshBannerObj(configs[i], obj);
            }

            return true;
        }

        private async Task<AdventureBannerObj> GetBannerObj()
        {
            for (int i = 0; i < bannerPool.Count; i++)
            {
                if (bannerPool[i] != null && bannerPool[i].IsFree)
                {
                    return bannerPool[i];
                }
            }

            var obj = await baseUI.LoadUIObject<AdventureBannerObj>("prefabs/ui/adventure/adventure_banner_obj.prefab", e_bannerNodeRtf);
            if (obj != null)
            {
                bannerPool.Add(obj);
            }

            return obj;
        }

        private void RecycleAllBanners()
        {
            for (int i = 0; i < bannerPool.Count; i++)
            {
                bannerPool[i]?.Recycle();
            }
        }

        private void RefreshBannerObj(MainChapterCfg data, AdventureBannerObj obj)
        {
            // obj.transform.localPosition = new Vector2(data.Coordinate[0], data.Coordinate[1]);
            obj.Refresh(data);

            if (data.Id == DataCenter.AdventureData.CurLevel)
            {
                curLevelCfg = data;
                LocateToCurLevel();
            }
        }

        public void ShowRoute()
        {
            ShowRoute(refreshVersion);
        }

        private async void ShowRoute(int version)
        {
            int routeVersion = ++routeRefreshVersion;
            e_routeNodeRtf.gameObject.SetActive(false);

            if (GameUtils.IsNull(routePool))
            {
                routePool = new List<AdventureRouteObj>();
            }

            RecycleAllRoutes();
            var configs = levelCfgs;

            GetPriorityLoadRange(configs, out int startIndex, out int endIndex);
            if (!await RefreshRouteRange(configs, startIndex, endIndex, version, routeVersion))
            {
                return;
            }

            if (version != refreshVersion || routeVersion != routeRefreshVersion)
            {
                return;
            }

            LocateToCurLevel();
            e_chapterBgImg.gameObject.SetActive(true);
            e_routeNodeRtf.gameObject.SetActive(true);

            if (!await DelayLoadRestOneFrame(version) || routeVersion != routeRefreshVersion)
            {
                return;
            }

            if (!await RefreshRouteRange(configs, endIndex + 1, configs.Count - 1, version, routeVersion))
            {
                return;
            }

            await RefreshRouteRange(configs, 0, startIndex - 1, version, routeVersion);
        }

        private async Task<bool> RefreshRouteRange(List<MainChapterCfg> configs, int startIndex, int endIndex, int version, int routeVersion)
        {
            if (startIndex > endIndex)
            {
                return true;
            }

            int curLevel = DataCenter.AdventureData.CurLevel;

            for (int i = startIndex; i <= endIndex; i++)
            {
                if (version != refreshVersion || routeVersion != routeRefreshVersion)
                {
                    return false;
                }

                var config = configs[i];

                bool notPassed = curLevel <= config.Id;
                if (notPassed) continue;
                //
                // string route = config.Route;
                // if (string.IsNullOrEmpty(route)) continue;
                //
                // var routePos = config.RouteCoordinate;
                // if (routePos == null || routePos.Count < 2) continue;
                //
                // var routeObj = await GetRouteObj();
                // if (routeObj == null)
                // {
                //     RELog.LogError("Adventure route object load failed.");
                //     return false;
                // }

                // if (version != refreshVersion || routeVersion != routeRefreshVersion)
                // {
                //     routeObj.Recycle();
                //     return false;
                // }
                //
                // routeObj.Refresh(config, notPassed);
            }

            return true;
        }

        private async Task<AdventureRouteObj> GetRouteObj()
        {
            for (int i = 0; i < routePool.Count; i++)
            {
                if (routePool[i] != null && routePool[i].IsFree)
                {
                    return routePool[i];
                }
            }

            var obj = await baseUI.LoadUIObject<AdventureRouteObj>("prefabs/ui/adventure/adventure_route_obj.prefab", e_routeNodeRtf);
            if (obj != null)
            {
                routePool.Add(obj);
            }

            return obj;
        }

        private void RecycleAllRoutes()
        {
            for (int i = 0; i < routePool.Count; i++)
            {
                routePool[i]?.Recycle();
            }
        }





        // 冒险宝箱
        public void RefreshChapterBox()
        {
            var adventureData = DataCenter.AdventureData;
            // var passLevel = adventureData.PassLevel;
            var curLevel = adventureData.CurLevel;
            // passLevel = passLevel == 0 ? 101 : passLevel;
            var stageRewardDic = adventureData.StageRewardDic;
            var claimedSet = new HashSet<int>(adventureData.StageRewardLevelIds);

            // var chapter = ConfigCenter.MainChapterCfgColl.GetDataById(passLevel);
            // var chapterName = chapter != null ? chapter.ChapterName : string.Empty;

            int idx = DataCenter.AdventureData.PassLevel + 1;
            if (DataCenter.AdventureData.IsCurChapterLastLevel(DataCenter.AdventureData.PassLevel) || DataCenter.AdventureData.PassLevel % 100 == 1)
                idx = DataCenter.AdventureData.PassLevel;

            // 全部有宝箱的关卡（不限制是否已通关），用于全局排序。
            var allRewardLevels = new List<int>();
            foreach (var pair in stageRewardDic)
            {
                if (pair.Value != null && pair.Value.Count > 0)
                {
                    allRewardLevels.Add(pair.Key);
                }
            }

            allRewardLevels.Sort();

            // 统计所有可以领取的宝箱（已通关且未领取）
            canRewardBox = new List<int>();
            foreach (var levelId in allRewardLevels)
            {
                if (curLevel > levelId && !claimedSet.Contains(levelId))
                {
                    canRewardBox.Add(levelId);
                }
            }

            // ===== 新规则 =====
            // 1. 三个宝箱始终显示同一章节
            // 2. 该章节是最后一个可领取的宝箱所在的章节
            // 3. 先按未领取区间定位，再保证三个宝箱严格递增，最后一个固定为章节末尾

            // 确定章节：最后一个可领取宝箱所在的章节
            int targetChapter = 0;
            if (canRewardBox.Count > 0)
            {
                // 获取最后一个可领取宝箱的章节
                int lastClaimableLevel = canRewardBox[canRewardBox.Count - 1];
                targetChapter = adventureData.GetChapterIdByLevelId(lastClaimableLevel);
            }
            else
            {
                // 如果没有可领取的，则选择当前章节
                targetChapter = adventureData.GetChapterIdByLevelId(curLevel);
            }

            // 获取该章节内所有有宝箱的关卡
            var chapterRewardLevels = new List<int>();
            foreach (var levelId in allRewardLevels)
            {
                if (adventureData.GetChapterIdByLevelId(levelId) == targetChapter)
                {
                    chapterRewardLevels.Add(levelId);
                }
            }

            chapterRewardLevels.Sort();

            int reward1Id = 0;
            int reward2Id = 0;
            int reward3Id = 0;

            if (chapterRewardLevels.Count > 0)
            {
                // 找到本章节第一个未领取的宝箱位置；如果都已领取，则视为落在末尾之后
                int firstUnclaimedIndex = chapterRewardLevels.Count;
                for (int i = 0; i < chapterRewardLevels.Count; i++)
                {
                    if (!claimedSet.Contains(chapterRewardLevels[i]))
                    {
                        firstUnclaimedIndex = i;
                        break;
                    }
                }

                if (chapterRewardLevels.Count >= 3)
                {
                    // 优先从未领取区间开始；但如果这样会让第3个不是章节末尾，则整体向后贴齐末尾
                    int startIndex = Math.Min(firstUnclaimedIndex, chapterRewardLevels.Count - 3);
                    reward1Id = chapterRewardLevels[startIndex];
                    reward2Id = chapterRewardLevels[startIndex + 1];
                    reward3Id = chapterRewardLevels[chapterRewardLevels.Count - 1];
                }
                else if (chapterRewardLevels.Count == 2)
                {
                    reward1Id = chapterRewardLevels[0];
                    reward2Id = chapterRewardLevels[1];
                    reward3Id = chapterRewardLevels[1];
                }
                else
                {
                    reward1Id = chapterRewardLevels[0];
                    reward2Id = chapterRewardLevels[0];
                    reward3Id = chapterRewardLevels[0];
                }
            }

            // 计算每个宝箱是否"可领取且未领取"
            bool canClaimReward1 = reward1Id > 0 && curLevel > reward1Id && !claimedSet.Contains(reward1Id);
            bool canClaimReward2 = reward2Id > 0 && curLevel > reward2Id && !claimedSet.Contains(reward2Id);
            bool canClaimReward3 = reward3Id > 0 && curLevel > reward3Id && !claimedSet.Contains(reward3Id);

            bool isClaimedReward1 = reward1Id > 0 && claimedSet.Contains(reward1Id);
            bool isClaimedReward2 = reward2Id > 0 && claimedSet.Contains(reward2Id);
            bool isClaimedReward3 = reward3Id > 0 && claimedSet.Contains(reward3Id);

            Progress1.Refresh(1, reward1Id, canClaimReward1, isClaimedReward1);
            Progress2.Refresh(2, reward2Id, canClaimReward2, isClaimedReward2);
            Progress3.Refresh(3, reward3Id, canClaimReward3, isClaimedReward3);

            // 进度条显示：第3个可领取优先满进度；否则第2个可领取显示半进度；否则第1个可领取显示进度。
            bool getAll = true;
            foreach (var allRewardLevel in allRewardLevels)
            {
                if (!claimedSet.Contains(allRewardLevel))
                {
                    getAll = false;
                }
            }
            if (canClaimReward3 || getAll || isClaimedReward3)
            {
                e_chapterProgressImg.fillAmount = 1f;
            }
            else if (canClaimReward2 || isClaimedReward2)
            {
                e_chapterProgressImg.fillAmount = 0.5f;
            }
            else
            {
                e_chapterProgressImg.fillAmount = 0f;
            }
        }

        public void OnClickChapterBox(int idx, int boxLevelId)
        {
            var offsetX = new Vector3(0.8f, 0, 0);
            switch (idx)
            {
                case 1:
                    e_showRewardsImg.transform.position = Progress1.transform.position + offsetX;
                    break;
                case 2:
                    e_showRewardsImg.transform.position = Progress2.transform.position + offsetX;
                    break;
                case 3:
                    e_showRewardsImg.transform.position = Progress3.transform.position + offsetX;
                    break;
            }

            e_showRewardsImg.gameObject.SetActive(true);
            // preRewardsObj.RefreshRewards(ConfigCenter.MainChapterCfgColl.GetDataById(boxLevelId).StageReward,
            //     center: true);
        }


        protected override void OnChallengeBtn()
        {
            int curLevel = DataCenter.AdventureData.CurLevel;

            if (curLevel <= DataCenter.AdventureData.PassLevel)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString("TODO:已通关"));
                return;
            }

            if (curLevel > DataCenter.AdventureData.CurLevel)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString("TOOD:请先通过前置关卡"));
                return;
            }


            //
            // EntityWorld world = BattleDataManager.Instance.GetWorld();
            // if (world == null || (!world.IsStart && world.FrameCount <= 0))
            // {
            //     Debug.Log(" waiting world start!!");
            //     return;
            // }

            // 打开布阵界面
            var atkForm = AdventureController.Instance.GetAtkForm(DataCenter.RoleData.CurHeroId);
            FormationUIData uiData = new FormationUIData(FormationUIType.Adventure, ArenaFormModeType.ATK_Mode);
            uiData.SelfFormInfo = atkForm;
            ArenaController.Instance.OpenArenaFormationUI(uiData);
        }


        protected override void OnShowRewardsCloseBtn()
        {
            e_showRewardsImg.gameObject.SetActive(false);
        }

        public override void InitEventListener()
        {
            HangupRewardObj.InitEventListener();
        }

        public override void RemoveEventListener()
        {
            HangupRewardObj.RemoveEventListener();
        }
    }
}
