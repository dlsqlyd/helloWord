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
	public class GuildBossRankCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "num")]
		public List<int> Num { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		public GuildBossRankCfg()
		{
		}

		[SerializationConstructor]
		public GuildBossRankCfg(int Id, List<int> Num, List<Reward> Reward)
		{
			this.Id = Id;
			this.Num = Num;
			this.Reward = Reward;
		}
	}
	public partial class GuildBossRankCfgCollection : CfgCollectionBase<GuildBossRankCfg>
	{
		private const string dataPath = "GuildBossRank";
		private Dictionary<int, GuildBossRankCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<GuildBossRankCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GuildBossRankCfg>();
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

			var config = await DataTableManager.LoadTableAsync<GuildBossRankCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GuildBossRankCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public GuildBossRankCfg GetDataById(int id)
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