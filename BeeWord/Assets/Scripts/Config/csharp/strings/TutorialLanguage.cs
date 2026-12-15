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
	public class TutorialLanguageCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "guideName")]
		public string GuideName { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "name")]
		public string Name { get; private set; }

		public TutorialLanguageCfg()
		{
		}

		[SerializationConstructor]
		public TutorialLanguageCfg(int Id, string GuideName, string Name)
		{
			this.Id = Id;
			this.GuideName = GuideName;
			this.Name = Name;
		}
	}
	public partial class TutorialLanguageCfgCollection : LocalizeCollectionBase<TutorialLanguageCfg>
	{
		private const string dataPath = "strings/{0}/TutorialLanguage";
		private Dictionary<int, TutorialLanguageCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadLocalizeTable<TutorialLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TutorialLanguageCfg>();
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

			var config = await DataTableManager.LoadLocalizeTableAsync<TutorialLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TutorialLanguageCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public TutorialLanguageCfg GetDataById(int id)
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