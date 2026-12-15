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
	public class SeasonChallengeAchievementCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "points")]
		public int Points { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "rewards")]
		public List<Reward> Rewards { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "actId")]
		public int ActId { get; private set; }

		public SeasonChallengeAchievementCfg()
		{
		}

		[SerializationConstructor]
		public SeasonChallengeAchievementCfg(int Id, int Points, List<Reward> Rewards, int ActId)
		{
			this.Id = Id;
			this.Points = Points;
			this.Rewards = Rewards;
			this.ActId = ActId;
		}
	}
	public partial class SeasonChallengeAchievementCfgCollection : CfgCollectionBase<SeasonChallengeAchievementCfg>
	{
		private const string dataPath = "SeasonChallengeAchievement";
		private Dictionary<int, SeasonChallengeAchievementCfg> idMapItems;
		private Dictionary<int, List<SeasonChallengeAchievementCfg>> actIdMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<SeasonChallengeAchievementCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SeasonChallengeAchievementCfg>();
			actIdMapItems = new Dictionary<int, List<SeasonChallengeAchievementCfg>>();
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

			var config = await DataTableManager.LoadTableAsync<SeasonChallengeAchievementCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SeasonChallengeAchievementCfg>();
			actIdMapItems = new Dictionary<int, List<SeasonChallengeAchievementCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(actIdMapItems, item.ActId, item);
			}

			loaded = true;
		}

		public SeasonChallengeAchievementCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<SeasonChallengeAchievementCfg> GetDataByActId(int actId)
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