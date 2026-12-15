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
	public class ActivityAgencyTaskCfg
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
		[JsonProperty(PropertyName = "taskLanguage")]
		public string TaskLanguage { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "taskGo")]
		public int TaskGo { get; private set; }

		public ActivityAgencyTaskCfg()
		{
		}

		[SerializationConstructor]
		public ActivityAgencyTaskCfg(int Id, int TaskList, int TaskCondi, string TaskLanguage, List<Reward> Reward, int TaskGo)
		{
			this.Id = Id;
			this.TaskList = TaskList;
			this.TaskCondi = TaskCondi;
			this.TaskLanguage = TaskLanguage;
			this.Reward = Reward;
			this.TaskGo = TaskGo;
		}
	}
	public partial class ActivityAgencyTaskCfgCollection : CfgCollectionBase<ActivityAgencyTaskCfg>
	{
		private const string dataPath = "ActivityAgencyTask";
		private Dictionary<int, ActivityAgencyTaskCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ActivityAgencyTaskCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityAgencyTaskCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ActivityAgencyTaskCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityAgencyTaskCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ActivityAgencyTaskCfg GetDataById(int id)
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