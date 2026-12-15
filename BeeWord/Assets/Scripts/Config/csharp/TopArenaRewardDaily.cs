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
	public class TopArenaRewardDailyCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "rank")]
		public List<int> Rank { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "rewards")]
		public List<Reward> Rewards { get; private set; }

		public TopArenaRewardDailyCfg()
		{
		}

		[SerializationConstructor]
		public TopArenaRewardDailyCfg(int Id, List<int> Rank, List<Reward> Rewards)
		{
			this.Id = Id;
			this.Rank = Rank;
			this.Rewards = Rewards;
		}
	}
	public partial class TopArenaRewardDailyCfgCollection : CfgCollectionBase<TopArenaRewardDailyCfg>
	{
		private const string dataPath = "TopArenaRewardDaily";
		private Dictionary<int, TopArenaRewardDailyCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<TopArenaRewardDailyCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TopArenaRewardDailyCfg>();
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

			var config = await DataTableManager.LoadTableAsync<TopArenaRewardDailyCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TopArenaRewardDailyCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public TopArenaRewardDailyCfg GetDataById(int id)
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