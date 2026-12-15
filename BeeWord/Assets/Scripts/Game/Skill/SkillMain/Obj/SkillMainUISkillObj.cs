using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using System.Collections.Generic;
using Slot.Config;

namespace Slot.Game
{
	public class SkillMainUISkillObj : SkillMainUISkillObjBase
	{
		public GameObject ProgressGo;
		private SkillEntity curSkillEntity;
		private List<SkillEntity> skillEntitys;
		public GameObject levelUpEff;
		private RectMask2D viewportRect;
		private MaterialPropertyBlock materialPropertyBlock;
		private List<ParticleSystemRenderer> particleRenderers = new List<ParticleSystemRenderer>();
		private static readonly string ClipKeyword = "UNITY_UI_CLIP_RECT";
		private int lastSkillLv = -1;
		private List<MaskableGraphic> _maskableList;

        public override void Init()
        {
            base.Init();
        }

        public override void Refresh()
		{
		}

		protected override void OnSkillClickBtn()
		{
			SkillController.Instance.OpenSkillInfoUI(curSkillEntity, skillEntitys);
		}
		
		void Start()
		{
			// 1. 获取当前物体及其所有子物体中的 ParticleSystemRenderer
			particleRenderers.Clear();
			GetComponentsInChildren<ParticleSystemRenderer>(true, particleRenderers);
			_maskableList = new List<MaskableGraphic>();
			GetComponentsInChildren(false, _maskableList);

			// 2. 初始化 MaterialPropertyBlock
			if (materialPropertyBlock == null)
				materialPropertyBlock = new MaterialPropertyBlock();

			// 3. 如果视口可能移动（如在 ScrollView 中），需要监听其位置变化事件
			ScrollRect scrollRect = GetComponentInParent<ScrollRect>();
			if (scrollRect != null)
			{
				scrollRect.onValueChanged.AddListener((Vector2 vec) => { UpdateClipRect(); });
			}

			// 4. 初次计算并设置裁剪区域
			UpdateClipRect();
		}

		void UpdateClipRect()
		{
			// 确保视口和属性块都存在
			if (viewportRect == null)
				viewportRect = GetComponentInParent<RectMask2D>();

			// 5. 获取视口（Viewport）在世界空间中的四个角点坐标
			Vector3[] maskCorners = new Vector3[4];
			viewportRect?.rectTransform.GetWorldCorners(maskCorners);
			Vector4 Vector = new Vector4(maskCorners[0].x, maskCorners[0].y, maskCorners[2].x, maskCorners[2].y);
			foreach (var renderer in particleRenderers)
			{
				if (renderer != null)
				{
					materialPropertyBlock.Clear();
					renderer.material.EnableKeyword(ClipKeyword);
					renderer.GetPropertyBlock(materialPropertyBlock);
					// materialPropertyBlock.SetVector("_ClipRect", clipRect);
					// 如果你在Shader中使用了开关，比如 "_UseClipRect"，也需要在这里设置为 1
					// materialPropertyBlock.SetFloat("_UseClipRect", 1.0f);
					materialPropertyBlock.SetVector("_ClipRect", Vector);
					renderer.SetPropertyBlock(materialPropertyBlock);
				}
			}
			
			// if (null != _maskableList)
			// {
			// 	Rect rect = new Rect(maskCorners[0].x, maskCorners[0].y, maskCorners[2].x, maskCorners[2].y);
			// 	for (var j = 0; j < _maskableList.Count; ++j)
			// 	{
			// 		var maskable = _maskableList[j];
			// 		if (null != maskable && maskable != this)
			// 			maskable.SetClipRect(rect, true);
			// 	}
			// }
		}

		public void RefreshContent(SkillEntity skillEntity)
		{
			curSkillEntity = skillEntity;
			levelUpEff.gameObject.SetActive(false);
			SkillCfg cfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(skillEntity.skillGrowCfg.Skill1, skillEntity.GetSkillLv());
			baseUI.SetImageSprite(e_qualityBgImg, GameConst.ImageCommonQualityPath, string.Format("skill_quality_{0}", skillEntity.skillGrowCfg.Qlt));
			baseUI.SetImageSprite(e_typeBgImg, GameConst.ImageSkillPath, string.Format("skill_type_{0}", skillEntity.skillGrowCfg.Group));
			baseUI.SetImageSprite(e_iconImg, GameConst.IconSkillPath, cfg.SkillIcon);
			e_headImg.gameObject.SetActive(skillEntity.skillGrowCfg.HeroId > 0);
			e_headGray.SetActive(skillEntity.skillGrowCfg.HeroId > 0);
			if (skillEntity.IsMaxLevel())
			{
				e_levelUpImg.gameObject.SetActive(false);
				e_levelTxt.text = string.Format("Lv.{0}", skillEntity.SkillLv);
				e_progressValueTxt.text = "Max";
				e_progressValueImg.fillAmount = 1;
				ShowGrey(false);
            }
			else
			{
				e_levelUpImg.gameObject.SetActive(skillEntity.IsCanUpgrade());
				e_levelTxt.text = skillEntity.SkillLv > 0 ? string.Format("Lv.{0}", skillEntity.SkillLv) : "";
				e_progressValueTxt.text = string.Format("{0}/{1}", skillEntity.Num, skillEntity.GetUpgradeCost());
				e_progressValueImg.fillAmount = skillEntity.Num * 1f / skillEntity.GetUpgradeCost();
				ShowGrey(!skillEntity.IsUnlock() && skillEntity.Num <= 0);

            }

			if (lastSkillLv != -1 && lastSkillLv != skillEntity.SkillLv)
			{
				levelUpEff.gameObject.SetActive(true);
			}

			if (lastSkillLv != skillEntity.SkillLv)
			{
				lastSkillLv = skillEntity.SkillLv;
			}
		}

		public void SetSkillEntitys(List<SkillEntity> list)
		{
			skillEntitys = list;
		}

		public void ShowGrey(bool show)
		{
            e_greyGo.SetActive(show);
            e_greyGo2.SetActive(show);
        }

		public void ShowPreView(bool show)
		{
			ProgressGo.SetActive(show);
            e_levelUpImg.gameObject.SetActive(show && curSkillEntity.IsCanUpgrade());
        }

		public override void RefreshContent()
		{
			if (curSkillEntity == null)
				return;
			RefreshContent(curSkillEntity);
		}

		public void ShowHead(bool show)
		{
			e_headImg.gameObject.SetActive(show);
			e_headGray.SetActive(show);
        }
		
	}
}
