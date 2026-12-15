using UnityEngine;
using System;
using System.CodeDom;
using System.Collections.Generic;
using Spine.Unity;
using Spine;
using SP.Base;

namespace SP.Framework
{
    public static partial class ExtensionMethod
    {
        public static T GetComponentStrict<T>(this GameObject gameObject) where T : Component
        {
            var result = gameObject.GetComponent<T>();
            if (!result)
            {
                result = gameObject.AddComponent<T>();
            }
            return result;
        }

        public static T GetComponentStrict<T>(this Component component) where T : Component
        {
            var result = component.GetComponent<T>();
            if (!result)
            {
                result = component.gameObject.AddComponent<T>();
            }
            return result;
        }

        public static void Clear(this Action action)
        {
            if (ReferenceEquals(null, action))
            {
                return;
            }

            var delegates = action.GetInvocationList();
            for (int i = 0; i < delegates.Length; i++)
            {
                action -= delegates[i] as Action;
            }
        }

        /// <summary>
        /// 显示隐藏所有的transform子类元素
        /// </summary>
        public static void SetShowChild(this Transform transform, bool show)
        {
            for (int i = 0; i < transform.childCount; i++)
            {
                transform.GetChild(i).gameObject.SetActive(show);
            }
        }

        /// <summary>
        /// 设置显示隐藏，判断是否已经设置了
        /// </summary>
        public static void CheckSetActive(this GameObject go, bool show)
        {
            if (go.activeSelf != show)
            {
                go.SetActive(show);
            }
        }

        /// <summary>
        /// 设置显示隐藏
        /// </summary> 
        public static void SetActive(this Transform tr, bool show)
        {
            if (tr == null)
                return;
            tr.gameObject.SetActive(show);
        }

        public static void SetActive(this UIClickEvent tr, bool show)
        {
            if (tr == null)
                return;
            tr.gameObject.SetActive(show);
        }

        /// <summary>
        /// 销毁所有子行
        /// </summary> 
        public static void DestroyChild(this Transform tr, BaseUI baseUI)
        {
            for (int i = 0; i < tr.childCount; i++)
            {
                GameObject obj = tr.GetChild(i).gameObject;
                baseUI.ReleaseGameObject(obj);
                GameObject.Destroy(obj);
            }
        }

        public static void DestroyChild(this Transform tr)
        {
            for (int i = 0; i < tr.childCount; i++)
            {
                GameObject obj = tr.GetChild(i).gameObject;
#if BEEWORD_DH_ONLINE
                DH.Asset.AssetsManager.ReleaseInstance(obj);
#else
                UnityEngine.Object.Destroy(obj);
#endif
                GameObject.Destroy(obj);
            }
        }

        /// <summary>
        /// 获取当前播放的动画时长, 0 is the base layer
        /// </summary> 
        public static float GetPlayTime(this Animator animator, int layer = 0)
        {
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(layer);
            float time = stateInfo.length;
            return time;
        }

        public static bool IsAnimatorName(this Animator animator, string name)
        {
            foreach (var param in animator.parameters)
            {
                if (param.name == name)
                    return true;
            }
            return false;
            // if(animator.runtimeAnimatorController != null && animator.runtimeAnimatorController.animationClips.Length > 0)
            // { 
            //     animator.runtimeAnimatorController as AnimatorController; 
            //     animator.runtimeAnimatorController.
            //     foreach(var clip in animator.runtimeAnimatorController.animationClips)
            //     {
            //         if(clip.name == name)
            //         {
            //             return true;
            //         }
            //     }
            // }
            // return false;
        }

        public static float GetAnimatorLength(this Animator animator, string name)
        {
            //动画片段时间长度
            float length = 1;
            if (animator == null || animator.runtimeAnimatorController == null)
                return length;
            AnimationClip[] clips = animator.runtimeAnimatorController.animationClips;
            foreach (AnimationClip clip in clips)
            {
                if (clip.name.Equals(name))
                {
                    length = clip.length;
                    break;
                }
            }
            return length;
        }

        /// <summary>
        /// 获取位置
        /// </summary> 
        public static Vector2 GetPosition(this List<int> ints)
        {
            if (ints == null)
                return Vector2.zero;
            return new Vector2(ints[0], ints[1]);
        }

        /// <summary>
        /// 设置皮肤
        /// </summary> 
        public static void SetSkins(this SkeletonMecanim skeletonMecanim, string[] skinNames)
        {
            var skeleton = skeletonMecanim.skeleton;
            var oldSkin = skeleton.Skin;
            var skeletonData = skeleton.Data;
            var mixAndMatchSkin = new Skin("custom");
            foreach (var name in skinNames)
            {
                var skin = skeletonData.FindSkin(name);
                if (skin != null)
                {
                    mixAndMatchSkin.AddSkin(skin);
                }
                else
                    RELog.LogWarning("dont have this skin name = " + name);
            }
            skeleton.SetSkin(mixAndMatchSkin);
            skeleton.SetSlotsToSetupPose();
            skeletonMecanim.Translator.Apply(skeleton);

        }

        public static void SetSkins(this SkeletonGraphic skeletonGraphic, string[] skinNames)
        {
            var skeleton = skeletonGraphic.Skeleton;
            var oldSkin = skeleton.Skin;
            var skeletonData = skeleton.Data;
            var mixAndMatchSkin = new Skin("custom");
            foreach (var name in skinNames)
            {
                var skin = skeletonData.FindSkin(name);
                if (skin != null)
                {
                    mixAndMatchSkin.AddSkin(skin);
                }
                else
                    RELog.LogWarning("dont have this skin name = " + name);
            }
            skeleton.SetSkin(mixAndMatchSkin);
            skeleton.SetSlotsToSetupPose();
            skeletonGraphic.AnimationState.Apply(skeleton);
            //skeletonGraphic.UpdateMesh();
        }


        /// <summary>
        /// 判断 target 是否至少有一部分在 viewport 的可视区域内。
        /// </summary>
        public static bool IsPartiallyVisibleInViewPort(this RectTransform target, RectTransform viewport)
        {
            // 获取 target 在 viewport 局部坐标系中的矩形边界
            Rect targetRect = GetLocalRectInViewport(target, viewport);
            // 获取 viewport 自身的矩形（局部坐标，通常 pivot 为 (0,0) 时 rect 即从 (0,0) 开始）
            Rect viewportRect = viewport.rect;

            // 如果 viewport 的 pivot 不是 (0,0)，则需要对 viewportRect 进行偏移
            // 但通常 ScrollView 的 Viewport 锚点设为左上角或左下角，这里做通用处理
            Vector2 viewportPivot = viewport.pivot;
            Rect viewportRectAligned = new Rect(
                -viewportPivot.x * viewportRect.width,
                -viewportPivot.y * viewportRect.height,
                viewportRect.width,
                viewportRect.height
            );

            return targetRect.Overlaps(viewportRectAligned);
        }

        /// <summary>
        /// 将 target 的四个世界角点转换到 viewport 的局部坐标系中，并返回包围矩形。
        /// </summary>
        private static Rect GetLocalRectInViewport(RectTransform target, RectTransform viewport)
        {
            Vector3[] worldCorners = new Vector3[4];
            target.GetWorldCorners(worldCorners);

            Matrix4x4 worldToLocal = viewport.worldToLocalMatrix;
            Vector2 min = Vector2.positiveInfinity;
            Vector2 max = Vector2.negativeInfinity;

            for (int i = 0; i < 4; i++)
            {
                Vector2 localPoint = worldToLocal.MultiplyPoint3x4(worldCorners[i]);
                min.x = Mathf.Min(min.x, localPoint.x);
                min.y = Mathf.Min(min.y, localPoint.y);
                max.x = Mathf.Max(max.x, localPoint.x);
                max.y = Mathf.Max(max.y, localPoint.y);
            }

            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        public static void PlayCustom(this UIEffect effect)
        {
            if (effect == null) return;
            effect.gameObject.SetActive(true);
            effect.Play();
        }

        public static void StopCustom(this UIEffect effect)
        {
            if (effect == null) return;
            effect.gameObject.SetActive(false);
            effect.Stop();
        }


    }
}