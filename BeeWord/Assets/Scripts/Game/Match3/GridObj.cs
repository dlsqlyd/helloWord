using System.Collections;
using SP.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game.Match3
{
    // 管理单个棋盘格的品质底图与合成表现
    public sealed class GridObj : MonoBehaviour
    {
        // 合成高亮固定等待时间 不受粒子生命周期影响
        private const float HighlightDuration = 0.2f;

        // 当前格子的品质底图
        [SerializeField] private Image _backgroundImage;

        // 空格子的默认底图
        private Sprite _defaultSprite;

        // 合成高亮节点
        [SerializeField] private GameObject _effectObject;
        // 合成高亮的根粒子及其子粒子
        [SerializeField] private ParticleSystem _effectObjectEff;

        // 合成高亮已有的UIEffect排序组件
        private UIEffect _highlightEffect;

        // 按目标品质二到五依次绑定烟雾特效
        [SerializeField] private UIEffect[] _smokeEffects;

        // 当前正在播放的品质烟雾
        private UIEffect _activeSmokeEffect;

        // 当前高亮播放协程
        private Coroutine _highlightRoutine;

        // 当前烟雾隐藏协程
        private Coroutine _smokeRoutine;

        // 拒绝格子复用后的旧图片回调
        private int _qualityGeneration;

        // 当前格子的棋盘列坐标
        private int _x;

        // 当前格子的棋盘行坐标
        private int _y;

        // 高亮是否已经结束
        private bool _highlightComplete = true;

        // 棋盘等待所有匹配格的高亮结束
        public bool IsHighlightComplete => _highlightComplete;

        // 供棋盘诊断当前显示的品质图片
        public string QualitySpriteName => _backgroundImage != null && _backgroundImage.sprite != null
            ? _backgroundImage.sprite.name
            : "Null";

        // 创建时检查Prefab绑定 播放和清理直接复用序列化引用
        private void Awake()
        {
            // 兼容尚未保存新字段引用的Prefab 只在创建时查找一次
            if (_effectObjectEff == null && _effectObject != null)
                _effectObjectEff = _effectObject.GetComponentInChildren<ParticleSystem>(true);
            if (_effectObject == null || _effectObjectEff == null)
                Debug.LogError("Match3 Grid合成高亮节点或根粒子绑定缺失", this);
            if (_effectObject != null)
                _highlightEffect = _effectObject.GetComponent<UIEffect>();
            if (_highlightEffect == null)
                Debug.LogError("Match3 Grid合成高亮缺少UIEffect排序组件", this);

            if (_smokeEffects == null || _smokeEffects.Length < 4)
            {
                Debug.LogError("Match3 Grid烟雾序列化绑定需按品质二到五配置四项", this);
            }
            else
            {
                for (int i = 0; i < _smokeEffects.Length; i++)
                {
                    if (_smokeEffects[i] == null)
                        Debug.LogError($"Match3 Grid烟雾序列化绑定缺失 Quality={i + 2}", this);
                }
            }
            ResetEffects();
        }

        // 缓存逻辑坐标和默认底图
        public void Initialize(int x, int y)
        {
            _x = x;
            _y = y;
            if (_backgroundImage != null)
                _defaultSprite = _backgroundImage.sprite;

            ResetEffects();
        }

        // 当前棋子变化后刷新品质底图并拒绝迟到的图片回调
        public void RefreshQuality(GameSweet sweet, int quality, MainMatchUI resourceOwner)
        {
            int generation = ++_qualityGeneration;
            if (_backgroundImage == null)
                return;
            if (sweet == null || quality <= 0)
                return;

            // 品质一不显示底图 同时通过generation阻断旧品质图片回调
            if (quality == 1)
            {
                _backgroundImage.gameObject.SetActive(false);
                return;
            }

            if (resourceOwner == null)
            {
                Debug.LogError("Match3 Grid品质底图缺少MainMatchUI资源所有者", this);
                return;
            }

            int heroId = sweet.SweetHeroComponent != null ? sweet.SweetHeroComponent.HeroId : 0;
            resourceOwner.LoadMatchQualitySprite(quality, sprite =>
            {
                if (this == null || !isActiveAndEnabled || _backgroundImage == null
                                        || generation != _qualityGeneration
                                        || sweet == null
                                        || sweet.GetSweetsType != GameManager.SweetsType.Normal
                                        || sweet.SweetHeroComponent == null || sweet.SweetHeroComponent.HeroId != heroId
                                        || sweet.X != _x || sweet.Y != _y)
                    return;

                if (sprite == null)
                    return;

                _backgroundImage.sprite = sprite;
                _backgroundImage.color = Color.white;
                _backgroundImage.gameObject.SetActive(true);
            });
        }

        // 空格等待新棋子时保留底图 同时拒绝旧棋子的异步图片回调
        public void KeepCurrentImage()
        {
            _qualityGeneration++;
        }

        // 重建棋盘或障碍格时恢复初始底图
        public void RestoreDefault()
        {
            _qualityGeneration++;
            if (_backgroundImage != null)
            {
                _backgroundImage.sprite = _defaultSprite;
                _backgroundImage.gameObject.SetActive(true);
            }
        }

        // 每次合成从第一帧开始播放一次高亮
        public void PlayHighlight(int uiSortingOrder)
        {
            ResetEffects();
            if (!isActiveAndEnabled || _effectObject == null || _effectObjectEff == null)
                return;

            try
            {
                _highlightComplete = false;
                _effectObject.SetActive(true);
                if (_highlightEffect != null)
                {
                    // 使用界面最高特效档位 同时保留各粒子的相对排序
                    _highlightEffect.orderLevel = OrderLevel.Level7;
                    _highlightEffect.SetSortingOrderByObj(uiSortingOrder);
                }
                // 清除上次残留及激活时的自动播放 从头重播整组粒子
                _effectObjectEff.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                _effectObjectEff.Play(true);
                _highlightRoutine = StartCoroutine(PlayHighlightRoutine());
            }
            catch (System.Exception exception)
            {
                ResetEffects();
                Debug.LogException(exception, this);
            }
        }

        // 只控制合成等待 时间到后让粒子继续自行播放
        private IEnumerator PlayHighlightRoutine()
        {
            float elapsed = 0f;
            while (elapsed < HighlightDuration)
            {
                yield return null;
                elapsed += Time.deltaTime;
            }

            _highlightComplete = true;
            _highlightRoutine = null;
        }

        // 棋子清除后启动烟雾 完成时由格子自行隐藏
        public void ShowSmoke(int uiSortingOrder, int targetQuality)
        {
            HideSmoke();
            if (!isActiveAndEnabled)
                return;

            int effectIndex = targetQuality - 2;
            if (_smokeEffects == null || effectIndex < 0 || effectIndex >= _smokeEffects.Length)
            {
                Debug.LogError($"Match3 Grid烟雾不支持目标品质 Quality={targetQuality}", this);
                return;
            }

            _activeSmokeEffect = _smokeEffects[effectIndex];
            if (_activeSmokeEffect == null)
            {
                Debug.LogError($"Match3 Grid目标品质烟雾缺失 回退基础烟雾 Quality={targetQuality}", this);
                _activeSmokeEffect = _smokeEffects[0];
                if (_activeSmokeEffect == null)
                    return;
            }

            try
            {
                _activeSmokeEffect.gameObject.SetActive(true);
                _activeSmokeEffect.Init();
                if (_activeSmokeEffect.RootParticle == null)
                {
                    Debug.LogError("Match3 Grid烟雾UIEffect缺少根粒子", _activeSmokeEffect);
                    HideSmoke();
                    return;
                }

                // Grid由棋盘直接实例化 播放前按界面Canvas刷新粒子层级
                _activeSmokeEffect.SetSortingOrderByObj(uiSortingOrder);
                _activeSmokeEffect.Stop();
                _activeSmokeEffect.Clear();
                _activeSmokeEffect.Play();
                _smokeRoutine = StartCoroutine(HideSmokeWhenFinished());
            }
            catch (System.Exception exception)
            {
                HideSmoke();
                Debug.LogException(exception, this);
            }
        }

        // 等到发射结束且粒子全部消失
        private IEnumerator HideSmokeWhenFinished()
        {
            yield return null;
            while (_activeSmokeEffect != null && _activeSmokeEffect.RootParticle != null && _activeSmokeEffect.RootParticle.IsAlive(true))
                yield return null;

            if (_activeSmokeEffect != null)
                _activeSmokeEffect.gameObject.SetActive(false);
            _activeSmokeEffect = null;
            _smokeRoutine = null;
        }

        // 重开或再次合成时取消旧表现
        public void ResetEffects()
        {
            if (_highlightRoutine != null)
            {
                StopCoroutine(_highlightRoutine);
                _highlightRoutine = null;
            }

            _highlightComplete = true;
            if (_effectObjectEff != null)
                _effectObjectEff.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (_effectObject != null)
                _effectObject.SetActive(false);
            HideSmoke();
        }

        // 界面关闭时阻断图片回调与粒子协程
        private void OnDisable()
        {
            _qualityGeneration++;
            ResetEffects();
        }

        // 停止已有烟雾 防止同一格再次触发时叠加
        private void HideSmoke()
        {
            if (_smokeRoutine != null)
            {
                StopCoroutine(_smokeRoutine);
                _smokeRoutine = null;
            }

            if (_smokeEffects != null)
            {
                for (int i = 0; i < _smokeEffects.Length; i++)
                {
                    UIEffect effect = _smokeEffects[i];
                    if (effect == null)
                        continue;
                    effect.Stop();
                    effect.Clear();
                    effect.gameObject.SetActive(false);
                }
            }
            _activeSmokeEffect = null;
        }
    }
}
