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
	public class ActivityCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "type")]
		public int Type { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "openTime")]
		public string OpenTime { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "endTime")]
		public string EndTime { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "lastDays")]
		public int LastDays { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "functionOpen")]
		public int FunctionOpen { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "functionOpenStage")]
		public int FunctionOpenStage { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "sort")]
		public int Sort { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "nameKey")]
		public string NameKey { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "show")]
		public string Show { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "rewardsDay1")]
		public List<Reward> RewardsDay1 { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "rewardsDay2")]
		public List<Reward> RewardsDay2 { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "rewardsDay3")]
		public List<Reward> RewardsDay3 { get; private set; }

		[Key(13)]
		[JsonProperty(PropertyName = "help")]
		public int Help { get; private set; }

		public ActivityCfg()
		{
		}

		[SerializationConstructor]
		public ActivityCfg(int Id, int Type, string OpenTime, string EndTime, int LastDays, int FunctionOpen, int FunctionOpenStage, int Sort, string NameKey, string Show, List<Reward> RewardsDay1, List<Reward> RewardsDay2, List<Reward> RewardsDay3, int Help)
		{
			this.Id = Id;
			this.Type = Type;
			this.OpenTime = OpenTime;
			this.EndTime = EndTime;
			this.LastDays = LastDays;
			this.FunctionOpen = FunctionOpen;
			this.FunctionOpenStage = FunctionOpenStage;
			this.Sort = Sort;
			this.NameKey = NameKey;
			this.Show = Show;
			this.RewardsDay1 = RewardsDay1;
			this.RewardsDay2 = RewardsDay2;
			this.RewardsDay3 = RewardsDay3;
			this.Help = Help;
		}
	}
	public partial class ActivityCfgCollection : CfgCollectionBase<ActivityCfg>
	{
		private const string dataPath = "Activity";
		private Dictionary<int, ActivityCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ActivityCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ActivityCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ActivityCfg GetDataById(int id)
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