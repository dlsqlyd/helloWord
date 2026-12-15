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
	public class SummonBoxRewardCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "type")]
		public int Type { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "power")]
		public int Power { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		public SummonBoxRewardCfg()
		{
		}

		[SerializationConstructor]
		public SummonBoxRewardCfg(int Id, int Type, int Power, List<Reward> Reward)
		{
			this.Id = Id;
			this.Type = Type;
			this.Power = Power;
			this.Reward = Reward;
		}
	}
	public partial class SummonBoxRewardCfgCollection : CfgCollectionBase<SummonBoxRewardCfg>
	{
		private const string dataPath = "SummonBoxReward";
		private Dictionary<int, SummonBoxRewardCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<SummonBoxRewardCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SummonBoxRewardCfg>();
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

			var config = await DataTableManager.LoadTableAsync<SummonBoxRewardCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SummonBoxRewardCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public SummonBoxRewardCfg GetDataById(int id)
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