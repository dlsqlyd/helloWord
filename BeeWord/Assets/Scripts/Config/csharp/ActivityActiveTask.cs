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
	public class ActivityActiveTaskCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "day")]
		public int Day { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "taskList")]
		public int TaskList { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "taskLoad")]
		public int TaskLoad { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "taskCondi")]
		public int TaskCondi { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "save")]
		public int Save { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "taskLanguage")]
		public string TaskLanguage { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "rewardPoint")]
		public int RewardPoint { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "taskGo")]
		public int TaskGo { get; private set; }

		public ActivityActiveTaskCfg()
		{
		}

		[SerializationConstructor]
		public ActivityActiveTaskCfg(int Id, int Day, int TaskList, int TaskLoad, int TaskCondi, int Save, string TaskLanguage, List<Reward> Reward, int RewardPoint, int TaskGo)
		{
			this.Id = Id;
			this.Day = Day;
			this.TaskList = TaskList;
			this.TaskLoad = TaskLoad;
			this.TaskCondi = TaskCondi;
			this.Save = Save;
			this.TaskLanguage = TaskLanguage;
			this.Reward = Reward;
			this.RewardPoint = RewardPoint;
			this.TaskGo = TaskGo;
		}
	}
	public partial class ActivityActiveTaskCfgCollection : CfgCollectionBase<ActivityActiveTaskCfg>
	{
		private const string dataPath = "ActivityActiveTask";
		private Dictionary<int, ActivityActiveTaskCfg> idMapItems;
		private Dictionary<int, List<ActivityActiveTaskCfg>> taskListMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ActivityActiveTaskCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityActiveTaskCfg>();
			taskListMapItems = new Dictionary<int, List<ActivityActiveTaskCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(taskListMapItems, item.TaskList, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<ActivityActiveTaskCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityActiveTaskCfg>();
			taskListMapItems = new Dictionary<int, List<ActivityActiveTaskCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(taskListMapItems, item.TaskList, item);
			}

			loaded = true;
		}

		public ActivityActiveTaskCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<ActivityActiveTaskCfg> GetDataByTaskList(int taskList)
		{
			Load();

			if(!taskListMapItems.TryGetValue(taskList, out var itemList))
			{
				return null;
			}
			return itemList;
		}

	}
}