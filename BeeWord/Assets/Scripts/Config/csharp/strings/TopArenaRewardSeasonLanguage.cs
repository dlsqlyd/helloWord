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
	public class TopArenaRewardSeasonLanguageCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "name")]
		public string Name { get; private set; }

		public TopArenaRewardSeasonLanguageCfg()
		{
		}

		[SerializationConstructor]
		public TopArenaRewardSeasonLanguageCfg(int Id, string Name)
		{
			this.Id = Id;
			this.Name = Name;
		}
	}
	public partial class TopArenaRewardSeasonLanguageCfgCollection : LocalizeCollectionBase<TopArenaRewardSeasonLanguageCfg>
	{
		private const string dataPath = "strings/{0}/TopArenaRewardSeasonLanguage";
		private Dictionary<int, TopArenaRewardSeasonLanguageCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadLocalizeTable<TopArenaRewardSeasonLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TopArenaRewardSeasonLanguageCfg>();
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

			var config = await DataTableManager.LoadLocalizeTableAsync<TopArenaRewardSeasonLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TopArenaRewardSeasonLanguageCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public TopArenaRewardSeasonLanguageCfg GetDataById(int id)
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