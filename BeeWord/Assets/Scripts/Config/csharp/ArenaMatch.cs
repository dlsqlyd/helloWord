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
	public class ArenaMatchCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "point")]
		public int Point { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "powerInterval")]
		public List<int> PowerInterval { get; private set; }

		public ArenaMatchCfg()
		{
		}

		[SerializationConstructor]
		public ArenaMatchCfg(int Id, int Point, List<int> PowerInterval)
		{
			this.Id = Id;
			this.Point = Point;
			this.PowerInterval = PowerInterval;
		}
	}
	public partial class ArenaMatchCfgCollection : CfgCollectionBase<ArenaMatchCfg>
	{
		private const string dataPath = "ArenaMatch";
		private Dictionary<int, ArenaMatchCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ArenaMatchCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ArenaMatchCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ArenaMatchCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ArenaMatchCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ArenaMatchCfg GetDataById(int id)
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