#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;

namespace Slot.Game
{
	public class CommonConsume2Obj : CommonConsume2ObjBase
	{
        public int Id { get; private set; }
        public bool Enough { get; private set; }
        public long Cost { get; private set; }
        public bool IsAddListener = true;

        private bool showColor, showOwnNum;

        private bool showItemTips;

        private long ownNum;

        public override void Init()
        {
            base.Init();
            var btn = e_iconImg.GetComponent<UIClickEvent>();
            btn.AddClickListener(OnClickItem);
        }

        public void Refresh(int itemId, long cost, bool showColor = true, bool showOwnNum = true, bool showBg = false, bool showItemTips = true)
        {
            Id = itemId;
            this.showColor = showColor;
            this.showOwnNum = showOwnNum;
            this.showItemTips = showItemTips;
            e_iconImg.raycastTarget = showItemTips;
            Cost = cost;
            RefreshNum();
            var itemCfg = ConfigCenter.ItemCfgColl.GetDataById(itemId);
            baseUI.SetImageSprite(e_iconImg, GameConst.IconItemPath, itemCfg.Icon);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_consumeTxt.transform.parent as RectTransform);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_layoutRtf);
        }



        public void RefreshShowNum(string str)
        {
            e_consumeTxt.text = str;
        }

    
        private void RefreshNum()
        {
            this.ownNum = DataCenter.BagData.GetItemNum(Id);
            Enough = ownNum > 0 && ownNum >= Cost;

            if (showColor)
            {
                string constColor = Enough ? GameConst.Green1Golor : GameConst.Red1Color;
                e_consumeTxt.text = showOwnNum 
                    ? $"<color={constColor}>{GameUtils.Num2Str(ownNum)}</color>/{GameUtils.Num2Str(Cost)}"
                    : $"<color={constColor}>{GameUtils.Num2Str(Cost)}</color>";
            }
            else
            {
                e_consumeTxt.text = showOwnNum 
                    ? $"{GameUtils.Num2Str(ownNum)}/{GameUtils.Num2Str(Cost)}" 
                    : GameUtils.Num2Str(Cost);
            }
        }

        private void OnClickItem()
        {
            if (!showItemTips) return;

            var itemCfg = ConfigCenter.ItemCfgColl.GetDataById(Id);
            if (itemCfg != null && itemCfg.ChoiceChest > 0)
            {
                //CommonPopUIController.Instance.OpenUseItemUI(Id);
            }
            else
            {
                RectTransform iconRtf = (RectTransform)e_iconImg.transform;
                CommonPopUIController.Instance.OpenIconTips(iconRtf.position, Id);
            }
        }

        public override void InitEventListener()
        {
            if (IsAddListener)
                DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
        }

        public override void RemoveEventListener()
        {
            if (IsAddListener)
                DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
        }

        private void HandleItemNumChange(int itemId)
        {
            if (itemId != Id) return;
            RefreshNum();
        }
    }
}

#endif  // [disabled]
