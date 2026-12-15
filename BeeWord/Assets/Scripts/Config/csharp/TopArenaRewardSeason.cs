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
	public class TopArenaRewardSeasonCfg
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

		[Key(3)]
		[JsonProperty(PropertyName = "rankName")]
		public string RankName { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "rankIcon")]
		public string RankIcon { get; private set; }

		public TopArenaRewardSeasonCfg()
		{
		}

		[SerializationConstructor]
		public TopArenaRewardSeasonCfg(int Id, List<int> Rank, List<Reward> Rewards, string RankName, string RankIcon)
		{
			this.Id = Id;
			this.Rank = Rank;
			this.Rewards = Rewards;
			this.RankName = RankName;
			this.RankIcon = RankIcon;
		}
	}
	public partial class TopArenaRewardSeasonCfgCollection : CfgCollectionBase<TopArenaRewardSeasonCfg>
	{
		private const string dataPath = "TopArenaRewardSeason";
		private Dictionary<int, TopArenaRewardSeasonCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<TopArenaRewardSeasonCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TopArenaRewardSeasonCfg>();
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

			var config = await DataTableManager.LoadTableAsync<TopArenaRewardSeasonCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TopArenaRewardSeasonCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public TopArenaRewardSeasonCfg GetDataById(int id)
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