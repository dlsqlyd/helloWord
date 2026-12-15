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
	public class SeasonCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "nameKey")]
		public string NameKey { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "show")]
		public string Show { get; private set; }

		public SeasonCfg()
		{
		}

		[SerializationConstructor]
		public SeasonCfg(int Id, string NameKey, string Show)
		{
			this.Id = Id;
			this.NameKey = NameKey;
			this.Show = Show;
		}
	}
	public partial class SeasonCfgCollection : CfgCollectionBase<SeasonCfg>
	{
		private const string dataPath = "Season";
		private Dictionary<int, SeasonCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<SeasonCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SeasonCfg>();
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

			var config = await DataTableManager.LoadTableAsync<SeasonCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SeasonCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public SeasonCfg GetDataById(int id)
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