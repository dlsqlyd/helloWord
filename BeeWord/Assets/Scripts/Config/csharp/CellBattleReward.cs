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
	public class CellBattleRewardCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "Reward")]
		public List<Reward> Reward { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "rewardKillRandom")]
		public List<List<int>> RewardKillRandom { get; private set; }

		public CellBattleRewardCfg()
		{
		}

		[SerializationConstructor]
		public CellBattleRewardCfg(int Id, List<Reward> Reward, List<List<int>> RewardKillRandom)
		{
			this.Id = Id;
			this.Reward = Reward;
			this.RewardKillRandom = RewardKillRandom;
		}
	}
	public partial class CellBattleRewardCfgCollection : CfgCollectionBase<CellBattleRewardCfg>
	{
		private const string dataPath = "CellBattleReward";
		private Dictionary<int, CellBattleRewardCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<CellBattleRewardCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, CellBattleRewardCfg>();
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

			var config = await DataTableManager.LoadTableAsync<CellBattleRewardCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, CellBattleRewardCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public CellBattleRewardCfg GetDataById(int id)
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