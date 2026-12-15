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
	public class BattleBaseScoreValueKCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "down")]
		public int Down { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "top")]
		public int Top { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "valueK")]
		public int ValueK { get; private set; }

		public BattleBaseScoreValueKCfg()
		{
		}

		[SerializationConstructor]
		public BattleBaseScoreValueKCfg(int Id, int Down, int Top, int ValueK)
		{
			this.Id = Id;
			this.Down = Down;
			this.Top = Top;
			this.ValueK = ValueK;
		}
	}
	public partial class BattleBaseScoreValueKCfgCollection : CfgCollectionBase<BattleBaseScoreValueKCfg>
	{
		private const string dataPath = "BattleBaseScoreValueK";
		private Dictionary<int, BattleBaseScoreValueKCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<BattleBaseScoreValueKCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BattleBaseScoreValueKCfg>();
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

			var config = await DataTableManager.LoadTableAsync<BattleBaseScoreValueKCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BattleBaseScoreValueKCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public BattleBaseScoreValueKCfg GetDataById(int id)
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