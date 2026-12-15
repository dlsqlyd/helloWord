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
	public class BattlePassCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "type")]
		public int Type { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "level")]
		public int Level { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "rewardLv")]
		public int RewardLv { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "normalReward")]
		public List<Reward> NormalReward { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "braveReward")]
		public List<Reward> BraveReward { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "braveChoiceReward")]
		public List<Reward> BraveChoiceReward { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "ChoiceRewardType")]
		public int ChoiceRewardType { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "typeId")]
		public int TypeId { get; private set; }

		public BattlePassCfg()
		{
		}

		[SerializationConstructor]
		public BattlePassCfg(int Id, int Type, int Level, int RewardLv, List<Reward> NormalReward, List<Reward> BraveReward, List<Reward> BraveChoiceReward, int ChoiceRewardType, int TypeId)
		{
			this.Id = Id;
			this.Type = Type;
			this.Level = Level;
			this.RewardLv = RewardLv;
			this.NormalReward = NormalReward;
			this.BraveReward = BraveReward;
			this.BraveChoiceReward = BraveChoiceReward;
			this.ChoiceRewardType = ChoiceRewardType;
			this.TypeId = TypeId;
		}
	}
	public partial class BattlePassCfgCollection : CfgCollectionBase<BattlePassCfg>
	{
		private const string dataPath = "BattlePass";
		private Dictionary<int, BattlePassCfg> idMapItems;
		private Dictionary<int, List<BattlePassCfg>> typeMapItems;
		private Dictionary<int, List<BattlePassCfg>> rewardLvMapItems;
		private Dictionary<int, List<BattlePassCfg>> typeIdMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<BattlePassCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BattlePassCfg>();
			typeMapItems = new Dictionary<int, List<BattlePassCfg>>();
			rewardLvMapItems = new Dictionary<int, List<BattlePassCfg>>();
			typeIdMapItems = new Dictionary<int, List<BattlePassCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(typeMapItems, item.Type, item);
				AddItem(rewardLvMapItems, item.RewardLv, item);
				AddItem(typeIdMapItems, item.TypeId, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<BattlePassCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BattlePassCfg>();
			typeMapItems = new Dictionary<int, List<BattlePassCfg>>();
			rewardLvMapItems = new Dictionary<int, List<BattlePassCfg>>();
			typeIdMapItems = new Dictionary<int, List<BattlePassCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(typeMapItems, item.Type, item);
				AddItem(rewardLvMapItems, item.RewardLv, item);
				AddItem(typeIdMapItems, item.TypeId, item);
			}

			loaded = true;
		}

		public BattlePassCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<BattlePassCfg> GetDataByType(int type)
		{
			Load();

			if(!typeMapItems.TryGetValue(type, out var itemList))
			{
				return null;
			}
			return itemList;
		}

		public List<BattlePassCfg> GetDataByRewardLv(int rewardLv)
		{
			Load();

			if(!rewardLvMapItems.TryGetValue(rewardLv, out var itemList))
			{
				return null;
			}
			return itemList;
		}

		public List<BattlePassCfg> GetDataByTypeId(int typeId)
		{
			Load();

			if(!typeIdMapItems.TryGetValue(typeId, out var itemList))
			{
				return null;
			}
			return itemList;
		}

	}
}