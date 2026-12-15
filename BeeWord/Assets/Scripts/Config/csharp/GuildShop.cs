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
	public class GuildShopCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "item")]
		public List<Reward> Item { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "priceMedal")]
		public List<Consume> PriceMedal { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "limit")]
		public int Limit { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "guildLv")]
		public int GuildLv { get; private set; }

		public GuildShopCfg()
		{
		}

		[SerializationConstructor]
		public GuildShopCfg(int Id, List<Reward> Item, List<Consume> PriceMedal, int Limit, int GuildLv)
		{
			this.Id = Id;
			this.Item = Item;
			this.PriceMedal = PriceMedal;
			this.Limit = Limit;
			this.GuildLv = GuildLv;
		}
	}
	public partial class GuildShopCfgCollection : CfgCollectionBase<GuildShopCfg>
	{
		private const string dataPath = "GuildShop";
		private Dictionary<int, GuildShopCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<GuildShopCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GuildShopCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<GuildShopCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GuildShopCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public GuildShopCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

	}
}