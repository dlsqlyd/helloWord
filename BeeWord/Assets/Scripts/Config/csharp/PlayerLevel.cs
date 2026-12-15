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
	public class PlayerLevelCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "allitem")]
		public long Allitem { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "juiceReward")]
		public int JuiceReward { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "item")]
		public long Item { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "reward")]
		public int Reward { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "rewardSum")]
		public int RewardSum { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "mainTask")]
		public int MainTask { get; private set; }

		public PlayerLevelCfg()
		{
		}

		[SerializationConstructor]
		public PlayerLevelCfg(int Id, long Allitem, int JuiceReward, long Item, int Reward, int RewardSum, int MainTask)
		{
			this.Id = Id;
			this.Allitem = Allitem;
			this.JuiceReward = JuiceReward;
			this.Item = Item;
			this.Reward = Reward;
			this.RewardSum = RewardSum;
			this.MainTask = MainTask;
		}
	}
	public partial class PlayerLevelCfgCollection : CfgCollectionBase<PlayerLevelCfg>
	{
		private const string dataPath = "PlayerLevel";
		private Dictionary<int, PlayerLevelCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<PlayerLevelCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, PlayerLevelCfg>();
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

			var config = await DataTableManager.LoadTableAsync<PlayerLevelCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, PlayerLevelCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public PlayerLevelCfg GetDataById(int id)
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