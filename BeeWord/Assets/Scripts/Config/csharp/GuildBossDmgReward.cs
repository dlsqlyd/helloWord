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
	public class GuildBossDmgRewardCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "num")]
		public List<long> Num { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		public GuildBossDmgRewardCfg()
		{
		}

		[SerializationConstructor]
		public GuildBossDmgRewardCfg(int Id, List<long> Num, List<Reward> Reward)
		{
			this.Id = Id;
			this.Num = Num;
			this.Reward = Reward;
		}
	}
	public partial class GuildBossDmgRewardCfgCollection : CfgCollectionBase<GuildBossDmgRewardCfg>
	{
		private const string dataPath = "GuildBossDmgReward";
		private Dictionary<int, GuildBossDmgRewardCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<GuildBossDmgRewardCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GuildBossDmgRewardCfg>();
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

			var config = await DataTableManager.LoadTableAsync<GuildBossDmgRewardCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GuildBossDmgRewardCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public GuildBossDmgRewardCfg GetDataById(int id)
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