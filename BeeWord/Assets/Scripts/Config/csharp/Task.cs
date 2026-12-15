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
	public class TaskCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "taskForm")]
		public int TaskForm { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "taskList")]
		public int TaskList { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "taskLoad")]
		public int TaskLoad { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "taskArea")]
		public List<int> TaskArea { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "taskChapter")]
		public int TaskChapter { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "taskCondi")]
		public List<List<int>> TaskCondi { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "taskPr")]
		public List<List<int>> TaskPr { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "taskLevel")]
		public int TaskLevel { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "taskDefault")]
		public int TaskDefault { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "taskFirst")]
		public int TaskFirst { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "nextId")]
		public int NextId { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "taskNum")]
		public int TaskNum { get; private set; }

		[Key(13)]
		[JsonProperty(PropertyName = "taskFirstId")]
		public int TaskFirstId { get; private set; }

		[Key(14)]
		[JsonProperty(PropertyName = "save")]
		public int Save { get; private set; }

		[Key(15)]
		[JsonProperty(PropertyName = "taskGo")]
		public int TaskGo { get; private set; }

		[Key(16)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		[Key(17)]
		[JsonProperty(PropertyName = "taskDrops")]
		public List<int> TaskDrops { get; private set; }

		public TaskCfg()
		{
		}

		[SerializationConstructor]
		public TaskCfg(int Id, int TaskForm, int TaskList, int TaskLoad, List<int> TaskArea, int TaskChapter, List<List<int>> TaskCondi, List<List<int>> TaskPr, int TaskLevel, int TaskDefault, int TaskFirst, int NextId, int TaskNum, int TaskFirstId, int Save, int TaskGo, List<Reward> Reward, List<int> TaskDrops)
		{
			this.Id = Id;
			this.TaskForm = TaskForm;
			this.TaskList = TaskList;
			this.TaskLoad = TaskLoad;
			this.TaskArea = TaskArea;
			this.TaskChapter = TaskChapter;
			this.TaskCondi = TaskCondi;
			this.TaskPr = TaskPr;
			this.TaskLevel = TaskLevel;
			this.TaskDefault = TaskDefault;
			this.TaskFirst = TaskFirst;
			this.NextId = NextId;
			this.TaskNum = TaskNum;
			this.TaskFirstId = TaskFirstId;
			this.Save = Save;
			this.TaskGo = TaskGo;
			this.Reward = Reward;
			this.TaskDrops = TaskDrops;
		}
	}
	public partial class TaskCfgCollection : CfgCollectionBase<TaskCfg>
	{
		private const string dataPath = "Task";
		private Dictionary<int, TaskCfg> idMapItems;
		private Dictionary<int, List<TaskCfg>> taskFormMapItems;
		private Dictionary<int, List<TaskCfg>> taskListMapItems;
		private Dictionary<int, List<TaskCfg>> taskDefaultMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<TaskCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TaskCfg>();
			taskFormMapItems = new Dictionary<int, List<TaskCfg>>();
			taskListMapItems = new Dictionary<int, List<TaskCfg>>();
			taskDefaultMapItems = new Dictionary<int, List<TaskCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(taskFormMapItems, item.TaskForm, item);
				AddItem(taskListMapItems, item.TaskList, item);
				AddItem(taskDefaultMapItems, item.TaskDefault, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<TaskCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TaskCfg>();
			taskFormMapItems = new Dictionary<int, List<TaskCfg>>();
			taskListMapItems = new Dictionary<int, List<TaskCfg>>();
			taskDefaultMapItems = new Dictionary<int, List<TaskCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(taskFormMapItems, item.TaskForm, item);
				AddItem(taskListMapItems, item.TaskList, item);
				AddItem(taskDefaultMapItems, item.TaskDefault, item);
			}

			loaded = true;
		}

		public TaskCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<TaskCfg> GetDataByTaskForm(int taskForm)
		{
			Load();

			if(!taskFormMapItems.TryGetValue(taskForm, out var itemList))
			{
				return null;
			}
			return itemList;
		}

		public List<TaskCfg> GetDataByTaskList(int taskList)
		{
			Load();

			if(!taskListMapItems.TryGetValue(taskList, out var itemList))
			{
				return null;
			}
			return itemList;
		}

		public List<TaskCfg> GetDataByTaskDefault(int taskDefault)
		{
			Load();

			if(!taskDefaultMapItems.TryGetValue(taskDefault, out var itemList))
			{
				return null;
			}
			return itemList;
		}

	}
}