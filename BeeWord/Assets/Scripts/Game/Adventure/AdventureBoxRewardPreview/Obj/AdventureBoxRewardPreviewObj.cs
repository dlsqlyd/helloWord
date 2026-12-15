using System.Collections.Generic;
using SP.Framework;
using Slot.Config;
using UnityEngine;
using UnityEngine.UI;
namespace Slot.Game
{
	public class AdventureBoxRewardPreviewObj : AdventureBoxRewardPreviewObjBase
	{
		// 当前预览奖励
		private readonly List<Reward> _rewardDatas = new List<Reward>(3);
		// 右侧布局初始位置
		private Vector2 _rightOriginPosition;
		// 左侧布局初始位置
		private Vector2 _leftOriginPosition;
		// 当前预览关卡ID
		private int _levelId;
		// 当前预览在根节点本地坐标系中的对齐偏移
		private Vector2 _alignOffset;

		// 当前奖励预览是否显示
		public bool IsVisible => gameObject.activeSelf;

		public override void Init()
		{
			base.Init();
			_rightOriginPosition = e_rightRtf.anchoredPosition;
			_leftOriginPosition = e_leftRtf.anchoredPosition;
			e_rightRtf.gameObject.SetActive(false);
			e_leftRtf.gameObject.SetActive(false);
			InitState();
			gameObject.SetActive(false);
		}

		// 切换指定关卡的奖励预览
		public bool Toggle(RectTransform anchorRtf, int levelId, IReadOnlyList<Reward> rewards, Vector2 offset = default)
		{
			if (IsVisible && _levelId == levelId)
			{
				Hide();
				return false;
			}

			return Show(anchorRtf, levelId, rewards, offset);
		}

		// 同步当前已显示奖励预览的位置与内容
		public void Sync(IReadOnlyList<MainChapterCfg> rewardLevels, IReadOnlyList<BoxRewardCellObj> rewardBoxes)
		{
			if (!IsVisible)
				return;

			if (rewardLevels == null || rewardBoxes == null)
			{
				Hide();
				return;
			}

			for (int i = 0; i < rewardLevels.Count; i++)
			{
				MainChapterCfg rewardLevel = rewardLevels[i];
				if (rewardLevel == null || rewardLevel.Id != _levelId)
					continue;

				if (i >= rewardBoxes.Count || rewardBoxes[i] == null)
				{
					Hide();
					return;
				}

				Show(rewardBoxes[i].transform as RectTransform, rewardLevel.Id, rewardLevel.AchieveReward, _alignOffset);
				return;
			}

			Hide();
		}

		// 隐藏并清理当前奖励预览状态
		public void Hide()
		{
			_levelId = 0;
			_alignOffset = Vector2.zero;
			_rewardDatas.Clear();
			e_rightRtf.gameObject.SetActive(false);
			e_leftRtf.gameObject.SetActive(false);
			SetObjActive(false);
		}

		public override void OnClose()
		{
			Hide();
			base.OnClose();
		}

		protected override void OnCloseBtn()
		{
			Hide();
		}

		// 显示指定关卡的奖励预览
		private bool Show(RectTransform anchorRtf, int levelId, IReadOnlyList<Reward> rewards, Vector2 offset)
		{
			if (anchorRtf == null || rewards == null || rewards.Count == 0)
			{
				Debug.LogError($"主线进度宝箱奖励预览参数无效 LevelId={levelId}", this);
				Hide();
				return false;
			}

			RectTransform rootRtf = transform as RectTransform;
			if (rootRtf == null || e_rightRtf == null || e_leftRtf == null ||
			    e_rightTipsRtf == null || e_leftTipsRtf == null ||
			    e_rightScroll == null || e_leftScroll == null)
			{
				Debug.LogError("主线进度宝箱奖励预览节点缺失", this);
				Hide();
				return false;
			}

			_levelId = levelId;
			_alignOffset = offset;
			_rewardDatas.Clear();
			for (int i = 0; i < rewards.Count; i++)
				_rewardDatas.Add(rewards[i]);

			e_rightRtf.anchoredPosition = _rightOriginPosition;
			e_leftRtf.anchoredPosition = _leftOriginPosition;

			Vector3 anchorCenter = anchorRtf.TransformPoint(anchorRtf.rect.center);
			float rightOverflow = GetHorizontalOverflow(rootRtf, e_rightRtf, e_rightTipsRtf, anchorCenter, offset.x);
			float leftOverflow = GetHorizontalOverflow(rootRtf, e_leftRtf, e_leftTipsRtf, anchorCenter, offset.x);
			bool useRightLayout = rightOverflow <= leftOverflow;
			RectTransform activePanel = useRightLayout ? e_rightRtf : e_leftRtf;
			RectTransform activeTips = useRightLayout ? e_rightTipsRtf : e_leftTipsRtf;
			REScrollRectBase activeScroll = useRightLayout ? e_rightScroll : e_leftScroll;

			e_rightRtf.gameObject.SetActive(useRightLayout);
			e_leftRtf.gameObject.SetActive(!useRightLayout);
			SetObjActive(true);
			AlignPanel(rootRtf, activePanel, activeTips, anchorCenter, offset);
			ScrollRect scrollRect = activeScroll.GetComponent<ScrollRect>();
			if (scrollRect == null || scrollRect.viewport == null || scrollRect.content == null)
			{
				Debug.LogError("主线进度宝箱奖励预览滚动节点缺失", this);
				Hide();
				return false;
			}

			scrollRect.enabled = _rewardDatas.Count > 3;
			activeScroll.ClearCacheData();
			activeScroll.RefillCells(_rewardDatas.Count);
			Vector2 contentPosition = scrollRect.content.anchoredPosition;
			contentPosition.x = 0f;
			scrollRect.content.anchoredPosition = contentPosition;
			return true;
		}

		// 计算面板对齐目标宝箱后的水平越界量
		private float GetHorizontalOverflow(RectTransform rootRtf, RectTransform panelRtf, RectTransform tipsRtf,
			Vector3 anchorCenter, float offsetX)
		{
			Vector3 localAnchorCenter = rootRtf.InverseTransformPoint(anchorCenter);
			// 面板直接挂在根节点下 按未缩放的矩形判断边界 避免首次打开动画缩放为零
			float panelX = localAnchorCenter.x - tipsRtf.localPosition.x - tipsRtf.rect.center.x + offsetX;
			float minX = panelX + panelRtf.rect.xMin;
			float maxX = panelX + panelRtf.rect.xMax;

			return Mathf.Max(0f, rootRtf.rect.xMin - minX) + Mathf.Max(0f, maxX - rootRtf.rect.xMax);
		}

		// 将选中布局的箭头中心对齐到目标宝箱中心
		private void AlignPanel(RectTransform rootRtf, RectTransform panelRtf, RectTransform tipsRtf, Vector3 anchorCenter, Vector2 offset)
		{
			Vector3 localAnchorCenter = rootRtf.InverseTransformPoint(anchorCenter);
			// 箭头是面板的直接子节点 使用本地坐标排除面板动画缩放的影响
			Vector3 localTipsCenter = panelRtf.localPosition + tipsRtf.localPosition + (Vector3)tipsRtf.rect.center;
			Vector2 panelPosition = panelRtf.anchoredPosition;
			panelPosition += new Vector2(localAnchorCenter.x - localTipsCenter.x, localAnchorCenter.y - localTipsCenter.y) + offset;
			panelRtf.anchoredPosition = panelPosition;
		}

		protected override void OnRightScrollInit(BaseCell baseCell)
		{
			InitRewardCell(baseCell);
		}

		protected override void OnRightScrollRefresh(int idx, BaseCell baseCell)
		{
			RefreshRewardCell(idx, baseCell);
		}

		protected override void OnLeftScrollInit(BaseCell baseCell)
		{
			InitRewardCell(baseCell);
		}

		protected override void OnLeftScrollRefresh(int idx, BaseCell baseCell)
		{
			RefreshRewardCell(idx, baseCell);
		}

		// 初始化奖励Cell
		private void InitRewardCell(BaseCell baseCell)
		{
			RewardCell rewardCell = baseCell as RewardCell;
			if (rewardCell == null)
			{
				return;
			}

			rewardCell.SetParentUI(baseUI);
			rewardCell.InitShowTipsClickListener();
		}

		// 刷新奖励Cell
		private void RefreshRewardCell(int idx, BaseCell baseCell)
		{
			if (idx < 0 || idx >= _rewardDatas.Count)
				return;

			RewardCell rewardCell = baseCell as RewardCell;
			if (rewardCell == null)
				return;

			rewardCell.Refresh(_rewardDatas[idx]);
			RefreshRewardCellPosition(rewardCell);
		}

		// 奖励数量不超过三个时居中，否则恢复左对齐
		private void RefreshRewardCellPosition(RewardCell rewardCell)
		{
			REScrollRectCommon scroll = rewardCell.scrollRectBase as REScrollRectCommon;
			if (scroll == null || scroll.cell == null) return;
			
			float cellWidth = scroll.cell.Width + scroll.spacing;
			float positionX = rewardCell.dataIndex * cellWidth;
			if (scroll.reverse)
				positionX = -positionX;

			if (_rewardDatas.Count <= 3)
			{
				ScrollRect scrollRect = scroll.GetComponent<ScrollRect>();
				if (scrollRect == null || scrollRect.viewport == null)
					return;

				float totalWidth = _rewardDatas.Count * cellWidth - scroll.spacing;
				float centerOffset = Mathf.Max(0f, (scrollRect.viewport.rect.width - totalWidth) * 0.5f);
				positionX += scroll.reverse ? -centerOffset : centerOffset;
			}

			rewardCell.CachedRectTransform.anchoredPosition = new Vector2(positionX, 0f);
		}
	}
}
