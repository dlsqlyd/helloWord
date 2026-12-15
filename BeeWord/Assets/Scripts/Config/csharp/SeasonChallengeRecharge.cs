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
	public class SeasonChallengeRechargeCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "points")]
		public int Points { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "rewards")]
		public List<Reward> Rewards { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "actId")]
		public int ActId { get; private set; }

		public SeasonChallengeRechargeCfg()
		{
		}

		[SerializationConstructor]
		public SeasonChallengeRechargeCfg(int Id, int Points, List<Reward> Rewards, int ActId)
		{
			this.Id = Id;
			this.Points = Points;
			this.Rewards = Rewards;
			this.ActId = ActId;
		}
	}
	public partial class SeasonChallengeRechargeCfgCollection : CfgCollectionBase<SeasonChallengeRechargeCfg>
	{
		private const string dataPath = "SeasonChallengeRecharge";
		private Dictionary<int, SeasonChallengeRechargeCfg> idMapItems;
		private Dictionary<int, List<SeasonChallengeRechargeCfg>> actIdMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<SeasonChallengeRechargeCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SeasonChallengeRechargeCfg>();
			actIdMapItems = new Dictionary<int, List<SeasonChallengeRechargeCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(actIdMapItems, item.ActId, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<SeasonChallengeRechargeCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SeasonChallengeRechargeCfg>();
			actIdMapItems = new Dictionary<int, List<SeasonChallengeRechargeCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(actIdMapItems, item.ActId, item);
			}

			loaded = true;
		}

		public SeasonChallengeRechargeCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<SeasonChallengeRechargeCfg> GetDataByActId(int actId)
		{
			Load();

			if(!actIdMapItems.TryGetValue(actId, out var itemList))
			{
				return null;
			}
			return itemList;
		}

	}
}