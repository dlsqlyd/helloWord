using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
namespace Slot.Game
{
	public class SelectRewardUI : SelectRewardUIBase
	{
        public RewardCell mainRewardCell;
        public Slider slider; 
        private int useId;
        private ChoiceChestCfg choiceChest;
        private int useNum;
        private int selectIndex = -1;
        private bool isPrew;
        private ItemShowType showType;
        public override void Init()
        {
            base.Init();
            mainRewardCell.SetParentUI(this);
            slider.onValueChanged.RemoveAllListeners();
            slider.onValueChanged.AddListener(OnValue); 
        }

        private void OnValue(float val)
        {
            useNum = (int)(val+0.0001);
            SetSliderText();
        }

        protected override void OnListScrollInit(BaseCell baseCell)
        {
            SelectRewardCell rewardCell = baseCell as SelectRewardCell;
            rewardCell.SetParentUI(this);
        }

        protected override void OnListScrollRefresh(int idx, BaseCell baseCell)
        {
            int index = idx;
            SelectRewardCell rewardCell = baseCell as SelectRewardCell;
            rewardCell.SetData(choiceChest.Reward[idx], showType, selectIndex == idx,isPrew);
            if(choiceChest.Reward.Count < 4)
                rewardCell.RefreshCellCenterPos(e_listScroll as REScrollRectGrid, choiceChest.Reward.Count);
            rewardCell.rewardCell.SetClickCall(() =>
            {
                if (isPrew)
                    rewardCell.rewardCell.ShowTipsUI();
                this.selectIndex = index; 
                e_listScroll.RefreshAll();
            });
        }

        protected override void OnListPrewScrollInit(BaseCell baseCell)
        {
            SelectRewardCell rewardCell = baseCell as SelectRewardCell;
            rewardCell.SetParentUI(this);
        }

        protected override void OnListPrewScrollRefresh(int idx, BaseCell baseCell)
        {
            int index = idx;
            SelectRewardCell rewardCell = baseCell as SelectRewardCell;
            rewardCell.SetData(choiceChest.Reward[idx], showType, selectIndex == idx, isPrew);
            if (choiceChest.Reward.Count < 4)
                rewardCell.RefreshCellCenterPos(e_listPrewScroll as REScrollRectGrid, choiceChest.Reward.Count);
            rewardCell.rewardCell.SetClickCall(() =>
            {
                if (isPrew)
                    rewardCell.rewardCell.ShowTipsUI();
                this.selectIndex = index;
                e_listScroll.RefreshAll();
            });
        }

        public override void Refresh()
        {
            selectIndex = -1;
            useId = (int)this.uiParams[0];
            isPrew = (bool)this.uiParams[1]; 
            e_buttomGo.SetActive(!isPrew);
            ItemCfg itemCfg = ConfigCenter.ItemCfgColl.GetDataById(useId);
            var lang = ConfigCenter.ItemLanguageCfgColl.GetDataById(useId);
            showType = (ItemShowType)itemCfg.ShowType;
            e_titleTxt.text = lang.Name;
            e_selectTxt.text = ConfigCenter.GetGlobalString("ConfChoiceChestTips1");
            GameUtils.SetTmpTextQltColor(e_titleTxt, itemCfg.Qlt);
            e_okTxt.text = ConfigCenter.GetGlobalString("ConfOk");
            e_cancelTxt.text = ConfigCenter.GetGlobalString("ConfCancel");
            long maxCount = DataCenter.BagData.GetItemNum(useId);
            mainRewardCell.Refresh(1, useId,rewardNum:(maxCount), showNum:(!isPrew));
            mainRewardCell.SetEnableBtn(false);
            int chestId = itemCfg.ChoiceChest;
            choiceChest = ConfigCenter.ChoiceChestCfgColl.GetDataById(chestId);
            if (isPrew)
            {
                e_listScroll.gameObject.SetActive(false);
                e_listPrewScroll.gameObject.SetActive(true);
                e_listPrewScroll.RefillCells(choiceChest.Reward.Count);
            }
            else
            {
                e_listPrewScroll.gameObject.SetActive(false);
                e_listScroll.gameObject.SetActive(true);
                e_listScroll.RefillCells(choiceChest.Reward.Count);
            } 
            slider.maxValue = maxCount;
            useNum = 1;
            slider.minValue = 0;
            slider.enabled = maxCount > 1;
            if (slider.enabled)
                slider.minValue = 1;
            slider.value = useNum; 
            SetSliderText(); 
        } 

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        protected override void OnAddBtn()
        {
            slider.value = slider.value + 1;
            SetSliderText();
        }

        protected override void OnReduceBtn()
        {
            if (slider.value <= 1)
                return;
            slider.value = slider.value - 1;
            SetSliderText();
        }

        private void SetSliderText()
        {
            long maxCount = DataCenter.BagData.GetItemNum(useId);
            e_sliderTxt.text = $"{slider.value}/{maxCount}";
        }

        protected override void OnOkBtn()
        {
            if (selectIndex == -1)
            {
                ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfChoiceChestTips2"));
                return;
            }
            SelectController.Instance.SendReqOptUseItem(useId, (int)(slider.value + 0.0001), selectIndex);
            CloseUI();
        }

        protected override void OnCencelBtn()
        {
            CloseUI();
        }
    }
}
