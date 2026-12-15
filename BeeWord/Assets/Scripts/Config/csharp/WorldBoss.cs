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
	public class WorldBossCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "monsterId")]
		public int MonsterId { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "rewardChallenge")]
		public List<Reward> RewardChallenge { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "rewardShow")]
		public List<Reward> RewardShow { get; private set; }

		public WorldBossCfg()
		{
		}

		[SerializationConstructor]
		public WorldBossCfg(int Id, int MonsterId, List<Reward> RewardChallenge, List<Reward> RewardShow)
		{
			this.Id = Id;
			this.MonsterId = MonsterId;
			this.RewardChallenge = RewardChallenge;
			this.RewardShow = RewardShow;
		}
	}
	public partial class WorldBossCfgCollection : CfgCollectionBase<WorldBossCfg>
	{
		private const string dataPath = "WorldBoss";
		private Dictionary<int, WorldBossCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<WorldBossCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, WorldBossCfg>();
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

			var config = await DataTableManager.LoadTableAsync<WorldBossCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, WorldBossCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public WorldBossCfg GetDataById(int id)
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