using System.Collections.Generic;
using BGame.Battle;
using Slot.Config;
using Slot.Data;
using SP.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{
    public class EquipHeroObj : EquipHeroObjBase
    {
        private const string HeroPreviewPath = "prefabs/ui/match/match_hero_spine.prefab"; // 战斗英雄详情使用的预览模板
        private const float HeroPreviewScale = 1.45f; // 英雄装备页模型缩放
        private readonly List<int> _heroIds = new List<int>(); // 按配置 ID 排序的可预览英雄
        private readonly List<long> _bagIds = new List<long>(); // 筛选后的背包装备
        private readonly HashSet<int> _upgradeItems = new HashSet<int>(); // 已穿装备升一级会用到的道具
        private EquipBagList _bagList; // 装备背包
        private EquipSprites _sprites; // 职业图标
        private UISpineRoleObject _heroPreview; // 当前页复用的英雄 Spine 实例
        private bool _heroPreviewLoading; // 预览模板是否正在实例化
        private int _heroPreviewGeneration; // 用于识别离开页签前的实例化回调
        private EquipSlotObj[] _slots; // 按部位顺序排列的装备槽
        private Image[] _partTabs; // 部位页签底图
        private Sprite _normalTabSprite; // 与全部页签共用的灰色底图
        private Sprite _selectedTabSprite; // 与全部页签共用的蓝色底图
        private int _heroId; // 当前英雄 ID
        private int _part; // 筛选部位，0 表示全部

        public override void Init()
        {
            base.Init();
            e_heroImg.enabled = false;
            // 首次进入英雄页就加载合成界面资源，点击时复用同一份 Prefab
            baseUI.LoadAssetAsync<GameObject>(EquipController.EquipSynthesisUIPath, null);
            _sprites = new EquipSprites(baseUI);
            _bagList = new EquipBagList(e_bagGo.GetComponentInChildren<REScrollRectGrid>(true), baseUI, SelectEquip);
            _normalTabSprite = e_normalBtn.GetComponent<Image>().sprite;
            _selectedTabSprite = e_selectedBtn.GetComponent<Image>().sprite;
            _partTabs = new[] {
                e_filterPart1Btn.GetComponent<Image>(), e_filterPart2Btn.GetComponent<Image>(),
                e_filterPart3Btn.GetComponent<Image>(), e_filterPart4Btn.GetComponent<Image>(),
                e_filterPart5Btn.GetComponent<Image>(), e_filterPart6Btn.GetComponent<Image>()
            };
            var anchors = new[] { e_equip1Go, e_equip2Go, e_equip3Go, e_equip4Go, e_equip5Go, e_equip6Go };
            _slots = new EquipSlotObj[anchors.Length];
            for (int i = 0; i < anchors.Length; i++)
            {
                int part = i + 1;
                _slots[i] = anchors[i].GetComponentInChildren<EquipSlotObj>(true);
                _slots[i].SetBaseUI(baseUI);
                _slots[i].Init();
                _slots[i].SetClick(() => SelectSlot(part));
            }
        }

        public override void RefreshContent()
        {
            _heroIds.Clear();
            foreach (var hero in ConfigCenter.HeroCfgColl.DataItems)
                _heroIds.Add(hero.Id);
            _heroIds.Sort();

            _heroId = 0;
            if (_heroIds.Count > 0)
                _heroId = _heroIds.Contains(Param1) ? Param1 : _heroIds[0];
            _part = 0;
            RefreshUpgradeItems();
            RefreshHero();
            RefreshFilter();
            RefreshBag(true);
        }

        public override void LanguageChange()
        {
            e_btn1Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip2);
            e_btn2Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip1);
            e_btn3Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip4);
            e_bagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip3);
            e_allTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip5);
            if (_heroId != 0)
                RefreshHeroText(ConfigCenter.HeroCfgColl.GetDataById(_heroId).Class);
        }

        private void RefreshUpgradeItems()
        {
            _upgradeItems.Clear();
            var data = DataCenter.EquipData;
            foreach (int heroId in _heroIds)
            {
                for (int part = 1; part <= EquipDataHub.HeroEquipPartCount; part++)
                {
                    var equip = data.GetEquip(data.GetWornEquipId(heroId, part));
                    if (equip == null)
                        continue;

                    var cost = equip.GetUpgradeConsume();
                    for (int i = 0; i < cost.Count; i++)
                        _upgradeItems.Add(cost[i].Id);
                }
            }
        }

        public override void InitEventListener()
        {
            DataEvent.RedPointContainer.AddListener<RedPointData>(RPListenerId.HeroEquipMergeBtn, HandleMergeRedPoint);
            DataCenter.RedPointData.AddListenerId(RPListenerId.HeroEquipMergeBtn, RPLiftType.RealTime);
            DataEvent.EquipContainer.AddListener(EquipEventType.EquipBagDataChanged, OnEquipsChanged);
            DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, OnItemChanged);
        }

        public override void RemoveEventListener()
        {
            DataEvent.RedPointContainer.RemoveListener<RedPointData>(RPListenerId.HeroEquipMergeBtn, HandleMergeRedPoint);
            e_mergeRedImg.gameObject.SetActive(false);
            DataEvent.EquipContainer.RemoveListener(EquipEventType.EquipBagDataChanged, OnEquipsChanged);
            DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, OnItemChanged);
        }

        private void HandleMergeRedPoint(RedPointData data)
        {
            e_mergeRedImg.gameObject.SetActive(data.TotalNum > 0);
        }

        private void OnEquipsChanged()
        {
            // 页签隐藏时仍会收到事件，切回来再刷新
            if (!isActiveAndEnabled)
                return;

            RefreshUpgradeItems();
            RefreshSlots();
            RefreshBag(false);
        }

        private void OnItemChanged(int itemId)
        {
            if (_upgradeItems.Contains(itemId))
                RefreshSlots();
        }

        public override void OnClose()
        {
            _heroPreviewGeneration++;
            _heroPreviewLoading = false;
            if (_heroPreview != null)
            {
                baseUI.ReleaseGameObject(_heroPreview.gameObject);
                _heroPreview = null;
            }
            _heroId = 0;
            _heroIds.Clear();
            _upgradeItems.Clear();
            _bagList.Clear();
            _sprites.Clear();
            _bagIds.Clear();
            base.OnClose();
        }

        private void RefreshHero()
        {
            bool hasHero = _heroId != 0;
            e_heroGo.SetActive(hasHero);
            e_equipGo.SetActive(hasHero);
            if (hasHero)
            {
                var cfg = ConfigCenter.HeroCfgColl.GetDataById(_heroId);
                RefreshHeroText(cfg.Class);
                RefreshHeroPreview();
                string professionIcon = GameUtils.GetProfessionIconName((PROFESSION_TYPE)cfg.Class);
                _sprites.Set(e_type1Img, GameConst.ImageProfessionPath, professionIcon);
            }
            RefreshSlots();
        }

        private void RefreshHeroPreview()
        {
            if (_heroPreview != null)
            {
                ApplyHeroPreview();
                return;
            }
            if (_heroPreviewLoading)
                return;

            _heroPreviewLoading = true;
            int generation = _heroPreviewGeneration;
            RectTransform parent = e_heroImg.rectTransform;
            baseUI.InstantiateGameObjectAsync(HeroPreviewPath, parent, previewObject =>
            {
                if (generation != _heroPreviewGeneration || baseUI.closed)
                {
                    if (previewObject != null)
                        baseUI.ReleaseGameObject(previewObject);
                    return;
                }

                _heroPreviewLoading = false;
                if (previewObject == null)
                {
                    Debug.LogError($"英雄装备页 Spine 模板加载失败 Path={HeroPreviewPath}", this);
                    return;
                }

                _heroPreview = previewObject.GetComponent<UISpineRoleObject>();
                _heroPreview.skeletonGraphic.raycastTarget = false;
                var previewRect = (RectTransform)previewObject.transform;
                // 预览容器的轴心是站位点 抵消模板内 Spine 的偏移
                previewRect.anchorMin = parent.pivot;
                previewRect.anchorMax = parent.pivot;
                previewRect.localScale = Vector3.one * HeroPreviewScale;
                previewRect.anchoredPosition = -_heroPreview.skeletonGraphic.rectTransform.anchoredPosition * HeroPreviewScale;
                // 模板加载期间可以继续切换，完成时以当前选中的英雄为准
                ApplyHeroPreview();
            });
        }

        private void ApplyHeroPreview()
        {
            HeroMergeCfg preview = null;
            foreach (var merge in ConfigCenter.HeroMergeCfgColl.DataItems)
            {
                if (merge.HeroId == _heroId && (preview == null || merge.Quality > preview.Quality))
                    preview = merge;
            }

            bool hasModel = !string.IsNullOrEmpty(preview?.Model);
            _heroPreview.gameObject.SetActive(hasModel);
            if (!hasModel)
            {
                Debug.LogError($"英雄装备页缺少合成模型 HeroId={_heroId}", this);
                return;
            }

            string model = preview.Model;
            _heroPreview.SetSpine($"Assets/GameRes/spines/hero/{model}/{model}_SkeletonData.asset", null, showShadow: true);
        }

        private void RefreshHeroText(int profession)
        {
            e_heronameTxt.text = ConfigCenter.HeroLanguageCfgColl.GetDataById(_heroId).Name;
            e_type1Txt.text = GameUtils.GetHeroEquipProfessionName(profession);
        }

        private void RefreshSlots()
        {
            if (!isActiveAndEnabled)
                return;

            bool hasHero = _heroId != 0;
            e_btn1Go.SetActive(hasHero);
            e_btn2Go.SetActive(hasHero);
            if (hasHero)
                RefreshWornEquips();

            RefreshSwitchButton(-1, e_arrow2Btn, e_leftRedImg, e_leftUpImg);
            RefreshSwitchButton(1, e_arrow3Btn, e_rightRedImg, e_rightUpImg);
        }

        private void RefreshWornEquips()
        {
            var data = DataCenter.EquipData;
            for (int i = 0; i < _slots.Length; i++)
            {
                int part = i + 1;
                long pkId = data.GetWornEquipId(_heroId, part);
                var equip = data.GetEquip(pkId);
                if (equip?.EquipCfg != null)
                {
                    _slots[i].Refresh(equip, data.CanUpgradeHeroEquip(pkId));
                }
                else
                {
                    bool canWear = pkId == 0 && data.HasHeroEquipForPart(part);
                    _slots[i].ShowEmpty(canWear);
                }
            }
        }

        private void RefreshSwitchButton(int offset, UIClickEvent button, Image red, Image up)
        {
            int currentIndex = _heroIds.IndexOf(_heroId);
            int nextIndex = currentIndex + offset;
            bool canSwitch = currentIndex >= 0 && nextIndex >= 0 && nextIndex < _heroIds.Count;
            var hint = HeroEquipHint.None;
            if (canSwitch)
            {
                // 显示该方向的所有待处理英雄，点击时仍逐个切换
                for (int i = nextIndex; i >= 0 && i < _heroIds.Count; i += offset)
                    hint |= EquipController.Instance.GetHeroEquipHint(_heroIds[i]);
            }
            red.gameObject.SetActive((hint & (HeroEquipHint.Wear | HeroEquipHint.Upgrade)) != 0);
            up.gameObject.SetActive((hint & HeroEquipHint.Better) != 0);
            button.gameObject.SetActive(canSwitch);
        }

        private int GetAdjacentHero(int offset)
        {
            int currentIndex = _heroIds.IndexOf(_heroId);
            if (currentIndex < 0)
                return 0;

            int index = currentIndex + offset;
            return index >= 0 && index < _heroIds.Count ? _heroIds[index] : 0;
        }

        private void SwitchHero(int offset)
        {
            int heroId = GetAdjacentHero(offset);
            if (heroId == 0)
                return;

            _heroId = heroId;
            RefreshHero();
            RefreshBag(true);
        }

        private void RefreshBag(bool resetPosition)
        {
            DataCenter.EquipData.GetHeroEquipBag(_heroId, _part, _bagIds);
            _bagList.Refresh(_bagIds, EquipBagMode.Hero, resetPosition, heroId: _heroId);
        }

        private void SelectSlot(int part)
        {
            var data = DataCenter.EquipData;
            long id = data.GetWornEquipId(_heroId, part);
            if (id != 0)
            {
                SelectEquip(id);
                return;
            }

            string tip = data.HasHeroEquipForPart(part)
                ? GlobalLanguageId.ConfEquipTip6
                : GlobalLanguageId.ConfEquipServerCode3;
            GameUtils.ShowToast(ConfigCenter.GetGlobalString(tip));
        }

        private void SelectEquip(long pkId)
        {
            if (_heroId != 0)
                EquipController.Instance.OpenEquipInfoUI(_heroId, pkId, _part);
        }

        private void SelectPart(int part)
        {
            if (_part == part)
                return;
            _part = part;
            RefreshFilter();
            RefreshBag(true);
        }

        private void RefreshFilter()
        {
            e_selectedBtn.gameObject.SetActive(_part == 0);
            e_normalBtn.gameObject.SetActive(_part != 0);
            for (int i = 0; i < _partTabs.Length; i++)
                _partTabs[i].sprite = _part == i + 1 ? _selectedTabSprite : _normalTabSprite;
        }

        protected override void OnCommonBtn1Btn()
        {
            EquipController.Instance.TryWearRecommendedHeroEquips(_heroId);
        }

        protected override void OnCommonBtn3Btn()
        {
            EquipController.Instance.TryRemoveAllHeroEquips(_heroId);
        }

        protected override void OnCommonBtnS2Btn()
        {
            EquipController.Instance.OpenEquipSynthesisUI();
        }

        protected override void OnArrow2Btn()
        {
            SwitchHero(-1);
        }

        protected override void OnArrow3Btn()
        {
            SwitchHero(1);
        }

        protected override void OnNormalBtn()
        {
            SelectPart(0);
        }

        protected override void OnSelectedBtn()
        {
            SelectPart(0);
        }

        protected override void OnFilterPart1Btn()
        {
            SelectPart(1);
        }

        protected override void OnFilterPart2Btn()
        {
            SelectPart(2);
        }

        protected override void OnFilterPart3Btn()
        {
            SelectPart(3);
        }

        protected override void OnFilterPart4Btn()
        {
            SelectPart(4);
        }

        protected override void OnFilterPart5Btn()
        {
            SelectPart(5);
        }

        protected override void OnFilterPart6Btn()
        {
            SelectPart(6);
        }
    }
}
