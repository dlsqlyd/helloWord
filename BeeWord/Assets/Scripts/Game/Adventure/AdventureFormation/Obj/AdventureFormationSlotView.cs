using SP.Framework;
using BGame.Battle.Client;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

namespace Slot.Game
{
    public sealed class AdventureFormationSlotView : MonoBehaviour
    {
        // 城墙中的固定站位下标
        [SerializeField] private int _positionIndex;
        // 当前站位的品质背景
        [SerializeField] private SpriteRenderer _qualityBackground;
        // 品质一到五对应的背景资源
        [SerializeField] private Sprite[] _qualitySprites;
        // 当前站位的星级根节点
        [SerializeField] private Canvas _starCanvas;
        // 当前站位的星级数字
        [SerializeField] private TextMeshProUGUI _starText;
        
        // 当前站位的未解锁遮罩根节点
        [SerializeField] private Canvas lockCanvas;
        // 当前站位的解锁条件提示文本
        [SerializeField] private TextMeshProUGUI lockTxt;

        [SerializeField] private Transform slotTimeTrans;
        //占位瞬间显示特效
        [SerializeField] private ParticleSystem slotTimeEffect;
        //地块提示特效
        [SerializeField] private Transform slotTipsRtf;

        public int PositionIndex => _positionIndex;

        private void Awake()
        {
            // 整组落位特效独立排序 高于英雄和站位信息 避免被城墙父级排序组限制
            if (slotTimeTrans != null && slotTimeEffect != null)
            {
                var effectSortingGroup = slotTimeTrans.GetComponent<SortingGroup>();
                if (effectSortingGroup == null)
                    effectSortingGroup = slotTimeTrans.gameObject.AddComponent<SortingGroup>();
                effectSortingGroup.sortAtRoot = true;
                effectSortingGroup.sortingLayerID = 0;
                effectSortingGroup.sortingOrder = BattleObjectLayer.FormationInfoSortingOrder + 10;
            }
            else
                Debug.LogError($"布阵站位特效排序缺少slotTimeTrans或slotTimeEffect引用 Position={_positionIndex}", this);
            // 地块提示保持在品质背景上方 Canvas单独排序并保持在英雄下方
            if (slotTipsRtf != null)
            {
                var tipRenderer = slotTipsRtf.GetComponent<SpriteRenderer>();
                if (tipRenderer != null)
                    tipRenderer.sortingOrder = 2;
                else
                    Debug.LogError($"布阵站位slotTipsRtf缺少SpriteRenderer Position={_positionIndex}", this);
            }
            if (_starCanvas != null)
            {
                _starCanvas.sortingLayerID = 0;
                _starCanvas.sortingOrder = BattleObjectLayer.FormationInfoSortingOrder;
            }
            if (lockCanvas != null)
            {
                lockCanvas.sortingLayerID = 0;
                lockCanvas.sortingOrder = BattleObjectLayer.FormationInfoSortingOrder;
            }
            HideSlotTimeEffect();
            SetSlotTipsVisible(false);
        }

        private void OnDisable()
        {
            HideSlotTimeEffect();
            SetSlotTipsVisible(false);
        }

        // 拖动期间启用Prefab自带的循环动画 隐藏后停止提示
        public void SetSlotTipsVisible(bool visible)
        {
            if (slotTipsRtf == null)
            {
                if (visible)
                    Debug.LogError($"布阵站位缺少slotTipsRtf引用 Position={_positionIndex}", this);
                return;
            }

            if (slotTipsRtf.gameObject.activeSelf != visible)
                slotTipsRtf.gameObject.SetActive(visible);
        }

        // 落位成功后重播特效 避免刷新数据或再次打开城墙时误播
        public void PlaySlotTimeEffect()
        {
            if (!isActiveAndEnabled)
                return;
            if (slotTimeEffect == null)
            {
                Debug.LogError($"布阵站位缺少slotTimeEffect引用 Position={_positionIndex}", this);
                return;
            }

            try
            {
                slotTimeTrans.SetActive(true);
                slotTimeEffect.gameObject.SetActive(true);
                slotTimeEffect.Stop();
                slotTimeEffect.Clear();
                slotTimeEffect.Play();
            }
            catch (System.Exception exception)
            {
                HideSlotTimeEffect();
                Debug.LogError($"布阵站位slotTimeEffect播放异常 Position={_positionIndex}\n{exception}", this);
            }
        }

        // 初始化和隐藏时清理残留粒子 特效跟随城墙实例释放
        private void HideSlotTimeEffect()
        {
            if (slotTimeEffect == null)
                return;
            slotTimeEffect.gameObject.SetActive(false);
            slotTimeTrans.SetActive(false);
            slotTimeEffect.Stop();
            slotTimeEffect.Clear();
        }

        // 同步当前站位的解锁状态 未解锁时显示遮罩并按需显示解锁条件
        public void SetLocked(bool isLocked, string lockTips = null)
        {
            if (lockCanvas != null)
                lockCanvas.gameObject.SetActive(isLocked);
            if (lockTxt == null)
                return;

            bool showTips = isLocked && !string.IsNullOrEmpty(lockTips);
            lockTxt.gameObject.SetActive(showTips);
            if (showTips)
                lockTxt.text = lockTips;
        }

        // 隐藏空站位的英雄品质和星级信息
        public void SetEmpty()
        {
            HideSlotTimeEffect();
            if (_qualityBackground != null)
                _qualityBackground.gameObject.SetActive(false);
            if (_starCanvas != null)
                _starCanvas.gameObject.SetActive(false);
        }

        // 同步当前站位的英雄品质和星级信息
        public void SetData(int quality, int star)
        {
            int spriteIndex = quality - 1;
            if (_qualityBackground == null || _qualitySprites == null || spriteIndex < 0 || spriteIndex >= _qualitySprites.Length || _qualitySprites[spriteIndex] == null)
            {
                SetEmpty();
                Debug.LogError($"布阵站位品质资源无效 Position={_positionIndex} Quality={quality}", this);
                return;
            }

            _qualityBackground.sprite = _qualitySprites[spriteIndex];
            _qualityBackground.gameObject.SetActive(true);

            if (star <= 0)
            {
                if (_starCanvas != null)
                    _starCanvas.gameObject.SetActive(false);
                return;
            }

            if (_starCanvas == null || _starText == null)
            {
                Debug.LogError($"布阵站位星级绑定缺失 Position={_positionIndex}", this);
                return;
            }

            _starText.SetText("{0}", Mathf.Clamp(star, 1, 10));
            _starCanvas.gameObject.SetActive(true);
        }
    }
}
