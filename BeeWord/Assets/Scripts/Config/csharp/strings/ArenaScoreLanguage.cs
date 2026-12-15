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
	public class ArenaScoreLanguageCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "arenaLv")]
		public string ArenaLv { get; private set; }

		public ArenaScoreLanguageCfg()
		{
		}

		[SerializationConstructor]
		public ArenaScoreLanguageCfg(int Id, string ArenaLv)
		{
			this.Id = Id;
			this.ArenaLv = ArenaLv;
		}
	}
	public partial class ArenaScoreLanguageCfgCollection : LocalizeCollectionBase<ArenaScoreLanguageCfg>
	{
		private const string dataPath = "strings/{0}/ArenaScoreLanguage";
		private Dictionary<int, ArenaScoreLanguageCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadLocalizeTable<ArenaScoreLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ArenaScoreLanguageCfg>();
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

			var config = await DataTableManager.LoadLocalizeTableAsync<ArenaScoreLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ArenaScoreLanguageCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ArenaScoreLanguageCfg GetDataById(int id)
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