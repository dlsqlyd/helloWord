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
	public class BattleBaseTipsLanguageCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "Text")]
		public string Text { get; private set; }

		public BattleBaseTipsLanguageCfg()
		{
		}

		[SerializationConstructor]
		public BattleBaseTipsLanguageCfg(int Id, string Text)
		{
			this.Id = Id;
			this.Text = Text;
		}
	}
	public partial class BattleBaseTipsLanguageCfgCollection : LocalizeCollectionBase<BattleBaseTipsLanguageCfg>
	{
		private const string dataPath = "strings/{0}/BattleBaseTipsLanguage";
		private Dictionary<int, BattleBaseTipsLanguageCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadLocalizeTable<BattleBaseTipsLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BattleBaseTipsLanguageCfg>();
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

			var config = await DataTableManager.LoadLocalizeTableAsync<BattleBaseTipsLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BattleBaseTipsLanguageCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public BattleBaseTipsLanguageCfg GetDataById(int id)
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