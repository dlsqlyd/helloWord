#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using Slot.Config;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using UnityEngine.EventSystems;
using DG.Tweening;

namespace Slot.Game
{
	public enum LevelRewardBoxState
	{
		Normal,
		CanGet,
		Get
	}
	public class BoxRewardCellObj : BoxRewardCellObjBase, IPointerClickHandler
	{
		private const float ClaimableShakeAngle = 7f; // 左右摆动角度
		private const float ClaimableShakeInterval = 0.65f; // 每轮摆动后的停顿时间

		// 按1至3档依次绑定三个嵌套宝箱光效
		[SerializeField] private UIEffect[] _boxRewardEffects;
		// 当前宝箱档位 用于显示恢复时选择对应光效
		private int _boxTier = 1;

		// 当前Cell对应的奖励关卡ID
		private int _levelId;
		// 当前Cell显示状态
		private LevelRewardBoxState _state;
		// 父Obj提供的点击回调
		private Action<BoxRewardCellObj, int, LevelRewardBoxState> _clickAction;
		// 可领取宝箱的循环摆动动画
		private Sequence _claimableShakeSequence;
		// 可领取宝箱节点的初始旋转
		private Vector3 _claimableOriginalEulerAngles;
		// 是否已经记录可领取宝箱节点的初始旋转
		private bool _hasClaimableOriginalRotation;

		public override void Init()
		{
			base.Init();
			if (e_boxStateNormalImg == null || e_boxStateCanGetImg == null || e_boxStateGetImg == null)
				Debug.LogError("进度宝箱状态Image未绑定 请检查Prefab生成结果", this);
			if (_boxRewardEffects == null || _boxRewardEffects.Length != 3)
				Debug.LogError("进度宝箱光效需按1至3档绑定三个UIEffect", this);
			if (_boxRewardEffects != null)
			{
				for (int i = 0; i < _boxRewardEffects.Length; i++)
				{
					if (_boxRewardEffects[i] == null)
						Debug.LogError($"进度宝箱光效未绑定 Tier={i + 1}", this);
				}
			}
			StopBoxRewardEffect();
		}

		// 设置稳定的父级点击回调
		public void SetClickAction(Action<BoxRewardCellObj, int, LevelRewardBoxState> clickAction)
		{
			_clickAction = clickAction;
		}

		// 刷新关卡标题与宝箱三态
		public void Refresh(MainChapterCfg levelCfg, LevelRewardBoxState state, int boxTier)
		{
			if (levelCfg == null)
			{
				_levelId = 0;
				_state = LevelRewardBoxState.Normal;
				StopClaimableShake();
				StopBoxRewardEffect();
				return;
			}

			StopClaimableShake();
			_levelId = levelCfg.Id;
			_state = state;
			if (boxTier < 1 || boxTier > 3)
				Debug.LogError($"进度宝箱档位超出资源范围 Tier={boxTier} LevelId={_levelId}", this);
			_boxTier = Mathf.Clamp(boxTier, 1, 3);
			RefreshBoxSprites(_boxTier);
			e_titleTxt.text = $"{levelCfg.Chapter}-{levelCfg.Stage}";
			e_boxStateNormalImg.gameObject.SetActive(state == LevelRewardBoxState.Normal);
			e_boxStateCanGetImg.gameObject.SetActive(state == LevelRewardBoxState.CanGet);
			e_boxStateGetImg.gameObject.SetActive(state == LevelRewardBoxState.Get);
			e_redPointGo.SetActive(state == LevelRewardBoxState.CanGet);

			if (state == LevelRewardBoxState.CanGet)
			{
				PlayClaimableShake();
				PlayBoxRewardEffect();
			}
			else
			{
				// 只在离开可领取态时停止 状态未变化时不打断正在播放的循环光效
				StopBoxRewardEffect();
			}
		}

		// 每档使用一组闭合与打开图片 可领取态复用闭合图片并保留摆动和光效
		private void RefreshBoxSprites(int boxTier)
		{
			if (baseUI == null)
			{
				Debug.LogError("进度宝箱未设置所属BaseUI 无法加载档位图片", this);
				return;
			}
			if (e_boxStateNormalImg == null || e_boxStateCanGetImg == null || e_boxStateGetImg == null)
				return;

			string closedSpriteName = $"adventure_box_{boxTier * 2 - 1}";
			string openedSpriteName = $"adventure_box_{boxTier * 2}";
			baseUI.SetImageSprite(e_boxStateNormalImg, GameConst.ImageAdventurePath, closedSpriteName);
			baseUI.SetImageSprite(e_boxStateCanGetImg, GameConst.ImageAdventurePath, closedSpriteName);
			baseUI.SetImageSprite(e_boxStateGetImg, GameConst.ImageAdventurePath, openedSpriteName);
		}

		public override void OnShow()
		{
			base.OnShow();
			if (_state == LevelRewardBoxState.CanGet)
			{
				PlayClaimableShake();
				PlayBoxRewardEffect();
			}
		}

		public override void OnHide()
		{
			StopClaimableShake();
			StopBoxRewardEffect();
			base.OnHide();
		}

		public override void OnClose()
		{
			StopClaimableShake();
			StopBoxRewardEffect();
			base.OnClose();
		}

		private void OnEnable()
		{
			if (_state == LevelRewardBoxState.CanGet)
			{
				PlayClaimableShake();
				PlayBoxRewardEffect();
			}
		}

		private void OnDisable()
		{
			StopClaimableShake();
			StopBoxRewardEffect();
		}

		// 播放可领取宝箱的左右衰减摆动
		private void PlayClaimableShake()
		{
			if (e_boxStateCanGetImg == null || !e_boxStateCanGetImg.gameObject.activeInHierarchy)
				return;
			if (_claimableShakeSequence != null && _claimableShakeSequence.IsActive())
				return;

			if (!_hasClaimableOriginalRotation)
			{
				_claimableOriginalEulerAngles = e_boxStateCanGetImg.transform.localEulerAngles;
				_hasClaimableOriginalRotation = true;
			}

			Vector3 leftRotation = _claimableOriginalEulerAngles + Vector3.forward * ClaimableShakeAngle;
			Vector3 rightRotation = _claimableOriginalEulerAngles - Vector3.forward * ClaimableShakeAngle;
			Vector3 leftSettleRotation = _claimableOriginalEulerAngles + Vector3.forward * (ClaimableShakeAngle * 0.55f);
			Vector3 rightSettleRotation = _claimableOriginalEulerAngles - Vector3.forward * (ClaimableShakeAngle * 0.55f);

			_claimableShakeSequence = DOTween.Sequence();
			_claimableShakeSequence.Append(e_boxStateCanGetImg.transform.DOLocalRotate(leftRotation, 0.08f).SetEase(Ease.OutQuad));
			_claimableShakeSequence.Append(e_boxStateCanGetImg.transform.DOLocalRotate(rightRotation, 0.12f).SetEase(Ease.InOutSine));
			_claimableShakeSequence.Append(e_boxStateCanGetImg.transform.DOLocalRotate(leftSettleRotation, 0.09f).SetEase(Ease.InOutSine));
			_claimableShakeSequence.Append(e_boxStateCanGetImg.transform.DOLocalRotate(rightSettleRotation, 0.09f).SetEase(Ease.InOutSine));
			_claimableShakeSequence.Append(e_boxStateCanGetImg.transform.DOLocalRotate(_claimableOriginalEulerAngles, 0.1f).SetEase(Ease.OutSine));
			_claimableShakeSequence.AppendInterval(ClaimableShakeInterval);
			_claimableShakeSequence.SetLoops(-1, LoopType.Restart);
			_claimableShakeSequence.SetLink(gameObject, LinkBehaviour.KillOnDestroy);
		}

		// 停止摆动并恢复节点初始旋转
		private void StopClaimableShake()
		{
			if (_claimableShakeSequence != null)
			{
				_claimableShakeSequence.Kill(false);
				_claimableShakeSequence = null;
			}

			if (_hasClaimableOriginalRotation && e_boxStateCanGetImg != null)
				e_boxStateCanGetImg.transform.localEulerAngles = _claimableOriginalEulerAngles;
		}
		
		private void PlayBoxRewardEffect()
		{
			if (_boxRewardEffects == null || !gameObject.activeInHierarchy)
				return;

			for (int i = 0; i < _boxRewardEffects.Length; i++)
			{
				UIEffect effect = _boxRewardEffects[i];
				if (effect == null)
					continue;

				if (i == _boxTier - 1)
				{
					effect.gameObject.SetActive(true);
					// 同档重复刷新不重启循环粒子 切档时关闭并清除其它光效
					effect.Play(false);
				}
				else
				{
					effect.Stop();
					effect.Clear();
					effect.gameObject.SetActive(false);
				}
			}
		}
		
		private void StopBoxRewardEffect()
		{
			if (_boxRewardEffects == null)
				return;

			for (int i = 0; i < _boxRewardEffects.Length; i++)
			{
				UIEffect effect = _boxRewardEffects[i];
				if (effect == null)
					continue;

				effect.Stop();
				effect.Clear();
				effect.gameObject.SetActive(false);
			}
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			if (_levelId <= 0)
				return;

			_clickAction?.Invoke(this, _levelId, _state);
		}
	}
}

#endif  // [disabled]
