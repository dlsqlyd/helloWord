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
	public class TitleMasterTaskLanguageCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "taskName")]
		public string TaskName { get; private set; }

		public TitleMasterTaskLanguageCfg()
		{
		}

		[SerializationConstructor]
		public TitleMasterTaskLanguageCfg(int Id, string TaskName)
		{
			this.Id = Id;
			this.TaskName = TaskName;
		}
	}
	public partial class TitleMasterTaskLanguageCfgCollection : LocalizeCollectionBase<TitleMasterTaskLanguageCfg>
	{
		private const string dataPath = "strings/{0}/TitleMasterTaskLanguage";
		private Dictionary<int, TitleMasterTaskLanguageCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadLocalizeTable<TitleMasterTaskLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TitleMasterTaskLanguageCfg>();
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

			var config = await DataTableManager.LoadLocalizeTableAsync<TitleMasterTaskLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TitleMasterTaskLanguageCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public TitleMasterTaskLanguageCfg GetDataById(int id)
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