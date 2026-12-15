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
	public class GuildBossCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "monsterId")]
		public int MonsterId { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "goal1")]
		public string Goal1 { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "goal2")]
		public string Goal2 { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "goal3")]
		public string Goal3 { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "goal")]
		public long Goal { get; private set; }

		public GuildBossCfg()
		{
		}

		[SerializationConstructor]
		public GuildBossCfg(int Id, int MonsterId, List<Reward> Reward, string Goal1, string Goal2, string Goal3, long Goal)
		{
			this.Id = Id;
			this.MonsterId = MonsterId;
			this.Reward = Reward;
			this.Goal1 = Goal1;
			this.Goal2 = Goal2;
			this.Goal3 = Goal3;
			this.Goal = Goal;
		}
	}
	public partial class GuildBossCfgCollection : CfgCollectionBase<GuildBossCfg>
	{
		private const string dataPath = "GuildBoss";
		private Dictionary<int, GuildBossCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<GuildBossCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GuildBossCfg>();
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

			var config = await DataTableManager.LoadTableAsync<GuildBossCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GuildBossCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public GuildBossCfg GetDataById(int id)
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