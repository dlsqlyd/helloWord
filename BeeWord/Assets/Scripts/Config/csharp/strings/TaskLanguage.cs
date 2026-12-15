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
	public class TaskLanguageCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "describe")]
		public string Describe { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "name")]
		public string Name { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "describeShort")]
		public string DescribeShort { get; private set; }

		public TaskLanguageCfg()
		{
		}

		[SerializationConstructor]
		public TaskLanguageCfg(int Id, string Describe, string Name, string DescribeShort)
		{
			this.Id = Id;
			this.Describe = Describe;
			this.Name = Name;
			this.DescribeShort = DescribeShort;
		}
	}
	public partial class TaskLanguageCfgCollection : LocalizeCollectionBase<TaskLanguageCfg>
	{
		private const string dataPath = "strings/{0}/TaskLanguage";
		private Dictionary<int, TaskLanguageCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadLocalizeTable<TaskLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TaskLanguageCfg>();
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

			var config = await DataTableManager.LoadLocalizeTableAsync<TaskLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TaskLanguageCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public TaskLanguageCfg GetDataById(int id)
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