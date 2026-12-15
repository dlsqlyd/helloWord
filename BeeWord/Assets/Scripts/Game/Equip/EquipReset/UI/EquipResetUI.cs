using System.Collections.Generic;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
    public class EquipResetUI : EquipResetUIBase
    {
        private readonly Dictionary<int, long> _returns = new Dictionary<int, long>(); // 各道具的返还数量
        private readonly List<RewardData> _rewards = new List<RewardData>(); // 按显示顺序保存返还材料
        private UIPreRewardsObj _rewardList;
        private long _pkId; // 待重置的装备 ID

        public override void Init()
        {
            base.Init();
            _rewardList = e_rewardsGo.GetComponentInChildren<UIPreRewardsObj>(true);
            _rewardList.baseUI = this;
            _rewardList.Init();
            _rewardList.SetShowCellEffect(false);
        }

        public override void Refresh()
        {
            _pkId = (long)uiParams[0];            
            _rewardList.ClearCacheData();
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips);
            e_describeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip16);
            e_btnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip17);
            RefreshRewards();
        }

        public override void InitEventListener()
        {
            DataEvent.EquipContainer.AddListener(EquipEventType.EquipBagDataChanged, RefreshRewards);
        }

        public override void RemoveEventListener()
        {
            DataEvent.EquipContainer.RemoveListener(EquipEventType.EquipBagDataChanged, RefreshRewards);
        }

        private void RefreshRewards()
        {
            var data = DataCenter.EquipData;
            if (!data.CanResetHeroEquip(_pkId))
            {
                CloseUI();
                return;
            }
            data.GetHeroEquipResetReturns(_pkId, _returns);
            _rewards.Clear();
            foreach (var item in _returns)
            {
                _rewards.Add(new RewardData(RewardType.Item, item.Key, item.Value));
            }
            _rewardList.RefreshRewards(_rewards, center: true);
        }

        protected override void OnBtnBtn() => EquipController.Instance.TryResetHeroEquip(_pkId);
        protected override void OnCloseBtn() => CloseUI();
    }
}
