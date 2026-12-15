using System.Collections.Generic;
using BGame.Battle;
using Slot.Config;
using Slot.Data;
using SP.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{
    public class EquipInfoUI : EquipInfoUIBase, ICanvasElement
    {
        private const int VisibleAffixRows = 6; // 参与弹窗占高的品质词条数
        private readonly List<long> _bagPage = new List<long>(); // 背包内可翻看的装备
        private EquipSlotObj _card; // 顶部装备卡片
        private EquipSprites _sprites; // 详情页图标
        private readonly List<EquipInfoUIAttrCell> _attrRows = new List<EquipInfoUIAttrCell>(); // 可复用的属性行
        private readonly List<EquipInfoUIAffixCell> _affixRows = new List<EquipInfoUIAffixCell>(); // 可复用的词条行
        private Vector2 _scrollOffsets; // Canvas 重排前两个列表的纵向阅读位置
        private int _heroId; // 当前英雄 ID
        private int _bagPart; // 打开详情时选的部位
        private long _pkId; // 正在查看的装备 ID
        private bool _worn; // 上次刷新时是否已穿戴

        public override void Init()
        {
            base.Init();
            _sprites = new EquipSprites(this);
            _card = e_equip1Go.GetComponentInChildren<EquipSlotObj>(true);
            _card.SetBaseUI(this);
            _card.Init();
            e_attrUscroll.content.GetComponentsInChildren(true, _attrRows);
            e_affixUscroll.content.GetComponentsInChildren(true, _affixRows);
            // 预制体中保留的预览行也按正式数据顺序复用
            for (int i = 0; i < _affixRows.Count; i++)
            {
                Transform parent = i < VisibleAffixRows ? e_affixCell.transform.parent : e_affixOverflowRtf;
                var row = _affixRows[i].transform;
                if (row.parent != parent)
                {
                    row.SetParent(parent, false);
                    row.SetSiblingIndex(i < VisibleAffixRows ? i : i - VisibleAffixRows);
                }
            }
        }

        public override void Refresh()
        {
            e_attriTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip9);
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip10);
            e_btn2Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip4);
            e_btn1Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip13);
            e_btn1Txt1.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip11);
            e_btn4Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip12);
            // 职业名称由右侧徽标单独显示
            e_recommendTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip8)?.Replace("{0}", string.Empty);
            if (uiParams.Length == 2)
            {
                // 奖励和展示卡只预览属性，不提供背包操作
                _pkId = 0;
                _worn = false;
                RefreshPanel(new EquipEntity((int)uiParams[0], (int)uiParams[1]));
                return;
            }

            _heroId = (int)uiParams[0];
            _pkId = (long)uiParams[1];
            _bagPart = (int)uiParams[2];
            _worn = DataCenter.EquipData.GetEquippedHeroId(_pkId) == _heroId;
            RefreshPanel(DataCenter.EquipData.GetEquip(_pkId));
        }

        public override void InitEventListener()
        {
            DataEvent.EquipContainer.AddListener(EquipEventType.EquipBagDataChanged, OnEquipChanged);
            DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, OnItemChanged);
            Canvas.preWillRenderCanvases += RememberScrollOffsets;
        }

        public override void RemoveEventListener()
        {
            DataEvent.EquipContainer.RemoveListener(EquipEventType.EquipBagDataChanged, OnEquipChanged);
            DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, OnItemChanged);
            Canvas.preWillRenderCanvases -= RememberScrollOffsets;
            CanvasUpdateRegistry.UnRegisterCanvasElementForRebuild(this);
        }

        private void RememberScrollOffsets()
        {
            _scrollOffsets.x = e_attrUscroll.content.anchoredPosition.y;
            _scrollOffsets.y = e_affixUscroll.content.anchoredPosition.y;
            if (_scrollOffsets.x > 0f || _scrollOffsets.y > 0f)
                CanvasUpdateRegistry.TryRegisterCanvasElementForLayoutRebuild(this);
        }

        void ICanvasElement.Rebuild(CanvasUpdate executing) { }
        void ICanvasElement.GraphicUpdateComplete() { }
        bool ICanvasElement.IsDestroyed() => this == null;

        void ICanvasElement.LayoutComplete()
        {
            // 原生布局已排完 Content，在 RectMask2D 裁剪之前恢复阅读位置
            RestoreScrollOffset(e_attrUscroll, _scrollOffsets.x);
            RestoreScrollOffset(e_affixUscroll, _scrollOffsets.y);
        }

        private void RestoreScrollOffset(ScrollRect scroll, float offset)
        {
            if (offset <= 0f || !scroll.isActiveAndEnabled)
                return;
            var content = scroll.content;
            var position = content.anchoredPosition;
            if (position.y == offset)
                return;
            position.y = Mathf.Clamp(offset, 0f, Mathf.Max(0f, content.rect.height - scroll.viewport.rect.height));
            content.anchoredPosition = position;
        }

        public override void OnClose()
        {
            _bagPage.Clear();
            _sprites.Clear();
        }

        private void OnEquipChanged()
        {
            if (_pkId == 0)
                return;
            int wearer = DataCenter.EquipData.GetEquippedHeroId(_pkId);
            if (wearer != _heroId && (_worn || wearer != 0))
            {
                CloseUI();
                return;
            }
            _worn = wearer == _heroId;
            RefreshPanel(DataCenter.EquipData.GetEquip(_pkId), false);
        }

        private void OnItemChanged(int itemId)
        {
            if (_worn)
                RefreshUpgradeRedPoint();
        }

        private void RefreshPanel(EquipEntity entity, bool resetScroll = true)
        {
            if (entity?.EquipCfg == null)
            {
                CloseUI();
                return;
            }

            _card.Refresh(entity);
            RefreshTop(entity);
            RefreshAttrs(entity.GetBaseAttrs());
            RefreshAffixes(entity.EquipCfg);
            RefreshButtons(entity);
            if (resetScroll)
            {
                e_attrUscroll.StopMovement();
                e_attrUscroll.content.anchoredPosition = Vector2.zero;
                e_affixUscroll.StopMovement();
                e_affixUscroll.content.anchoredPosition = Vector2.zero;
            }
        }

        private void RefreshTop(EquipEntity entity)
        {
            var cfg = entity.EquipCfg;
            e_equipnameTxt.text = GameUtils.GetHeroEquipDisplayName(cfg);
            _sprites.Set(e_equipbgImg, GameConst.ImageCommonQualityPath, GameUtils.GetHeroDetailBgName(entity.Quality));
            e_type1Txt.text = GameUtils.GetHeroEquipProfessionName(cfg.Class);
            string icon = GameUtils.GetProfessionIconName((PROFESSION_TYPE)cfg.Class);
            e_type1Img.gameObject.SetActive(!string.IsNullOrEmpty(icon));
            _sprites.Set(e_type1Img, GameConst.ImageProfessionPath, icon);
        }

        private void RefreshAttrs(IReadOnlyDictionary<int, long> attrs)
        {
            e_attriGo.SetActive(attrs.Count > 0);
            SetRowCount(_attrRows, attrs.Count);
            int index = 0;
            foreach (var pair in attrs)
            {
                _attrRows[index++].Refresh(pair.Key, pair.Value, _sprites);
            }
        }

        private void RefreshAffixes(EquipCfg cfg)
        {
            int count = cfg.AttSpecial.Count;
            e_qualityEntriesGo.SetActive(count > 0);
            SetRowCount(_affixRows, count, e_affixOverflowRtf);
            for (int i = 0; i < count; i++)
            {
                var row = cfg.AttSpecial[i];
                var affix = new HeroEquipAffix(row[0], row[1], row[2]);
                _affixRows[i].Refresh(affix, cfg.Qlt, _sprites);
            }
        }

        private void SetRowCount<T>(List<T> rows, int count, Transform overflow = null) where T : BaseCell
        {
            var template = rows[0];
            while (rows.Count < count)
            {
                Transform parent = overflow != null && rows.Count >= VisibleAffixRows ? overflow : template.transform.parent;
                rows.Add(Instantiate(template, parent, false));
            }

            for (int i = 0; i < rows.Count; i++)
                rows[i].gameObject.SetActive(i < count);
        }

        private void RefreshButtons(EquipEntity equip)
        {
            var data = DataCenter.EquipData;
            e_actionsGo.SetActive(_pkId != 0);
            e_btn1Go.SetActive(_worn);
            e_btn2Go.SetActive(_worn);
            e_btnGo.SetActive(_worn);
            bool inBag = _pkId != 0 && !_worn;
            e_btn3Go.SetActive(inBag);
            e_resetBtn.gameObject.SetActive(_pkId != 0 && data.CanResetHeroEquip(_pkId));
            e_redImg.gameObject.SetActive(_worn && data.CanMergeHeroEquip(_pkId));
            RefreshUpgradeRedPoint();
            // 红点取决于材料是否足够，入口灰态只取决于品质和等级是否到顶
            bool maxQuality = equip.MergeMaterialCount == 0;
            GameUtils.SetGrey(e_btn2Btn.GetComponent<Image>(), maxQuality);
            GameUtils.SetGreyText(e_btn2Txt, maxQuality);
            GameUtils.SetGrey(e_btn3Btn.GetComponent<Image>(), equip.IsMaxLevel);
            GameUtils.SetGreyText(e_btn1Txt, equip.IsMaxLevel);
            if (inBag)
            {
                data.GetHeroEquipBag(_heroId, _bagPart, _bagPage);
            }
            bool canPage = _worn ? data.GetAdjacentWornEquip(_heroId, _pkId, 1) != _pkId : inBag && _bagPage.Count > 1;
            e_arrow2Btn.gameObject.SetActive(canPage);
            e_arrow3Btn.gameObject.SetActive(canPage);
        }

        private void RefreshUpgradeRedPoint()
        {
            e_upgradeRedImg.gameObject.SetActive(_worn && DataCenter.EquipData.CanUpgradeHeroEquip(_pkId));
        }

        private void Page(int offset)
        {
            if (_worn)
            {
                _pkId = DataCenter.EquipData.GetAdjacentWornEquip(_heroId, _pkId, offset);
            }
            else
            {
                _pkId = _bagPage[(_bagPage.IndexOf(_pkId) + _bagPage.Count + offset) % _bagPage.Count];
            }
            uiParams[1] = _pkId;
            RefreshPanel(DataCenter.EquipData.GetEquip(_pkId));
        }

        protected override void OnBtn2Btn()
        {
            if (DataCenter.EquipData.GetEquip(_pkId).MergeMaterialCount == 0)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip14));
                return;
            }
            EquipController.Instance.OpenEquipSynthesisUI(_pkId);
        }

        protected override void OnBtn3Btn()
        {
            if (DataCenter.EquipData.GetEquip(_pkId).IsMaxLevel)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip15));
                return;
            }
            EquipController.Instance.OpenEquipStrengthenUI(_heroId, _pkId);
        }

        protected override void OnBtn1Btn()
        {
            var equip = DataCenter.EquipData.GetEquip(_pkId);
            EquipController.Instance.TryWearHeroEquip(_heroId, equip.Part, _pkId);
        }

        protected override void OnBtnS3Btn()
        {
            var equip = DataCenter.EquipData.GetEquip(_pkId);
            EquipController.Instance.TryRemoveHeroEquip(_heroId, equip.Part);
        }

        protected override void OnResetBtn() => EquipController.Instance.OpenEquipResetUI(_pkId);
        protected override void OnArrow2Btn() => Page(-1);
        protected override void OnArrow3Btn() => Page(1);
        protected override void OnCloseBtn() => CloseUI();
    }
}
