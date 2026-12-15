using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;

namespace Slot.Game
{
	public class WeaponSummonResultUICell : WeaponSummonResultUICellBase
	{
        public RewardCell WeaponCell;

        private RectMask2D viewportRect;
        private static readonly string ClipKeyword = "UNITY_UI_CLIP_RECT";
        // 用于存储所有需要裁剪的粒子系统的渲染器
        private List<ParticleSystemRenderer> particleRenderers = new List<ParticleSystemRenderer>();
        // 用于高效地传递材质属性，避免创建新的材质实例
        private MaterialPropertyBlock materialPropertyBlock;

        public override void Init()
        {
            base.Init();
            WeaponCell.SetParentUI(baseUI);
            WeaponCell.InitShowTipsClickListener();
        }

        private void Start()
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

        public void Refresh(int rewardType, int rewardId, long rewardNum, bool isNew)
        {
            WeaponCell.Refresh(rewardType, rewardId, rewardNum);
            WeaponCell.ShowNewMark(isNew);
            WeaponCell.PlayHighQualityEffect(true);
        }

        void UpdateClipRect()
        {
            // 确保视口和属性块都存在
            if (viewportRect == null)
                viewportRect = GetComponentInParent<RectMask2D>();

            // 5. 获取视口（Viewport）在世界空间中的四个角点坐标
            Vector3[] maskCorners = new Vector3[4];
            viewportRect.rectTransform.GetWorldCorners(maskCorners);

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

    }
}
