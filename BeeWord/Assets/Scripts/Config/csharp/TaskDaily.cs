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
	public class TaskDailyCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "taskList")]
		public int TaskList { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "taskLoad")]
		public int TaskLoad { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "save")]
		public int Save { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "taskLanguage")]
		public string TaskLanguage { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "activePoint")]
		public int ActivePoint { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "taskGo")]
		public int TaskGo { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "taskDisplay")]
		public int TaskDisplay { get; private set; }

		public TaskDailyCfg()
		{
		}

		[SerializationConstructor]
		public TaskDailyCfg(int Id, int TaskList, int TaskLoad, int Save, string TaskLanguage, List<Reward> Reward, int ActivePoint, int TaskGo, int TaskDisplay)
		{
			this.Id = Id;
			this.TaskList = TaskList;
			this.TaskLoad = TaskLoad;
			this.Save = Save;
			this.TaskLanguage = TaskLanguage;
			this.Reward = Reward;
			this.ActivePoint = ActivePoint;
			this.TaskGo = TaskGo;
			this.TaskDisplay = TaskDisplay;
		}
	}
	public partial class TaskDailyCfgCollection : CfgCollectionBase<TaskDailyCfg>
	{
		private const string dataPath = "TaskDaily";
		private Dictionary<int, TaskDailyCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<TaskDailyCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TaskDailyCfg>();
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

			var config = await DataTableManager.LoadTableAsync<TaskDailyCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TaskDailyCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public TaskDailyCfg GetDataById(int id)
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