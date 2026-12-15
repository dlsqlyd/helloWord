using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;

namespace Slot.Game
{
	using Qd.Proto;
	public class SkillSummonResultUICellObj : SkillSummonResultUICellObjBase
	{
		private SkillEntity CurSkillEntity;
		public List<GameObject> effects;
		private RectMask2D viewportRect;
        private static readonly string ClipKeyword = "UNITY_UI_CLIP_RECT";
	    // 用于存储所有需要裁剪的粒子系统的渲染器
	    private List<ParticleSystemRenderer> particleRenderers = new List<ParticleSystemRenderer>();
	    // 用于高效地传递材质属性，避免创建新的材质实例
	    private MaterialPropertyBlock materialPropertyBlock;

	    void Start()
	    {
	        // 1. 获取当前物体及其所有子物体中的 ParticleSystemRenderer
	        particleRenderers.Clear();
	        GetComponentsInChildren<ParticleSystemRenderer>(true, particleRenderers);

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
	        
	        // // 6. 将四个角点转换为屏幕空间或UI相机的坐标系下的坐标
	        // //    注意：这里假设 Canvas 的 Render Mode 为 Screen Space - Camera，并且已经正确设置了 Render Camera。
	        // //    如果情况不同，需要调整转换方式。
	        // Canvas canvas = GetComponentInParent<Canvas>();
	        // Camera uiCamera = canvas.worldCamera;
	        // if (uiCamera == null) return;
	        //
	        // Vector2 bottomLeft = uiCamera.WorldToScreenPoint(worldCorners[0]);
	        // Vector2 topRight = uiCamera.WorldToScreenPoint(worldCorners[2]);
	        //
	        // // 7. 构造裁剪矩形向量 (xMin, yMin, xMax, yMax)
	        // Vector4 clipRect = new Vector4(bottomLeft.x, bottomLeft.y, topRight.x, topRight.y);

	        // 8. 为所有粒子系统渲染器设置这个裁剪区域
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
	                materialPropertyBlock.SetVector("_ClipRect",
		                new Vector4(maskCorners[0].x, maskCorners[0].y, maskCorners[2].x, maskCorners[2].y));
	                renderer.SetPropertyBlock(materialPropertyBlock);
	            }
	        }
	    }
		public void Refresh(SkillPer skillPer)
		{
			SkillEntity skillEntity = DataCenter.SkillData.GetSkillEntity(skillPer.Id);
			CurSkillEntity = skillEntity;
			SkillCfg cfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(skillEntity.skillGrowCfg.Skill1, skillEntity.GetSkillLv());
			baseUI.SetImageSprite(e_qualityBgImg, GameConst.ImageCommonQualityPath, string.Format("skill_quality_{0}", skillEntity.skillGrowCfg.Qlt));
			baseUI.SetImageSprite(e_typeBgImg, GameConst.ImageSkillPath, string.Format("skill_type_{0}", skillEntity.skillGrowCfg.Group));
			SetImageSprite(e_IconImg, GameConst.IconSkillPath, cfg.SkillIcon);
			e_headBgImg.gameObject.SetActive(skillEntity.skillGrowCfg.HeroId > 0);
			e_numTxt.text = string.Format("X{0}", skillPer.Num);
			
			// Debug.LogError("----id = " + skillPer.Id + " / ---- level = " + skillPer.Lv + " / ----- num = " + skillPer.Num);
			if (skillEntity.skillGrowCfg.Qlt >= 2)
			{
				int index = skillEntity.skillGrowCfg.Qlt - 2;
				index = index > effects.Count - 1 ? effects.Count - 1 : index;
				for (int i = 0; i < effects.Count; i++)
				{
					effects[i].SetActive(i == index);
					// if (i == index)
					// {
					// 	var list = effects[i].transform.GetComponentsInChildren<ParticleSystem>();
					// 	foreach (var par in list)
					// 	{
					// 		par.Pause(true);
					// 		par.Play(true);
					// 	}
					// }
				}
			}
			else
			{
				for (int i = 0; i < effects.Count; i++)
				{
					effects[i].SetActive(false);
				}
			}
		}
		
		protected override void OnSkillClickBtn()
		{
			// SkillController.Instance.OpenSkillInfoUI(CurSkillEntity, null);
		}
		
		// public void RefreshContent(SkillEntity skillEntity)
		// {
		// 	curSkillEntity = skillEntity;
		
		// 	e_levelUpImg.gameObject.SetActive(skillEntity.IsCanUpgrade());
		// 	e_levelTxt.text = string.Format("Lv.{0}", skillEntity.GetSkillLv());
		// 	e_progressValueTxt.text = string.Format("{0}/{1}", skillEntity.Num, skillEntity.GetUpgradeCost());
		// 	e_progressValueImg.fillAmount = skillEntity.Num * 1f / skillEntity.GetUpgradeCost();
		// 	e_greyGo.SetActive(!skillEntity.IsUnlock());
		// }
	}
}
