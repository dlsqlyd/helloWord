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
	public class ActivityAgencyBattlepassCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "level")]
		public int Level { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "rewardLv")]
		public int RewardLv { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "normalReward")]
		public List<Reward> NormalReward { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "braveReward")]
		public List<Reward> BraveReward { get; private set; }

		public ActivityAgencyBattlepassCfg()
		{
		}

		[SerializationConstructor]
		public ActivityAgencyBattlepassCfg(int Id, int Level, int RewardLv, List<Reward> NormalReward, List<Reward> BraveReward)
		{
			this.Id = Id;
			this.Level = Level;
			this.RewardLv = RewardLv;
			this.NormalReward = NormalReward;
			this.BraveReward = BraveReward;
		}
	}
	public partial class ActivityAgencyBattlepassCfgCollection : CfgCollectionBase<ActivityAgencyBattlepassCfg>
	{
		private const string dataPath = "ActivityAgencyBattlepass";
		private Dictionary<int, ActivityAgencyBattlepassCfg> idMapItems;
		private Dictionary<int, List<ActivityAgencyBattlepassCfg>> rewardLvMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ActivityAgencyBattlepassCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityAgencyBattlepassCfg>();
			rewardLvMapItems = new Dictionary<int, List<ActivityAgencyBattlepassCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(rewardLvMapItems, item.RewardLv, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<ActivityAgencyBattlepassCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityAgencyBattlepassCfg>();
			rewardLvMapItems = new Dictionary<int, List<ActivityAgencyBattlepassCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(rewardLvMapItems, item.RewardLv, item);
			}

			loaded = true;
		}

		public ActivityAgencyBattlepassCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<ActivityAgencyBattlepassCfg> GetDataByRewardLv(int rewardLv)
		{
			Load();

			if(!rewardLvMapItems.TryGetValue(rewardLv, out var itemList))
			{
				return null;
			}
			return itemList;
		}

	}
}