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
	public class SummonRewardCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "poolType")]
		public int PoolType { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "weight")]
		public List<int> Weight { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "guarantee")]
		public int Guarantee { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "hero")]
		public int Hero { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "cost")]
		public List<Consume> Cost { get; private set; }

		public SummonRewardCfg()
		{
		}

		[SerializationConstructor]
		public SummonRewardCfg(int Id, int PoolType, List<Reward> Reward, List<int> Weight, int Guarantee, int Hero, List<Consume> Cost)
		{
			this.Id = Id;
			this.PoolType = PoolType;
			this.Reward = Reward;
			this.Weight = Weight;
			this.Guarantee = Guarantee;
			this.Hero = Hero;
			this.Cost = Cost;
		}
	}
	public partial class SummonRewardCfgCollection : CfgCollectionBase<SummonRewardCfg>
	{
		private const string dataPath = "SummonReward";
		private Dictionary<int, SummonRewardCfg> idMapItems;
		private Dictionary<int, List<SummonRewardCfg>> poolTypeMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<SummonRewardCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SummonRewardCfg>();
			poolTypeMapItems = new Dictionary<int, List<SummonRewardCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(poolTypeMapItems, item.PoolType, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<SummonRewardCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SummonRewardCfg>();
			poolTypeMapItems = new Dictionary<int, List<SummonRewardCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(poolTypeMapItems, item.PoolType, item);
			}

			loaded = true;
		}

		public SummonRewardCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<SummonRewardCfg> GetDataByPoolType(int poolType)
		{
			Load();

			if(!poolTypeMapItems.TryGetValue(poolType, out var itemList))
			{
				return null;
			}
			return itemList;
		}

		public SummonRewardCfg GetDataByPoolTypeHero(int poolType, int hero)
		{
			Load();

			Predicate<SummonRewardCfg> predicate = cfg => cfg.PoolType == poolType && cfg.Hero == hero;
			return GetData(predicate);
		}
	}
}