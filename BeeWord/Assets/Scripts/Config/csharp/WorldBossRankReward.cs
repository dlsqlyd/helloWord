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
	public class WorldBossRankRewardCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "num")]
		public List<int> Num { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		public WorldBossRankRewardCfg()
		{
		}

		[SerializationConstructor]
		public WorldBossRankRewardCfg(int Id, List<int> Num, List<Reward> Reward)
		{
			this.Id = Id;
			this.Num = Num;
			this.Reward = Reward;
		}
	}
	public partial class WorldBossRankRewardCfgCollection : CfgCollectionBase<WorldBossRankRewardCfg>
	{
		private const string dataPath = "WorldBossRankReward";
		private Dictionary<int, WorldBossRankRewardCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<WorldBossRankRewardCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, WorldBossRankRewardCfg>();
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

			var config = await DataTableManager.LoadTableAsync<WorldBossRankRewardCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, WorldBossRankRewardCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public WorldBossRankRewardCfg GetDataById(int id)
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