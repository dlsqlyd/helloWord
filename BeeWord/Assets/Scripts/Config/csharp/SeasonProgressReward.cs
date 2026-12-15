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
	public class SeasonProgressRewardCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "num")]
		public int Num { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "stage")]
		public int Stage { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "rewards")]
		public List<Reward> Rewards { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "map")]
		public string Map { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "mapName")]
		public string MapName { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "actId")]
		public int ActId { get; private set; }

		public SeasonProgressRewardCfg()
		{
		}

		[SerializationConstructor]
		public SeasonProgressRewardCfg(int Id, int Num, int Stage, List<Reward> Rewards, string Map, string MapName, int ActId)
		{
			this.Id = Id;
			this.Num = Num;
			this.Stage = Stage;
			this.Rewards = Rewards;
			this.Map = Map;
			this.MapName = MapName;
			this.ActId = ActId;
		}
	}
	public partial class SeasonProgressRewardCfgCollection : CfgCollectionBase<SeasonProgressRewardCfg>
	{
		private const string dataPath = "SeasonProgressReward";
		private Dictionary<int, SeasonProgressRewardCfg> idMapItems;
		private Dictionary<int, List<SeasonProgressRewardCfg>> actIdMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<SeasonProgressRewardCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SeasonProgressRewardCfg>();
			actIdMapItems = new Dictionary<int, List<SeasonProgressRewardCfg>>();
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

			var config = await DataTableManager.LoadTableAsync<SeasonProgressRewardCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SeasonProgressRewardCfg>();
			actIdMapItems = new Dictionary<int, List<SeasonProgressRewardCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(actIdMapItems, item.ActId, item);
			}

			loaded = true;
		}

		public SeasonProgressRewardCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<SeasonProgressRewardCfg> GetDataByActId(int actId)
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