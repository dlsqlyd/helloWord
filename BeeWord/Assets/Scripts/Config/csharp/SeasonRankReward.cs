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
	public class SeasonRankRewardCfg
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
		[JsonProperty(PropertyName = "actId")]
		public int ActId { get; private set; }

		public SeasonRankRewardCfg()
		{
		}

		[SerializationConstructor]
		public SeasonRankRewardCfg(int Id, List<int> Rank, List<Reward> Rewards, int ActId)
		{
			this.Id = Id;
			this.Rank = Rank;
			this.Rewards = Rewards;
			this.ActId = ActId;
		}
	}
	public partial class SeasonRankRewardCfgCollection : CfgCollectionBase<SeasonRankRewardCfg>
	{
		private const string dataPath = "SeasonRankReward";
		private Dictionary<int, SeasonRankRewardCfg> idMapItems;
		private Dictionary<int, List<SeasonRankRewardCfg>> actIdMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<SeasonRankRewardCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SeasonRankRewardCfg>();
			actIdMapItems = new Dictionary<int, List<SeasonRankRewardCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(actIdMapItems, item.ActId, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<SeasonRankRewardCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SeasonRankRewardCfg>();
			actIdMapItems = new Dictionary<int, List<SeasonRankRewardCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(actIdMapItems, item.ActId, item);
			}

			loaded = true;
		}

		public SeasonRankRewardCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<SeasonRankRewardCfg> GetDataByActId(int actId)
		{
			Load();

			if(!actIdMapItems.TryGetValue(actId, out var itemList))
			{
				return null;
			}
			return itemList;
		}

	}
}