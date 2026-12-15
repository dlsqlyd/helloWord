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
	public class BattleBaseMapCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "interval")]
		public List<int> Interval { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "map")]
		public string Map { get; private set; }

		public BattleBaseMapCfg()
		{
		}

		[SerializationConstructor]
		public BattleBaseMapCfg(int Id, List<int> Interval, string Map)
		{
			this.Id = Id;
			this.Interval = Interval;
			this.Map = Map;
		}
	}
	public partial class BattleBaseMapCfgCollection : CfgCollectionBase<BattleBaseMapCfg>
	{
		private const string dataPath = "BattleBaseMap";
		private Dictionary<int, BattleBaseMapCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<BattleBaseMapCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BattleBaseMapCfg>();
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

			var config = await DataTableManager.LoadTableAsync<BattleBaseMapCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BattleBaseMapCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public BattleBaseMapCfg GetDataById(int id)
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