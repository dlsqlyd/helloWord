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
	public class ChapterTextLanguageCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "Text")]
		public string Text { get; private set; }

		public ChapterTextLanguageCfg()
		{
		}

		[SerializationConstructor]
		public ChapterTextLanguageCfg(int Id, string Text)
		{
			this.Id = Id;
			this.Text = Text;
		}
	}
	public partial class ChapterTextLanguageCfgCollection : LocalizeCollectionBase<ChapterTextLanguageCfg>
	{
		private const string dataPath = "strings/{0}/ChapterTextLanguage";
		private Dictionary<int, ChapterTextLanguageCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadLocalizeTable<ChapterTextLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ChapterTextLanguageCfg>();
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

			var config = await DataTableManager.LoadLocalizeTableAsync<ChapterTextLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ChapterTextLanguageCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ChapterTextLanguageCfg GetDataById(int id)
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