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
	public class ArenaRewardAchievementCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "scoreId")]
		public int ScoreId { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "conditionPoint")]
		public int ConditionPoint { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "rewards")]
		public List<Reward> Rewards { get; private set; }

		public ArenaRewardAchievementCfg()
		{
		}

		[SerializationConstructor]
		public ArenaRewardAchievementCfg(int Id, int ScoreId, int ConditionPoint, List<Reward> Rewards)
		{
			this.Id = Id;
			this.ScoreId = ScoreId;
			this.ConditionPoint = ConditionPoint;
			this.Rewards = Rewards;
		}
	}
	public partial class ArenaRewardAchievementCfgCollection : CfgCollectionBase<ArenaRewardAchievementCfg>
	{
		private const string dataPath = "ArenaRewardAchievement";
		private Dictionary<int, ArenaRewardAchievementCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ArenaRewardAchievementCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ArenaRewardAchievementCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ArenaRewardAchievementCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ArenaRewardAchievementCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ArenaRewardAchievementCfg GetDataById(int id)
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