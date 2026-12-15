using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using MessagePack;
using DH.Config;
using System;

using UnityEngine.Scripting;

namespace Slot.Config 
{
	[Preserve]
	[DHDataTableObject]
	[MessagePackObject]
	public class ShopCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "type")]
		public int Type { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "item")]
		public List<Reward> Item { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "order")]
		public int Order { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "buyType")]
		public int BuyType { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "priceDimond")]
		public int PriceDimond { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "limit")]
		public int Limit { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "limitWeek")]
		public int LimitWeek { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "functionOpen")]
		public int FunctionOpen { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "adRefresh")]
		public int AdRefresh { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "itemRandom")]
		public int ItemRandom { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "discount")]
		public int Discount { get; private set; }

		public ShopCfg()
		{
		}

		[SerializationConstructor]
		public ShopCfg(int Id, int Type, List<Reward> Item, int Order, int BuyType, int PriceDimond, int Limit, int LimitWeek, int FunctionOpen, int AdRefresh, int ItemRandom, int Discount)
		{
			this.Id = Id;
			this.Type = Type;
			this.Item = Item;
			this.Order = Order;
			this.BuyType = BuyType;
			this.PriceDimond = PriceDimond;
			this.Limit = Limit;
			this.LimitWeek = LimitWeek;
			this.FunctionOpen = FunctionOpen;
			this.AdRefresh = AdRefresh;
			this.ItemRandom = ItemRandom;
			this.Discount = Discount;
		}
	}
	public partial class ShopCfgCollection : CfgCollectionBase<ShopCfg>
	{
		private const string dataPath = "Shop";
		private Dictionary<int, ShopCfg> idMapItems;
		private Dictionary<int, List<ShopCfg>> typeMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ShopCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ShopCfg>();
			typeMapItems = new Dictionary<int, List<ShopCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(typeMapItems, item.Type, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<ShopCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ShopCfg>();
			typeMapItems = new Dictionary<int, List<ShopCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(typeMapItems, item.Type, item);
			}

			loaded = true;
		}

		public ShopCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<ShopCfg> GetDataByType(int type)
		{
			Load();

			if(!typeMapItems.TryGetValue(type, out var itemList))
			{
				return null;
			}
			return itemList;
		}

	}
}