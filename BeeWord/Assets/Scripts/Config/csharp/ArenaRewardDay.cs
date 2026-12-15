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
	public class ArenaRewardDayCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "scoreId")]
		public int ScoreId { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "point")]
		public List<int> Point { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "rewards")]
		public List<Reward> Rewards { get; private set; }

		public ArenaRewardDayCfg()
		{
		}

		[SerializationConstructor]
		public ArenaRewardDayCfg(int Id, int ScoreId, List<int> Point, List<Reward> Rewards)
		{
			this.Id = Id;
			this.ScoreId = ScoreId;
			this.Point = Point;
			this.Rewards = Rewards;
		}
	}
	public partial class ArenaRewardDayCfgCollection : CfgCollectionBase<ArenaRewardDayCfg>
	{
		private const string dataPath = "ArenaRewardDay";
		private Dictionary<int, ArenaRewardDayCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ArenaRewardDayCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ArenaRewardDayCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ArenaRewardDayCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ArenaRewardDayCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ArenaRewardDayCfg GetDataById(int id)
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