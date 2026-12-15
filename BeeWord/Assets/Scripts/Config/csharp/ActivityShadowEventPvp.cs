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
	public class ActivityShadowEventPvpCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "rewardChallenge")]
		public List<Reward> RewardChallenge { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "rewardChallengeRandom")]
		public List<List<int>> RewardChallengeRandom { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "rewardKill")]
		public List<Reward> RewardKill { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "rewardKillRandom")]
		public List<List<int>> RewardKillRandom { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "rewardKillDinoRandomTimes")]
		public int RewardKillDinoRandomTimes { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "rewardKillDinoRandom")]
		public List<List<int>> RewardKillDinoRandom { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "monsterRewardPreview")]
		public List<Reward> MonsterRewardPreview { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "rewardKillhelped")]
		public List<Reward> RewardKillhelped { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "rewardKillhelpedRandom")]
		public List<List<int>> RewardKillhelpedRandom { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "rewardKillhelpedDinoRandomTimes")]
		public int RewardKillhelpedDinoRandomTimes { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "rewardKillhelpedDinoRandom")]
		public List<List<int>> RewardKillhelpedDinoRandom { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "rewardHelp")]
		public List<Reward> RewardHelp { get; private set; }

		[Key(13)]
		[JsonProperty(PropertyName = "rewardHelpRandom")]
		public List<List<int>> RewardHelpRandom { get; private set; }

		[Key(14)]
		[JsonProperty(PropertyName = "map1")]
		public string Map1 { get; private set; }

		[Key(15)]
		[JsonProperty(PropertyName = "map2")]
		public string Map2 { get; private set; }

		public ActivityShadowEventPvpCfg()
		{
		}

		[SerializationConstructor]
		public ActivityShadowEventPvpCfg(int Id, List<Reward> RewardChallenge, List<List<int>> RewardChallengeRandom, List<Reward> RewardKill, List<List<int>> RewardKillRandom, int RewardKillDinoRandomTimes, List<List<int>> RewardKillDinoRandom, List<Reward> MonsterRewardPreview, List<Reward> RewardKillhelped, List<List<int>> RewardKillhelpedRandom, int RewardKillhelpedDinoRandomTimes, List<List<int>> RewardKillhelpedDinoRandom, List<Reward> RewardHelp, List<List<int>> RewardHelpRandom, string Map1, string Map2)
		{
			this.Id = Id;
			this.RewardChallenge = RewardChallenge;
			this.RewardChallengeRandom = RewardChallengeRandom;
			this.RewardKill = RewardKill;
			this.RewardKillRandom = RewardKillRandom;
			this.RewardKillDinoRandomTimes = RewardKillDinoRandomTimes;
			this.RewardKillDinoRandom = RewardKillDinoRandom;
			this.MonsterRewardPreview = MonsterRewardPreview;
			this.RewardKillhelped = RewardKillhelped;
			this.RewardKillhelpedRandom = RewardKillhelpedRandom;
			this.RewardKillhelpedDinoRandomTimes = RewardKillhelpedDinoRandomTimes;
			this.RewardKillhelpedDinoRandom = RewardKillhelpedDinoRandom;
			this.RewardHelp = RewardHelp;
			this.RewardHelpRandom = RewardHelpRandom;
			this.Map1 = Map1;
			this.Map2 = Map2;
		}
	}
	public partial class ActivityShadowEventPvpCfgCollection : CfgCollectionBase<ActivityShadowEventPvpCfg>
	{
		private const string dataPath = "ActivityShadowEventPvp";
		private Dictionary<int, ActivityShadowEventPvpCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ActivityShadowEventPvpCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityShadowEventPvpCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ActivityShadowEventPvpCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityShadowEventPvpCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ActivityShadowEventPvpCfg GetDataById(int id)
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