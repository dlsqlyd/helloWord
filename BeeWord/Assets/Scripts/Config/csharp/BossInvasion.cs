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
	public class BossInvasionCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "monsterId")]
		public int MonsterId { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "challengeReward")]
		public List<Reward> ChallengeReward { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "showReward")]
		public List<Reward> ShowReward { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "map")]
		public string Map { get; private set; }

		public BossInvasionCfg()
		{
		}

		[SerializationConstructor]
		public BossInvasionCfg(int Id, int MonsterId, List<Reward> ChallengeReward, List<Reward> ShowReward, string Map)
		{
			this.Id = Id;
			this.MonsterId = MonsterId;
			this.ChallengeReward = ChallengeReward;
			this.ShowReward = ShowReward;
			this.Map = Map;
		}
	}
	public partial class BossInvasionCfgCollection : CfgCollectionBase<BossInvasionCfg>
	{
		private const string dataPath = "BossInvasion";
		private Dictionary<int, BossInvasionCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<BossInvasionCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BossInvasionCfg>();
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

			var config = await DataTableManager.LoadTableAsync<BossInvasionCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BossInvasionCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public BossInvasionCfg GetDataById(int id)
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