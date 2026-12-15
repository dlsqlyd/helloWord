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
	public class ReputationShopCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "item")]
		public List<Reward> Item { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "chapter")]
		public int Chapter { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "reputationLevel")]
		public int ReputationLevel { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "price")]
		public List<Consume> Price { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "limitType")]
		public int LimitType { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "limit")]
		public int Limit { get; private set; }

		public ReputationShopCfg()
		{
		}

		[SerializationConstructor]
		public ReputationShopCfg(int Id, List<Reward> Item, int Chapter, int ReputationLevel, List<Consume> Price, int LimitType, int Limit)
		{
			this.Id = Id;
			this.Item = Item;
			this.Chapter = Chapter;
			this.ReputationLevel = ReputationLevel;
			this.Price = Price;
			this.LimitType = LimitType;
			this.Limit = Limit;
		}
	}
	public partial class ReputationShopCfgCollection : CfgCollectionBase<ReputationShopCfg>
	{
		private const string dataPath = "ReputationShop";
		private Dictionary<int, ReputationShopCfg> idMapItems;
		private Dictionary<int, List<ReputationShopCfg>> chapterMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ReputationShopCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ReputationShopCfg>();
			chapterMapItems = new Dictionary<int, List<ReputationShopCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(chapterMapItems, item.Chapter, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<ReputationShopCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ReputationShopCfg>();
			chapterMapItems = new Dictionary<int, List<ReputationShopCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(chapterMapItems, item.Chapter, item);
			}

			loaded = true;
		}

		public ReputationShopCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<ReputationShopCfg> GetDataByChapter(int chapter)
		{
			Load();

			if(!chapterMapItems.TryGetValue(chapter, out var itemList))
			{
				return null;
			}
			return itemList;
		}

	}
}