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
	public class CellBattleRankRewardCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "rank")]
		public List<int> Rank { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "rewards")]
		public List<Reward> Rewards { get; private set; }

		public CellBattleRankRewardCfg()
		{
		}

		[SerializationConstructor]
		public CellBattleRankRewardCfg(int Id, List<int> Rank, List<Reward> Rewards)
		{
			this.Id = Id;
			this.Rank = Rank;
			this.Rewards = Rewards;
		}
	}
	public partial class CellBattleRankRewardCfgCollection : CfgCollectionBase<CellBattleRankRewardCfg>
	{
		private const string dataPath = "CellBattleRankReward";
		private Dictionary<int, CellBattleRankRewardCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<CellBattleRankRewardCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, CellBattleRankRewardCfg>();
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

			var config = await DataTableManager.LoadTableAsync<CellBattleRankRewardCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, CellBattleRankRewardCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public CellBattleRankRewardCfg GetDataById(int id)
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