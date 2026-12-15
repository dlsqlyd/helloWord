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
	public class SeasonChallengeTaskCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "type")]
		public int Type { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "parameter")]
		public List<int> Parameter { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "rewards")]
		public List<Reward> Rewards { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "point")]
		public int Point { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "key")]
		public string Key { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "actId")]
		public int ActId { get; private set; }

		public SeasonChallengeTaskCfg()
		{
		}

		[SerializationConstructor]
		public SeasonChallengeTaskCfg(int Id, int Type, List<int> Parameter, List<Reward> Rewards, int Point, string Key, int ActId)
		{
			this.Id = Id;
			this.Type = Type;
			this.Parameter = Parameter;
			this.Rewards = Rewards;
			this.Point = Point;
			this.Key = Key;
			this.ActId = ActId;
		}
	}
	public partial class SeasonChallengeTaskCfgCollection : CfgCollectionBase<SeasonChallengeTaskCfg>
	{
		private const string dataPath = "SeasonChallengeTask";
		private Dictionary<int, SeasonChallengeTaskCfg> idMapItems;
		private Dictionary<int, List<SeasonChallengeTaskCfg>> typeMapItems;
		private Dictionary<int, List<SeasonChallengeTaskCfg>> actIdMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<SeasonChallengeTaskCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SeasonChallengeTaskCfg>();
			typeMapItems = new Dictionary<int, List<SeasonChallengeTaskCfg>>();
			actIdMapItems = new Dictionary<int, List<SeasonChallengeTaskCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(typeMapItems, item.Type, item);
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

			var config = await DataTableManager.LoadTableAsync<SeasonChallengeTaskCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SeasonChallengeTaskCfg>();
			typeMapItems = new Dictionary<int, List<SeasonChallengeTaskCfg>>();
			actIdMapItems = new Dictionary<int, List<SeasonChallengeTaskCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(typeMapItems, item.Type, item);
				AddItem(actIdMapItems, item.ActId, item);
			}

			loaded = true;
		}

		public SeasonChallengeTaskCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<SeasonChallengeTaskCfg> GetDataByType(int type)
		{
			Load();

			if(!typeMapItems.TryGetValue(type, out var itemList))
			{
				return null;
			}
			return itemList;
		}

		public List<SeasonChallengeTaskCfg> GetDataByActId(int actId)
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