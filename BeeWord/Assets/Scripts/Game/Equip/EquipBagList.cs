using System;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using SP.Framework;
using UnityEngine.UI;

namespace Slot.Game
{
    public enum EquipBagMode
    {
        Hero, // 英雄装备背包
        MergeTarget, // 选择合成本体
        MergeMaterial // 选择合成材料
    }

    // 英雄装备页与合成页共用项目网格和奖励 Cell，数据顺序由对应的装备查询决定
    public sealed class EquipBagList
    {
        private readonly REScrollRectGrid _grid; // 负责裁剪和复用 Cell 的网格
        private readonly EquipSprites _portraits; // 已穿戴装备的角色头像
        private readonly Action<long> _onClick; // 向宿主传递当前装备实例
        private IReadOnlyList<long> _equipIds; // 当前显示的有序实例 ID
        private List<long> _selectedIds; // 已选合成材料
        private int _heroId; // 用于比较装备的英雄
        private EquipBagMode _mode; // 背包用途

        public EquipBagList(REScrollRectGrid grid, BaseUI owner, Action<long> onClick)
        {
            _grid = grid;
            _portraits = new EquipSprites(owner);
            _onClick = onClick;
            grid.baseUI = owner;
            grid.SetOnInstantiateCellAction(InitCell);
            grid.SetRefreshAction(RefreshCell);
        }

        public void Refresh(IReadOnlyList<long> equipIds, EquipBagMode mode, bool resetPosition,
            int heroId = 0, List<long> selectedIds = null)
        {
            _equipIds = equipIds;
            _heroId = heroId;
            _mode = mode;
            _selectedIds = selectedIds;
            if (!resetPosition && _grid.GetTotalCount() == equipIds.Count)
                _grid.RefreshAll();
            else
                _grid.RefillCells(equipIds.Count);
        }

        public void Clear()
        {
            _portraits.Clear();
            _selectedIds = null;
            _equipIds = Array.Empty<long>();
            _grid.RefillCells(0);
        }

        private void InitCell(BaseCell baseCell)
        {
            var cell = (RewardCell)baseCell;
            cell.SetClickCall(() => _onClick(_equipIds[cell.dataIndex]));
        }

        private void RefreshCell(int index, BaseCell baseCell)
        {
            var cell = (RewardCell)baseCell;
            long pkId = _equipIds[index];
            var data = DataCenter.EquipData;
            var equip = data.GetEquip(pkId);
            bool isHeroBag = _mode == EquipBagMode.Hero;
            bool showBetterEquip = isHeroBag && _heroId != 0 && data.IsBetterHeroEquip(_heroId, pkId);
            cell.RefreshEquipCard(equip, showBetterEquip);

            cell.selectObj.SetActive(_selectedIds != null && _selectedIds.Contains(pkId));
            int wornHero = isHeroBag ? 0 : data.GetEquippedHeroId(pkId);
            cell.JobImg.gameObject.SetActive(wornHero != 0);
            if (wornHero != 0)
            {
                var hero = ConfigCenter.HeroCfgColl.GetDataById(wornHero);
                string head = ConfigCenter.HeroMergeCfgColl.GetDataById(hero.HeroShow).Head;
                _portraits.Set(cell.JobImg, GameConst.IconHeadPath, head);
            }
            cell.lockMaskObj.SetActive(_mode == EquipBagMode.MergeMaterial && wornHero != 0);
            cell.NewMark.SetActive(_mode == EquipBagMode.MergeTarget && data.CanMergeHeroEquip(pkId));
        }
    }

    // 装备图标加载，格子和弹窗共用
    internal sealed class EquipSprites
    {
        private readonly BaseUI _owner; // 负责释放图标的界面
        private readonly Dictionary<Image, string> _requestedSprites = new Dictionary<Image, string>(); // 每张图最后请求的地址

        public EquipSprites(BaseUI owner)
        {
            _owner = owner;
        }

        public void Clear()
        {
            _requestedSprites.Clear();
        }

        public void Set(Image image, string atlas, string name)
        {
            string path = string.IsNullOrEmpty(name) ? null : string.Format(atlas, name);
            if (_requestedSprites.TryGetValue(image, out var requested) && requested == path)
                return;
            _requestedSprites[image] = path;
            image.sprite = null;
            image.enabled = false;
            if (path == null)
                return;

            _owner.uiResContainer.LoadSpriteAsync(path, sprite =>
            {                
                if (_requestedSprites.TryGetValue(image, out var current) && current == path)
                {
                    image.sprite = sprite;
                    image.enabled = sprite != null;
                }
            });
        }
    }
}
