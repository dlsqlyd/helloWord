using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{
    public class EquipSynthesisUI : EquipSynthesisUIBase
    {
        private readonly List<long> _equipIds = new List<long>(); // 列表中的装备 ID
        private readonly List<long> _materials = new List<long>(3); // 已选材料，按点击顺序排列
        private EquipBagList _bagList; // 合成页背包
        private Image[] _filterImages; // 部位页签底图
        private EquipSlotObj _targetCard; // 合成本体卡片
        private EquipSlotObj _resultCard; // 下一品质预览
        private float _headerOffset; // 短屏上图标和名称共同下移的距离
        private readonly List<HeroEquipAffix> _affixes = new List<HeroEquipAffix>(3); // 本次升品新解锁的词条
        private readonly List<EquipSynthesisUIAffixCell> _affixRows = new List<EquipSynthesisUIAffixCell>(3); // 随界面复用的词条行
        private VerticalLayoutGroup _affixLayout; // 按词条数量调整垂直对齐
        private Image[] _materialSlots; // 材料槽底图
        private EquipSlotObj[] _materialCards; // 材料槽里的装备
        private int _part; // 当前筛选部位
        private long _targetId; // 合成本体 ID
        private object[] _openParams; // 切换语言时沿用本次选择
        private long _submittedId; // 等合成结果的本体 ID

        public override void Init()
        {
            base.Init();
            _bagList = new EquipBagList(e_bagGo.GetComponentInChildren<REScrollRectGrid>(true), this, OnEquipClicked);
            _resultCard = e_resultCardImg.GetComponentInChildren<EquipSlotObj>(true);
            _resultCard.SetBaseUI(this);
            _resultCard.Init();
            _resultCard.SetClick(_resultCard.ShowEquipTips);
            FitPreviewHeader();
            _affixRows.Add((EquipSynthesisUIAffixCell)e_affixCell);
            _affixLayout = e_affixUscroll.content.GetComponent<VerticalLayoutGroup>();
            _targetCard = e_selectedSlot1Img.GetComponentInChildren<EquipSlotObj>(true);
            _targetCard.SetBaseUI(this);
            _targetCard.Init();
            _targetCard.SetClick(ClearTarget);
            _materialSlots = new[] { e_selectedSlot2Img, e_selectedSlot3Img, e_selectedSlot4Img };
            _materialCards = new EquipSlotObj[_materialSlots.Length];
            for (int i = 0; i < _materialSlots.Length; i++)
            {
                int slot = i;
                _materialCards[i] = _materialSlots[i].GetComponentInChildren<EquipSlotObj>(true);
                _materialCards[i].SetBaseUI(this);
                _materialCards[i].Init();
                _materialCards[i].SetClick(() => RemoveMaterial(slot));
            }
            var buttons = new[] { e_selectedBtn, e_filterPart1Btn, e_filterPart2Btn, e_filterPart3Btn, e_filterPart4Btn, e_filterPart5Btn, e_filterPart6Btn };
            _filterImages = new Image[buttons.Length];
            for (int i = 0; i < buttons.Length; i++)
                _filterImages[i] = buttons[i].GetComponent<Image>();
        }

        private void OnRectTransformDimensionsChange()
        {
            if (_resultCard != null)
                FitPreviewHeader();
        }

        private void FitPreviewHeader()
        {
            // 只有原尺寸图标靠近屏幕上沿时才收回部分上移量
            var panel = (RectTransform)transform;
            var card = e_resultCardImg.rectTransform;
            float top = panel.InverseTransformPoint(card.TransformPoint(new Vector2(0f, card.rect.yMax))).y;
            float offset = Mathf.Clamp(top + _headerOffset + 6f - panel.rect.yMax, 0f, 30f);
            var shift = Vector2.up * (_headerOffset - offset);
            _headerOffset = offset;
            card.anchoredPosition += shift;
            e_equipnameTxt.rectTransform.anchoredPosition += shift;
        }

        protected override void OnSelectedBtn() => SetPart(0);
        protected override void OnFilterPart1Btn() => SetPart(1);
        protected override void OnFilterPart2Btn() => SetPart(2);
        protected override void OnFilterPart3Btn() => SetPart(3);
        protected override void OnFilterPart4Btn() => SetPart(4);
        protected override void OnFilterPart5Btn() => SetPart(5);
        protected override void OnFilterPart6Btn() => SetPart(6);

        public override void InitEventListener()
        {
            DataEvent.EquipContainer.AddListener(EquipEventType.EquipBagDataChanged, OnBagChanged);
            DataEvent.EquipContainer.AddListener<long>(EquipEventType.EquipMerged, HandleEquipMerged);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpQltEquip, HandleMergeError);
        }

        public override void RemoveEventListener()
        {
            DataEvent.EquipContainer.RemoveListener(EquipEventType.EquipBagDataChanged, OnBagChanged);
            DataEvent.EquipContainer.RemoveListener<long>(EquipEventType.EquipMerged, HandleEquipMerged);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpQltEquip, HandleMergeError);
        }

        public override void Refresh()
        {
            e_allTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip5);
            e_equipTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip19);
            e_consumeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip20);
            e_equipNoneTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip21);
            e_btn2Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip4);
            bool newOpen = !ReferenceEquals(_openParams, uiParams);
            if (newOpen)
            {
                _openParams = uiParams;
                _targetId = (long)uiParams[0];
                _part = 0;
                _materials.Clear();
                _submittedId = 0;
            }
            RefreshBag(newOpen);
        }

        private void OnBagChanged()
        {
            RefreshBag(false);
        }

        private void SetPart(int part)
        {
            if (_part == part)
                return;
            _part = part;
            RefreshBag(true);
        }

        private void RefreshBag(bool resetPosition)
        {
            var data = DataCenter.EquipData;
            var target = data.GetEquip(_targetId);
            int required = target?.MergeMaterialCount ?? 0;
            e_bagTxt.text = ConfigCenter.GetGlobalString(required == 0 ? GlobalLanguageId.ConfEquipTip3 : GlobalLanguageId.ConfEquipTip22);
            e_unselectedGo.SetActive(required == 0);
            e_selectedGo.SetActive(required > 0);
            if (required == 0)
            {
                resetPosition |= _targetId != 0;
                _targetId = 0;
                _materials.Clear();
                data.GetHeroEquipMergeTargets(_part, _equipIds);
                for (int i = 0; i < _filterImages.Length; i++)
                    _filterImages[i].color = i == _part ? Color.white : new Color(0.75f, 0.75f, 0.75f);
            }
            else
            {
                data.GetHeroEquipMergeMaterials(_targetId, _equipIds);
                // 材料被穿上后仍可见，但要取消勾选
                for (int i = _materials.Count - 1; i >= 0; i--)
                {
                    if (!_equipIds.Contains(_materials[i]) || data.GetEquippedHeroId(_materials[i]) != 0)
                        _materials.RemoveAt(i);
                }
                if (_materials.Count > required)
                    _materials.RemoveRange(required, _materials.Count - required);
                RefreshPreview(target, resetPosition);
                RefreshMaterialSlots(target);
            }

            var mode = _targetId == 0 ? EquipBagMode.MergeTarget : EquipBagMode.MergeMaterial;
            _bagList.Refresh(_equipIds, mode, resetPosition, selectedIds: _materials);
        }

        private void OnEquipClicked(long id)
        {
            if (DataCenter.EquipData.HasPendingHeroEquipRequest)
                return;
            var data = DataCenter.EquipData;
            if (_targetId == 0)
            {
                if (data.GetEquip(id).MergeMaterialCount == 0)
                {
                    GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip14));
                    return;
                }
                _targetId = id;
                RefreshBag(true);
                return;
            }

            if (data.GetEquippedHeroId(id) != 0)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip25));
                return;
            }
            var target = data.GetEquip(_targetId);
            if (!_materials.Remove(id))
            {
                if (_materials.Count >= target.MergeMaterialCount)
                    return;
                _materials.Add(id);
            }
            RefreshSelection(target);
        }

        private void ClearTarget()
        {
            if (DataCenter.EquipData.HasPendingHeroEquipRequest)
                return;
            _targetId = 0;
            RefreshBag(true);
        }

        private void RemoveMaterial(int slot)
        {
            if (slot >= _materials.Count || DataCenter.EquipData.HasPendingHeroEquipRequest)
                return;
            _materials.RemoveAt(slot);
            RefreshSelection(DataCenter.EquipData.GetEquip(_targetId));
        }

        private void RefreshSelection(EquipEntity target)
        {
            RefreshMaterialSlots(target);
            _bagList.Refresh(_equipIds, EquipBagMode.MergeMaterial, false, selectedIds: _materials);
        }

        private void RefreshPreview(EquipEntity target, bool resetPosition)
        {
            var result = new EquipEntity(target.EquipCfg.Break, target.StageLevel);
            _targetCard.Refresh(target);
            _resultCard.Refresh(result);
            e_equipnameTxt.text = GameUtils.GetHeroEquipDisplayName(result.EquipCfg);
            result.GetUnlockedHeroEquipAffixes(_affixes, currentQualityOnly: true);
            var qualityIcon = _affixes.Count > 0
                ? LoadSpriteSync(GameConst.ImageCommonQualityPath, $"point_quality_{result.Quality}")
                : null;
            RefreshAffixRows(qualityIcon, result.QualityRank, resetPosition);
        }

        private void RefreshAffixRows(Sprite qualityIcon, int rank, bool resetPosition)
        {
            int count = _affixes.Count;
            e_affixUscroll.gameObject.SetActive(count > 0);
            _affixLayout.childAlignment = count == 1 ? TextAnchor.MiddleCenter : TextAnchor.UpperCenter;
            e_affixUscroll.vertical = count > 2;
            if (resetPosition || count <= 2)
            {
                e_affixUscroll.StopMovement();
                e_affixUscroll.content.anchoredPosition = Vector2.zero;
            }
            for (int i = 0; i < count; i++)
            {
                if (i == _affixRows.Count)
                    _affixRows.Add(Instantiate(_affixRows[0], e_affixUscroll.content, false));
                var row = _affixRows[i];
                row.gameObject.SetActive(true);
                row.Refresh(_affixes[i], qualityIcon, rank);
            }
            for (int i = count; i < _affixRows.Count; i++)
            {
                _affixRows[i].gameObject.SetActive(false);
            }
        }

        private void RefreshMaterialSlots(EquipEntity target)
        {
            var data = DataCenter.EquipData;
            int required = target.MergeMaterialCount;
            for (int i = 0; i < _materialSlots.Length; i++)
            {
                _materialSlots[i].gameObject.SetActive(i < required);
                if (i >= required)
                {
                    continue;
                }
                if (i < _materials.Count)
                {
                    _materialCards[i].Refresh(data.GetEquip(_materials[i]));
                }
                else
                {
                    _materialCards[i].Refresh(target, overrideLevel: 0);
                }
            }
            bool canMerge = data.CanMergeHeroEquip(_targetId, _materials);
            GameUtils.SetGrey(e_btn2Btn.GetComponent<Image>(), !canMerge);
            GameUtils.SetGreyText(e_btn2Txt, !canMerge);
        }

        protected override void OnBtn2Btn()
        {
            if (DataCenter.EquipData.HasPendingHeroEquipRequest)
                return;
            _submittedId = _targetId;
            if (!EquipController.Instance.TryMergeHeroEquip(_targetId, _materials))
            {
                _submittedId = 0;
            }
        }

        private void HandleMergeError(IMessage message)
        {
            if (((RspUpQltEquip)message).Status != 0)
            {
                _submittedId = 0;
            }
        }

        private void HandleEquipMerged(long pkId)
        {
            if (_submittedId != pkId)
            {
                return;
            }
            _submittedId = 0;
            _targetId = 0;
            RefreshBag(true);
            var result = DataCenter.EquipData.GetEquip(pkId);
            EquipController.Instance.OpenEquipSuccessUI(result.CfgId, result.StageLevel);
        }

        protected override void OnBackBtn()
        {
            CloseUI();
        }

        public override void OnClose()
        {
            _submittedId = 0;
            _openParams = null;
            _materials.Clear();
            _equipIds.Clear();
            _bagList.Clear();
        }
    }
}
