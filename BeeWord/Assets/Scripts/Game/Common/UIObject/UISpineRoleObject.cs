#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using Spine;
using SP.Base;
using Spine.Unity;
using SP.Framework;
using Slot.Config;
using System;
using Slot.Data;
using UnityEngine;

namespace Slot.Game
{
    public class UISpineRoleObject : UISpineObject
    {
        [SerializeField] private bool _useRoleShadowScale; // 预览阴影是否按模型类型设置X缩放
        [SerializeField] private float _heroShadowScaleX = 0.6f; // 英雄预览阴影的X缩放
        [SerializeField] private float _monsterShadowScaleX = 0.4f; // 怪物预览阴影的X缩放
        private string _spinePath; // 已请求的Spine数据路径 同路径复用
        private SkeletonDataAsset _skeletonDataAsset; // 已加载的Spine数据 换模型或销毁时释放
        private string _requestedSkin; // 最近请求的皮肤名
        private string _appliedSkin; // 已应用的皮肤名
        private int _loadGeneration; // 加载代际 用于丢弃过期回调
        private bool _showShadow; // 当前Spine加载完成后是否显示阴影

        public void ChangeSkin(string[] skinNames,int moutId = 0)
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
            skeletonGraphic.UpdateMesh();
        }

        // 按资源路径加载并应用Spine数据 同路径复用 换模型重载
        public void SetSpine(string skeletonPath, string skinName, bool showShadow = false)
        {
            if (string.IsNullOrEmpty(skeletonPath))
            {
                RELog.LogError("UISpineRoleObject SetSpine skeletonPath is empty");
                return;
            }

            if (skeletonGraphic == null)
            {
                RELog.LogError($"UISpineRoleObject skeletonGraphic未绑定 Path={skeletonPath}");
                return;
            }

            _requestedSkin = skinName;
            _showShadow = showShadow;
            RefreshShadowScale(skeletonPath);
            if (_spinePath == skeletonPath)
            {
                // 加载中直接返回 回调按最新皮肤应用
                if (_skeletonDataAsset == null)
                    return;

                SetSpineActive(true);
                ApplySkin(skinName);
                return;
            }

            // 换模型先隐藏
            SetSpineActive(false);
            _spinePath = skeletonPath;
            _appliedSkin = null;
            int generation = ++_loadGeneration;
            ManagerCenter.ResMgr.LoadAssetAsync<SkeletonDataAsset>(skeletonPath, (skeletonDataAsset) =>
            {
                if (generation != _loadGeneration)
                {
                    // 过期回调必须释放句柄
                    if (skeletonDataAsset != null)
                        ManagerCenter.ResMgr.Release(skeletonDataAsset);
                    return;
                }

                if (skeletonDataAsset == null)
                {
                    // 失败后清空路径 便于重试
                    _spinePath = null;
                    RELog.LogError($"UISpineRoleObject Spine数据加载失败 Path={skeletonPath}");
                    return;
                }

                ReleaseSpineData();
                _skeletonDataAsset = skeletonDataAsset;
                try
                {
                    skeletonGraphic.skeletonDataAsset = skeletonDataAsset;
                    skeletonGraphic.Initialize(true);
                    SetSpineActive(true);
                    ApplySkin(_requestedSkin);
                }
                catch (Exception exception)
                {
                    _spinePath = null;
                    SetSpineActive(false);
                    ReleaseSpineData();
                    RELog.LogError($"UISpineRoleObject Spine初始化失败 Path={skeletonPath}\n{exception}");
                }
            });
        }

        // 只改阴影X缩放 保留预制体的Y和Z 同模型复用时也应用当前设置
        private void RefreshShadowScale(string skeletonPath)
        {
            if (!_useRoleShadowScale)
                return;
            if (shadow == null)
            {
                RELog.LogError($"UISpineRoleObject Shadow未绑定 Path={skeletonPath}");
                return;
            }

            Vector3 shadowScale = shadow.transform.localScale;
            if (skeletonPath.StartsWith("Assets/GameRes/spines/monster/", StringComparison.Ordinal))
                shadowScale.x = _monsterShadowScaleX;
            else if (skeletonPath.StartsWith("Assets/GameRes/spines/hero/", StringComparison.Ordinal))
                shadowScale.x = _heroShadowScaleX;
            else
                return;
            shadow.transform.localScale = shadowScale;
        }

        private void ApplySkin(string skinName)
        {
            if (_appliedSkin == skinName)
                return;

            if (!string.IsNullOrEmpty(skinName) && skeletonGraphic.Skeleton != null)
                GameUtils.ChangeSpineSkin(skeletonGraphic, skinName);
            _appliedSkin = skinName;
        }

        private void SetSpineActive(bool active)
        {
            skeletonGraphic.gameObject.SetActive(active);
            if (active)
                SetShadowActive(_showShadow);
        }

        // 释放当前持有的Spine数据
        private void ReleaseSpineData()
        {
            _appliedSkin = null;
            if (_skeletonDataAsset == null)
                return;

            ManagerCenter.ResMgr.Release(_skeletonDataAsset);
            _skeletonDataAsset = null;
        }

        // 与SetSpine的加载成对
        private void OnDestroy()
        {
            _loadGeneration++;
            ReleaseSpineData();
        }

        //public void ChangeSkin(string[] skinNames)
        //{
        //    string[] skinDatas = new string[skinNames.Length];
        //    Array.Copy(skinNames, skinDatas, skinNames.Length);
        //    skeletonGraphic.SetSkins(skinDatas);
        //}

    }
}

#endif  // [disabled]
