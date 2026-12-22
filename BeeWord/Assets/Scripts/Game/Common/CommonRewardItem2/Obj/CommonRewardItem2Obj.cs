#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
namespace Slot.Game
{
	public class CommonRewardItem2Obj : CommonRewardItem2ObjBase
	{
        public CommonStarHObj StarObj;

        private RewardData rewardData;
        public override void Init()
        {
            base.Init();
        }

        public void Refresh(RewardData data, bool showNum, bool showEffect = false, EquipEntity equipEntity = null)
        {
            rewardData = data;
            e_numTxt.gameObject.SetActive(showNum);
            var rewardType = rewardData.Type;
            StarObj.gameObject.SetActive(false);
            e_jobImg.gameObject.SetActive(false);
            e_qualityImg.gameObject.SetActive(rewardType != RewardType.Item);
            e_effectGo.SetActive(showEffect);
            switch (rewardType)
            {
                case RewardType.Item:
                    RefreshItem();
                    break;
                case RewardType.Equip:
                    RefreshEquip(equipEntity?.EquipCfg ?? ConfigCenter.EquipCfgColl.GetDataById(data.Id));
                    break;
            }
        }


        private void RefreshItem()
        {
            long itemNum = rewardData.Count;
            long maxNum = rewardData.MaxCount;
            e_numTxt.text = itemNum == 0 ? string.Empty : $"x{GameUtils.Num2Str(itemNum)}";
            var itemCfg = ConfigCenter.ItemCfgColl.GetDataById(rewardData.Id);
            //GameUtils.SetIconLenQuality(baseUI, e_qualityImg, itemCfg.Qlt);
            baseUI.SetImageSprite(e_iconImg, GameConst.IconItemPath, itemCfg.Icon);
        }

        private void RefreshEquip(EquipCfg cfg)
        {
            long itemNum = rewardData.Count;
            e_numTxt.text = itemNum == 0 ? string.Empty : $"x{GameUtils.Num2Str(itemNum)}";
            GameUtils.SetIconQuality(baseUI, e_qualityImg, DataUtils.GetHeroEquipColor(cfg));
            baseUI.SetImageSprite(e_iconImg, GameConst.IconEquipPath, cfg.Icon);
        }

        public void InitShowTipsClickListener()
        {
            e_btn.AddClickListener(ShowTipsUI);
        }

        public void SetEnableBtn(bool val)
        {
            e_btn.enabled = val;
        }

        public void InitHoldListener()
        {
            e_btn.AddLongClickListener(() =>
            {
                ShowTipsUI();
            });
        }

        public void ShowTipsUI()
        {
            if (GameUtils.IsNull(rewardData)) return;

            int rewardId = rewardData.Id;
            int rewardType = (int)rewardData.Type;
            switch (rewardType)
            {
                case (int)RewardType.Item:
                    {
                        ItemCfg itemCfg = ConfigCenter.ItemCfgColl.GetDataById(rewardId);
                        switch ((ItemShowType)itemCfg.ShowType)
                        {
                            case ItemShowType.SelectPartner:
                            case ItemShowType.SelectGem:
                                SelectController.Instance.OpenSelectRewardUI(rewardId, true);
                                break;
                            case ItemShowType.RandomChest:
                                CommonPopUIController.Instance.OpenRandomBoxPreviewUI(rewardId);
                                break;
                            default:
                                CommonPopUIController.Instance.OpenIconTips(e_btn.transform.position, rewardId);
                                break;
                        }
                    }
                    break;
                case (int)RewardType.Equip:
                    EquipController.Instance.OpenEquipPreviewUI(rewardId);
                    break;
            }
        }

        protected override void OnBtn()
        {
            ShowTipsUI();
        }
	}
}

#endif  // [disabled]
