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
	public class FossilSummonCfg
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
		[JsonProperty(PropertyName = "guarantee")]
		public int Guarantee { get; private set; }

		public FossilSummonCfg()
		{
		}

		[SerializationConstructor]
		public FossilSummonCfg(int Id, List<Reward> Reward, int Weight, int Guarantee)
		{
			this.Id = Id;
			this.Reward = Reward;
			this.Weight = Weight;
			this.Guarantee = Guarantee;
		}
	}
	public partial class FossilSummonCfgCollection : CfgCollectionBase<FossilSummonCfg>
	{
		private const string dataPath = "FossilSummon";
		private Dictionary<int, FossilSummonCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<FossilSummonCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, FossilSummonCfg>();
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

			var config = await DataTableManager.LoadTableAsync<FossilSummonCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, FossilSummonCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public FossilSummonCfg GetDataById(int id)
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