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
	public class TitleMainLanguageCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "titleGetWay")]
		public string TitleGetWay { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "name")]
		public string Name { get; private set; }

		public TitleMainLanguageCfg()
		{
		}

		[SerializationConstructor]
		public TitleMainLanguageCfg(int Id, string TitleGetWay, string Name)
		{
			this.Id = Id;
			this.TitleGetWay = TitleGetWay;
			this.Name = Name;
		}
	}
	public partial class TitleMainLanguageCfgCollection : LocalizeCollectionBase<TitleMainLanguageCfg>
	{
		private const string dataPath = "strings/{0}/TitleMainLanguage";
		private Dictionary<int, TitleMainLanguageCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadLocalizeTable<TitleMainLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TitleMainLanguageCfg>();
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

			var config = await DataTableManager.LoadLocalizeTableAsync<TitleMainLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TitleMainLanguageCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public TitleMainLanguageCfg GetDataById(int id)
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