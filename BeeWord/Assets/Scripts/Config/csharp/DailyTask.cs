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
	public class DailyTaskCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "taskLanguage")]
		public string TaskLanguage { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "UnlockConditions")]
		public int UnlockConditions { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "taskList")]
		public int TaskList { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "taskCondi")]
		public List<List<int>> TaskCondi { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "reward")]
		public List<List<Reward>> Reward { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "taskGo")]
		public int TaskGo { get; private set; }

		public DailyTaskCfg()
		{
		}

		[SerializationConstructor]
		public DailyTaskCfg(int Id, string TaskLanguage, int UnlockConditions, int TaskList, List<List<int>> TaskCondi, List<List<Reward>> Reward, int TaskGo)
		{
			this.Id = Id;
			this.TaskLanguage = TaskLanguage;
			this.UnlockConditions = UnlockConditions;
			this.TaskList = TaskList;
			this.TaskCondi = TaskCondi;
			this.Reward = Reward;
			this.TaskGo = TaskGo;
		}
	}
	public partial class DailyTaskCfgCollection : CfgCollectionBase<DailyTaskCfg>
	{
		private const string dataPath = "DailyTask";
		private Dictionary<int, DailyTaskCfg> idMapItems;
		private Dictionary<int, List<DailyTaskCfg>> taskListMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<DailyTaskCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, DailyTaskCfg>();
			taskListMapItems = new Dictionary<int, List<DailyTaskCfg>>();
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

			var config = await DataTableManager.LoadTableAsync<DailyTaskCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, DailyTaskCfg>();
			taskListMapItems = new Dictionary<int, List<DailyTaskCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(taskListMapItems, item.TaskList, item);
			}

			loaded = true;
		}

		public DailyTaskCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<DailyTaskCfg> GetDataByTaskList(int taskList)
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