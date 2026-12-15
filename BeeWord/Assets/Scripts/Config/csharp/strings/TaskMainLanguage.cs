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
	public class TaskMainLanguageCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "taskDec")]
		public string TaskDec { get; private set; }

		public TaskMainLanguageCfg()
		{
		}

		[SerializationConstructor]
		public TaskMainLanguageCfg(int Id, string TaskDec)
		{
			this.Id = Id;
			this.TaskDec = TaskDec;
		}
	}
	public partial class TaskMainLanguageCfgCollection : LocalizeCollectionBase<TaskMainLanguageCfg>
	{
		private const string dataPath = "strings/{0}/TaskMainLanguage";
		private Dictionary<int, TaskMainLanguageCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadLocalizeTable<TaskMainLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TaskMainLanguageCfg>();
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

			var config = await DataTableManager.LoadLocalizeTableAsync<TaskMainLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TaskMainLanguageCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public TaskMainLanguageCfg GetDataById(int id)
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