using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{
    public class EquipStrengthenUI : EquipStrengthenUIBase, ICanvasElement
    {
        private const float UpgradeInterval = 0.2f;
        private EquipSlotObj _card; // 待强化的装备卡片
        private EquipSprites _sprites; // 强化预览与消耗图标
        private readonly List<EquipStrengthenUIAttrCell> _attrRows = new List<EquipStrengthenUIAttrCell>(); // 可复用的强化属性行
        private Vector2 _levelPreviewPosition; // 未满级时当前等级的原始位置
        private float _scrollOffset; // Canvas 重排前的属性列表阅读位置
        private GameObject[] _costSlots; // 金币和卷轴的消耗栏
        private Image[] _costIcons; // 材料图标
        private TextMeshProUGUI[] _costLabels; // 已有数量和所需数量
        private IReadOnlyList<Consume> _costs = System.Array.Empty<Consume>(); // 升一级的消耗
        private int _heroId; // 当前英雄 ID
        private long _pkId; // 待强化的装备 ID
        private long _pressedEquipId; // 按下强化按钮时选中的装备
        private bool _longUpgradeTriggered;

        public override void Init()
        {
            base.Init();
            _levelPreviewPosition = e_level2Txt.rectTransform.anchoredPosition;
            _sprites = new EquipSprites(this);
            _card = e_equip1Go.GetComponentInChildren<EquipSlotObj>(true);
            _card.SetBaseUI(this);
            _card.Init();
            _card.SetClick(_card.ShowEquipTips);
            e_attrUscroll.content.GetComponentsInChildren(true, _attrRows);
            _costSlots = new[] { e_consume1Go, e_consume2Go };
            _costIcons = new[] { e_icon1Img, e_icon2Img };
            _costLabels = new[] { e_numberTxt, e_amount2Txt };
            for (int i = 0; i < _costSlots.Length; i++)
            {
                int index = i;
                _costSlots[i].GetComponent<UIClickEvent>().AddClickListener(() => ShowItem(index));
            }
            e_btn3Btn.AddLongClickListener(OnLongUpgrade, UpgradeInterval, true);
            e_btn3Btn.AddTouchEventListener((state, x, y) =>
            {
                if (state == UITouchEventType.Down)
                {
                    _pressedEquipId = _pkId;
                    _longUpgradeTriggered = false;
                }
                else if (state == UITouchEventType.UpOutside || state == UITouchEventType.DragCancelUp)
                {
                    _pressedEquipId = 0;
                }
            });
        }

        public override void InitEventListener()
        {
            DataEvent.EquipContainer.AddListener(EquipEventType.EquipBagDataChanged, RefreshPanel);
            DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, RefreshCosts);
            Canvas.preWillRenderCanvases += RememberScrollOffset;
        }

        public override void RemoveEventListener()
        {
            DataEvent.EquipContainer.RemoveListener(EquipEventType.EquipBagDataChanged, RefreshPanel);
            DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, RefreshCosts);
            Canvas.preWillRenderCanvases -= RememberScrollOffset;
            CanvasUpdateRegistry.UnRegisterCanvasElementForRebuild(this);
            e_btn3Btn.ClearLongClickSId();
        }

        private void RememberScrollOffset()
        {
            _scrollOffset = e_attrUscroll.content.anchoredPosition.y;
            if (_scrollOffset > 0f)
                CanvasUpdateRegistry.TryRegisterCanvasElementForLayoutRebuild(this);
        }

        void ICanvasElement.Rebuild(CanvasUpdate executing) { }
        void ICanvasElement.GraphicUpdateComplete() { }
        bool ICanvasElement.IsDestroyed() => this == null;

        void ICanvasElement.LayoutComplete()
        {
            // 视口布局会重设 Content 的位置，在裁剪前恢复仍然可读的偏移
            if (_scrollOffset <= 0f || !e_attrUscroll.isActiveAndEnabled)
                return;
            var content = e_attrUscroll.content;
            var position = content.anchoredPosition;
            float maxOffset = Mathf.Max(0f, content.rect.height - e_attrUscroll.viewport.rect.height);
            float offset = Mathf.Clamp(_scrollOffset, 0f, maxOffset);
            if (position.y != offset)
            {
                position.y = offset;
                content.anchoredPosition = position;
            }
        }

        public override void OnClose()
        {
            _sprites.Clear();
        }

        public override void Refresh()
        {
            _heroId = (int)uiParams[0];
            e_attriTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip9);
            SelectEquip((long)uiParams[1]);
        }

        private void RefreshPanel()
        {
            var data = DataCenter.EquipData;
            var equip = data.GetEquip(_pkId);
            if (equip?.EquipCfg == null || data.GetEquippedHeroId(_pkId) != _heroId)
            {
                CloseUI();
                return;
            }

            _card.Refresh(equip);
            e_equipnameTxt.text = GameUtils.GetHeroEquipDisplayName(equip.EquipCfg);
            _sprites.Set(e_equipbgImg, GameConst.ImageCommonQualityPath, GameUtils.GetHeroDetailBgName(equip.Quality));
            RefreshAttrs(equip);
            RefreshButtons(equip.IsMaxLevel);
            _costs = equip.GetUpgradeConsume();
            RefreshCosts();
        }

        private void RefreshAttrs(EquipEntity equip)
        {
            int level = equip.StageLevel;
            bool max = equip.IsMaxLevel;
            RefreshLevel(level, max);

            var nextAttrs = max ? null : new EquipEntity(equip.CfgId, level + 1).GetBaseAttrs();
            RefreshAttrRows(equip.GetBaseAttrs(), nextAttrs);
        }

        private void RefreshLevel(int level, bool max)
        {
            // 满级时将当前等级水平移到等级条中心，切回未满级时恢复预览位置
            e_level2Txt.rectTransform.anchoredPosition = max
                ? new Vector2(0f, _levelPreviewPosition.y)
                : _levelPreviewPosition;
            const string levelFormat = "Lv.{0}";
            e_level2Txt.SetText(levelFormat, level);
            e_arrowImg.gameObject.SetActive(!max);
            e_level1Txt.gameObject.SetActive(!max);
            if (!max)
                e_level1Txt.SetText(levelFormat, level + 1);
        }

        private void RefreshAttrRows(IReadOnlyDictionary<int, long> attrs, IReadOnlyDictionary<int, long> nextAttrs)
        {
            e_attriGo.SetActive(attrs.Count > 0);
            int index = 0;
            foreach (var attr in attrs)
            {
                if (index == _attrRows.Count)
                    _attrRows.Add(Instantiate(_attrRows[0], _attrRows[0].transform.parent, false));

                var row = _attrRows[index++];
                row.gameObject.SetActive(true);
                long? nextValue = nextAttrs == null ? (long?)null : nextAttrs[attr.Key];
                row.Refresh(attr.Key, attr.Value, nextValue, _sprites);
            }
            for (int i = index; i < _attrRows.Count; i++)
                _attrRows[i].gameObject.SetActive(false);
        }

        private void RefreshButtons(bool max)
        {
            if (max)
            {
                e_btn3Btn.ClearLongClickSId();
            }

            e_btn3Btn.gameObject.SetActive(!max);
            e_btn1Txt.text = ConfigCenter.GetGlobalString(max ? GlobalLanguageId.ConfEquipTip15 : GlobalLanguageId.ConfEquipTip13);
            bool canPage = DataCenter.EquipData.GetAdjacentWornEquip(_heroId, _pkId, 1, true) != _pkId;
            e_arrow2Btn.gameObject.SetActive(canPage);
            e_arrow3Btn.gameObject.SetActive(canPage);
        }

        private void RefreshCosts(int changedItemId = 0)
        {
            for (int i = 0; i < _costSlots.Length; i++)
            {
                bool show = i < _costs.Count;
                _costSlots[i].SetActive(show);
                if (!show)
                {
                    continue;
                }
                var cost = _costs[i];
                if (changedItemId != 0 && cost.Id != changedItemId)
                {
                    continue;
                }
                long owned = DataCenter.BagData.GetItemNum(cost.Id);
                var item = ConfigCenter.ItemCfgColl.GetDataById(cost.Id);
                _sprites.Set(_costIcons[i], GameConst.IconItemPath, item.Icon);                
                string color = owned >= cost.Count ? "#51EC5C" : "#FF4242";
                _costLabels[i].text = $"<color={color}>{GameUtils.Num2Str(owned)}</color>/{GameUtils.Num2Str(cost.Count)}";
            }
        }

        private void ShowItem(int index)
        {
            CommonPopUIController.Instance.OpenIconTips(_costSlots[index].transform.position, _costs[index].Id);
        }

        private void OnDisable() => e_btn3Btn.ClearLongClickSId();

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus) e_btn3Btn.ClearLongClickSId();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) e_btn3Btn.ClearLongClickSId();
        }

        private void OnLongUpgrade()
        {
            _longUpgradeTriggered = true;
            if (_pressedEquipId != _pkId || ManagerCenter.UiMgr.GetTopUI() != this)
            {
                e_btn3Btn.ClearLongClickSId();
                return;
            }
            // 上次请求仍在等待回包时留到下一次长按回调再尝试
            if (!EquipController.Instance.TryUpgradeHeroEquip(_pkId) && !DataCenter.EquipData.HasPendingHeroEquipRequest)
            {
                e_btn3Btn.ClearLongClickSId();
            }
        }

        protected override void OnBtn3Btn()
        {
            if (!_longUpgradeTriggered && (_pressedEquipId == 0 || _pressedEquipId == _pkId))
            {
                EquipController.Instance.TryUpgradeHeroEquip(_pkId);
            }
            _longUpgradeTriggered = false;
            _pressedEquipId = 0;
        }

        private void Page(int offset)
        {
            SelectEquip(DataCenter.EquipData.GetAdjacentWornEquip(_heroId, _pkId, offset, true));
        }

        private void SelectEquip(long pkId)
        {
            // 满级会在按住时隐藏按钮，切换后恢复下一次按下并取消旧装备的长按
            e_btn3Btn.ClearLongClickSId();
            e_btn3Btn.SetTouchEnable(true);
            if (_pressedEquipId != 0)
                _longUpgradeTriggered = true;
            _pkId = pkId;
            uiParams[1] = _pkId;
            _scrollOffset = 0f;
            e_attrUscroll.StopMovement();
            e_attrUscroll.content.anchoredPosition = Vector2.zero;
            RefreshPanel();
        }

        protected override void OnArrow2Btn() => Page(-1);
        protected override void OnArrow3Btn() => Page(1);
        protected override void OnCloseBtn() => CloseUI();
    }
}
