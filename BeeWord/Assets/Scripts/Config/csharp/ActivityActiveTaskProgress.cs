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
	public class ActivityActiveTaskProgressCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "activeLevel")]
		public int ActiveLevel { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "rewardShow")]
		public string RewardShow { get; private set; }

		public ActivityActiveTaskProgressCfg()
		{
		}

		[SerializationConstructor]
		public ActivityActiveTaskProgressCfg(int Id, int ActiveLevel, List<Reward> Reward, string RewardShow)
		{
			this.Id = Id;
			this.ActiveLevel = ActiveLevel;
			this.Reward = Reward;
			this.RewardShow = RewardShow;
		}
	}
	public partial class ActivityActiveTaskProgressCfgCollection : CfgCollectionBase<ActivityActiveTaskProgressCfg>
	{
		private const string dataPath = "ActivityActiveTaskProgress";
		private Dictionary<int, ActivityActiveTaskProgressCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ActivityActiveTaskProgressCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityActiveTaskProgressCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ActivityActiveTaskProgressCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityActiveTaskProgressCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ActivityActiveTaskProgressCfg GetDataById(int id)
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