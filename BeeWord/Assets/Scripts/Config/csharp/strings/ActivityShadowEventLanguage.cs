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
	public class ActivityShadowEventLanguageCfg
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

		public ActivityShadowEventLanguageCfg()
		{
		}

		[SerializationConstructor]
		public ActivityShadowEventLanguageCfg(int Id, string Describe, string Name)
		{
			this.Id = Id;
			this.Describe = Describe;
			this.Name = Name;
		}
	}
	public partial class ActivityShadowEventLanguageCfgCollection : LocalizeCollectionBase<ActivityShadowEventLanguageCfg>
	{
		private const string dataPath = "strings/{0}/ActivityShadowEventLanguage";
		private Dictionary<int, ActivityShadowEventLanguageCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadLocalizeTable<ActivityShadowEventLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityShadowEventLanguageCfg>();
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

			var config = await DataTableManager.LoadLocalizeTableAsync<ActivityShadowEventLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityShadowEventLanguageCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ActivityShadowEventLanguageCfg GetDataById(int id)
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