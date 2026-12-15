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
	public class SummonGachaCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "poolType")]
		public int PoolType { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "itemCost")]
		public int ItemCost { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "itemCost1")]
		public int ItemCost1 { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "mmuGuarantee")]
		public int MmuGuarantee { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "lvTimes")]
		public List<int> LvTimes { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "probabilityShow")]
		public List<List<int>> ProbabilityShow { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "lvTReward")]
		public List<Reward> LvTReward { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "dailyLimit")]
		public int DailyLimit { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "addPower")]
		public int AddPower { get; private set; }

		public SummonGachaCfg()
		{
		}

		[SerializationConstructor]
		public SummonGachaCfg(int Id, int PoolType, int ItemCost, int ItemCost1, int MmuGuarantee, List<int> LvTimes, List<List<int>> ProbabilityShow, List<Reward> LvTReward, int DailyLimit, int AddPower)
		{
			this.Id = Id;
			this.PoolType = PoolType;
			this.ItemCost = ItemCost;
			this.ItemCost1 = ItemCost1;
			this.MmuGuarantee = MmuGuarantee;
			this.LvTimes = LvTimes;
			this.ProbabilityShow = ProbabilityShow;
			this.LvTReward = LvTReward;
			this.DailyLimit = DailyLimit;
			this.AddPower = AddPower;
		}
	}
	public partial class SummonGachaCfgCollection : CfgCollectionBase<SummonGachaCfg>
	{
		private const string dataPath = "SummonGacha";
		private Dictionary<int, SummonGachaCfg> idMapItems;
		private Dictionary<int, List<SummonGachaCfg>> poolTypeMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<SummonGachaCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SummonGachaCfg>();
			poolTypeMapItems = new Dictionary<int, List<SummonGachaCfg>>();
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

			var config = await DataTableManager.LoadTableAsync<SummonGachaCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SummonGachaCfg>();
			poolTypeMapItems = new Dictionary<int, List<SummonGachaCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(poolTypeMapItems, item.PoolType, item);
			}

			loaded = true;
		}

		public SummonGachaCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<SummonGachaCfg> GetDataByPoolType(int poolType)
		{
			Load();

			if(!poolTypeMapItems.TryGetValue(poolType, out var itemList))
			{
				return null;
			}
			return itemList;
		}

	}
}