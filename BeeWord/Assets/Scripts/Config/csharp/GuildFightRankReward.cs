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
	public class GuildFightRankRewardCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "rankType")]
		public int RankType { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "num")]
		public List<int> Num { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		public GuildFightRankRewardCfg()
		{
		}

		[SerializationConstructor]
		public GuildFightRankRewardCfg(int Id, int RankType, List<int> Num, List<Reward> Reward)
		{
			this.Id = Id;
			this.RankType = RankType;
			this.Num = Num;
			this.Reward = Reward;
		}
	}
	public partial class GuildFightRankRewardCfgCollection : CfgCollectionBase<GuildFightRankRewardCfg>
	{
		private const string dataPath = "GuildFightRankReward";
		private Dictionary<int, GuildFightRankRewardCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<GuildFightRankRewardCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GuildFightRankRewardCfg>();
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

			var config = await DataTableManager.LoadTableAsync<GuildFightRankRewardCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GuildFightRankRewardCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public GuildFightRankRewardCfg GetDataById(int id)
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