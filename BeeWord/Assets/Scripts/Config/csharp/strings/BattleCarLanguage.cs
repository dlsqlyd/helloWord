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
	public class BattleCarLanguageCfg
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
		[JsonProperty(PropertyName = "condition")]
		public string Condition { get; private set; }

		public BattleCarLanguageCfg()
		{
		}

		[SerializationConstructor]
		public BattleCarLanguageCfg(int Id, string Describe, string Name, string Condition)
		{
			this.Id = Id;
			this.Describe = Describe;
			this.Name = Name;
			this.Condition = Condition;
		}
	}
	public partial class BattleCarLanguageCfgCollection : LocalizeCollectionBase<BattleCarLanguageCfg>
	{
		private const string dataPath = "strings/{0}/BattleCarLanguage";
		private Dictionary<int, BattleCarLanguageCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadLocalizeTable<BattleCarLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BattleCarLanguageCfg>();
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

			var config = await DataTableManager.LoadLocalizeTableAsync<BattleCarLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BattleCarLanguageCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public BattleCarLanguageCfg GetDataById(int id)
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