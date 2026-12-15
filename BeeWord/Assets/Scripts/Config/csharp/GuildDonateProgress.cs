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
	public class GuildDonateProgressCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "progress")]
		public int Progress { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		public GuildDonateProgressCfg()
		{
		}

		[SerializationConstructor]
		public GuildDonateProgressCfg(int Id, int Progress, List<Reward> Reward)
		{
			this.Id = Id;
			this.Progress = Progress;
			this.Reward = Reward;
		}
	}
	public partial class GuildDonateProgressCfgCollection : CfgCollectionBase<GuildDonateProgressCfg>
	{
		private const string dataPath = "GuildDonateProgress";
		private Dictionary<int, GuildDonateProgressCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<GuildDonateProgressCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GuildDonateProgressCfg>();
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

			var config = await DataTableManager.LoadTableAsync<GuildDonateProgressCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GuildDonateProgressCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public GuildDonateProgressCfg GetDataById(int id)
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