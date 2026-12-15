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
	public class TaskMainCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "taskList")]
		public int TaskList { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "save")]
		public int Save { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "taskLoad")]
		public int TaskLoad { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "taskCondi")]
		public int TaskCondi { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "rewardShow")]
		public List<Reward> RewardShow { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "nextId")]
		public int NextId { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "guide")]
		public int Guide { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "functionPath")]
		public string FunctionPath { get; private set; }

		public TaskMainCfg()
		{
		}

		[SerializationConstructor]
		public TaskMainCfg(int Id, int TaskList, int Save, int TaskLoad, int TaskCondi, List<Reward> Reward, List<Reward> RewardShow, int NextId, int Guide, string FunctionPath)
		{
			this.Id = Id;
			this.TaskList = TaskList;
			this.Save = Save;
			this.TaskLoad = TaskLoad;
			this.TaskCondi = TaskCondi;
			this.Reward = Reward;
			this.RewardShow = RewardShow;
			this.NextId = NextId;
			this.Guide = Guide;
			this.FunctionPath = FunctionPath;
		}
	}
	public partial class TaskMainCfgCollection : CfgCollectionBase<TaskMainCfg>
	{
		private const string dataPath = "TaskMain";
		private Dictionary<int, TaskMainCfg> idMapItems;
		private Dictionary<int, List<TaskMainCfg>> taskListMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<TaskMainCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TaskMainCfg>();
			taskListMapItems = new Dictionary<int, List<TaskMainCfg>>();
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

			var config = await DataTableManager.LoadTableAsync<TaskMainCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TaskMainCfg>();
			taskListMapItems = new Dictionary<int, List<TaskMainCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(taskListMapItems, item.TaskList, item);
			}

			loaded = true;
		}

		public TaskMainCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<TaskMainCfg> GetDataByTaskList(int taskList)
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