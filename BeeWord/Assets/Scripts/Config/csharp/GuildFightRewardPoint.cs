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
	public class GuildFightRewardPointCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "levelNum")]
		public List<int> LevelNum { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "rewardPointWin")]
		public int RewardPointWin { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "rewardPointLose")]
		public int RewardPointLose { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "winRewards")]
		public List<Reward> WinRewards { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "loseRewards")]
		public List<Reward> LoseRewards { get; private set; }

		public GuildFightRewardPointCfg()
		{
		}

		[SerializationConstructor]
		public GuildFightRewardPointCfg(int Id, List<int> LevelNum, int RewardPointWin, int RewardPointLose, List<Reward> WinRewards, List<Reward> LoseRewards)
		{
			this.Id = Id;
			this.LevelNum = LevelNum;
			this.RewardPointWin = RewardPointWin;
			this.RewardPointLose = RewardPointLose;
			this.WinRewards = WinRewards;
			this.LoseRewards = LoseRewards;
		}
	}
	public partial class GuildFightRewardPointCfgCollection : CfgCollectionBase<GuildFightRewardPointCfg>
	{
		private const string dataPath = "GuildFightRewardPoint";
		private Dictionary<int, GuildFightRewardPointCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<GuildFightRewardPointCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GuildFightRewardPointCfg>();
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

			var config = await DataTableManager.LoadTableAsync<GuildFightRewardPointCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GuildFightRewardPointCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public GuildFightRewardPointCfg GetDataById(int id)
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