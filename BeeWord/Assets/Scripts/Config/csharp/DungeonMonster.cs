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
	public class DungeonMonsterCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "monsterId")]
		public List<int> MonsterId { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "ProbabilityReward")]
		public List<List<int>> ProbabilityReward { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "ProbabilityRewardLimit")]
		public int ProbabilityRewardLimit { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "taskReward")]
		public List<RandomRewardPer> TaskReward { get; private set; }

		public DungeonMonsterCfg()
		{
		}

		[SerializationConstructor]
		public DungeonMonsterCfg(int Id, List<int> MonsterId, List<Reward> Reward, List<List<int>> ProbabilityReward, int ProbabilityRewardLimit, List<RandomRewardPer> TaskReward)
		{
			this.Id = Id;
			this.MonsterId = MonsterId;
			this.Reward = Reward;
			this.ProbabilityReward = ProbabilityReward;
			this.ProbabilityRewardLimit = ProbabilityRewardLimit;
			this.TaskReward = TaskReward;
		}
	}
	public partial class DungeonMonsterCfgCollection : CfgCollectionBase<DungeonMonsterCfg>
	{
		private const string dataPath = "DungeonMonster";
		private Dictionary<int, DungeonMonsterCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<DungeonMonsterCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, DungeonMonsterCfg>();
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

			var config = await DataTableManager.LoadTableAsync<DungeonMonsterCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, DungeonMonsterCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public DungeonMonsterCfg GetDataById(int id)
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