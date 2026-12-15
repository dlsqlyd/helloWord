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
	public class SeasonBattleBaseCupCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "oldCup")]
		public List<int> OldCup { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "newCup")]
		public int NewCup { get; private set; }

		public SeasonBattleBaseCupCfg()
		{
		}

		[SerializationConstructor]
		public SeasonBattleBaseCupCfg(int Id, List<int> OldCup, int NewCup)
		{
			this.Id = Id;
			this.OldCup = OldCup;
			this.NewCup = NewCup;
		}
	}
	public partial class SeasonBattleBaseCupCfgCollection : CfgCollectionBase<SeasonBattleBaseCupCfg>
	{
		private const string dataPath = "SeasonBattleBaseCup";
		private Dictionary<int, SeasonBattleBaseCupCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<SeasonBattleBaseCupCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SeasonBattleBaseCupCfg>();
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

			var config = await DataTableManager.LoadTableAsync<SeasonBattleBaseCupCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SeasonBattleBaseCupCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public SeasonBattleBaseCupCfg GetDataById(int id)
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