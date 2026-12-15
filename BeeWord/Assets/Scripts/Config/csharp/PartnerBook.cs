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
	public class PartnerBookCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "bookInclude")]
		public List<int> BookInclude { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "bookReward")]
		public List<Reward> BookReward { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "bookName")]
		public string BookName { get; private set; }

		public PartnerBookCfg()
		{
		}

		[SerializationConstructor]
		public PartnerBookCfg(int Id, List<int> BookInclude, List<Reward> BookReward, string BookName)
		{
			this.Id = Id;
			this.BookInclude = BookInclude;
			this.BookReward = BookReward;
			this.BookName = BookName;
		}
	}
	public partial class PartnerBookCfgCollection : CfgCollectionBase<PartnerBookCfg>
	{
		private const string dataPath = "PartnerBook";
		private Dictionary<int, PartnerBookCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<PartnerBookCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, PartnerBookCfg>();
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

			var config = await DataTableManager.LoadTableAsync<PartnerBookCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, PartnerBookCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public PartnerBookCfg GetDataById(int id)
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