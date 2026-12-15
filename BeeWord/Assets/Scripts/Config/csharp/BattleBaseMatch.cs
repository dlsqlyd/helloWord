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
	public class BattleBaseMatchCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "interval")]
		public List<int> Interval { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "add")]
		public List<int> Add { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "minus")]
		public List<int> Minus { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "time")]
		public List<int> Time { get; private set; }

		public BattleBaseMatchCfg()
		{
		}

		[SerializationConstructor]
		public BattleBaseMatchCfg(int Id, List<int> Interval, List<int> Add, List<int> Minus, List<int> Time)
		{
			this.Id = Id;
			this.Interval = Interval;
			this.Add = Add;
			this.Minus = Minus;
			this.Time = Time;
		}
	}
	public partial class BattleBaseMatchCfgCollection : CfgCollectionBase<BattleBaseMatchCfg>
	{
		private const string dataPath = "BattleBaseMatch";
		private Dictionary<int, BattleBaseMatchCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<BattleBaseMatchCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BattleBaseMatchCfg>();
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

			var config = await DataTableManager.LoadTableAsync<BattleBaseMatchCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BattleBaseMatchCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public BattleBaseMatchCfg GetDataById(int id)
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