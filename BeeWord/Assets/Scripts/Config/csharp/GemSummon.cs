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
	public class GemSummonCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "gemId")]
		public int GemId { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "weight")]
		public int Weight { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "cost")]
		public List<Consume> Cost { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "weightType")]
		public int WeightType { get; private set; }

		public GemSummonCfg()
		{
		}

		[SerializationConstructor]
		public GemSummonCfg(int Id, int GemId, List<Reward> Reward, int Weight, List<Consume> Cost, int WeightType)
		{
			this.Id = Id;
			this.GemId = GemId;
			this.Reward = Reward;
			this.Weight = Weight;
			this.Cost = Cost;
			this.WeightType = WeightType;
		}
	}
	public partial class GemSummonCfgCollection : CfgCollectionBase<GemSummonCfg>
	{
		private const string dataPath = "GemSummon";
		private Dictionary<int, GemSummonCfg> idMapItems;
		private Dictionary<int, List<GemSummonCfg>> gemIdMapItems;
		private Dictionary<int, List<GemSummonCfg>> weightTypeMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<GemSummonCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GemSummonCfg>();
			gemIdMapItems = new Dictionary<int, List<GemSummonCfg>>();
			weightTypeMapItems = new Dictionary<int, List<GemSummonCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(gemIdMapItems, item.GemId, item);
				AddItem(weightTypeMapItems, item.WeightType, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<GemSummonCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GemSummonCfg>();
			gemIdMapItems = new Dictionary<int, List<GemSummonCfg>>();
			weightTypeMapItems = new Dictionary<int, List<GemSummonCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(gemIdMapItems, item.GemId, item);
				AddItem(weightTypeMapItems, item.WeightType, item);
			}

			loaded = true;
		}

		public GemSummonCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<GemSummonCfg> GetDataByGemId(int gemId)
		{
			Load();

			if(!gemIdMapItems.TryGetValue(gemId, out var itemList))
			{
				return null;
			}
			return itemList;
		}

		public List<GemSummonCfg> GetDataByWeightType(int weightType)
		{
			Load();

			if(!weightTypeMapItems.TryGetValue(weightType, out var itemList))
			{
				return null;
			}
			return itemList;
		}

	}
}