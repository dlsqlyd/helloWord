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
	public class NormalShopCfg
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
		[JsonProperty(PropertyName = "box2Reward")]
		public List<Reward> Box2Reward { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "price")]
		public List<Consume> Price { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "limit")]
		public int Limit { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "off")]
		public int Off { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "level")]
		public int Level { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "unlockCondition")]
		public int UnlockCondition { get; private set; }

		public NormalShopCfg()
		{
		}

		[SerializationConstructor]
		public NormalShopCfg(int Id, int Type, List<Reward> Item, List<Reward> Box2Reward, List<Consume> Price, int Limit, int Off, int Level, int UnlockCondition)
		{
			this.Id = Id;
			this.Type = Type;
			this.Item = Item;
			this.Box2Reward = Box2Reward;
			this.Price = Price;
			this.Limit = Limit;
			this.Off = Off;
			this.Level = Level;
			this.UnlockCondition = UnlockCondition;
		}
	}
	public partial class NormalShopCfgCollection : CfgCollectionBase<NormalShopCfg>
	{
		private const string dataPath = "NormalShop";
		private Dictionary<int, NormalShopCfg> idMapItems;
		private Dictionary<int, List<NormalShopCfg>> typeMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<NormalShopCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, NormalShopCfg>();
			typeMapItems = new Dictionary<int, List<NormalShopCfg>>();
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

			var config = await DataTableManager.LoadTableAsync<NormalShopCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, NormalShopCfg>();
			typeMapItems = new Dictionary<int, List<NormalShopCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(typeMapItems, item.Type, item);
			}

			loaded = true;
		}

		public NormalShopCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<NormalShopCfg> GetDataByType(int type)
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