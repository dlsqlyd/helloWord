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
	public class PartnerSummonCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "weight")]
		public int Weight { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "cost")]
		public List<Consume> Cost { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "guarantee")]
		public int Guarantee { get; private set; }

		public PartnerSummonCfg()
		{
		}

		[SerializationConstructor]
		public PartnerSummonCfg(int Id, List<Reward> Reward, int Weight, List<Consume> Cost, int Guarantee)
		{
			this.Id = Id;
			this.Reward = Reward;
			this.Weight = Weight;
			this.Cost = Cost;
			this.Guarantee = Guarantee;
		}
	}
	public partial class PartnerSummonCfgCollection : CfgCollectionBase<PartnerSummonCfg>
	{
		private const string dataPath = "PartnerSummon";
		private Dictionary<int, PartnerSummonCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<PartnerSummonCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, PartnerSummonCfg>();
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

			var config = await DataTableManager.LoadTableAsync<PartnerSummonCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, PartnerSummonCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public PartnerSummonCfg GetDataById(int id)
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