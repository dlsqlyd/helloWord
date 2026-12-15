using System.Collections.Generic;
using System.Linq;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class InventryMainUI : InventryMainUIBase
	{
		public override bool FullScreen => false;

		private List<ItemEntity> _itemList;

		private List<int> _bagTypeList;

		private GameObject _lastLightGo;

		private int _lastBagType;

		public override void Init()
		{
			base.Init();
			_bagTypeList = new List<int>(){0, 1, 2, 3, 4};
			// _bagTypeList.Sort((a, b) => a - b);
		}

		public override void OnClose()
		{
			base.OnClose();
			_lastLightGo = null;
		}

		public override void Refresh()
		{
			base.Refresh();
			RefreshText();
			_lastBagType = 0;
			e_tabScroll.RefillCells(_bagTypeList.Count);
		}

		private void RefreshText()
		{
			// e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCity4);
		}

		private void RefreshInventory(int bagType)
		{
			_lastBagType = bagType;
			if (bagType <= 0)
			{
				_itemList = DataCenter.BagData.itemList.FindAll(item => item.ItemCfg?.Page > 0);
				_itemList.Sort((a, b) =>
				{
					if (a.ItemCfg.Page != b.ItemCfg.Page)
					{
						return a.ItemCfg.Page - b.ItemCfg.Page;
					}
					if (a.ItemCfg.Qlt != b.ItemCfg.Qlt)
					{
						return b.ItemCfg.Qlt - a.ItemCfg.Qlt;
					}
					return a.ItemCfg.Id - b.ItemCfg.Id;
				});
			}
			else
			{
				_itemList = DataCenter.BagData.itemList.FindAll(item => item.ItemCfg?.Page == bagType);
			}
			for (int i = 0; i < _itemList.Count; i++)
			{
				if (_itemList[i].Id == ItemConst.ForgeUpTimeItemId)
				{
					_itemList.RemoveAt(i);
					break;
				}
			}
			
			e_bagScroll.RefillCells(_itemList.Count);
		}

		protected override void OnBagScrollInit(BaseCell baseCell)
		{
			var cell = baseCell as RewardCell;
			cell.SetParentUI(this);
			// cell.InitShowTipsClickListener();
		}

		protected override void OnBagScrollRefresh(int idx, BaseCell baseCell)
		{
			var cell = baseCell as RewardCell;
			int index = idx;
            cell.btn.AddClickListener(() =>
			{
                ItemEntity item = _itemList[index];
				switch((ItemShowType)item.ItemCfg.ShowType)
				{
					case ItemShowType.SelectPartner:
					case ItemShowType.SelectGem:
						{
							SelectController.Instance.OpenSelectRewardUI(item.ItemCfg.Id,false);
						}
						break;
					default:
						{
                            //后台报错修复。
                            if (cell.dataIndex < _itemList.Count)
                                InventoryController.Instance.OpenInventoryInfoUI(_itemList[cell.dataIndex]);
                            else
                                InventoryController.Instance.OpenInventoryInfoUI(_itemList[_itemList.Count - 1]);
                        }
						break;
				}
			});
			//后台报错。
			if(idx < _itemList.Count)
			{
				var item = _itemList[idx];
				cell.Refresh(new RewardData((int)RewardType.Item, item.Id, item.Num));
			} 
		}

		protected override void OnTabScrollInit(BaseCell baseCell)
		{
			var cell = baseCell as InventryMainUITabCell;
			cell.SetParentUI(this);
			cell.ClickTab += OnClickTab;
			cell.Init();
		}

		protected override void OnTabScrollRefresh(int idx, BaseCell baseCell)
		{
			var cell = baseCell as InventryMainUITabCell;
			cell.Refresh(_bagTypeList[idx], _lastBagType);
			cell.RefreshCellCenterPos(e_tabScroll as REScrollRectCommon, _bagTypeList.Count);
		}

		public override void InitEventListener()
		{
			DataEvent.BagContainer.AddListener<int>(BagEventType.BagItemChange, HandleBagItemChange);
			DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemNumChang);
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRecoveryItem, HandleRecoveryItem);
            GameEvent.BagContainer.AddListener(Bag.InventryMainUI, HandleInventryMainUI);
        }

		public override void RemoveEventListener()
		{
			DataEvent.BagContainer.RemoveListener<int>(BagEventType.BagItemChange, HandleBagItemChange);
			DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleItemNumChang);
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRecoveryItem, HandleRecoveryItem);
            GameEvent.BagContainer.RemoveListener(Bag.InventryMainUI, HandleInventryMainUI);
        }

		private void HandleInventryMainUI()
		{ 
			Refresh();
        }


        private void HandleBagItemChange(int itemId)
		{
			// RefreshInventory(_lastBagType);
		}

		private void HandleItemNumChang(int itemId)
		{
			// e_bagScroll.RefreshAll();
		}
		
		private void HandleRecoveryItem(IMessage message)
		{
			var data = message as RspRecoveryItem;
			if (data?.Status != 0)
			{
				return;
			}
			RefreshInventory(_lastBagType);
		}

		private void OnClickTab(int bagType, GameObject lightGo)
		{
			if (_lastLightGo != null)
			{
				_lastLightGo.SetActive(false);
			}
			lightGo.SetActive(true);
			_lastLightGo = lightGo;
			RefreshInventory(bagType);
		}

		protected override void OnCloseBtn()
		{
			CloseUI();
		}
	}
}
