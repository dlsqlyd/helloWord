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
	public class TowerCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "type")]
		public int Type { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "floor")]
		public int Floor { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "power")]
		public int Power { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "cost")]
		public int Cost { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "freeTimes")]
		public int FreeTimes { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "sweep")]
		public List<int> Sweep { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "rewardFirst")]
		public List<Reward> RewardFirst { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "rewardSweep")]
		public List<Reward> RewardSweep { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "monster")]
		public List<List<int>> Monster { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "battleMap")]
		public string BattleMap { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "Monsterbg")]
		public string Monsterbg { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "pagebg")]
		public string Pagebg { get; private set; }

		public TowerCfg()
		{
		}

		[SerializationConstructor]
		public TowerCfg(int Id, int Type, int Floor, int Power, int Cost, int FreeTimes, List<int> Sweep, List<Reward> RewardFirst, List<Reward> RewardSweep, List<List<int>> Monster, string BattleMap, string Monsterbg, string Pagebg)
		{
			this.Id = Id;
			this.Type = Type;
			this.Floor = Floor;
			this.Power = Power;
			this.Cost = Cost;
			this.FreeTimes = FreeTimes;
			this.Sweep = Sweep;
			this.RewardFirst = RewardFirst;
			this.RewardSweep = RewardSweep;
			this.Monster = Monster;
			this.BattleMap = BattleMap;
			this.Monsterbg = Monsterbg;
			this.Pagebg = Pagebg;
		}
	}
	public partial class TowerCfgCollection : CfgCollectionBase<TowerCfg>
	{
		private const string dataPath = "Tower";
		private Dictionary<int, TowerCfg> idMapItems;
		private Dictionary<int, List<TowerCfg>> typeMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<TowerCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TowerCfg>();
			typeMapItems = new Dictionary<int, List<TowerCfg>>();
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

			var config = await DataTableManager.LoadTableAsync<TowerCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TowerCfg>();
			typeMapItems = new Dictionary<int, List<TowerCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(typeMapItems, item.Type, item);
			}

			loaded = true;
		}

		public TowerCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<TowerCfg> GetDataByType(int type)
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