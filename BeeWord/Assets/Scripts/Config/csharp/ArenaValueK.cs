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
	public class ArenaValueKCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "down")]
		public int Down { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "top")]
		public int Top { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "valueK")]
		public int ValueK { get; private set; }

		public ArenaValueKCfg()
		{
		}

		[SerializationConstructor]
		public ArenaValueKCfg(int Id, int Down, int Top, int ValueK)
		{
			this.Id = Id;
			this.Down = Down;
			this.Top = Top;
			this.ValueK = ValueK;
		}
	}
	public partial class ArenaValueKCfgCollection : CfgCollectionBase<ArenaValueKCfg>
	{
		private const string dataPath = "ArenaValueK";
		private Dictionary<int, ArenaValueKCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ArenaValueKCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ArenaValueKCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ArenaValueKCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ArenaValueKCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ArenaValueKCfg GetDataById(int id)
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