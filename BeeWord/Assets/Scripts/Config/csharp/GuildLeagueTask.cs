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
	public class GuildLeagueTaskCfg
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
		[JsonProperty(PropertyName = "taskCondi")]
		public int TaskCondi { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "taskRating")]
		public int TaskRating { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "taskPoint")]
		public int TaskPoint { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "taskIcon")]
		public string TaskIcon { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "taskLanguage")]
		public string TaskLanguage { get; private set; }

		public GuildLeagueTaskCfg()
		{
		}

		[SerializationConstructor]
		public GuildLeagueTaskCfg(int Id, int TaskList, int TaskLoad, int TaskCondi, int TaskRating, int TaskPoint, string TaskIcon, string TaskLanguage)
		{
			this.Id = Id;
			this.TaskList = TaskList;
			this.TaskLoad = TaskLoad;
			this.TaskCondi = TaskCondi;
			this.TaskRating = TaskRating;
			this.TaskPoint = TaskPoint;
			this.TaskIcon = TaskIcon;
			this.TaskLanguage = TaskLanguage;
		}
	}
	public partial class GuildLeagueTaskCfgCollection : CfgCollectionBase<GuildLeagueTaskCfg>
	{
		private const string dataPath = "GuildLeagueTask";
		private Dictionary<int, GuildLeagueTaskCfg> idMapItems;
		private Dictionary<int, List<GuildLeagueTaskCfg>> taskListMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<GuildLeagueTaskCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GuildLeagueTaskCfg>();
			taskListMapItems = new Dictionary<int, List<GuildLeagueTaskCfg>>();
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

			var config = await DataTableManager.LoadTableAsync<GuildLeagueTaskCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GuildLeagueTaskCfg>();
			taskListMapItems = new Dictionary<int, List<GuildLeagueTaskCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(taskListMapItems, item.TaskList, item);
			}

			loaded = true;
		}

		public GuildLeagueTaskCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<GuildLeagueTaskCfg> GetDataByTaskList(int taskList)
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