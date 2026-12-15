using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Base;
using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{
	public class TitleMainUI : TitleMainUIBase
	{
        public static IReadOnlyList<TitleMainCfg> TitleConfigs = new List<TitleMainCfg>();
        public TitleInfoItemObj TitleInfoObj;
        public TitleScrollGroupObj ScrollGroupObj;
        private RectTransform customScrollContent;

        private readonly int maxPerCreateCellNum = 4;
        private int lastShowTitleType;

        private TitleDataHub dataHub => DataCenter.TitleData;
        private Dictionary<int, List<TitleMainCfg>> titleCfgDic;
        private List<TitleScrollGroupObj> groupObjs;
        private int refreshTitleGroupsScheduleId;
        private int nextBuildGroupIndex;
        private bool needLocateAfterRefreshTitleGroups;
        private int refreshActiveGroupCount;
        private Transform locateTitleTran;

        private int newTitleId; // 最新称号
        private int lastWearTitleId;

        public override void Init()
        {
            base.Init();
            TitleInfoObj.SetBaseUI(this);
            TitleInfoObj.Init();
            ScrollGroupObj.SetBaseUI(this);
            ScrollGroupObj.Init();
            ScrollGroupObj.gameObject.SetActive(false);
            customScrollContent = e_uscroll.content;
            groupObjs = new List<TitleScrollGroupObj> { ScrollGroupObj };
            titleCfgDic = new Dictionary<int, List<TitleMainCfg>>();
            var cfgs = ConfigCenter.TitleMainCfgColl.DataItems;
            for (int i = 0; i < cfgs.Count; i++)
            {
                var cfg = cfgs[i];
                int typ = cfg.TitleType;
                if (titleCfgDic.ContainsKey(typ))
                {
                    titleCfgDic[typ].Add(cfg);
                }
                else
                {
                    titleCfgDic.Add(typ, new List<TitleMainCfg>() { cfg });
                }
            }

            foreach (var item in titleCfgDic)
            {
                item.Value.Sort((a, b) => a.TitleSort.CompareTo(b.TitleSort));
            }
        }

        public override void Refresh()
        {
            RefreshLanguage();
            RefreshPanel();
            dataHub.SeenNewTitle();
        }

        private void RefreshPanel()
        {
            TitleConfigs = ConfigCenter.TitleMainCfgColl.DataItems;
            RefreshHeroInfo();
            RefreshCurTitleInfo();
            RefreshTitleGroups(true);
        }

        private void RefreshHeroInfo()
        {
            RefreshCurHeroTitle();
            GameUtils.LoadHeroSpine(this, DataCenter.RoleData.CurHeroId, e_spineNodeRtf);
        }

        private void RefreshCurHeroTitle()
        {
            e_titleNameTxt.text = GameUtils.GetTitleName(dataHub.CurTitle);
        }

        public void RefreshCurTitleInfo()
        {
            int wearTitleId = dataHub.CurTitle;
            e_noWearTitleGo.SetActive(wearTitleId <= 0);
            TitleInfoObj.gameObject.SetActive(wearTitleId > 0);
            if (wearTitleId > 0)
            {
                var cfg = ConfigCenter.TitleMainCfgColl.GetDataById(dataHub.CurTitle);
                TitleInfoObj.Refresh(cfg);
            }

            lastWearTitleId = wearTitleId;
        }

        public void RefreshLanguage()
        {
            e_noWearTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTitle23);
        }

        private void RefreshTitleGroups(bool needLocate = false)
        {
            StopRefreshTitleGroups();

            List<int> typs = GetSortedTitleTypes();
            newTitleId = dataHub.CurNewTitleId;
            lastShowTitleType = typs.Count > 0 ? typs[typs.Count - 1] : 0;
            nextBuildGroupIndex = 0;

            PrepareGroupObjs(typs);
            LayoutRebuilder.ForceRebuildLayoutImmediate(customScrollContent);

            if (typs.Count == 0)
            {
                if (needLocate)
                {
                    LocateTitle(null);
                }
                return;
            }

            needLocateAfterRefreshTitleGroups = needLocate;
            refreshActiveGroupCount = typs.Count;
            locateTitleTran = null;
            refreshTitleGroupsScheduleId = RETime.Instance.CreateSchedule(RefreshTitleGroupsStep, 0f, true);
            RefreshTitleGroupsStep();
        }

        private List<int> GetSortedTitleTypes()
        {
            List<int> typs = new List<int>();
            foreach (var item in titleCfgDic)
            {
                typs.Add(item.Key);
            }
            typs.Sort((a, b) => a.CompareTo(b));
            return typs;
        }

        private void PrepareGroupObjs(List<int> typs)
        {
            EnsureGroupObjCount(typs.Count);
            for (int i = 0; i < groupObjs.Count; i++)
            {
                bool active = i < typs.Count;
                var groupObj = groupObjs[i];
                groupObj.gameObject.SetActive(active);
                if (!active)
                {
                    continue;
                }

                int typ = typs[i];
                groupObj.PrepareRefresh(typ, titleCfgDic[typ], newTitleId);
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(customScrollContent);
        }

        private void EnsureGroupObjCount(int groupCount)
        {
            while (groupObjs.Count < groupCount)
            {
                groupObjs.Add(CloneGroupObj());
            }
        }

        private void RefreshTitleGroupsStep()
        {
            if (refreshActiveGroupCount <= 0 || IsAllTitleGroupsBuildCompleted())
            {
                CompleteRefreshTitleGroups();
                return;
            }

            int createdThisFrame = 0;
            int checkedGroupCount = 0;
            int batchSizePerGroup = Mathf.Max(1, maxPerCreateCellNum / Mathf.Max(1, refreshActiveGroupCount));
            while (createdThisFrame < maxPerCreateCellNum && checkedGroupCount < refreshActiveGroupCount)
            {
                int groupIndex = nextBuildGroupIndex % refreshActiveGroupCount;
                nextBuildGroupIndex = (groupIndex + 1) % refreshActiveGroupCount;
                checkedGroupCount++;
                TitleScrollGroupObj groupObj = groupObjs[groupIndex];
                if (groupObj.IsBuildCompleted)
                {
                    continue;
                }

                int remainCount = maxPerCreateCellNum - createdThisFrame;
                int createdCount = groupObj.BuildNextBatch(Mathf.Min(batchSizePerGroup, remainCount), ref locateTitleTran);
                createdThisFrame += createdCount;
            }

            if (createdThisFrame <= 0 || IsAllTitleGroupsBuildCompleted())
            {
                CompleteRefreshTitleGroups();
                return;
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(customScrollContent);
        }

        private bool IsAllTitleGroupsBuildCompleted()
        {
            for (int i = 0; i < refreshActiveGroupCount; i++)
            {
                if (!groupObjs[i].IsBuildCompleted)
                {
                    return false;
                }
            }

            return true;
        }

        private void StopRefreshTitleGroups()
        {
            if (refreshTitleGroupsScheduleId > 0)
            {
                RETime.Instance.UnSchedule(refreshTitleGroupsScheduleId);
                refreshTitleGroupsScheduleId = 0;
            }
        }

        private void CompleteRefreshTitleGroups()
        {
            StopRefreshTitleGroups();

            if (needLocateAfterRefreshTitleGroups)
            {
                LocateTitle(locateTitleTran);
            }

            needLocateAfterRefreshTitleGroups = false;
            refreshActiveGroupCount = 0;
            locateTitleTran = null;

            LayoutRebuilder.ForceRebuildLayoutImmediate(customScrollContent);
        }

        private TitleScrollGroupObj CloneGroupObj()
        {
            var cloneObj = GameObject.Instantiate<TitleScrollGroupObj>(ScrollGroupObj);
            cloneObj.transform.SetParent(customScrollContent);
            cloneObj.transform.localPosition = Vector3.zero;
            cloneObj.transform.localScale = Vector3.one;
            cloneObj.SetBaseUI(this);
            cloneObj.Init();
            return cloneObj;
        }


        private void LocateTitle(Transform targetTran)
        {
            if (targetTran == null)
            {
                e_uscroll.verticalNormalizedPosition = 1;
                return;
            }

            var targetRect = targetTran as RectTransform;
            var viewport = e_uscroll.viewport;
            var content = e_uscroll.content;
            if (targetRect == null || viewport == null || content == null)
            {
                return;
            }

            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(content);

            Bounds targetBounds = RectTransformUtility.CalculateRelativeRectTransformBounds(content, targetRect);
            float maxScrollY = Mathf.Max(0f, content.rect.height - viewport.rect.height);
            float targetTopOffset = -targetBounds.max.y;
            Vector2 anchoredPosition = content.anchoredPosition;
            anchoredPosition.y = Mathf.Clamp(targetTopOffset, 0f, maxScrollY);
            e_uscroll.StopMovement();
            content.anchoredPosition = anchoredPosition;
        }

        protected override void OnBackBtn()
        {
            CloseUI();
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWearTitle, HandleWearTitle);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspTitleSync, HandleTitleSync);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUnlockPath, HandleRspUnlockPath);
        }

        public override void RemoveEventListener()
        {
            StopRefreshTitleGroups();
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWearTitle, HandleWearTitle);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspTitleSync, HandleTitleSync);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUnlockPath, HandleRspUnlockPath);
        }

        private void HandleTimeTick()
        {
            if (groupObjs == null)
            {
                return;
            }

            for (int i = 0; i < groupObjs.Count; i++)
            {
                TitleScrollGroupObj groupObj = groupObjs[i];
                if (groupObj == null || !groupObj.gameObject.activeSelf)
                {
                    continue;
                }

                groupObj.UpdateTime();
            }
        }

        private void HandleWearTitle(IMessage message)
        {
            var data = message as RspWearTitle;
            if (data.Status != 0) return;

            int wearTitleId = data.Id;
            int oldWearTitleId = lastWearTitleId;
            if (oldWearTitleId > 0 && oldWearTitleId != wearTitleId)
            {
                RefreshWearTitleItem(oldWearTitleId, wearTitleId);
            }

            RefreshWearTitleItem(wearTitleId, wearTitleId);
            RefreshCurTitleInfo();
            RefreshCurHeroTitle();
        }

        private void RefreshWearTitleItem(int titleId, int wearTitleId)
        {
            if (groupObjs == null)
            {
                return;
            }

            for (int i = 0; i < groupObjs.Count; i++)
            {
                TitleScrollGroupObj groupObj = groupObjs[i];
                if (groupObj == null || !groupObj.gameObject.activeSelf)
                {
                    continue;
                }

                if (groupObj.RefreshTitleItemWearState(titleId, wearTitleId))
                {
                    LayoutRebuilder.ForceRebuildLayoutImmediate(customScrollContent);
                    return;
                }
            }
        }

        private void HandleTitleSync(IMessage message)
        {
            var data = message as RspTitleSync;
            if (data.Status != 0) return;
            RefreshTitleGroups();
        }

        private void HandleRspUnlockPath(IMessage message)
        {
            var data = message as RspUnlockPath;
            if (data.Status != 0) return;
            RefreshTitleGroups();
        }
    }
}
