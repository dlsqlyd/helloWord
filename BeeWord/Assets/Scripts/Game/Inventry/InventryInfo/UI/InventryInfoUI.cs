using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using UnityEngine.Serialization;

namespace Slot.Game
{
	public class InventryInfoUI : InventryInfoUIBase
	{
		public override bool FullScreen => false;

		public RewardCell rewardCell;
		
		public InventrySkipObj skipObj;

		public List<InventrySkipObj> skipObjs = new();
		
		private ItemEntity _itemEntity;

		public override void Init()
		{
			base.Init();
			rewardCell.SetParentUI(this);
			rewardCell.btn.RemoveClickListener();
			skipObjs.ForEach(obj =>
			{
				obj.SetBaseUI(this);
				obj.Init();
				obj.Skip += OnSkip;
			});
		}

		public override void Refresh()
		{
			base.Refresh();
			RefreshText();
			_itemEntity = (ItemEntity)uiParams[0];
			RefreshView();
		}

		private void RefreshText()
		{
			// e_descTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfItem6);
			// e_useTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfItem7);
			// e_sellTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquip18);
		}

		private void RefreshView()
		{
			rewardCell.Refresh(new RewardData((int)RewardType.Item, _itemEntity.Id, _itemEntity.Num));
			
			var itemLangCfg = ConfigCenter.ItemLanguageCfgColl.GetDataById(_itemEntity.Id);
			GameUtils.SetTmpTextQltColor(e_titleTxt, _itemEntity.Quality);
			e_titleTxt.text = itemLangCfg.Name;

			e_descTxt.text = itemLangCfg.Explain;

			var hasUseRoute = _itemEntity.ItemCfg.TaskGo?.Count > 0;
			e_useTitleGo.SetActive(hasUseRoute);
			e_useLayoutGo.SetActive(hasUseRoute);
			if (hasUseRoute)
			{
				skipObjs.ForEach(obj =>
				{
					obj.gameObject.SetActive(false);
				});
				for (var i = 0; i < _itemEntity.ItemCfg.TaskGo.Count; i++)
				{
					if (i < skipObjs.Count)
					{
						skipObjs[i].Refresh(_itemEntity.ItemCfg.TaskGo[i]);
						skipObjs[i].gameObject.SetActive(true);
					}
					else
					{
						var obj = Instantiate(skipObj.gameObject, e_useLayoutGo.transform).GetComponent<InventrySkipObj>();
						obj.SetBaseUI(this);
						obj.Init();
						obj.Skip += OnSkip;
						skipObjs.Add(obj);
						obj.Refresh(_itemEntity.ItemCfg.TaskGo[i]);
					}
				}
				GridLayoutGroup layoutGroup = e_useLayoutGo.GetComponent<GridLayoutGroup>();
				if(_itemEntity.ItemCfg.TaskGo.Count == 1)
					layoutGroup.childAlignment = TextAnchor.UpperCenter;
				else
					layoutGroup.childAlignment = TextAnchor.UpperLeft;
			}
			
			e_sellBtnGo.gameObject.SetActive(_itemEntity.ItemCfg.Recovery > 0);
			
			LayoutRebuilder.ForceRebuildLayoutImmediate(e_descBgGo.transform as RectTransform);
			LayoutRebuilder.ForceRebuildLayoutImmediate(e_bgRtf);
		}
		
		public override void InitEventListener()
		{
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRecoveryItem, HandleRecoveryItem);
		}

		public override void RemoveEventListener()
		{
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRecoveryItem, HandleRecoveryItem);
		}

		private void HandleRecoveryItem(IMessage message)
		{
			var data = message as RspRecoveryItem;
			if (data?.Status != 0)
			{
				return;
			}
			CloseUI();
		}

		private void OnSkip()
		{
			// InventoryController.Instance.CloseInventoryUI();
			// CloseUI();
		}

		protected override void OnSellBtn()
		{
			CommonPopUIController.Instance.OpenSellConfirm(_itemEntity.Id, _itemEntity.Num);
		}

		protected override void OnCloseBtn()
		{
			CloseUI();
		}
	}
}
