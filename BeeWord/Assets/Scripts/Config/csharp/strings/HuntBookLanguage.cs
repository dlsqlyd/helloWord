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
	public class HuntBookLanguageCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "title")]
		public string Title { get; private set; }

		public HuntBookLanguageCfg()
		{
		}

		[SerializationConstructor]
		public HuntBookLanguageCfg(int Id, string Title)
		{
			this.Id = Id;
			this.Title = Title;
		}
	}
	public partial class HuntBookLanguageCfgCollection : LocalizeCollectionBase<HuntBookLanguageCfg>
	{
		private const string dataPath = "strings/{0}/HuntBookLanguage";
		private Dictionary<int, HuntBookLanguageCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadLocalizeTable<HuntBookLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, HuntBookLanguageCfg>();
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

			var config = await DataTableManager.LoadLocalizeTableAsync<HuntBookLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, HuntBookLanguageCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public HuntBookLanguageCfg GetDataById(int id)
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