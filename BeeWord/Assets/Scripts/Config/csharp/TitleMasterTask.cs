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
	public class TitleMasterTaskCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "taskList")]
		public int TaskList { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "taskCondi")]
		public int TaskCondi { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "taskLoad")]
		public int TaskLoad { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "save")]
		public int Save { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "taskReward")]
		public List<Reward> TaskReward { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "taskPoint")]
		public int TaskPoint { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "getWays")]
		public int GetWays { get; private set; }

		public TitleMasterTaskCfg()
		{
		}

		[SerializationConstructor]
		public TitleMasterTaskCfg(int Id, int TaskList, int TaskCondi, int TaskLoad, int Save, List<Reward> TaskReward, int TaskPoint, int GetWays)
		{
			this.Id = Id;
			this.TaskList = TaskList;
			this.TaskCondi = TaskCondi;
			this.TaskLoad = TaskLoad;
			this.Save = Save;
			this.TaskReward = TaskReward;
			this.TaskPoint = TaskPoint;
			this.GetWays = GetWays;
		}
	}
	public partial class TitleMasterTaskCfgCollection : CfgCollectionBase<TitleMasterTaskCfg>
	{
		private const string dataPath = "TitleMasterTask";
		private Dictionary<int, TitleMasterTaskCfg> idMapItems;
		private Dictionary<int, List<TitleMasterTaskCfg>> taskListMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<TitleMasterTaskCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TitleMasterTaskCfg>();
			taskListMapItems = new Dictionary<int, List<TitleMasterTaskCfg>>();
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

			var config = await DataTableManager.LoadTableAsync<TitleMasterTaskCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TitleMasterTaskCfg>();
			taskListMapItems = new Dictionary<int, List<TitleMasterTaskCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(taskListMapItems, item.TaskList, item);
			}

			loaded = true;
		}

		public TitleMasterTaskCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<TitleMasterTaskCfg> GetDataByTaskList(int taskList)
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