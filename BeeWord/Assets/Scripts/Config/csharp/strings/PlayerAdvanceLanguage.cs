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
	public class PlayerAdvanceLanguageCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "arenaLv")]
		public string ArenaLv { get; private set; }

		public PlayerAdvanceLanguageCfg()
		{
		}

		[SerializationConstructor]
		public PlayerAdvanceLanguageCfg(int Id, string ArenaLv)
		{
			this.Id = Id;
			this.ArenaLv = ArenaLv;
		}
	}
	public partial class PlayerAdvanceLanguageCfgCollection : LocalizeCollectionBase<PlayerAdvanceLanguageCfg>
	{
		private const string dataPath = "strings/{0}/PlayerAdvanceLanguage";
		private Dictionary<int, PlayerAdvanceLanguageCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadLocalizeTable<PlayerAdvanceLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, PlayerAdvanceLanguageCfg>();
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

			var config = await DataTableManager.LoadLocalizeTableAsync<PlayerAdvanceLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, PlayerAdvanceLanguageCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public PlayerAdvanceLanguageCfg GetDataById(int id)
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