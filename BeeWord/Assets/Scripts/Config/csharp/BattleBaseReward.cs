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
	public class BattleBaseRewardCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "interval")]
		public List<int> Interval { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "Reward")]
		public List<Reward> Reward { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "rewardKillRandom")]
		public List<List<int>> RewardKillRandom { get; private set; }

		public BattleBaseRewardCfg()
		{
		}

		[SerializationConstructor]
		public BattleBaseRewardCfg(int Id, List<int> Interval, List<Reward> Reward, List<List<int>> RewardKillRandom)
		{
			this.Id = Id;
			this.Interval = Interval;
			this.Reward = Reward;
			this.RewardKillRandom = RewardKillRandom;
		}
	}
	public partial class BattleBaseRewardCfgCollection : CfgCollectionBase<BattleBaseRewardCfg>
	{
		private const string dataPath = "BattleBaseReward";
		private Dictionary<int, BattleBaseRewardCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<BattleBaseRewardCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BattleBaseRewardCfg>();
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

			var config = await DataTableManager.LoadTableAsync<BattleBaseRewardCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BattleBaseRewardCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public BattleBaseRewardCfg GetDataById(int id)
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