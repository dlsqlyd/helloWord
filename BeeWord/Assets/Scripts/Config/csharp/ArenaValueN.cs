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
	public class ArenaValueNCfg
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
		[JsonProperty(PropertyName = "valueN")]
		public int ValueN { get; private set; }

		public ArenaValueNCfg()
		{
		}

		[SerializationConstructor]
		public ArenaValueNCfg(int Id, int Down, int Top, int ValueN)
		{
			this.Id = Id;
			this.Down = Down;
			this.Top = Top;
			this.ValueN = ValueN;
		}
	}
	public partial class ArenaValueNCfgCollection : CfgCollectionBase<ArenaValueNCfg>
	{
		private const string dataPath = "ArenaValueN";
		private Dictionary<int, ArenaValueNCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ArenaValueNCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ArenaValueNCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ArenaValueNCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ArenaValueNCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ArenaValueNCfg GetDataById(int id)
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