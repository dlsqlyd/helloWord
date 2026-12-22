#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;

namespace Slot.Game
{
	public class CommonConsumeObj : CommonConsumeObjBase
	{
        public int Id { get; private set; }
        public long Value { get; private set; }
        public bool Enough { get; private set; }

        private bool showColor, showOwnNum;

        private bool showItemTips;

        private long ownNum;

        public override void Init()
        {
            base.Init();
            var btn = e_iconImg.GetComponent<UIClickEvent>();
            btn.AddClickListener(OnClickItem);
        }

        public void Refresh(Consume consume, bool showColor = true, bool showOwnNum = true, bool showBg = false, bool showItemTips = true, bool showGrey = false)
        {
            Refresh(consume.Id, consume.Count, showColor, showOwnNum, showBg, showItemTips, showGrey);
        }

        public void Refresh(int itemId, long costValue, bool showColor = true, bool showOwnNum = true, bool showBg = false, bool showItemTips = true, bool showGrey = false)
        {
            long ownNum = DataCenter.BagData.GetItemNum(itemId);
            Refresh(itemId, costValue, ownNum, showColor, showOwnNum, showBg, showItemTips, showGrey);
        }

        public void Refresh(int itemId, long costValue, long ownValue, bool showColor = true, bool showOwnNum = true, bool showBg = false, bool showItemTips = true, bool showGrey = false)
        {
            Id = itemId;
            Value = costValue;
            this.showColor = showColor;
            this.showOwnNum = showOwnNum;
            this.showItemTips = showItemTips;
            e_iconImg.raycastTarget = showItemTips;
            RefreshNum(ownValue, showGrey);
            var itemCfg = ConfigCenter.ItemCfgColl.GetDataById(itemId);
            baseUI.SetImageSprite(e_iconImg, GameConst.IconItemPath, itemCfg.Icon);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_consumeTxt.transform.parent as RectTransform);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_layoutRtf);
        }



        public void RefreshShowNum(string str)
        {
            e_consumeTxt.text = str;
        }

        public void SetGrey(bool grey)
        {
            GameUtils.SetGrey(e_iconImg, grey);
            GameUtils.SetGreyText(e_consumeTxt, grey);
            RefreshNum(ownNum, grey);
        }

        private void RefreshNum(long ownNum = -1, bool showGrey = false)
        {
            if (ownNum < 0) ownNum = DataCenter.BagData.GetItemNum(Id);
            this.ownNum = ownNum;
            Enough = ownNum >= Value;
            if (showColor && !showGrey)
            {
                if (!Enough)
                {
                    e_consumeTxt.text = showOwnNum ? $"<color={GameConst.Red1Color}>{GameUtils.Num2Str(ownNum)}</color>/{GameUtils.Num2Str(Value)}" : $"<color={GameConst.Red1Color}>{GameUtils.Num2Str(Value)}</color>";
                }
                else
                {
                    e_consumeTxt.text = showOwnNum ? $"<color={GameConst.Green1Golor}>{GameUtils.Num2Str(ownNum)}</color>/{GameUtils.Num2Str(Value)}" : $"<color={GameConst.Green1Golor}>{GameUtils.Num2Str(Value)}</color>";
                }
            }
            else
                e_consumeTxt.text = showOwnNum ? GameUtils.Num2Str(ownNum) + "/" + GameUtils.Num2Str(Value) : GameUtils.Num2Str(Value);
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
            DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
        }

        public override void RemoveEventListener()
        {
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
