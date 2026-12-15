using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using SP.Base;
using System;
using Spine.Unity;

namespace Slot.Game
{
	public class BattleWinfailUI : BattleWinfailUIBase
	{
		public CommonRewardsObj UIPreRewardsObj;
		public ChapterTxtObj WinChapterTxtObj;
		public ChapterTxtObj FailChapterTxtObj;
		public List<RewardData> DropRewardDatas = new List<RewardData>();
		public GameObject content;
		private readonly int autoCloseTime = 10;
		private int curLevelId;
		private int waitingTime;
		private bool isWin;
		private bool needAutoClose;
		private SkeletonGraphic _resultSkeletonGraphic; // 结算动画的UI渲染组件

		public override void Init()
		{
			base.Init();
			UIPreRewardsObj.SetBaseUI(this);
			UIPreRewardsObj.Init();
        }

		public override void Refresh()
		{
            isWin = (bool)uiParams[0];
            int level = (int)uiParams[1];
            DropRewardDatas = (List<RewardData>)uiParams[2];
            waitingTime = (int)uiParams[3];
			curLevelId = level;
            e_winGo.SetActive(isWin);
			e_failGo.SetActive(!isWin);
			content.SetActive(true);
			ClearResultAnimation();
			if (isWin)
			{
				WinChapterTxtObj.SetObjActive(true);
				FailChapterTxtObj.SetObjActive(false);
				// PlayResultAnimation(e_winSpineRtf);
			}
			else
			{
				FailChapterTxtObj.SetObjActive(true);
				WinChapterTxtObj.SetObjActive(false);
				// 失败结算仅显示原有标题和奖励
				// PlayResultAnimation(e_failSpineRtf);
			}
			if (!isWin)
			{
				//int totalLv = DataCenter.AdventureData.GetChapterConfigs(DataCenter.AdventureData.BattleChapter).Count;
				//e_levelProgressTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText32), level % 100 - 1, totalLv) ;
			}
			RefreshScroll();
			RefreshLan();
			// bool isShow = DataCenter.AdventureData.BattleChapter > 1;
			// e_func1Btn.gameObject.SetActive(isShow);
			// e_func2Btn.gameObject.SetActive(isShow);
			// e_func3Btn.gameObject.SetActive(isShow);
			// e_failTipsTxt.gameObject.SetActive(isShow);
			e_func1Btn.gameObject.SetActive(false);
			e_func2Btn.gameObject.SetActive(false);
			e_func3Btn.gameObject.SetActive(false);
			e_failTipsTxt.gameObject.SetActive(false);

			needAutoClose = level > DataCenter.AdventureData.ConstAdventureAutoCloseLevel;
			RefreshAutoCloseTips();
			// 结算界面按胜负播放音效
			ManagerCenter.SoundMgr?.PlayEffect(isWin ? SoundEffectConst.UIBattleSuccess : SoundEffectConst.UIBattleFail);
		}

		private void PlayResultAnimation(RectTransform animationNode)
		{
			if (animationNode == null)
			{
				Debug.LogError($"战斗结算Spine节点未绑定 IsWin={isWin}", this);
				return;
			}

			try
			{
				RectTransform titleNode = animationNode.parent as RectTransform;
				if (titleNode == null)
					throw new InvalidOperationException("结算Spine缺少标题父节点");
				CanvasGroup titleGroup = titleNode.GetComponent<CanvasGroup>();
				if (titleGroup == null)
					throw new InvalidOperationException("结算标题父节点缺少CanvasGroup");
				// 开场标题由Spine表现 重开时恢复关闭动画留下的父节点姿势
				titleNode.localScale = Vector3.one;
				titleNode.anchoredPosition = Vector2.zero;
				titleGroup.alpha = 1f;

				SkeletonGraphic graphic = animationNode.GetComponentInChildren<SkeletonGraphic>(true);
				if (graphic == null)
					throw new InvalidOperationException("结算节点缺少SkeletonGraphic");
				graphic.Initialize(false);
				Spine.Animation openAnimation = graphic.SkeletonData?.FindAnimation("open");
				if (openAnimation == null || graphic.AnimationState == null ||
					graphic.SkeletonData.FindAnimation("loop") == null)
					throw new InvalidOperationException("Spine数据无效或缺少open/loop动画");

				_resultSkeletonGraphic = graphic;
				graphic.raycastTarget = false;
				// 缓存界面重开时复用嵌套Prefab 从首帧重播且不受战斗暂停影响
				graphic.UnscaledTime = true;
				graphic.timeScale = 1f;
				graphic.freeze = false;
				graphic.AnimationState.ClearTracks();
				graphic.Skeleton.SetToSetupPose();
				GameUtils.SetAnimation(graphic, "open", false);
				// 按open实际时长排队 避免默认混合时长让loop提前开始
				graphic.AnimationState.AddAnimation(0, "loop", true, openAnimation.Duration);
				animationNode.gameObject.SetActive(true);
				graphic.Update(0f);
				graphic.UpdateMesh();
			}
			catch (Exception exception)
			{
				ClearResultAnimation();
				Debug.LogError($"战斗结算动画播放失败 IsWin={isWin}\n{exception}", this);
			}
		}

		private void ClearResultAnimation()
		{
			if (_resultSkeletonGraphic != null)
			{
				_resultSkeletonGraphic.freeze = true;
				_resultSkeletonGraphic.AnimationState?.ClearTracks();
			}
			_resultSkeletonGraphic = null;
			if (e_winSpineRtf != null)
				e_winSpineRtf.gameObject.SetActive(false);
			if (e_failSpineRtf != null)
				e_failSpineRtf.gameObject.SetActive(false);
		}
		
		public override void InitEventListener()
		{
			DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTick);
		}

		public override void RemoveEventListener()
		{
			DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTick);
		}
		
		private void HandleTick()
		{
            waitingTime--;
			if (waitingTime < 0) return;

            RefreshAutoCloseTips();
            if (waitingTime <= 0 && needAutoClose)
                BattleUIController.Instance.CloseBattleWinfailUI();
        }
		
		private void RefreshLan()
		{
			Image title = isWin ? e_winTitleImg : e_failTitleImg;
			title.enabled = false;
			GameUtils.SetLanImage(this, title, isWin ? "battle_victory" : "battle_fail", image =>
			{				
				image.SetNativeSize();
				image.enabled = true;
			});
			WinChapterTxtObj.e_chapterTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapterTips11);
			FailChapterTxtObj.e_chapterTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapterTips12);
            e_failTipsTxt.text =  ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapterTips14);
			e_func1BtnTxt.text =  ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapterTips15);
			e_func2BtnTxt.text =  ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapterTips16);
			e_func3BtnTxt.text =  ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapterTips17);
			e_rewardTitleTxt.text =  ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapterTips7);
		}

		private void RefreshAutoCloseTips()
		{
			if (!needAutoClose)
			{
				e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText37);
                return;
			}

            e_tipsTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapterTips13), waitingTime);
        }

		private void RefreshScroll()
		{
			//DropRewardDatas = DataCenter.AdventureData.GetSortDropRewards();
			// e_scroll.RefillCells(DropRewardDatas.Count);
			if (DropRewardDatas != null)
				UIPreRewardsObj.RefreshRewards(DropRewardDatas);
		}

		public override void OnClose()
        {
			ClearResultAnimation();
            DataEvent.GuideContainer.TriggerEvent(GuideEventType.BattleExit, curLevelId, isWin);
        }

        protected override void OnCloseBtn()
        {
	        BattleUIController.Instance.CloseBattleWinfailUI();
        }
		
		protected override void OnFunc1Btn()
		{
			BattleController.Instance.BackMainScene(() =>
			{
				SkipController.Instance.SkipByGetWayCfgId(19);
			});
		}
		protected override void OnFunc2Btn()
		{
			BattleController.Instance.BackMainScene(() =>
			{
				SkipController.Instance.SkipByGetWayCfgId(6);
			});
		}
		protected override void OnFunc3Btn()
		{
			BattleController.Instance.BackMainScene(() =>
			{
				SkipController.Instance.SkipByGetWayCfgId(5);
			});
		}
    }
}
